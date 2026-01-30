namespace Newsly.Data.Configurations
{
    using Newsly.Data.Models;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class TagConfiguration : IEntityTypeConfiguration<Tag>
    {
        public void Configure(EntityTypeBuilder<Tag> tag)
        {
            tag
                .HasIndex(t => t.Name)
                .IsUnique();
        }
    }
}
