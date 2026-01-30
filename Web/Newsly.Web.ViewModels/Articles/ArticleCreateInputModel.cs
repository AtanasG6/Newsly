namespace Newsly.Web.ViewModels.Articles
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ArticleCreateInputModel
    {
        [Required(ErrorMessage = "Заглавието е задължително.")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "Заглавието трябва да е между {2} и {1} символа.")]
        [Display(Name = "Заглавие")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Съдържанието е задължително.")]
        [MinLength(50, ErrorMessage = "Съдържанието трябва да е поне {1} символа.")]
        [Display(Name = "Съдържание")]
        public string Content { get; set; }

        [StringLength(500, ErrorMessage = "Резюмето не може да надвишава {1} символа.")]
        [Display(Name = "Резюме")]
        public string Summary { get; set; }

        [Required(ErrorMessage = "Моля, изберете категория.")]
        [Display(Name = "Категория")]
        public int CategoryId { get; set; }

        public IEnumerable<KeyValuePair<string, string>> Categories { get; set; }
    }
}
