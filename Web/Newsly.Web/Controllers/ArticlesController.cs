namespace Newsly.Web.Controllers
{
    using System.Security.Claims;
    using System.Threading.Tasks;

    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Newsly.Services.Data;
    using Newsly.Web.ViewModels.Articles;

    public class ArticlesController : BaseController
    {
        private readonly IArticlesService articlesService;
        private readonly ICategoriesService categoriesService;

        public ArticlesController(
            IArticlesService articlesService,
            ICategoriesService categoriesService)
        {
            this.articlesService = articlesService;
            this.categoriesService = categoriesService;
        }

        [Authorize]
        public IActionResult Create()
        {
            var viewModel = new ArticleCreateInputModel
            {
                Categories = this.categoriesService.GetAllAsKeyValuePairs(),
            };

            return this.View(viewModel);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create(ArticleCreateInputModel input)
        {
            if (!this.ModelState.IsValid)
            {
                input.Categories = this.categoriesService.GetAllAsKeyValuePairs();
                return this.View(input);
            }

            var userId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);

            var dto = new ArticleCreateDto
            {
                Title = input.Title,
                Content = input.Content,
                Summary = input.Summary,
                CategoryId = input.CategoryId,
                AuthorId = userId,
            };

            var articleId = await this.articlesService.CreateAsync(dto);

            return this.RedirectToAction("Index", "Home");
        }
    }
}
