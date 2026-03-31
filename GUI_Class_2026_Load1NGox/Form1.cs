using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI_Class_2026_Load1NGox
{
    public partial class frm_BigForm : Form
    {
        public frm_BigForm()
        {
            InitializeComponent();
        }

        private void btn_FuckMe_Click(object sender, EventArgs e)
        {
            if (btn_FuckMe.Text =="FUCK ME")
                btn_FuckMe.Text ="SUCK ME";

            else if (btn_FuckMe.Text =="SUCK ME")
                     btn_FuckMe.Text ="FUCK ME";

            if (lbl.SuckMe.Text =="SUCK ME")
                lbl.SuckMe.Text ="FUCK ME";

            else if (lbl.SuckMe.Text =="FUCK ME")
                     lbl.SuckMe.Text ="SUCK ME";
        }

        private void label1_Click(object sender, EventArgs e)
        {
           
        }
    }
}
