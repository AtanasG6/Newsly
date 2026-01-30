namespace Newsly.Data.Models
{
    using System.ComponentModel.DataAnnotations;

    using Newsly.Data.Common.Models;

    public class Image : BaseDeletableModel<int>
    {
        [Required]
        [MaxLength(10)]
        public string Extension { get; set; }

        [MaxLength(200)]
        public string Caption { get; set; }

        public int ArticleId { get; set; }

        public virtual Article Article { get; set; }
    }
}
