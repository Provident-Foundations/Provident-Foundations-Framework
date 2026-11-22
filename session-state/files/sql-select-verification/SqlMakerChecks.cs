using Adaptive.SqlMaker;
using Provident.Foundations.Collections;

internal static class SqlMakerChecks
{
    public static void Run()
    {
        CheckSchemaLookupsAndExplicitAmbiguity();
        CheckValidationAndAtomicRanges();
        CheckMutableIdentityAndMutationPaths();
        CheckReentrantCollectionNotifications();
        CheckReaderWriterRoundTripAndLegacy();
        Console.WriteLine("SQL Maker schema identity, validation, mutation, and persistence checks passed.");
    }

    private static void CheckSchemaLookupsAndExplicitAmbiguity()
    {
        var tables = new SqlDataProjectTableCollection();
        var dbo = new SqlDataProjectTable { Name = "Shared", Qualifier = "dbo" };
        var audit = new SqlDataProjectTable { Name = "Shared", Qualifier = "audit" };
        tables.Add(dbo);
        tables.Add(audit);
        Check(tables.Count == 2, "Same table name in different schemas should both be included.");
        Check(ReferenceEquals(dbo, tables["dbo", "Shared"]), "Schema lookup returned the wrong dbo table.");
        Check(ReferenceEquals(audit, tables["audit", "Shared"]), "Schema lookup returned the wrong audit table.");
        Check(tables.Contains("Shared") && tables.Contains("dbo", "Shared"), "Contains should support legacy and schema-aware lookup.");
        Expect<InvalidOperationException>(() => _ = tables["Shared"], "Ambiguous unqualified get did not report ambiguity.");
        Expect<InvalidOperationException>(() => tables.Remove("Shared"), "Ambiguous unqualified remove did not report ambiguity.");
        Expect<InvalidOperationException>(() => tables["Shared"] = new SqlDataProjectTable { Name = "Shared", Qualifier = "dbo" }, "Ambiguous unqualified set did not report ambiguity.");
        NamedIndexCollection<SqlDataProjectTable> asBase = tables;
        Expect<InvalidOperationException>(() => _ = asBase["Shared"], "Base-typed ambiguous get bypassed ambiguity reporting.");
        Expect<InvalidOperationException>(() => asBase.Remove("Shared"), "Base-typed ambiguous remove bypassed ambiguity reporting.");
        tables.Remove("dbo", "Shared");
        Check(ReferenceEquals(audit, tables["Shared"]), "Unqualified lookup should work after the name becomes unique.");
    }

    private static void CheckValidationAndAtomicRanges()
    {
        var tables = new SqlDataProjectTableCollection();
        tables.Add(new SqlDataProjectTable { Name = "Only", Qualifier = "dbo" });
        Expect<ArgumentException>(() => tables.Add(new SqlDataProjectTable { Name = "Only", Qualifier = "dbo" }), "Duplicate identity was silently ignored.");
        Expect<ArgumentException>(() => tables.Add(new SqlDataProjectTable { Name = "" }), "Invalid name was silently ignored.");
        Expect<ArgumentException>(() => tables.AddRange(new[]
        {
            new SqlDataProjectTable { Name = "New" },
            new SqlDataProjectTable { Name = "New" }
        }), "Duplicate range did not fail.");
        Check(tables.Count == 1, "Failed AddRange partially changed the collection.");
        NamedIndexCollection<SqlDataProjectTable> asBase = tables;
        Expect<ArgumentException>(() => asBase.AddRange(new[]
        {
            new SqlDataProjectTable { Name = "BaseRange" },
            new SqlDataProjectTable { Name = "BaseRange" }
        }), "Base-typed AddRange bypassed duplicate checks.");
        Check(tables.Count == 1, "Base-typed failed AddRange partially changed the collection.");
    }

    private static void CheckMutableIdentityAndMutationPaths()
    {
        var tables = new SqlDataProjectTableCollection();
        var item = new SqlDataProjectTable { Name = "Before", Qualifier = "old" };
        tables.Add(item);
        item.Name = "After";
        item.Qualifier = "new";
        Check(tables["old", "Before"] == null, "Old key remained after table identity mutation.");
        Check(ReferenceEquals(item, tables["new", "After"]), "Updated key was not rebuilt after mutation.");
        NamedIndexCollection<SqlDataProjectTable> asBase = tables;
        var renamed = new SqlDataProjectTable { Name = "After", Qualifier = "new" };
        asBase["After"] = renamed;
        Check(ReferenceEquals(renamed, tables["new", "After"]), "Base-typed string indexer replacement did not update the list.");
        asBase[0] = new SqlDataProjectTable { Name = "Replacement", Qualifier = "new" };
        Check(tables["new", "After"] == null && tables["new", "Replacement"] != null, "Base-typed integer indexer replacement left a stale key.");
        asBase.Insert(1, new SqlDataProjectTable { Name = "Second" });
        asBase.RemoveAt(0);
        Check(tables.Count == 1 && tables["Second"] != null, "Base-typed RemoveAt left the index inconsistent.");
        asBase.RemoveRange(0, 1);
        Check(tables.Count == 0, "Base-typed RemoveRange did not update the collection.");
        tables.Add(new SqlDataProjectTable { Name = "Third" });
        asBase.RemoveAll(table => table.Name == "Third");
        Check(tables.Count == 0, "Base-typed RemoveAll did not update the collection.");

        var mutable = new SqlDataProjectTable { Name = "Changed", Qualifier = "schema" };
        tables.Add(mutable);
        mutable.Name = "";
        Expect<ArgumentException>(() => _ = tables.Contains("schema", "Changed"), "Invalid mutation was not reported.");

        var collidingTables = new SqlDataProjectTableCollection
        {
            new() { Name = "Duplicate", Qualifier = "one" },
            new() { Name = "Other", Qualifier = "two" }
        };
        collidingTables[1].Name = "Duplicate";
        collidingTables[1].Qualifier = "one";
        Expect<InvalidOperationException>(() => _ = collidingTables["one", "Duplicate"], "Mutation-created duplicate identity was not reported.");
    }

    private static void CheckReentrantCollectionNotifications()
    {
        var tables = new SqlDataProjectTableCollection();
        var added = new SqlDataProjectTable { Name = "Reentrant", Qualifier = "events" };
        bool observed = false;
        tables.CollectionChanged += (_, _) =>
        {
            if (tables.Count == 1)
            {
                observed = ReferenceEquals(added, tables["events", "Reentrant"]);
            }
        };

        tables.Add(added);
        Check(observed, "A CollectionChanged handler could not resolve the table during Add.");
        Check(tables.Count == 1 && ReferenceEquals(added, tables["events", "Reentrant"]), "Reentrant lookup left Add inconsistent.");

        var inserted = new SqlDataProjectTable { Name = "Inserted", Qualifier = "events" };
        tables.Insert(0, inserted);
        Check(tables.Count == 2 && ReferenceEquals(inserted, tables["events", "Inserted"]), "Insert notification left the schema index inconsistent.");
    }

    private static void CheckReaderWriterRoundTripAndLegacy()
    {
        string fileName = Path.Combine(AppContext.BaseDirectory, $"{Guid.NewGuid():N}.adbx");
        try
        {
            var tables = new SqlDataProjectTableCollection
            {
                new() { Name = "Shared", Qualifier = "dbo" },
                new() { Name = "Shared", Qualifier = "audit" },
                new() { Name = "Legacy" }
            };
            using (var writer = new SqlDataProjectWriter())
            {
                Check(writer.WriteTables(tables) && writer.WriteFile(fileName), "Could not write SQL Maker tables.");
            }
            var restored = new SqlDataProjectTableCollection();
            using (var reader = new SqlDataProjectReader())
            {
                Check(reader.ReadFile(fileName) && reader.ReadTables(restored), "Could not read SQL Maker tables.");
            }
            Check(restored.Count == 3, "Round trip lost tables.");
            Check(restored["dbo", "Shared"]?.Qualifier == "dbo", "dbo qualifier did not round-trip.");
            Check(restored["audit", "Shared"]?.Qualifier == "audit", "audit qualifier did not round-trip.");
            Expect<InvalidOperationException>(() => _ = restored["Shared"], "Ambiguous round-trip lookup did not report ambiguity.");
            Check(restored["Legacy"]?.Name == "Legacy", "Unique legacy lookup failed.");

            File.WriteAllText(fileName, "<DatabaseProject><Table name=\"Legacy\" /></DatabaseProject>");
            var legacy = new SqlDataProjectTableCollection();
            using var legacyReader = new SqlDataProjectReader();
            Check(legacyReader.ReadFile(fileName) && legacyReader.ReadTables(legacy), "Could not read legacy root-level table.");
            Check(legacy.Count == 1 && legacy["Legacy"]?.Name == "Legacy", "Legacy unqualified table was not retained.");
        }
        finally
        {
            if (File.Exists(fileName))
                File.Delete(fileName);
        }
    }

    private static void Check(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }

    private static void Expect<TException>(Action action, string message) where TException : Exception
    {
        try
        {
            action();
        }
        catch (TException)
        {
            return;
        }
        throw new InvalidOperationException(message);
    }
}
