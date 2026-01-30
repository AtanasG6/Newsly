namespace Newsly.Data.Configurations
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using Newsly.Data.Models;

    public class ArticleTagConfiguration : IEntityTypeConfiguration<ArticleTag>
    {
        public void Configure(EntityTypeBuilder<ArticleTag> articleTag)
        {
            articleTag.HasKey(at => new { at.ArticleId, at.TagId });

            articleTag
                .HasOne(at => at.Article)
                .WithMany(a => a.Tags)
                .HasForeignKey(at => at.ArticleId)
                .OnDelete(DeleteBehavior.Restrict);

            articleTag
                .HasOne(at => at.Tag)
                .WithMany(t => t.Articles)
                .HasForeignKey(at => at.TagId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
