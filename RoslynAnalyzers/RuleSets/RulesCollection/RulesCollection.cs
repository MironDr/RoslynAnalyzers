using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using RoslynAnalyzers.RuleSets.Base;

namespace RoslynAnalyzers.RuleSets.RulesCollection;

public static class RulesCollection
{
    public static readonly ParametersRuleSet Parameter = new();
    
    private static readonly RuleSetBase[] AllRuleSets = [Parameter];
    
    public static ImmutableArray<DiagnosticDescriptor> All =>
        [..AllRuleSets.SelectMany(rs => rs.Rules)];
    
    public static ImmutableArray<DiagnosticDescriptor> ByCategory(string category) =>
        [
            ..AllRuleSets
                .Where(rs => rs.Category == category)
                .SelectMany(rs => rs.Rules)
        ];
}