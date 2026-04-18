using System.Text.Json;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.Extensions.AI;

namespace BookStoreAssistant.Infrastructure.Converters;

public class ContentsConverter() : ValueConverter<IList<AIContent>, string>(
    contents => JsonSerializer.Serialize(contents, Options),
    json => JsonSerializer.Deserialize<IList<AIContent>>(json, Options)!)
{
    private static readonly JsonSerializerOptions Options = new(AIJsonUtilities.DefaultOptions)
    {
        AllowOutOfOrderMetadataProperties = true
    };
}