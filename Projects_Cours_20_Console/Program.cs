using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projects_Cours_20_Console.Events._4__News_Publisher_Subscriber_Example
{
    public class Program
    {
        static void Main(string[] args)
        {


            NewsPublisher newsPublisher = new NewsPublisher();

            NewsSubscriber subscriber = new NewsSubscriber("Mohamed");
            subscriber.Subscriber(newsPublisher);

            NewsSubscriber subscriber2 = new NewsSubscriber("Eslam");
            subscriber2.Subscriber(newsPublisher);

            NewsSubscriber subscriber3 = new NewsSubscriber("Ahmed");
            subscriber3.Subscriber(newsPublisher);

            newsPublisher.PublishNews("Egypt’s FM ", "\r\nEgyptian Foreign Minister Badr Abdelatty held a series of meetings with his French, Ukrainian and Canadian counterparts on Tuesday on the sidelines of a Group of Seven (G7)");
            
            subscriber2.Subscriber(newsPublisher);
            newsPublisher.PublishNews("Egypt’s FM ", "\r\ncounterparts on Tuesday on the sidelines of a Group of Seven (G7)");
        }
    }
}

