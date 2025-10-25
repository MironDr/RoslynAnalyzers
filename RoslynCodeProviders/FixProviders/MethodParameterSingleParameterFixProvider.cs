using System.Collections.Immutable;
using System.Composition;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Rename;
using RoslynAnalyzers.Analyzers;
using RoslynAnalyzers.RuleSets.RulesCollection;
using SyntaxFactory = Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace RoslynCodeProviders.FixProviders;

[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(MethodParameterSingleParameterFixProvider)), Shared]
public class MethodParameterSingleParameterFixProvider : MethodParameterFixProvider
{
    public override ImmutableArray<string> FixableDiagnosticIds { get; } =
        [RulesCollection.Parameter.ParameterCounter.Id];
    
    private const string Suffix = "Duplicated";
    
    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        var diagnostic = context.Diagnostics.Single();
        
        var diagnosticSpan = diagnostic.Location.SourceSpan;
        
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        
        var diagnosticNode = root?.FindNode(diagnosticSpan);
        
        
        if (diagnosticNode is not ParameterSyntax parameterSyntax)
            return;
        
        var methodDeclaration = parameterSyntax.FirstAncestorOrSelf<MethodDeclarationSyntax>();
        
        if (methodDeclaration == null)
            return;
        
        if(methodDeclaration.ParameterList.Parameters.Count != 1)
            return;
        
        var parameterName = parameterSyntax.Identifier.Text;
        
        context.RegisterCodeFix(
            CodeAction.Create(
                title: string.Format(Resources.Resources.AB0002CodeFixTitle, parameterName),
                createChangedSolution: c => AddCopyParameterAsync(context.Document, parameterSyntax, methodDeclaration, c),
                equivalenceKey: nameof(Resources.Resources.AB0002CodeFixTitle)),
            diagnostic);
    }
    
    private async Task<Solution> AddCopyParameterAsync(Document document,
        ParameterSyntax parameterSyntax, MethodDeclarationSyntax methodDeclaration, CancellationToken cancellationToken)
    {
        
        var newIdentifier = SyntaxFactory.Identifier(parameterSyntax.Identifier.Text + Suffix);
        
        var newParameter = parameterSyntax
            .WithIdentifier(newIdentifier)
            .WithLeadingTrivia(SyntaxFactory.Space) 
            .WithTrailingTrivia(SyntaxFactory.TriviaList()); 
        
        var updatedParameterList = methodDeclaration.ParameterList.AddParameters(newParameter);
    
        var updatedMethod = methodDeclaration.WithParameterList(updatedParameterList);
    
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
    
        if(root == null)
            return document.Project.Solution;
        
        var newRoot = root.ReplaceNode(methodDeclaration, updatedMethod);
  
        var newDocument = document.WithSyntaxRoot(newRoot);

        return newDocument.Project.Solution;
    }
    
}