namespace Newsly.Services.Data
{
    using System.Linq;

    using Newsly.Data.Common.Repositories;
    using Newsly.Data.Models;

    public class TagsService : ITagsService
    {
        private readonly IDeletableEntityRepository<Tag> tagsRepository;

        public TagsService(IDeletableEntityRepository<Tag> tagsRepository)
        {
            this.tagsRepository = tagsRepository;
        }

        public int GetCount()
        {
            return this.tagsRepository.AllAsNoTracking().Count();
        }
    }
}
