using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projects_Cours_20.Event._4__News_Publisher_Subscriber_Example
{
    public class NewsArticle
    {
        public string Title { get; set; }
        public string Description { get; set; }

        public NewsArticle(string Title , string Description) { 
            this.Title = Title;
            this.Description = Description;
        }


    }

}
