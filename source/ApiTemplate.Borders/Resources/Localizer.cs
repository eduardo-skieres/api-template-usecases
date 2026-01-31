using Microsoft.Extensions.Localization;

namespace ApiTemplate.Borders.Resources;

public class Localizer(IStringLocalizer stringLocalizer)
{
    public string this[string name]                            => stringLocalizer[name];
    public string this[string name, params object[] arguments] => stringLocalizer[name, arguments];

    public string RequiredField { get; } = stringLocalizer["required_field"];
    public string LengthMustBeInRange(int start, int end) => stringLocalizer["length_must_be_in_range", start, end];
    public string TheLengthMustBeAtLeastNCharacters(int length) => stringLocalizer["the_length_must_be_at_least_n_characters", length];
    public string TheLengthMustBeLessThanOrEqualToNCharacters(int length) => stringLocalizer["the_length_must_be_less_than_or_equal_to_n_characters", length];
}
