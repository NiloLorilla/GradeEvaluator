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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void nextBTN_Click(object sender, EventArgs e)
        {
            string Name = namefield.Text;
            Form2 form2 = new Form2(Name);
            form2.Show();
            this.Close();
        }
    }
}
