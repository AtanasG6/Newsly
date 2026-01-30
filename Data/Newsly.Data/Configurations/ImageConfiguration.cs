namespace Newsly.Data.Configurations
{
    using Newsly.Data.Models;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class ImageConfiguration : IEntityTypeConfiguration<Image>
    {
        public void Configure(EntityTypeBuilder<Image> image)
        {
            image
                .HasOne(i => i.Article)
                .WithMany(a => a.Images)
                .HasForeignKey(i => i.ArticleId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
