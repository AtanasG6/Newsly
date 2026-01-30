namespace Newsly.Services.Data
{
    using System.Linq;

    using Newsly.Data.Common.Repositories;
    using Newsly.Data.Models;

    public class ImagesService : IImagesService
    {
        private readonly IDeletableEntityRepository<Image> imagesRepository;

        public ImagesService(IDeletableEntityRepository<Image> imagesRepository)
        {
            this.imagesRepository = imagesRepository;
        }

        public int GetCount()
        {
            return this.imagesRepository.AllAsNoTracking().Count();
        }
    }
}
