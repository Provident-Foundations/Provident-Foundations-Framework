using Provident.Foundation.Sql.Schema.DOM.Expressions;
using Provident.Foundation.Sql.Schema.DOM.Enumerations;
using Provident.Foundations.Sql.Schema.DOM.Enumerations;
using Provident.Foundations.Sql.Schema.DOM.Clauses;
using Provident.Foundations.Sql.Schema.DOM.IO;
using Provident.Foundations.Sql.Schema.DOM.Statements;
using Provident.Foundations.Sql.Schema.DOM.Expressions;
using Provident.Foundations.SqlServer.CodeDom.CodeProvider;

static void Check(bool condition, string message)
{
    if (!condition) throw new Exception(message);
}

using var provider = new TransactSqlCodeProvider();
using var statement = new SqlCodeSelectStatement();
statement.SelectClause.SelectItemsList.AddExpression(new SqlCodeLiteralExpression("category"));
statement.SelectClause.SelectItemsList.AddExpression(new SqlCodeLiteralExpression("COUNT(*)"));
statement.FromClause.SourceTable = new SqlCodeTableReferenceExpression("dbo", "Events");
statement.FromClause.Joins!.Add(new SqlCodeJoinClause(new SqlCodeTableReferenceExpression("dbo", "Regions"), new SqlCodeTableColumnReferenceExpression("Events", "RegionId"), new SqlCodeTableColumnReferenceExpression("Regions", "Id"), false) { Operator = SqlComparisonOperator.EqualTo });
statement.WhereClause.Conditions.Add(new SqlCodeConditionListExpression(new SqlCodeConditionExpression(new SqlCodeLiteralExpression("active"), new SqlCodeLiteralExpression("1"), SqlComparisonOperator.EqualTo), SqlConditionOperator.And));
statement.WhereClause.Conditions.Add(new SqlCodeConditionListExpression(new SqlCodeConditionExpression(new SqlCodeLiteralExpression("visible"), new SqlCodeLiteralExpression("1"), SqlComparisonOperator.EqualTo), SqlConditionOperator.NotSpecified));
statement.GroupByExpressions.Add(new SqlCodeLiteralExpression("category"));
statement.GroupByExpressions.Add(new SqlCodeLiteralExpression("region"));
statement.OrderByItems.Add(new SqlCodeOrderByItem(new SqlCodeLiteralExpression("category")));
statement.OrderByItems.Add(new SqlCodeOrderByItem(new SqlCodeLiteralExpression("COUNT(*)"), true));
using var sync = new SqlWriter(provider);
sync.WriteStatement(statement);
string sql = sync.GetGeneratedSql();
Check(sql.Contains("category,") && sql.Contains("COUNT(*)\r\n") && !sql.Contains("COUNT(*),"), "Invalid select list: " + sql);
Check(sql.Contains("JOIN [dbo].[Regions]") && sql.Contains("(active = 1) AND"), "Invalid join or WHERE: " + sql);
Check(sql.Contains("GROUP BY category, region"), "Missing group: " + sql);
Check(sql.Contains("ORDER BY category ASC, COUNT(*) DESC"), "Missing order: " + sql);
Check(sql.IndexOf("GROUP BY", StringComparison.Ordinal) < sql.IndexOf("ORDER BY", StringComparison.Ordinal), "Wrong clause order");
using var asyncWriter = new SqlWriter(provider);
await asyncWriter.WriteStatementAsync(statement);
Check(sql == asyncWriter.GetGeneratedSql(), "Sync and async results differ");
using var clone = statement.Clone();
((SqlCodeLiteralExpression)statement.GroupByExpressions[0]).Expression = "modified";
((SqlCodeLiteralExpression)statement.OrderByItems[0].Expression).Expression = "modified";
((SqlCodeLiteralExpression)statement.WhereClause.Conditions[0].Expression!.LeftExpression!).Expression = "modified";
using var cloneWriter = new SqlWriter(provider);
cloneWriter.WriteStatement(clone);
Check(cloneWriter.GetGeneratedSql() == sql, "Clone did not preserve independent expressions");
statement.Dispose();
using var postDisposeWriter = new SqlWriter(provider);
postDisposeWriter.WriteStatement(clone);
Check(postDisposeWriter.GetGeneratedSql() == sql, "Disposing the original invalidated the clone");
using var empty = new SqlCodeSelectStatement();
empty.SelectClause.SelectItemsList.AddSelectAllExpression();
using var emptyWriter = new SqlWriter(provider);
emptyWriter.WriteStatement(empty);
string emptySql = emptyWriter.GetGeneratedSql();
Check(!emptySql.Contains("GROUP BY") && !emptySql.Contains("ORDER BY") && !emptySql.Contains("*,"), "Unexpected empty clause or comma: " + emptySql);
Console.WriteLine("SELECT grouping, ordering, cloning, empty clauses, and sync/async checks passed.");
SqlMakerChecks.Run();
