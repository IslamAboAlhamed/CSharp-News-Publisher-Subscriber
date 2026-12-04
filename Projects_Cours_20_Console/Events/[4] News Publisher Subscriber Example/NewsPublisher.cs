using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projects_Cours_20_Console.Events._4__News_Publisher_Subscriber_Example
{
    public class NewsPublisher
    {
        public event EventHandler<NewsArticle> NewsArticle;

        public void PublishNews(string title, string description)
        {
            NewsArticle News = new NewsArticle(title, description);
            OnNewNewsPublished(this, News);
        }
        protected virtual void OnNewNewsPublished(object sender, NewsArticle e)
        {
            NewsArticle?.Invoke(sender, e);
        }
    }
}
