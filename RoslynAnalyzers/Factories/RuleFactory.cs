using Microsoft.CodeAnalysis;

namespace RoslynAnalyzers.Factories;

public static class RuleFactory
{
    public static DiagnosticDescriptor CreateRule(
        string id, 
        LocalizableString title, 
        LocalizableString message,
        string category,
        DiagnosticSeverity severity = DiagnosticSeverity.Info,
        bool isEnabledByDefault = true,
        LocalizableString? description = null)
    {
       return new DiagnosticDescriptor(id, title, message, category, severity, isEnabledByDefault, description);
    }
}