using R2U.IoT.ResourcesQueue.Constants;

namespace R2U.IoT.ResourcesQueue.Configs;

public static class DittoConfigurationExtensions
{
    public static DittoServiceSettings GetDittoBaseUrl(this IConfiguration configuration)
    {
        return configuration.GetSettings<DittoServiceSettings>()
            ?? throw new ArgumentNullException(SectionExtensions.ConfigKeyNotFoundErrMsg($"{DittoServiceSettings.SectionName}."));
    }
}