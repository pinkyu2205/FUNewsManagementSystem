using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManagementSystem.repository.Entites
{
    public class SystemAccount
    {
            public int AccountId { get; set; }
            public string AccountName { get; set; }
            public string AccountEmail { get; set; }
            public string AccountPassword { get; set; }
            public int? AccountRole { get; set; }

            public virtual ICollection<NewsArticle> CreatedNewsArticles { get; set; }
            public virtual ICollection<NewsArticle> UpdatedNewsArticles { get; set; }
        
    }
}
