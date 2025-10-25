using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using RoslynAnalyzers.RuleSets.RulesCollection;

namespace RoslynAnalyzers.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class MethodParametersSpecialNameTriggerAnalyzer : MethodParametersAnalyzer
{
    public const string InvalidName = "HelloWorld";
    
    protected override void Register(AnalysisContext context)
    {
        context.RegisterSyntaxNodeAction(AnalyzeSyntax, SyntaxKind.MethodDeclaration);
    }
    
    private void AnalyzeSyntax(SyntaxNodeAnalysisContext context)
    {
        if(context.Node is not MethodDeclarationSyntax methodDeclarationSyntax)
            return;
        
        var methodDeclaration = methodDeclarationSyntax.Identifier;
        
        var parameter = methodDeclarationSyntax.ParameterList.Parameters
            .FirstOrDefault(p => p.Identifier.Text == InvalidName);

        if (parameter == null)
            return;
        
        var diagnostic = Diagnostic.Create(RulesCollection.Parameter.ParameterSpecialNameTrigger,
            parameter.GetLocation(), 
            methodDeclaration.Text, InvalidName);
        
        context.ReportDiagnostic(diagnostic);
     
    }

}