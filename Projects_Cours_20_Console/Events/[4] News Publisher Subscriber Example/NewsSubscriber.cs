using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projects_Cours_20_Console.Events._4__News_Publisher_Subscriber_Example
{
    public class NewsSubscriber
    {
        string Name { get; set; }

        public NewsSubscriber(string name)
        {
            Name = name;
        }

        public void Subscriber(NewsPublisher publisher)
        {
            publisher.NewsArticle += HandleNewNews;
        }
        public void UnSubscriber(NewsPublisher publisher)
        {
            publisher.NewsArticle -= HandleNewNews;
        }

        public void HandleNewNews(object sender, NewsArticle e)
        {
            Console.WriteLine($"\n\n{Name} Received a new news article:");
            Console.WriteLine($"Title   {e.Title}     ");
            Console.WriteLine($"Content {e.Description}");

        }
    }
}
