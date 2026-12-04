using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projects_Cours_20.Event._4__News_Publisher_Subscriber_Example.NewsPublisher
{
    public class clsNewsPublisher
    {
        public event EventHandler<NewsArticle> News;


        public void Publish(string title, string description)
        {
            var article = new NewsArticle(title, description);
            OnNewNewsPublished(article);
        }

        protected virtual void OnNewNewsPublished(NewsArticle article)
        {
            {
                News?.Invoke(this, article);
            }
        }


    }

}
