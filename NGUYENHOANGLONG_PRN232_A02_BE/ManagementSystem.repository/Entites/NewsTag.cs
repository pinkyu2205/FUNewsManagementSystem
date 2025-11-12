using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManagementSystem.repository.Entites
{
    public class NewsTag
    {
        public int NewsArticleId { get; set; }
        public int TagId { get; set; }

        public virtual NewsArticle NewsArticle { get; set; }
        public virtual Tag Tag { get; set; }
    }
}
