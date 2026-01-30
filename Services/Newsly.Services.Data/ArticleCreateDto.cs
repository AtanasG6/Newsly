namespace Newsly.Services.Data
{
    public class ArticleCreateDto
    {
        public string Title { get; set; }

        public string Content { get; set; }

        public string Summary { get; set; }

        public int CategoryId { get; set; }

        public string AuthorId { get; set; }
    }
}
