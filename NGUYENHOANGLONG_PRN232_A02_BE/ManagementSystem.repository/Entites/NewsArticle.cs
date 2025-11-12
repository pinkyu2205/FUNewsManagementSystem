using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManagementSystem.repository.Entites
{
    public class NewsArticle
    {
        public int NewsArticleId { get; set; }
        public string NewsTitle { get; set; }
        public string Headline { get; set; }
        public DateTime CreatedDate { get; set; }
        public string NewsContent { get; set; }
        public string NewsSource { get; set; }
        public int? CategoryId { get; set; }
        public bool NewsStatus { get; set; }
        public int? CreatedById { get; set; }
        public int? UpdatedById { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public virtual Category Category { get; set; }
        public virtual SystemAccount Author { get; set; }
        public virtual SystemAccount Updater { get; set; }
        public virtual ICollection<NewsTag> NewsTags { get; set; }
    }
}
