using Projects_Cours_20.Event._4__News_Publisher_Subscriber_Example.Subscriber;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Projects_Cours_20.Event._4__News_Publisher_Subscriber_Example.NewsPublisher
{
    public partial class NewsPublisher : Form
    {
        public  static clsNewsPublisher clsnewsPublisher  = new  clsNewsPublisher();
        public NewsPublisher()
        {
            InitializeComponent();
            Subscriber1 frm = new Subscriber1();
            Subscriber2 frm2 = new Subscriber2();
            frm. Show();
            frm2.Show();

        }



        private void button1_Click(object sender, EventArgs e)
        {
           clsnewsPublisher.Publish(Title.Text, describtion.Text);
            MessageBox.Show("Successful Publisher", "Done!", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            label6.Visible = true;
            pictureBox3.Visible = true;
        }
    }
}
