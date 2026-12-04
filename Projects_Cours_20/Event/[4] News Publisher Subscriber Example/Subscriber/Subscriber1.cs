using Projects_Cours_20.Event._4__News_Publisher_Subscriber_Example.NewsPublisher;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Projects_Cours_20.Event._4__News_Publisher_Subscriber_Example.Subscriber
{
    public partial class Subscriber1 : Form
    {
     
        public Subscriber1()
        {
            InitializeComponent();
        }
        public void Subscribe(clsNewsPublisher NewsPublisher)
        {
            NewsPublisher.News += HandleNewArticle;
        }

        public void UnScribe(clsNewsPublisher NewsPublisher)
        {
            NewsPublisher.News -= HandleNewArticle;
        }

        public void HandleNewArticle(object sender, NewsArticle e)
        {
            textBox1.Text = e.Title;
        }
        private void button2_Click(object sender, EventArgs e)
        {
            Subscribe(NewsPublisher.NewsPublisher.clsnewsPublisher);
            MessageBox.Show("Sccessfule Subscribe !", "Done Subscribe", MessageBoxButtons.OK);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            UnScribe(NewsPublisher.NewsPublisher.clsnewsPublisher);
            MessageBox.Show("Sccessfule UnSubscribe !", "Done UnSubscribe", MessageBoxButtons.OK);
        }
    }
}
