using BookStoreAssistant.Infrastructure.Converters;
using BookStoreAssistant.Workflows.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookStoreAssistant.Infrastructure.EntitiesConfigurations;

public class ConversationMessageConfiguration : IEntityTypeConfiguration<ConversationMessage>
{
    public void Configure(EntityTypeBuilder<ConversationMessage> builder)
    {
        builder.Property(m => m.Id).ValueGeneratedNever();
        builder.Property(m => m.Agent).HasColumnType("varchar(50)");
        builder.Property(m => m.Role).HasConversion<ChatRoleConverter>().HasColumnType("varchar(32)");
        builder.Property(m => m.Contents).HasConversion<ContentsConverter>().HasColumnType("jsonb");
        builder.HasOne(m => m.Conversation).WithMany(c => c.Messages);
    }
}