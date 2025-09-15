namespace unit_converter
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblJudul = new Label();
            cmbKategori = new ComboBox();
            cmbKe = new ComboBox();
            cmbDari = new ComboBox();
            txtInput = new TextBox();
            txtHasil = new TextBox();
            btnSwapUnits = new Button();
            lblEror = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btnClear = new Button();
            SuspendLayout();
            // 
            // lblJudul
            // 
            lblJudul.AutoSize = true;
            lblJudul.BackColor = SystemColors.ButtonHighlight;
            lblJudul.Font = new Font("Arial Rounded MT Bold", 18F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblJudul.ForeColor = SystemColors.ControlDarkDark;
            lblJudul.Location = new Point(168, 37);
            lblJudul.Name = "lblJudul";
            lblJudul.Size = new Size(182, 28);
            lblJudul.TabIndex = 1;
            lblJudul.Text = "Unit Converter";
            lblJudul.Click += label1_Click;
            // 
            // cmbKategori
            // 
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Items.AddRange(new object[] { "Panjang", "Suhu", "Berat", "Volume" });
            cmbKategori.Location = new Point(168, 137);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(164, 23);
            cmbKategori.TabIndex = 2;
            cmbKategori.SelectedIndexChanged += cmbKategori_SelectedIndexChanged;
            // 
            // cmbKe
            // 
            cmbKe.FormattingEnabled = true;
            cmbKe.Items.AddRange(new object[] { "Panjang", "Suhu", "Berat", "Volume" });
            cmbKe.Location = new Point(168, 225);
            cmbKe.Name = "cmbKe";
            cmbKe.Size = new Size(164, 23);
            cmbKe.TabIndex = 3;
            // 
            // cmbDari
            // 
            cmbDari.FormattingEnabled = true;
            cmbDari.Items.AddRange(new object[] { "Panjang", "Suhu", "Berat", "Volume" });
            cmbDari.Location = new Point(168, 180);
            cmbDari.Name = "cmbDari";
            cmbDari.Size = new Size(164, 23);
            cmbDari.TabIndex = 4;
            // 
            // txtInput
            // 
            txtInput.Location = new Point(347, 180);
            txtInput.Name = "txtInput";
            txtInput.PlaceholderText = "Ketik Nilai...";
            txtInput.Size = new Size(164, 23);
            txtInput.TabIndex = 5;
            txtInput.TextChanged += txtInput_TextChanged_1;
            // 
            // txtHasil
            // 
            txtHasil.Location = new Point(345, 224);
            txtHasil.Name = "txtHasil";
            txtHasil.ReadOnly = true;
            txtHasil.Size = new Size(166, 23);
            txtHasil.TabIndex = 6;
            // 
            // btnSwapUnits
            // 
            btnSwapUnits.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSwapUnits.Location = new Point(168, 278);
            btnSwapUnits.Name = "btnSwapUnits";
            btnSwapUnits.Size = new Size(118, 40);
            btnSwapUnits.TabIndex = 7;
            btnSwapUnits.Text = "Swaps";
            btnSwapUnits.UseVisualStyleBackColor = true;
            btnSwapUnits.Click += btnSwapUnits_Click_1;
            // 
            // lblEror
            // 
            lblEror.AutoSize = true;
            lblEror.ForeColor = Color.Red;
            lblEror.Location = new Point(347, 206);
            lblEror.Name = "lblEror";
            lblEror.Size = new Size(32, 15);
            lblEror.TabIndex = 8;
            lblEror.Text = "Error";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Rounded MT Bold", 15.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(29, 137);
            label1.Name = "label1";
            label1.Size = new Size(98, 24);
            label1.TabIndex = 9;
            label1.Text = "Kategori";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial Rounded MT Bold", 15.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(29, 180);
            label2.Name = "label2";
            label2.Size = new Size(53, 24);
            label2.TabIndex = 10;
            label2.Text = "Dari";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial Rounded MT Bold", 15.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(29, 224);
            label3.Name = "label3";
            label3.Size = new Size(38, 24);
            label3.TabIndex = 11;
            label3.Text = "Ke";
            // 
            // btnClear
            // 
            btnClear.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.ForeColor = Color.Black;
            btnClear.Location = new Point(302, 278);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(118, 40);
            btnClear.TabIndex = 12;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(551, 411);
            Controls.Add(btnClear);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblEror);
            Controls.Add(btnSwapUnits);
            Controls.Add(txtHasil);
            Controls.Add(txtInput);
            Controls.Add(cmbDari);
            Controls.Add(cmbKe);
            Controls.Add(cmbKategori);
            Controls.Add(lblJudul);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblJudul;
        private ComboBox cmbKategori;
        private ComboBox cmbKe;
        private ComboBox cmbDari;
        private TextBox txtInput;
        private TextBox txtHasil;
        private Button btnSwapUnits;
        private Label lblEror;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnClear;
    }
}
