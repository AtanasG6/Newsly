namespace Newsly.Services.Data
{
    using System.Linq;
    using System.Threading.Tasks;

    using Newsly.Data.Common.Repositories;
    using Newsly.Data.Models;

    public class ArticlesService : IArticlesService
    {
        private readonly IDeletableEntityRepository<Article> articlesRepository;

        public ArticlesService(IDeletableEntityRepository<Article> articlesRepository)
        {
            this.articlesRepository = articlesRepository;
        }

        public int GetCount()
        {
            return this.articlesRepository.AllAsNoTracking().Count();
        }

        public async Task<int> CreateAsync(ArticleCreateDto dto)
        {
            var article = new Article
            {
                Title = dto.Title,
                Content = dto.Content,
                Summary = dto.Summary,
                CategoryId = dto.CategoryId,
                AuthorId = dto.AuthorId,
            };

            await this.articlesRepository.AddAsync(article);
            await this.articlesRepository.SaveChangesAsync();

            return article.Id;
        }
    }
}
