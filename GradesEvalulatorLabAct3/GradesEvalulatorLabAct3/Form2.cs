using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GradesEvalulatorLabAct3
{
    public partial class Form2 : Form
    {
        public Form2(string Name)
        {
            InitializeComponent();
            Names.Text = Name;
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void calc_Click(object sender, EventArgs e)
        {
            int copper = Convert.ToInt32(spring.Text);
            int iron = Convert.ToInt32(summer.Text);
            int gold = Convert.ToInt32(fall.Text);

            int winter = (copper + iron + gold) / 3;
            aveseasons.Text = winter.ToString();

            if (winter >= 90 && winter <= 100)
            {
                markfarmer.Text = "EXCELLENT";
            }
            else if (winter >= 85)
            {
                markfarmer.Text = "VERY GOOD";
            }
            else if (winter >= 75)
            {
                markfarmer.Text = "PASSED";
            }
            else
            {
                markfarmer.Text = "FAILED";
            }
        }

        private void Names_Click(object sender, EventArgs e)
        {

        }
    }
}
