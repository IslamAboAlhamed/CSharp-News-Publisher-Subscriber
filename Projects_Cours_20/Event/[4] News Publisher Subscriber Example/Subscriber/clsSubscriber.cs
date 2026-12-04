using Projects_Cours_20.Event._4__News_Publisher_Subscriber_Example.NewsPublisher;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Projects_Cours_20.Event._4__News_Publisher_Subscriber_Example.Subscriber
{
    public class clsSubscriber
    {
        public string NameSubscriber { get; set; }

        public clsSubscriber(string NameSubscriber)
        {
            this.NameSubscriber = NameSubscriber;
        }

        public void Subscribe(clsNewsPublisher newsPublisher)
        {
            newsPublisher.News += HandleNewNews;
        }
        public void HandleNewNews(object Sender, NewsArticle NewsArticle )
        {
            
        }

    }
}
