using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kasir_13_Ibnu
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        private void HitungTotal()
        {
            int totalBelanja = 0;

            // looping semua baris di DataGridView
            foreach (DataGridViewRow row in dataGridViewbrg.Rows)
            {
                if (row.Cells["Total"].Value != null) // pastikan cell tidak kosong
                {
                    totalBelanja += Convert.ToInt32(row.Cells["Total"].Value);
                }
            }

            // tampilkan ke textbox total
            txtTotal.Text = totalBelanja.ToString();
        }


        private void grpdaftar_Enter(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbminum.SelectedItem != null)
            {
                switch (cmbminum.SelectedItem.ToString())
                {
                    case "Es Teh":
                        txtHargaMinuman.Text = "5000";
                        break;
                    case "Es Jeruk":
                        txtHargaMinuman.Text = "7000";
                        break;
                    case "Air Mineral":
                        txtHargaMinuman.Text = "3000";
                        break;
                }
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // isi daftar makanan
            cmbmkn.Items.Add("Nasi Goreng");
            cmbmkn.Items.Add("Mie Ayam");
            cmbmkn.Items.Add("Sate Ayam");

            // isi daftar minuman
            cmbminum.Items.Add("Es Teh");
            cmbminum.Items.Add("Es Jeruk");
            cmbminum.Items.Add("Air Mineral");
        }


        private void button1_Click(object sender, EventArgs e)
        {
            if (cmbmkn.Text != "")
            {
                int jumlah = int.Parse(txtJumlahmkn.Text);
                int harga = int.Parse(txtHargaMakanan.Text);
                int total = jumlah * harga;

                dataGridViewbrg.Rows.Add(cmbmkn.Text, harga, jumlah, total);
            }

            if (cmbminum.Text != "")
            {
                int jumlah = int.Parse(txtJumlahminum.Text);
                int harga = int.Parse(txtHargaMinuman.Text);
                int total = jumlah * harga;

                dataGridViewbrg.Rows.Add(cmbminum.Text, harga, jumlah, total);
            }

            // hitung ulang total belanja
            HitungTotal();

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void btnKembali_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 f1 = new Form1(); // Form1 = Login
            f1.Show();
        }

        private void cmbmkn_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbmkn.SelectedItem != null)
            {
                switch (cmbmkn.SelectedItem.ToString())
                {
                    case "Nasi Goreng":
                        txtHargaMakanan.Text = "15000";
                        break;
                    case "Mie Ayam":
                        txtHargaMakanan.Text = "12000";
                        break;
                    case "Sate Ayam":
                        txtHargaMakanan.Text = "20000";
                        break;
                }
            }
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            dataGridViewbrg.Rows.Clear();
    txtTotal.Clear();
    txtBayar.Clear();
    txtKembalian.Clear();
        }

        private void btnProses_Click(object sender, EventArgs e)
        {
            int total = int.Parse(txtTotal.Text);
            int bayar = int.Parse(txtBayar.Text);

            if (bayar < total)
            {
                MessageBox.Show("Uang tidak cukup!");
            }
            else
            {
                int kembalian = bayar - total;
                txtKembalian.Text = kembalian.ToString();
                MessageBox.Show("Pembayaran berhasil!");
            }
        }
    }
}
