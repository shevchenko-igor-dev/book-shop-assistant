using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.Extensions.AI;

namespace BookStoreAssistant.Infrastructure.Converters;

public class ChatRoleConverter() : ValueConverter<ChatRole, string>(
    r => r.Value,
    r => new ChatRole(r));