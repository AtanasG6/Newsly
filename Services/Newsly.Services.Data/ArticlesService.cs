namespace Newsly.Services.Data
{
    using System.Linq;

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
    }
}
