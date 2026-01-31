using Microsoft.Extensions.Localization;

namespace Meta.Localization;

public class JsonStringLocalizer : IStringLocalizer
{
    private readonly Dictionary<string, LocalizedString> entries;

    public LocalizedString this[string name] => this.entries.TryGetValue(name, out var value) ? value : new(name, name, true);

    public LocalizedString this[string name, params object[] arguments]
    {
        get
        {
            var found = this.entries.TryGetValue(name, out var value);

            return new LocalizedString(name, string.Format(value ?? name, arguments), !found);
        }
    }

    public JsonStringLocalizer(ReadOnlySpan<byte> buffer)
    {
        var values = LocalizedStringParser.Parse(buffer);

        this.entries = new(values.Length);

        foreach (var item in values)
        {
            this.entries.Add(item.Name, item);
        }
    }

    public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures) =>
        this.entries.Values;
}
