using Adaptive.SqlMaker;
using Provident.Foundations.Sql.Schema.DOM.Enumerations;
using Provident.Foundations.SqlServer.Schema;

if (args.Length != 1)
    throw new ArgumentException("Pass the generated C# output file path.");

using var entityOptions = new SqlDataProjectOptions { EntityNamespace = "Generated.Entities" };
using var entityProfile = new SqlDataProjectTableProfile { TableName = "sales.Orders", QualifiedName = "[sales].[Orders]", DataDefinitionClassName = "OrderEntity" };
using var entityTable = Table("sales", "Orders", Column("OrderId", SqlDataTypes.Int, columnId: 1), Column("Name", SqlDataTypes.NVarCharOrSysName, nullable: true, maxLength: 100, columnId: 2));
string entityCode = SqlMakerCodeGenerator.GenerateEntityClass(entityOptions, entityProfile, entityTable);
Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(args[0]))!);
File.WriteAllText(args[0], entityCode);

using var collisionProfile = new SqlDataProjectTableProfile { TableName = "Orders", DataDefinitionClassName = "Orders" };
using var collisionTable = Table("sales", "Orders", Column("Orders", SqlDataTypes.Int, columnId: 1));
Throws<ArgumentException>(() => SqlMakerCodeGenerator.GenerateEntityClass(entityOptions, collisionProfile, collisionTable));

using var wrongNameProfile = new SqlDataProjectTableProfile { TableName = "other.Orders", DataDefinitionClassName = "Order" };
Throws<ArgumentException>(() => SqlMakerCodeGenerator.GenerateEntityClass(entityOptions, wrongNameProfile, entityTable));
Throws<ArgumentException>(() => SqlMakerCodeGenerator.GenerateStoredProcedures(new SqlDataProjectOptions(), wrongNameProfile, entityTable));
using var wrongQualifiedProfile = new SqlDataProjectTableProfile { TableName = "Orders", QualifiedName = "other.Orders", DataDefinitionClassName = "Order" };
Throws<ArgumentException>(() => SqlMakerCodeGenerator.GenerateEntityClass(entityOptions, wrongQualifiedProfile, entityTable));

using var sqlOptions = new SqlDataProjectOptions();
using var fixedProfile = new SqlDataProjectTableProfile { TableName = "T", InsertSpName = "InsertT" };
CheckLengthFailure(SqlDataTypes.Char, -1, false, fixedProfile, sqlOptions);
CheckLengthFailure(SqlDataTypes.NChar, -1, false, fixedProfile, sqlOptions);
CheckLengthFailure(SqlDataTypes.Binary, -1, false, fixedProfile, sqlOptions);
CheckLengthFailure(SqlDataTypes.NChar, 3, false, fixedProfile, sqlOptions);
CheckLengthFailure(SqlDataTypes.NChar, 8002, false, fixedProfile, sqlOptions);
CheckLengthFailure(SqlDataTypes.NVarCharOrSysName, 8002, false, fixedProfile, sqlOptions);

using var widthProfile = new SqlDataProjectTableProfile { TableName = "T", InsertSpName = "InsertT" };
string maxVarchar = SqlMakerCodeGenerator.GenerateStoredProcedures(sqlOptions, widthProfile, Table("dbo", "T", Column("Text", SqlDataTypes.VarChar, maxLength: -1, columnId: 1)))[0].Source;
Check(maxVarchar.Contains("@Text VARCHAR(MAX)", StringComparison.Ordinal), "Variable-length MAX was rejected or lost.");
string ncharMax = SqlMakerCodeGenerator.GenerateStoredProcedures(sqlOptions, widthProfile, Table("dbo", "T", Column("Text", SqlDataTypes.NChar, maxLength: 8000, columnId: 1)))[0].Source;
Check(ncharMax.Contains("@Text NCHAR(4000)", StringComparison.Ordinal), "NCHAR maximum length conversion failed.");

using var unsafeIdProfile = new SqlDataProjectTableProfile { TableName = "dbo.Records", IdField = "Id", UpdateSpName = "UpdateRecord", DeleteSpName = "DeleteRecord" };
var unsafeIdTable = Table("dbo", "Records", Column("Id", SqlDataTypes.Int, identity: true, columnId: 1), Column("Value", SqlDataTypes.Int, columnId: 2));
Throws<NotSupportedException>(() => SqlMakerCodeGenerator.GenerateStoredProcedures(sqlOptions, unsafeIdProfile, unsafeIdTable));
unsafeIdTable.Dispose();

using var uniqueIdProfile = new SqlDataProjectTableProfile { TableName = "[dbo].[Records]", QualifiedName = "dbo.Records", IdField = "Id", UpdateSpName = "UpdateRecord", DeleteSpName = "DeleteRecord" };
var uniqueIdTable = Table("dbo", "Records", Column("Id", SqlDataTypes.Int, identity: true, columnId: 1), Column("Value", SqlDataTypes.Int, columnId: 2));
uniqueIdTable.Indexes.Add(UniqueConstraint(uniqueIdTable.Columns["Id"]!, 1));
var safeProcedures = SqlMakerCodeGenerator.GenerateStoredProcedures(sqlOptions, uniqueIdProfile, uniqueIdTable);
Check(safeProcedures.Count == 2, "Unique-key update/delete procedures were not generated.");
Check(safeProcedures[0].Source.Contains("WHERE [Id] = @Id", StringComparison.Ordinal), "Unique-key update predicate missing.");
Check(safeProcedures[1].Source.Contains("DELETE FROM [dbo].[Records] WHERE [Id] = @Id;", StringComparison.Ordinal), "Unique-key delete predicate missing.");
uniqueIdTable.Dispose();

using var compositeProfile = new SqlDataProjectTableProfile { TableName = "Records", IdField = "Id", DeleteSpName = "DeleteRecord" };
var compositeTable = Table("dbo", "Records", Column("Id", SqlDataTypes.Int, columnId: 1), Column("TenantId", SqlDataTypes.Int, columnId: 2));
var composite = new SqlIndex { IsUnique = true, IsUniqueConstraint = true };
composite.Columns!.Add(new SqlIndexColumn { TableColumnId = 1, KeyOrdinal = 1, TableColumn = compositeTable.Columns["Id"] });
composite.Columns.Add(new SqlIndexColumn { TableColumnId = 2, KeyOrdinal = 2, TableColumn = compositeTable.Columns["TenantId"] });
compositeTable.Indexes.Add(composite);
Throws<NotSupportedException>(() => SqlMakerCodeGenerator.GenerateStoredProcedures(sqlOptions, compositeProfile, compositeTable));
compositeTable.Dispose();

var invalidIdentityTable = Table("dbo", "Records", Column("Id", SqlDataTypes.Int, identity: true, columnId: 1), Column("Id2", SqlDataTypes.Int, identity: true, columnId: 2));
using var invalidIdentityProfile = new SqlDataProjectTableProfile { TableName = "Records", InsertSpName = "InsertRecord" };
Throws<ArgumentException>(() => SqlMakerCodeGenerator.GenerateStoredProcedures(sqlOptions, invalidIdentityProfile, invalidIdentityTable));
invalidIdentityTable.Dispose();

Console.WriteLine("SQL Maker hardening edge checks passed; generated entity source written.");

static void CheckLengthFailure(SqlDataTypes type, short length, bool nullable, SqlDataProjectTableProfile profile, SqlDataProjectOptions options)
{
    var table = Table("dbo", "T", Column("Value", type, nullable: nullable, maxLength: length, columnId: 1));
    try { Throws<ArgumentException>(() => SqlMakerCodeGenerator.GenerateStoredProcedures(options, profile, table)); }
    finally { table.Dispose(); }
}

static SqlIndex UniqueConstraint(SqlColumn column, int columnId)
{
    var index = new SqlIndex { IsUnique = true, IsPrimaryKey = true };
    index.Columns!.Add(new SqlIndexColumn { TableColumnId = columnId, TableColumn = column, KeyOrdinal = 1 });
    return index;
}

static SqlTable Table(string schema, string name, params SqlColumn[] columns)
{
    var table = new SqlTable { Schema = schema, TableName = name };
    foreach (SqlColumn column in columns) table.Columns.Add(column);
    return table;
}

static SqlColumn Column(string name, SqlDataTypes type, bool nullable = false, short maxLength = 0, bool identity = false, int columnId = 0) => new()
{
    ColumnName = name, TypeId = (int)type, IsNullable = nullable, MaxLength = maxLength, IsIdentity = identity, ColumnId = columnId
};

static void Check(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
}

static void Throws<TException>(Action action) where TException : Exception
{
    try { action(); }
    catch (TException) { return; }
    throw new InvalidOperationException($"Expected {typeof(TException).Name}.");
}
