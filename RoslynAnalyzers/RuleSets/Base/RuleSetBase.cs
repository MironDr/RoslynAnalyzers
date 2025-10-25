using System.Collections.Generic;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using RoslynAnalyzers.Factories;
using RoslynAnalyzers.Utilities;

namespace RoslynAnalyzers.RuleSets.Base;

public abstract class RuleSetBase
{
    public abstract string Category { get; }
    
    private readonly List<DiagnosticDescriptor> _rules = [];

    public ImmutableArray<DiagnosticDescriptor> Rules => [.._rules];

    protected DiagnosticDescriptor CreateRule(
        string id,
        string title,
        string message,
        string? description = null,
        DiagnosticSeverity severity = DiagnosticSeverity.Warning,
        bool isEnabledByDefault = true
        )
    {
        var rule = RuleFactory.CreateRule(id, Localizer.LocalizeString(title),
            Localizer.LocalizeString(message),
            Category, severity, isEnabledByDefault,
            string.IsNullOrEmpty(description) ? description : Localizer.LocalizeString(description!));
        
        _rules.Add(rule);
        
        return rule;
    }
}