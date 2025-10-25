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


public abstract class MethodParameterFixProvider : CodeFixProvider
{
    
    public sealed override FixAllProvider? GetFixAllProvider() => null;
    
    
}