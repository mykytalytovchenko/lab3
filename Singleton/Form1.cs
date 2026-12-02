using System;
using System.Windows.Forms;
using SingletonLib;

namespace Singleton
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Logger.GetInstance().Log("Користувач запустив програму");
            DbManager.GetInstance().Connect();
        }

        private void btnEmployees_Click(object sender, EventArgs e)
        {
            Logger.GetInstance().Log("Користувач відкрив форму \"Співробітники\"");
            new Form2().Show();
        }

        private void btnLog_Click(object sender, EventArgs e)
        {
            Logger.GetInstance().Log("Користувач відкрив форму \"Журнал\"");
            new Form3().Show();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            DbManager.GetInstance().Disconnect();
            Logger.GetInstance().Log("Користувач закрив програму");
        }
    }
}
