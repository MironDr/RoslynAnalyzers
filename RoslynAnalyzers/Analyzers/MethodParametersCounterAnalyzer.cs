using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using RoslynAnalyzers.RuleSets.RulesCollection;

namespace RoslynAnalyzers.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class MethodParametersCounterAnalyzer : MethodParametersAnalyzer
{
    
    protected override void Register(AnalysisContext context)
    {
        context.RegisterSyntaxNodeAction(AnalyzeSyntax, SyntaxKind.MethodDeclaration);
    }

    private void AnalyzeSyntax(SyntaxNodeAnalysisContext context)
    {
        if(context.Node is not MethodDeclarationSyntax methodDeclarationSyntax)
            return;
        
        if(methodDeclarationSyntax.ParameterList.Parameters.Count != 1)
            return;
        
        var diagnostic = Diagnostic.Create(RulesCollection.Parameter.ParameterCounter,
            methodDeclarationSyntax.ParameterList.Parameters.First().Identifier.GetLocation(), 
            methodDeclarationSyntax.Identifier.Text, methodDeclarationSyntax.ParameterList.Parameters.Count);
        
        context.ReportDiagnostic(diagnostic);
    }
}