using Microsoft.CodeAnalysis;

namespace RoslynAnalyzers.Utilities;

public static class Localizer
{
    public static LocalizableString LocalizeString(string key)
    {
        return new LocalizableResourceString(
            key,
            Resources.Resources.ResourceManager,
            typeof(Resources.Resources)
            );
    }
    
}