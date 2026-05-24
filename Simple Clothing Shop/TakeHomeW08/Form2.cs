using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TakeHomeW08
{
    public partial class Form2 : Form
    {
        public string Brg { get; private set; }
        public int Qty { get; private set; }
        public string Price { get; private set; }

        private DataTable dt;

        public Form2(DataTable dt, string subtotal, string total)
        {
            InitializeComponent();

            dgv_new.DataSource = dt;

            tb_subtotalnew.Text = subtotal;
            tb_totalnew.Text = total;
        }

        private void Form2_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Close();
        }

        private void tb_price_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btn_addnewtc_Click(object sender, EventArgs e)
        {
            if (Brg == tb_nama.Text)
            {
                Qty++;
            }
            else
            {
                Brg = tb_nama.Text;
                Price = tb_price.Text;
                Qty = 1;
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
