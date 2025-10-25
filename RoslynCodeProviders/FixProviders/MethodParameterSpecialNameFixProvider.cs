using System.Collections.Immutable;
using System.Composition;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Rename;
using RoslynAnalyzers.Analyzers;
using RoslynAnalyzers.RuleSets.RulesCollection;

namespace RoslynCodeProviders.FixProviders;

[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(MethodParameterSpecialNameFixProvider)), Shared]
public abstract class MethodParameterSpecialNameFixProvider : MethodParameterFixProvider
{
    private const string SuggestedName = "helloWorld";
    
    public override ImmutableArray<string> FixableDiagnosticIds { get; } =
        [RulesCollection.Parameter.ParameterSpecialNameTrigger.Id];
    
    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        var diagnostic = context.Diagnostics.Single();
        
        var diagnosticSpan = diagnostic.Location.SourceSpan;
        
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        
        var diagnosticNode = root?.FindNode(diagnosticSpan);
        
        if (diagnosticNode is not MethodDeclarationSyntax declaration)
            return;
        
        context.RegisterCodeFix(
            CodeAction.Create(
                title: string.Format(Resources.Resources.AB0001CodeFixTitle, RulesCollection.Parameter.ParameterSpecialNameTrigger.Title, SuggestedName),
                createChangedSolution: c => SanitizeCompanyNameAsync(context.Document, declaration, c),
                equivalenceKey: nameof(Resources.Resources.AB0001CodeFixTitle)),
            diagnostic);
    }
    
    private async Task<Solution> SanitizeCompanyNameAsync(Document document,
        MethodDeclarationSyntax methodDeclarationSyntax, CancellationToken cancellationToken)
    {
        var parameter = methodDeclarationSyntax.ParameterList.Parameters.First(p =>
            p.Identifier.Text == MethodParametersSpecialNameTriggerAnalyzer.InvalidName
        );
        
        var newName = parameter.Identifier.Text.Replace(MethodParametersSpecialNameTriggerAnalyzer.InvalidName, SuggestedName);
        
        var semanticModel = await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);
       
        var typeSymbol = semanticModel?.GetDeclaredSymbol(parameter, cancellationToken);
        if (typeSymbol == null) return document.Project.Solution;
        
        var newSolution = await Renamer
            .RenameSymbolAsync(
                document.Project.Solution, 
                typeSymbol,
                new SymbolRenameOptions(), 
                newName,
                cancellationToken)
            .ConfigureAwait(false);
        
        return newSolution;
    }
    
}