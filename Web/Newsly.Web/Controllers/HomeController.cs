namespace Newsly.Web.Controllers
{
    using System.Diagnostics;

    using Microsoft.AspNetCore.Mvc;
    using Newsly.Services.Data;
    using Newsly.Web.ViewModels;
    using Newsly.Web.ViewModels.Home;

    public class HomeController : BaseController
    {
        private readonly ICategoriesService categoriesService;
        private readonly IArticlesService articlesService;
        private readonly ITagsService tagsService;
        private readonly IImagesService imagesService;

        public HomeController(
            ICategoriesService categoriesService,
            IArticlesService articlesService,
            ITagsService tagsService,
            IImagesService imagesService)
        {
            this.categoriesService = categoriesService;
            this.articlesService = articlesService;
            this.tagsService = tagsService;
            this.imagesService = imagesService;
        }

        public IActionResult Index()
        {
            var viewModel = new IndexViewModel
            {
                CategoriesCount = this.categoriesService.GetCount(),
                ArticlesCount = this.articlesService.GetCount(),
                TagsCount = this.tagsService.GetCount(),
                ImagesCount = this.imagesService.GetCount(),
            };

            return this.View(viewModel);
        }

        public IActionResult Privacy()
        {
            return this.View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return this.View(
                new ErrorViewModel { RequestId = Activity.Current?.Id ?? this.HttpContext.TraceIdentifier });
        }
    }
}
