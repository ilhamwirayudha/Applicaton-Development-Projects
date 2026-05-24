using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TakeHomeW08
{
    public partial class Form1 : Form
    {
        DataTable topwear = new DataTable();
        DataTable buttomwear = new DataTable();
        DataTable accessories = new DataTable();
        DataTable others = new DataTable();
        DataTable strip = new DataTable();
        public DataTable dt;
        Form2 form2;

        public Form1(Form _form)
        {
            form2 = _form as Form2;
            InitializeComponent();

            topwear.Columns.Add("name");
            topwear.Columns.Add("price");
            buttomwear.Columns.Add("name");
            buttomwear.Columns.Add("price");
            accessories.Columns.Add("name");
            accessories.Columns.Add("price");
            others.Columns.Add("name");
            others.Columns.Add("price");

            topwear.Rows.Add("T-Shirt White", "Rp.120.000,00");
            topwear.Rows.Add("AlRism T-SHirt", "Rp.150.000,00");
            topwear.Rows.Add("T-SHirt VNeck", "Rp.170.000,00");
            buttomwear.Rows.Add("Palazzo Pants", "Rp.629.900,00");
            buttomwear.Rows.Add("Flare Pants", "Rp.1.590.000,00");
            buttomwear.Rows.Add("Skinny Jeans", "Rp.699.000,00");
            accessories.Rows.Add("Kalung Salib", "Rp.300.000,00");
            accessories.Rows.Add("Tommy Hilfiger", "Rp.712.000,00");
            accessories.Rows.Add("Jam Tangan Rolex", "Rp.90.000.000,00");
            others.Rows.Add(" ", "Rp.300.000,00");
            others.Rows.Add(" ", "Rp.300.000,00");
            others.Rows.Add(" ", "Rp.300.000,00");

            strip.Columns.Add("Item Name");
            strip.Columns.Add("Quantity");
            strip.Columns.Add("Price");
            strip.Columns.Add("Total");

            dgv_current.DataSource = strip;

            dt = strip;
        }

        private void Form_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (form2.Brg == null)
            {

            }
            else
            {
                string itemName = form2.Brg;
                string itemPrice = form2.Price;
                int quantity = form2.Qty;

                decimal price = decimal.Parse(itemPrice.Replace("Rp.", "").Replace(".", "").Replace(",", ""));
                decimal total = price * quantity;

                bool itemExists = false;

                for (int i = 0; i < strip.Rows.Count; i++)
                {
                    DataRow row = strip.Rows[i];

                    if (row["Item Name"].ToString() == itemName)
                    {
                        int existingQuantity = int.Parse(row["Quantity"].ToString());
                        row["Quantity"] = existingQuantity + quantity;

                        decimal existingPrice = decimal.Parse(row["Price"].ToString().Replace("Rp.", "").Replace(".", ""));
                        decimal newTotal = existingPrice * (existingQuantity + quantity);
                        row["Total"] = string.Format("Rp.{0:#,##0.00}", newTotal);

                        itemExists = true;
                        subtotal();
                        break;
                    }
                }
                if (!itemExists)
                {
                    strip.Rows.Add(itemName, quantity, string.Format("Rp.{0:#,##0.00}", price), string.Format("Rp.{0:#,##0.00}", total));
                    subtotal();
                }
            }
        }
        private void show_picture()
        {
            pb_item1.Visible = true;
            pb_item2.Visible = true;
            pb_item3.Visible = true;

            lb_item1.Visible = true;
            lb_nama2.Visible = true;
            lb_name3.Visible = true;

            lb_price1.Visible = true;
            lb_price2.Visible = true;
            lb_harga3.Visible = true;

            btn_addcart1.Visible = true;
            btn_addcart2.Visible = true;
            btn_addcart3.Visible = true;
        }

        private void AddItemToStrip(string itemName, string itemPrice)
        {
            string cleanPrice = itemPrice.Replace("Rp.", "").Replace(",00", "").Replace(".", "");

            int harga = int.Parse(cleanPrice);

            bool itemExists = false;

            foreach (DataRow row in strip.Rows)
            {
                if (row["Item Name"].ToString() == itemName)
                {
                    int quantity = int.Parse(row["Quantity"].ToString()) + 1;
                    row["Quantity"] = quantity;

                    int totalHarga = harga * quantity;
                    string formattedTotal = string.Format("Rp.{0:#,##0.00}", totalHarga);
                    row["Total"] = formattedTotal;

                    itemExists = true;
                    break;
                }
            }

            if (!itemExists)
            {
                strip.Rows.Add(itemName, 1, itemPrice, itemPrice);
            }
        }

        private void subtotal()
        {
            string[] subtotal = new string[strip.Rows.Count];
            for (int i = 0; i < strip.Rows.Count; i++)
            {
                subtotal[i] = strip.Rows[i]["Total"].ToString().Replace("Rp.", "").Replace(".", "").Replace(",00", "");
            }
            decimal total = 0; 
            for (int i = 0; i < strip.Rows.Count; i++)
            {
                total += Convert.ToDecimal(subtotal[i].ToString());
            }
            tb_subtotal.Text = String.Format("Rp.{0:#,##0.00}", total);
            decimal tax = total + (total / 10);
            tb_total.Text = String.Format("Rp.{0:#,##0.00}", tax);
        }
        public string tbsubtotal()
        {
            return tb_subtotal.Text;
        }
        public string tbtotal()
        {
            return tb_total.Text;
        }

        private void btn_addcart1_Click(object sender, EventArgs e)
        {
            AddItemToStrip(lb_item1.Text, lb_price1.Text);
            subtotal();
        }

        private void btn_addcart2_Click(object sender, EventArgs e)
        {
            AddItemToStrip(lb_nama2.Text, lb_price2.Text);
            subtotal();
        }

        private void btn_addcart3_Click(object sender, EventArgs e)
        {
            AddItemToStrip(lb_name3.Text, lb_harga3.Text);
            subtotal();
        }

        private void tsmi_topwear_Click(object sender, EventArgs e)
        {
            lb_item1.Text = topwear.Rows[0][0].ToString();
            lb_price1.Text = topwear.Rows[0][1].ToString();
            lb_nama2.Text = topwear.Rows[1][0].ToString();
            lb_price2.Text = topwear.Rows[1][1].ToString();
            lb_name3.Text = topwear.Rows[2][0].ToString();
            lb_harga3.Text = topwear.Rows[2][1].ToString();

            show_picture();
        }

        private void tsmi_bottomwear_Click(object sender, EventArgs e)
        {
            lb_item1.Text = buttomwear.Rows[0][0].ToString();
            lb_price1.Text = buttomwear.Rows[0][1].ToString();
            lb_nama2.Text = buttomwear.Rows[1][0].ToString();
            lb_price2.Text = buttomwear.Rows[1][1].ToString();
            lb_name3.Text = buttomwear.Rows[2][0].ToString();
            lb_harga3.Text = buttomwear.Rows[2][1].ToString();
            show_picture();
        }

        private void tsmni_aksesoris_Click(object sender, EventArgs e)
        {
            lb_item1.Text = accessories.Rows[0][0].ToString();
            lb_price1.Text = accessories.Rows[0][1].ToString();
            lb_nama2.Text = accessories.Rows[1][0].ToString();
            lb_price2.Text = accessories.Rows[1][1].ToString();
            lb_name3.Text = accessories.Rows[2][0].ToString();
            lb_harga3.Text = accessories.Rows[2][1].ToString();
            show_picture();
        }

        private void tsmi_others_Click(object sender, EventArgs e)
        {
            pb_item1.Visible = false;
            pb_item2.Visible = false;
            pb_item3.Visible = false;

            lb_item1.Visible = false;
            lb_nama2.Visible = false;
            lb_name3.Visible = false;

            lb_price1.Visible = false;
            lb_price2.Visible = false;
            lb_harga3.Visible = false;

            btn_addcart1.Visible = false;
            btn_addcart2.Visible = false;
            btn_addcart3.Visible = false;

            form2 = new Form2(strip, tbsubtotal(), tbtotal());
            form2.FormClosed += Form_FormClosed;
            form2.ShowDialog();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
