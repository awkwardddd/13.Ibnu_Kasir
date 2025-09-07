namespace Kasir_13_Ibnu
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            grpdaftar = new GroupBox();
            label4 = new Label();
            label3 = new Label();
            txtHargaMinuman = new TextBox();
            txtHargaMakanan = new TextBox();
            cmbminum = new ComboBox();
            cmbmkn = new ComboBox();
            label2 = new Label();
            label1 = new Label();
            grpjumlah = new GroupBox();
            btnTambah = new Button();
            label5 = new Label();
            label6 = new Label();
            txtJumlahminum = new TextBox();
            txtJumlahmkn = new TextBox();
            txtTotal = new TextBox();
            txtBayar = new TextBox();
            txtKembalian = new TextBox();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            btnProses = new Button();
            btnCancel = new Button();
            btnKembali = new Button();
            dataGridViewbrg = new DataGridView();
            Barang = new DataGridViewTextBoxColumn();
            Harga = new DataGridViewTextBoxColumn();
            Jumlah = new DataGridViewTextBoxColumn();
            Total = new DataGridViewTextBoxColumn();
            numericUpDown1 = new NumericUpDown();
            grpdaftar.SuspendLayout();
            grpjumlah.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewbrg).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            SuspendLayout();
            // 
            // grpdaftar
            // 
            grpdaftar.Controls.Add(label4);
            grpdaftar.Controls.Add(label3);
            grpdaftar.Controls.Add(txtHargaMinuman);
            grpdaftar.Controls.Add(txtHargaMakanan);
            grpdaftar.Controls.Add(cmbminum);
            grpdaftar.Controls.Add(cmbmkn);
            grpdaftar.Controls.Add(label2);
            grpdaftar.Controls.Add(label1);
            grpdaftar.Location = new Point(12, 12);
            grpdaftar.Name = "grpdaftar";
            grpdaftar.Size = new Size(260, 209);
            grpdaftar.TabIndex = 0;
            grpdaftar.TabStop = false;
            grpdaftar.Text = "Daftar Makanan dan Minuman";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(5, 162);
            label4.Name = "label4";
            label4.Size = new Size(116, 20);
            label4.TabIndex = 7;
            label4.Text = "Harga Minuman";
            label4.Click += label4_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(4, 122);
            label3.Name = "label3";
            label3.Size = new Size(114, 20);
            label3.TabIndex = 6;
            label3.Text = "Harga Makanan";
            // 
            // txtHargaMinuman
            // 
            txtHargaMinuman.Location = new Point(124, 163);
            txtHargaMinuman.Name = "txtHargaMinuman";
            txtHargaMinuman.Size = new Size(121, 23);
            txtHargaMinuman.TabIndex = 5;
            txtHargaMinuman.TextChanged += textBox2_TextChanged;
            // 
            // txtHargaMakanan
            // 
            txtHargaMakanan.Location = new Point(124, 123);
            txtHargaMakanan.Name = "txtHargaMakanan";
            txtHargaMakanan.Size = new Size(121, 23);
            txtHargaMakanan.TabIndex = 4;
            txtHargaMakanan.TextChanged += textBox1_TextChanged;
            // 
            // cmbminum
            // 
            cmbminum.FormattingEnabled = true;
            cmbminum.Location = new Point(113, 74);
            cmbminum.Name = "cmbminum";
            cmbminum.Size = new Size(121, 23);
            cmbminum.TabIndex = 3;
            cmbminum.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // cmbmkn
            // 
            cmbmkn.FormattingEnabled = true;
            cmbmkn.Location = new Point(113, 29);
            cmbmkn.Name = "cmbmkn";
            cmbmkn.Size = new Size(121, 23);
            cmbmkn.TabIndex = 2;
            cmbmkn.SelectedIndexChanged += cmbmkn_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(6, 73);
            label2.Name = "label2";
            label2.Size = new Size(103, 20);
            label2.TabIndex = 1;
            label2.Text = "Pilih Minuman";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(6, 29);
            label1.Name = "label1";
            label1.Size = new Size(101, 20);
            label1.TabIndex = 0;
            label1.Text = "Pilih Makanan";
            // 
            // grpjumlah
            // 
            grpjumlah.Controls.Add(btnTambah);
            grpjumlah.Controls.Add(label5);
            grpjumlah.Controls.Add(label6);
            grpjumlah.Controls.Add(txtJumlahminum);
            grpjumlah.Controls.Add(txtJumlahmkn);
            grpjumlah.Location = new Point(447, 12);
            grpjumlah.Name = "grpjumlah";
            grpjumlah.Size = new Size(260, 162);
            grpjumlah.TabIndex = 8;
            grpjumlah.TabStop = false;
            grpjumlah.Text = "Jumlah Makanan dan Minuman";
            // 
            // btnTambah
            // 
            btnTambah.Location = new Point(113, 122);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new Size(141, 32);
            btnTambah.TabIndex = 8;
            btnTambah.Text = "Tambah ke Keranjang";
            btnTambah.UseVisualStyleBackColor = true;
            btnTambah.Click += button1_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(6, 73);
            label5.Name = "label5";
            label5.Size = new Size(121, 20);
            label5.TabIndex = 7;
            label5.Text = "Jumlah Minuman";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(6, 32);
            label6.Name = "label6";
            label6.Size = new Size(119, 20);
            label6.TabIndex = 6;
            label6.Text = "Jumlah Makanan";
            // 
            // txtJumlahminum
            // 
            txtJumlahminum.Location = new Point(126, 73);
            txtJumlahminum.Name = "txtJumlahminum";
            txtJumlahminum.Size = new Size(121, 23);
            txtJumlahminum.TabIndex = 5;
            // 
            // txtJumlahmkn
            // 
            txtJumlahmkn.Location = new Point(126, 33);
            txtJumlahmkn.Name = "txtJumlahmkn";
            txtJumlahmkn.Size = new Size(121, 23);
            txtJumlahmkn.TabIndex = 4;
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(522, 335);
            txtTotal.Name = "txtTotal";
            txtTotal.ReadOnly = true;
            txtTotal.Size = new Size(125, 23);
            txtTotal.TabIndex = 10;
            // 
            // txtBayar
            // 
            txtBayar.Location = new Point(522, 364);
            txtBayar.Name = "txtBayar";
            txtBayar.Size = new Size(125, 23);
            txtBayar.TabIndex = 11;
            txtBayar.TextChanged += textBox6_TextChanged;
            // 
            // txtKembalian
            // 
            txtKembalian.Location = new Point(522, 393);
            txtKembalian.Name = "txtKembalian";
            txtKembalian.ReadOnly = true;
            txtKembalian.Size = new Size(125, 23);
            txtKembalian.TabIndex = 12;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(436, 338);
            label7.Name = "label7";
            label7.Size = new Size(42, 20);
            label7.TabIndex = 8;
            label7.Text = "Total";
            label7.Click += label7_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(436, 364);
            label8.Name = "label8";
            label8.Size = new Size(46, 20);
            label8.TabIndex = 13;
            label8.Text = "Bayar";
            label8.Click += label8_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(436, 396);
            label9.Name = "label9";
            label9.Size = new Size(80, 20);
            label9.TabIndex = 14;
            label9.Text = "Kembalian";
            // 
            // btnProses
            // 
            btnProses.Location = new Point(207, 437);
            btnProses.Name = "btnProses";
            btnProses.Size = new Size(103, 29);
            btnProses.TabIndex = 15;
            btnProses.Text = "Proses";
            btnProses.UseVisualStyleBackColor = true;
            btnProses.Click += btnProses_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(316, 437);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(103, 29);
            btnCancel.TabIndex = 16;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnKembali
            // 
            btnKembali.Location = new Point(4, 437);
            btnKembali.Name = "btnKembali";
            btnKembali.Size = new Size(103, 29);
            btnKembali.TabIndex = 17;
            btnKembali.Text = "Kembali";
            btnKembali.UseVisualStyleBackColor = true;
            btnKembali.Click += btnKembali_Click;
            // 
            // dataGridViewbrg
            // 
            dataGridViewbrg.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewbrg.Columns.AddRange(new DataGridViewColumn[] { Barang, Harga, Jumlah, Total });
            dataGridViewbrg.Location = new Point(346, 180);
            dataGridViewbrg.Name = "dataGridViewbrg";
            dataGridViewbrg.Size = new Size(442, 137);
            dataGridViewbrg.TabIndex = 18;
            dataGridViewbrg.CellContentClick += dataGridView1_CellContentClick_1;
            // 
            // Barang
            // 
            Barang.HeaderText = "Barang";
            Barang.Name = "Barang";
            // 
            // Harga
            // 
            Harga.HeaderText = "Harga";
            Harga.Name = "Harga";
            Harga.ReadOnly = true;
            // 
            // Jumlah
            // 
            Jumlah.HeaderText = "Jumlah";
            Jumlah.Name = "Jumlah";
            // 
            // Total
            // 
            Total.HeaderText = "Total";
            Total.Name = "Total";
            Total.ReadOnly = true;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(169, 294);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(120, 23);
            numericUpDown1.TabIndex = 19;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 488);
            Controls.Add(numericUpDown1);
            Controls.Add(dataGridViewbrg);
            Controls.Add(btnKembali);
            Controls.Add(btnCancel);
            Controls.Add(btnProses);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(txtKembalian);
            Controls.Add(txtBayar);
            Controls.Add(txtTotal);
            Controls.Add(grpjumlah);
            Controls.Add(grpdaftar);
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            grpdaftar.ResumeLayout(false);
            grpdaftar.PerformLayout();
            grpjumlah.ResumeLayout(false);
            grpjumlah.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewbrg).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void grpDaftar()
        {
            grpdaftar.Enter += grpdaftar_Enter;
        }

        #endregion

        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private GroupBox grpdaftar;
        private ComboBox cmbminum;
        private ComboBox cmbmkn;
        private Label label2;
        private Label label1;
        private Label label3;
        private TextBox txtHargaMinuman;
        private TextBox txtHargaMakanan;
        private Label label4;
        private GroupBox grpjumlah;
        private Label label5;
        private Label label6;
        private TextBox txtJumlahminum;
        private TextBox txtJumlahmkn;
        private Button btnTambah;
        private TextBox txtTotal;
        private TextBox txtBayar;
        private TextBox txtKembalian;
        private Label label7;
        private Label label8;
        private Label label9;
        private Button btnProses;
        private Button btnCancel;
        private Button btnKembali;
        private DataGridView dataGridViewbrg;
        private DataGridViewTextBoxColumn Barang;
        private DataGridViewTextBoxColumn Harga;
        private DataGridViewTextBoxColumn Jumlah;
        private DataGridViewTextBoxColumn Total;
        private NumericUpDown numericUpDown1;
    }
}