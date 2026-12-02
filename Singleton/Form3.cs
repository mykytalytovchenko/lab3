using System;
using System.Windows.Forms;
using SingletonLib;

namespace Singleton
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            txtLog.Text = Logger.GetInstance().ReadLog();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            Logger.GetInstance().Log("Користувач оновив журнал");
            txtLog.Text = Logger.GetInstance().ReadLog();
        }
    }
}
