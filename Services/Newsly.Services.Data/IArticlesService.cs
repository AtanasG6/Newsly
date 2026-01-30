namespace Newsly.Services.Data
{
    using System.Threading.Tasks;

    public interface IArticlesService
    {
        int GetCount();

        Task<int> CreateAsync(ArticleCreateDto dto);
    }
}
