using Microsoft.Extensions.Localization;

namespace Meta.Localization;

public class JsonStringLocalizerFactory(string defaultLocale) : IStringLocalizerFactory
{
    private readonly Dictionary<string, JsonStringLocalizer> localizers = [];

    public IStringLocalizer Create(Type resourceSource) =>
        this.Create("", Path.Join(Path.GetDirectoryName(resourceSource.Assembly.Location), "Resources"));

    public IStringLocalizer Create(string baseName, string location)
    {
        var culture = Thread.CurrentThread.CurrentCulture.Name;
        var name    = string.IsNullOrEmpty(baseName) ? culture : $"{baseName}.{culture}";
        var path    = Path.Join(location, $"{name}.json");

        if (!this.localizers.TryGetValue(path, out var localizer))
        {
            if (File.Exists(path))
            {
                localizer = new JsonStringLocalizer(File.ReadAllBytes(path));
            }
            else
            {
                var fallbackName = string.IsNullOrEmpty(baseName) ? defaultLocale : $"{baseName}.{defaultLocale}";
                var fallback     = Path.Join(location, $"{fallbackName}.json");

                if (!this.localizers.TryGetValue(fallback, out localizer))
                {
                    if (File.Exists(fallback))
                    {
                        localizer = new JsonStringLocalizer(File.ReadAllBytes(fallback));
                    }
                }
            }

            this.localizers[path] = localizer ??= new JsonStringLocalizer("{}"u8);
        }

        return localizer;
    }
}
