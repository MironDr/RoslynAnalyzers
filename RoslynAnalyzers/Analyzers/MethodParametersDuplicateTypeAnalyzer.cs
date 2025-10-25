using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using RoslynAnalyzers.RuleSets.RulesCollection;

namespace RoslynAnalyzers.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class MethodParametersDuplicateTypeAnalyzer : MethodParametersAnalyzer
{
    protected override void Register(AnalysisContext context)
    {
        context.RegisterOperationAction(AnalyzeOperation, OperationKind.MethodBody);
    }

    private void AnalyzeOperation(OperationAnalysisContext context)
    {
        if(context.Operation is not IMethodBodyOperation methodBodyOperation)
            return;

        if (methodBodyOperation.SemanticModel?.GetDeclaredSymbol(methodBodyOperation.Syntax) is not IMethodSymbol methodSymbol)
            return;
        
        
        var methodParameters = methodSymbol.Parameters;
        var typeCounts = methodParameters
            .Select(p => p.Type?.ToString())
            .Where(t => t != null)
            .GroupBy(t => t!)
            .ToDictionary(g => g.Key, g => g.Count());

        var duplicates = typeCounts.Where(kv => kv.Value >= 2).ToList();
        
        if(!duplicates.Any())
            return; 
        
        foreach (var dup in duplicates)
        {
            
            var diagnostic = Diagnostic.Create(
                RulesCollection.Parameter.ParameterDuplicateType,
                methodSymbol.Locations.First(),
                methodSymbol.Name,
                dup.Value,
                dup.Key
            );

            context.ReportDiagnostic(diagnostic);
        }
     
    }
}