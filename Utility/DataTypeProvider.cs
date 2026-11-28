using System.Collections.Concurrent;
using Provident.Foundations.Constants;

namespace Provident.Foundations.Utility;

/// <summary>
/// Resolves well-known .NET type names (C#, VB, and CLR forms) to <see cref="Type"/> instances.
/// </summary>
/// <remarks>
/// This implementation is whitelist-based to avoid runtime assembly scanning and to remain trim/AOT friendly.
/// </remarks>
public static class DataTypeProvider
{
    #region Constants

    private const char GenericCloseChar = '>';
    private const char NullableSuffixChar = '?';

    private const string NullableGenericPrefix = "Nullable<";
    private const string NullableVbPrefix = "Nullable" + CharacterConstants.OpenParen + "Of" + CharacterConstants.Space;

    private const string AliasBool = "bool";
    private const string AliasBoolean = "Boolean";
    private const string AliasByte = "byte";
    private const string AliasBytePascal = "Byte";
    private const string AliasChar = "char";
    private const string AliasCharPascal = "Char";
    private const string AliasDate = "Date";
    private const string AliasDateTime = "DateTime";
    private const string AliasDateTimeOffset = "DateTimeOffset";
    private const string AliasDecimal = "decimal";
    private const string AliasDecimalPascal = "Decimal";
    private const string AliasDouble = "double";
    private const string AliasDoublePascal = "Double";
    private const string AliasFloat = "float";
    private const string AliasGuid = "Guid";
    private const string AliasInt = "int";
    private const string AliasInteger = "Integer";
    private const string AliasIntPtr = "IntPtr";
    private const string AliasInt16 = "Int16";
    private const string AliasInt32 = "Int32";
    private const string AliasInt64 = "Int64";
    private const string AliasLong = "Long";
    private const string AliasNint = "nint";
    private const string AliasNuint = "nuint";
    private const string AliasObject = "object";
    private const string AliasObjectPascal = "Object";
    private const string AliasSbyte = "sbyte";
    private const string AliasSByte = "SByte";
    private const string AliasShort = "short";
    private const string AliasSingle = "Single";
    private const string AliasString = "string";
    private const string AliasStringPascal = "String";
    private const string AliasTimeSpan = "TimeSpan";
    private const string AliasUInt = "uint";
    private const string AliasUInteger = "UInteger";
    private const string AliasUIntPtr = "UIntPtr";
    private const string AliasUInt16 = "UInt16";
    private const string AliasUInt32 = "UInt32";
    private const string AliasUInt64 = "UInt64";
    private const string AliasUlong = "ulong";
    private const string AliasULong = "ULong";
    private const string AliasUshort = "ushort";
    private const string AliasUShort = "UShort";

    private const string SystemBoolean = "System.Boolean";
    private const string SystemByte = "System.Byte";
    private const string SystemChar = "System.Char";
    private const string SystemDateTime = "System.DateTime";
    private const string SystemDateTimeOffset = "System.DateTimeOffset";
    private const string SystemDecimal = "System.Decimal";
    private const string SystemDouble = "System.Double";
    private const string SystemGuid = "System.Guid";
    private const string SystemIntPtr = "System.IntPtr";
    private const string SystemInt16 = "System.Int16";
    private const string SystemInt32 = "System.Int32";
    private const string SystemInt64 = "System.Int64";
    private const string SystemObject = "System.Object";
    private const string SystemSByte = "System.SByte";
    private const string SystemSingle = "System.Single";
    private const string SystemString = "System.String";
    private const string SystemTimeSpan = "System.TimeSpan";
    private const string SystemUIntPtr = "System.UIntPtr";
    private const string SystemUInt16 = "System.UInt16";
    private const string SystemUInt32 = "System.UInt32";
    private const string SystemUInt64 = "System.UInt64";

    #endregion

    #region Type Name Map

    private static readonly Dictionary<string, Type> _standardDotNetTypeNames = new(StringComparer.OrdinalIgnoreCase)
    {
        [AliasString] = typeof(string),
        [AliasStringPascal] = typeof(string),
        [SystemString] = typeof(string),

        [AliasObject] = typeof(object),
        [AliasObjectPascal] = typeof(object),
        [SystemObject] = typeof(object),

        [AliasBool] = typeof(bool),
        [AliasBoolean] = typeof(bool),
        [SystemBoolean] = typeof(bool),

        [AliasByte] = typeof(byte),
        [AliasBytePascal] = typeof(byte),
        [SystemByte] = typeof(byte),

        [AliasSbyte] = typeof(sbyte),
        [AliasSByte] = typeof(sbyte),
        [SystemSByte] = typeof(sbyte),

        [AliasShort] = typeof(short),
        [AliasInt16] = typeof(short),
        [SystemInt16] = typeof(short),

        [AliasUshort] = typeof(ushort),
        [AliasUShort] = typeof(ushort),
        [AliasUInt16] = typeof(ushort),
        [SystemUInt16] = typeof(ushort),

        [AliasInt] = typeof(int),
        [AliasInteger] = typeof(int),
        [AliasInt32] = typeof(int),
        [SystemInt32] = typeof(int),

        [AliasUInt] = typeof(uint),
        [AliasUInteger] = typeof(uint),
        [AliasUInt32] = typeof(uint),
        [SystemUInt32] = typeof(uint),

        [AliasLong] = typeof(long),
        [AliasInt64] = typeof(long),
        [SystemInt64] = typeof(long),

        [AliasUlong] = typeof(ulong),
        [AliasULong] = typeof(ulong),
        [AliasUInt64] = typeof(ulong),
        [SystemUInt64] = typeof(ulong),

        [AliasNint] = typeof(nint),
        [AliasIntPtr] = typeof(nint),
        [SystemIntPtr] = typeof(nint),

        [AliasNuint] = typeof(nuint),
        [AliasUIntPtr] = typeof(nuint),
        [SystemUIntPtr] = typeof(nuint),

        [AliasFloat] = typeof(float),
        [AliasSingle] = typeof(float),
        [SystemSingle] = typeof(float),

        [AliasDouble] = typeof(double),
        [AliasDoublePascal] = typeof(double),
        [SystemDouble] = typeof(double),

        [AliasDecimal] = typeof(decimal),
        [AliasDecimalPascal] = typeof(decimal),
        [SystemDecimal] = typeof(decimal),

        [AliasChar] = typeof(char),
        [AliasCharPascal] = typeof(char),
        [SystemChar] = typeof(char),

        [AliasDateTime] = typeof(DateTime),
        [AliasDate] = typeof(DateTime),
        [SystemDateTime] = typeof(DateTime),

        [AliasDateTimeOffset] = typeof(DateTimeOffset),
        [SystemDateTimeOffset] = typeof(DateTimeOffset),

        [AliasTimeSpan] = typeof(TimeSpan),
        [SystemTimeSpan] = typeof(TimeSpan),

        [AliasGuid] = typeof(Guid),
        [SystemGuid] = typeof(Guid),
    };

    #endregion

    #region Public API

    /// <summary>
    /// Attempts to resolve a supported textual type name to a <see cref="Type"/>.
    /// </summary>
    /// <param name="typeName">A candidate type name in C#, VB, or CLR form.</param>
    /// <param name="resolvedType">Resolved <see cref="Type"/> when successful; otherwise <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if resolution succeeded; otherwise <see langword="false"/>.</returns>
    public static bool TryResolveType(string? typeName, out Type? resolvedType)
    {
        resolvedType = null;

        if (string.IsNullOrWhiteSpace(typeName))
        {
            return false;
        }

        string name = typeName.Trim();

        if (_standardDotNetTypeNames.TryGetValue(name, out Type? directType))
        {
            resolvedType = directType;
            return true;
        }

        return TryResolveNullableType(name, out resolvedType);
    }

    /// <summary>
    /// Resolves a type name and returns <see langword="null"/> when unresolved.
    /// </summary>
    public static Type? ResolveTypeOrDefault(string? typeName) =>
        TryResolveType(typeName, out Type? resolvedType) ? resolvedType : null;

    #endregion

    #region Private Helpers

    /// <summary>
    /// Attempts to resolve nullable forms:
    /// <c>T?</c>, <c>Nullable&lt;T&gt;</c>, and <c>Nullable(Of T)</c>.
    /// </summary>
    /// <param name="name">The normalized input name.</param>
    /// <param name="resolvedType">Resolved nullable type when successful.</param>
    /// <returns><see langword="true"/> when nullable syntax was valid and inner type resolved.</returns>
    private static bool TryResolveNullableType(string name, out Type? resolvedType)
    {
        resolvedType = null;

        if (name.EndsWith(NullableSuffixChar, StringComparison.Ordinal))
        {
            return TryResolveInner(name[..^1], out resolvedType);
        }

        if (name.StartsWith(NullableGenericPrefix, StringComparison.OrdinalIgnoreCase) &&
            name.EndsWith(GenericCloseChar, StringComparison.Ordinal))
        {
            return TryResolveInner(name[NullableGenericPrefix.Length..^1], out resolvedType);
        }

        if (name.StartsWith(NullableVbPrefix, StringComparison.OrdinalIgnoreCase) &&
            name.EndsWith(CharacterConstants.CloseParenChar, StringComparison.Ordinal))
        {
            return TryResolveInner(name[NullableVbPrefix.Length..^1], out resolvedType);
        }

        return false;
    }

    /// <summary>
    /// Resolves an inner type token and converts it to nullable form when applicable.
    /// </summary>
    /// <param name="innerTypeName">The inner type token (for example, <c>int</c>).</param>
    /// <param name="resolvedType">Resolved nullable or reference type.</param>
    /// <returns><see langword="true"/> when the inner type can be resolved.</returns>
    private static bool TryResolveInner(string innerTypeName, out Type? resolvedType)
    {
        resolvedType = null;

        if (!TryResolveType(innerTypeName.Trim(), out Type? innerType) || innerType is null)
        {
            return false;
        }

        resolvedType = ToNullableType(innerType);
        return resolvedType is not null;
    }

    /// <summary>
    /// Converts a value type to <see cref="Nullable{T}"/>; reference types are returned as-is.
    /// </summary>
    /// <param name="type">The source type.</param>
    /// <returns>A nullable value type or the original reference type.</returns>
    private static Type? ToNullableType(Type type)
    {
        if (!type.IsValueType)
        {
            return type;
        }

        if (Nullable.GetUnderlyingType(type) is not null)
        {
            return type;
        }

        return typeof(Nullable<>).MakeGenericType(type);
    }

    #endregion
}
