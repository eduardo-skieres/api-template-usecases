using System.Text.Json;
using Microsoft.Extensions.Localization;

namespace Meta.Localization;

public class UnexpectedTokenExpecetion(string message) : Exception(message);

public ref struct LocalizedStringParser
{
    private readonly List<LocalizedString> entries = [];
    private readonly Stack<string>         stack   = [];

    private Utf8JsonReader reader;

    private LocalizedStringParser(ReadOnlySpan<byte> buffer) =>
        this.reader = new(buffer, new() { AllowTrailingCommas = true, CommentHandling = JsonCommentHandling.Skip });

    public static LocalizedString[] Parse(ReadOnlySpan<byte> buffer) =>
        new LocalizedStringParser(buffer).Parse();

    private void Advance()
    {
        if (!this.reader.Read())
        {
            throw new UnexpectedTokenExpecetion("<EoF>");
        }
    }

    private void CollectValue() =>
        this.entries.Add(new(string.Join('.', this.stack.Reverse()), this.reader.GetString()!));

    private LocalizedString[] Parse()
    {
        this.Advance();

        if (this.reader.TokenType != JsonTokenType.None)
        {
            this.ParserValue();
        }

        return [..this.entries];
    }

    private void ParseArray()
    {
        var index = 0;

        this.Advance();

        while (this.reader.TokenType != JsonTokenType.EndArray)
        {
            this.stack.Push(index.ToString());

            this.ParserValue();

            this.stack.Pop();

            this.Advance();

            index++;
        }
    }

    private void ParseObject()
    {
        this.Advance();

        while (this.reader.TokenType != JsonTokenType.EndObject)
        {
            this.stack.Push(this.reader.GetString()!);

            this.Advance();

            switch (this.reader.TokenType)
            {
                case JsonTokenType.String:
                    this.CollectValue();

                    break;

                case JsonTokenType.StartObject:
                    this.ParseObject();

                    break;

                case JsonTokenType.StartArray:
                    this.ParseArray();

                    break;

                default:
                    break;
            }

            this.stack.Pop();

            this.Advance();
        }
    }

    private void ParserValue()
    {
        switch (this.reader.TokenType)
        {
            case JsonTokenType.String:
                this.CollectValue();

                break;

            case JsonTokenType.StartObject:
                this.ParseObject();

                break;

            case JsonTokenType.StartArray:
                this.ParseArray();

                break;

            default:
                break;
        }
    }
}
