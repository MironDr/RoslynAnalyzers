using Microsoft.CodeAnalysis;
using RoslynAnalyzers.RuleSets.Base;

namespace RoslynAnalyzers.RuleSets;

public class ParametersRuleSet : RuleSetBase
{
    public override string Category => "Parameter";
    
    public readonly DiagnosticDescriptor ParameterCounter;
    public readonly DiagnosticDescriptor ParameterDuplicateType;
    public readonly DiagnosticDescriptor ParameterSpecialNameTrigger;
    public ParametersRuleSet()
    {
        ParameterCounter = CreateRule("AB0001","AB0001Title", "AB0001MessageFormat", null, DiagnosticSeverity.Info);
        ParameterDuplicateType = CreateRule("AB0002","AB0002Title", "AB0002MessageFormat", "AB0002Description");
        ParameterSpecialNameTrigger = CreateRule("AB0003","AB0003Title", "AB0003MessageFormat", "AB0003Description", DiagnosticSeverity.Error);
    }
}