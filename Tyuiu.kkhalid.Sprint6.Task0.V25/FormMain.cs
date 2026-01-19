using System;
using System.Windows.Forms;
using Tyuiu.Kkhalid.Sprint6.Task0.V25.Lib;

namespace Tyuiu.Kkhalid.Sprint6.Task0.V25
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonCalculate_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            try
            {
                int x = int.Parse(textBoxInputX.Text);
                double result = ds.Calculate(x);
                textBoxResult.Text = result.ToString("F3");
            }
            catch
            {
                MessageBox.Show("??????? ???????? ??????", "??????", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("???? 0 ???????? ??????? ?????? ... ????? ?.?.", "???????", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}