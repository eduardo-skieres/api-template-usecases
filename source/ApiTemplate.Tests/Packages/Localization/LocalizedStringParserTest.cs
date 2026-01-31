using Meta.Localization;
using Microsoft.Extensions.Localization;

namespace ApiTemplate.Tests.Packages.Localization;

public class LocalizedStringParserTest
{
    private static (string, string) Map(LocalizedString localizedString) =>
        (localizedString.Name, localizedString.Value);

    [Fact]
    public void ParseEmpty() =>
        Assert.ThrowsAny<Exception>(() => LocalizedStringParser.Parse(""u8));

    [Fact]
    public void ParseIgnoredValues()
    {
        static void arrangeAndAssert(ReadOnlySpan<byte> json)
        {
            var entries = LocalizedStringParser.Parse(json);;

            Assert.Equal(entries, []);
        }

        arrangeAndAssert("0"u8);
        arrangeAndAssert("false"u8);
        arrangeAndAssert("null"u8);
    }

    [Fact]
    public void ParseArray()
    {
        var json =
        """
        [
            "foo",
            "bar",
            ["baz"]
        ]
        """u8;

        var entries = LocalizedStringParser.Parse(json);

        var expected = new LocalizedString[]
        {
            new("0",   "foo"),
            new("1",   "bar"),
            new("2.0", "baz"),
        };

        Assert.Equal(expected.Select(Map), entries.Select(Map));
    }

    [Fact]
    public void ParseJson()
    {
        var json =
        """
        {
            "ignored_number": 0,
            // Some Comment
            "ignored_boolean": false,
            "ignored_null": null,
            "array": [
                "First",
                [
                    "Nested first",
                    "Nested second",
                ],
                0,
                "Second",
                {
                    "property_of_object_inside_array": "Property of object inside array"
                }
            ],
            "object": {
                "property": "Property",
                "nested_object": {
                    "nested_object_property": "Nested object property",
                    "nested_object_array": ["Nested object array first"]
                }
            }
        }
        """u8;

        var entries = LocalizedStringParser.Parse(json);

        var expected = new LocalizedString[]
        {
            new("array.0",                                     "First"),
            new("array.1.0",                                   "Nested first"),
            new("array.1.1",                                   "Nested second"),
            new("array.3",                                     "Second"),
            new("array.4.property_of_object_inside_array",     "Property of object inside array"),
            new("object.property",                             "Property"),
            new("object.nested_object.nested_object_property", "Nested object property"),
            new("object.nested_object.nested_object_array.0",  "Nested object array first"),
        };

        Assert.Equal(expected.Select(Map), entries.Select(Map));
    }
}
