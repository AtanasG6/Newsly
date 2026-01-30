namespace Newsly.Services.Data
{
    using System.Linq;

    using Newsly.Data.Common.Repositories;
    using Newsly.Data.Models;

    public class CategoriesService : ICategoriesService
    {
        private readonly IDeletableEntityRepository<Category> categoriesRepository;

        public CategoriesService(IDeletableEntityRepository<Category> categoriesRepository)
        {
            this.categoriesRepository = categoriesRepository;
        }

        public int GetCount()
        {
            return this.categoriesRepository.AllAsNoTracking().Count();
        }
    }
}
