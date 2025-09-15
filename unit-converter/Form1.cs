namespace unit_converter
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            InitializeCategories(); // Inisialisasi kategori saat form dimuat
        }

        private void InitializeCategories()
        {
            // Menambahkan kategori ke combobox
            cmbKategori.Items.Clear();
            cmbKategori.Items.AddRange(new string[] { "Panjang", "Suhu", "Berat", "Volume" });

            // Set default selection
            if (cmbKategori.Items.Count > 0)
            {
                cmbKategori.SelectedIndex = 0;
            }
        }

        private void txtInput_TextChanged(object sender, EventArgs e)
        {
            // Method ini sudah tidak digunakan, bisa dihapus atau dikosongkan
        }

        private void ConvertUnit()
        {
            lblEror.Text = ""; // Perbaikan: lblError (typo diperbaiki)

            // Validasi input kosong
            if (string.IsNullOrWhiteSpace(txtInput.Text))
            {
                txtHasil.Clear();
                return;
            }

            // Validasi input angka
            if (!double.TryParse(txtInput.Text, out double nilai))
            {
                txtHasil.Clear();
                lblEror.Text = "Masukkan angka yang valid";
                return;
            }

            string kat = cmbKategori.SelectedItem?.ToString();
            string dari = cmbDari.SelectedItem?.ToString();
            string ke = cmbKe.SelectedItem?.ToString();

            // Validasi combobox selection
            if (string.IsNullOrEmpty(kat) || string.IsNullOrEmpty(dari) || string.IsNullOrEmpty(ke))
            {
                lblEror.Text = "Pilih kategori dan satuan dengan lengkap";
                return;
            }

            try
            {
                double hasil = kat switch
                {
                    "Panjang" => ConvertPanjang(nilai, dari, ke),
                    "Suhu" => ConvertSuhu(nilai, dari, ke),
                    "Berat" => ConvertBerat(nilai, dari, ke),
                    "Volume" => ConvertVolume(nilai, dari, ke),
                    _ => throw new ArgumentException("Kategori tidak dikenali")
                };

                // Format hasil dengan lebih baik
                txtHasil.Text = FormatResult(hasil);
            }
            catch (Exception ex)
            {
                lblEror.Text = $"Error: {ex.Message}";
                txtHasil.Clear();
            }
        }

        private string FormatResult(double result)
        {
            // Format angka dengan lebih intelligent
            if (Math.Abs(result) >= 1000000)
                return result.ToString("0.##E+0"); // Scientific notation untuk angka besar
            else if (Math.Abs(result) < 0.001 && result != 0)
                return result.ToString("0.##E+0"); // Scientific notation untuk angka kecil
            else if (Math.Abs(result) >= 100)
                return result.ToString("N2"); // 2 desimal untuk angka >= 100
            else if (Math.Abs(result) >= 1)
                return result.ToString("N3"); // 3 desimal untuk angka >= 1
            else
                return result.ToString("N6"); // 6 desimal untuk angka < 1
        }

        private void PopulateSatuan()
        {
            cmbDari.Items.Clear();
            cmbKe.Items.Clear();

            string kat = cmbKategori.SelectedItem?.ToString();
            string[] satuan = kat switch
            {
                "Panjang" => new[] { "mm", "cm", "m", "km", "inci", "kaki", "yard", "mil" },
                "Suhu" => new[] { "Celsius", "Fahrenheit", "Kelvin", "Rankine" }, // Tambah Rankine
                "Berat" => new[] { "mg", "g", "kg", "ton", "pon", "ons", "stone" }, // Tambah stone
                "Volume" => new[] { "ml", "liter", "m³", "galon (US)", "galon (UK)", "cup", "fl oz" }, // Perbaiki simbol m³ dan tambah unit
                _ => Array.Empty<string>()
            };

            cmbDari.Items.AddRange(satuan);
            cmbKe.Items.AddRange(satuan);

            if (satuan.Length > 0)
            {
                cmbDari.SelectedIndex = 0;
                cmbKe.SelectedIndex = satuan.Length > 1 ? 1 : 0;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // Event handler kosong, bisa dihapus jika tidak digunakan
        }

        private void cmbKategori_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopulateSatuan();   // Isi cmbDari & cmbKe
            txtInput.Clear();
            txtHasil.Clear();
            lblEror.Text = ""; // Clear error message
            lblEror.ForeColor = Color.Red; // Reset warna ke default
        }

        private void cmbDari_SelectedIndexChanged(object sender, EventArgs e)
        {
            ConvertUnit(); // Auto convert saat unit berubah
        }

        private void cmbKe_SelectedIndexChanged(object sender, EventArgs e)
        {
            ConvertUnit(); // Auto convert saat unit berubah
        }

        private double ConvertPanjang(double val, string dari, string ke)
        {
            // Conversion factors ke meter
            Dictionary<string, double> toMeter = new()
            {
                {"mm", 0.001}, {"cm", 0.01}, {"m", 1}, {"km", 1000},
                {"inci", 0.0254}, {"kaki", 0.3048}, {"yard", 0.9144}, {"mil", 1609.344}
            };

            if (!toMeter.ContainsKey(dari) || !toMeter.ContainsKey(ke))
                throw new ArgumentException("Unit panjang tidak dikenali");

            return val * toMeter[dari] / toMeter[ke];
        }

        private double ConvertSuhu(double val, string dari, string ke)
        {
            // Konversi ke Celsius terlebih dahulu
            double celsius = dari switch
            {
                "Celsius" => val,
                "Fahrenheit" => (val - 32) * 5.0 / 9.0,
                "Kelvin" => val - 273.15,
                "Rankine" => (val - 491.67) * 5.0 / 9.0,
                _ => throw new ArgumentException("Unit suhu tidak dikenali")
            };

            // Konversi dari Celsius ke unit tujuan
            return ke switch
            {
                "Celsius" => celsius,
                "Fahrenheit" => celsius * 9.0 / 5.0 + 32,
                "Kelvin" => celsius + 273.15,
                "Rankine" => (celsius + 273.15) * 9.0 / 5.0,
                _ => throw new ArgumentException("Unit suhu tidak dikenali")
            };
        }

        private double ConvertBerat(double val, string dari, string ke)
        {
            // Conversion factors ke kilogram
            Dictionary<string, double> toKilogram = new()
            {
                {"mg", 0.000001}, {"g", 0.001}, {"kg", 1}, {"ton", 1000},
                {"pon", 0.453592}, {"ons", 0.1}, {"stone", 6.35029}
            };

            if (!toKilogram.ContainsKey(dari) || !toKilogram.ContainsKey(ke))
                throw new ArgumentException("Unit berat tidak dikenali");

            return val * toKilogram[dari] / toKilogram[ke];
        }

        private double ConvertVolume(double val, string dari, string ke)
        {
            // Conversion factors ke liter
            Dictionary<string, double> toLiter = new()
            {
                {"ml", 0.001}, {"liter", 1}, {"m³", 1000},
                {"galon (US)", 3.78541}, {"galon (UK)", 4.54609},
                {"cup", 0.236588}, {"fl oz", 0.0295735}
            };

            if (!toLiter.ContainsKey(dari) || !toLiter.ContainsKey(ke))
                throw new ArgumentException("Unit volume tidak dikenali");

            return val * toLiter[dari] / toLiter[ke];
        }

        private void txtInput_TextChanged_1(object sender, EventArgs e)
        {
            ConvertUnit();
        }

        // Method tambahan untuk swap unit (opsional)
        private void btnSwapUnits_Click(object sender, EventArgs e)
        {

        }


        // Method untuk handle Enter key di textbox input
        private void txtInput_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Jika user tekan Enter, langsung convert
            if (e.KeyChar == (char)Keys.Enter)
            {
                ConvertUnit();
                e.Handled = true; // Mencegah suara beep
            }
        }

        private void btnClear_Click_1(object sender, EventArgs e)
        {
            txtInput.Clear();
            txtHasil.Clear();
            lblEror.Text = "";
            lblEror.ForeColor = Color.Red; // Reset warna
            if (cmbKategori.Items.Count > 0)
                cmbKategori.SelectedIndex = 0;
        }

        private void btnSwapUnits_Click_1(object sender, EventArgs e)
        {
            if (cmbDari.SelectedIndex != -1 && cmbKe.SelectedIndex != -1)
            {
                int tempIndex = cmbDari.SelectedIndex;
                cmbDari.SelectedIndex = cmbKe.SelectedIndex;
                cmbKe.SelectedIndex = tempIndex;
                ConvertUnit();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}