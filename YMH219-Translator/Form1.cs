using System.Diagnostics;

namespace YMH219_Translator
{
    public partial class Form1 : Form
    {
        private readonly CeviriServisi servis = new CeviriServisi();

        private readonly ComboBox cmbKaynak;
        private readonly ComboBox cmbHedef;
        private readonly Button btnDegistir;
        private readonly TextBox txtKaynak;
        private readonly TextBox txtHedef;
        private readonly Label lblKarakter;
        private readonly Button btnCevir;
        private readonly Button btnKopyala;
        private readonly Button btnTemizle;
        private readonly Label lblDurum;

        public Form1()
        {
            InitializeComponent();

            Text = "Çeviri Uygulaması";
            ClientSize = new Size(780, 460);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Font = new Font("Segoe UI", 10);
            KeyPreview = true;

            // ----- Dil seçimi -----
            var lblKaynak = new Label { Text = "Kaynak dil:", AutoSize = true, Location = new Point(20, 23) };
            cmbKaynak = new ComboBox { Location = new Point(120, 20), Width = 190, DropDownStyle = ComboBoxStyle.DropDownList };

            btnDegistir = new Button
            {
                Text = "⇄",
                Location = new Point(365, 17),
                Size = new Size(50, 32),
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };

            var lblHedef = new Label { Text = "Hedef dil:", AutoSize = true, Location = new Point(475, 23) };
            cmbHedef = new ComboBox { Location = new Point(560, 20), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };

            foreach (var dil in Dil.Tumu)
            {
                cmbKaynak.Items.Add(dil);
                cmbHedef.Items.Add(dil);
            }
            cmbKaynak.SelectedIndex = 0;   // Türkçe
            cmbHedef.SelectedIndex = 1;    // İngilizce

            // ----- Metin kutuları -----
            txtKaynak = new TextBox
            {
                Location = new Point(20, 60),
                Size = new Size(360, 260),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                MaxLength = CeviriServisi.MaksimumUzunluk,
                PlaceholderText = "Çevrilecek metni yazın... (Ctrl + Enter ile çevir)"
            };
            txtHedef = new TextBox
            {
                Location = new Point(400, 60),
                Size = new Size(360, 260),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                ReadOnly = true,
                BackColor = Color.WhiteSmoke
            };

            lblKarakter = new Label
            {
                Text = $"0 / {CeviriServisi.MaksimumUzunluk}",
                AutoSize = true,
                Location = new Point(20, 325),
                ForeColor = Color.DimGray
            };

            // ----- Butonlar -----
            btnCevir = new Button
            {
                Text = "🌐 Çevir",
                Location = new Point(20, 355),
                Size = new Size(360, 45),
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
            btnKopyala = new Button { Text = "📋 Kopyala", Location = new Point(400, 355), Size = new Size(175, 45) };
            btnTemizle = new Button { Text = "Temizle", Location = new Point(585, 355), Size = new Size(175, 45) };

            // ----- Durum çubuğu -----
            lblDurum = new Label
            {
                AutoSize = false,
                Location = new Point(20, 415),
                Size = new Size(740, 30),
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.White,
                Padding = new Padding(8, 0, 0, 0)
            };

            Controls.AddRange(new Control[]
            {
                lblKaynak, cmbKaynak, btnDegistir, lblHedef, cmbHedef,
                txtKaynak, txtHedef, lblKarakter, btnCevir, btnKopyala, btnTemizle, lblDurum
            });

            // ----- Olaylar -----
            btnCevir.Click += async (s, e) => await CevirAsync();
            btnDegistir.Click += (s, e) => DilleriDegistir();
            btnKopyala.Click += (s, e) => Kopyala();
            btnTemizle.Click += (s, e) => Temizle();
            txtKaynak.TextChanged += (s, e) =>
                lblKarakter.Text = $"{txtKaynak.TextLength} / {CeviriServisi.MaksimumUzunluk}";

            KeyDown += async (s, e) =>
            {
                if (e.Control && e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    await CevirAsync();
                }
            };

            Durum("Hazır. Metni yazıp Çevir'e basın.", Color.SlateGray);
        }

        private async Task CevirAsync()
        {
            if (!btnCevir.Enabled) return;   // önceki istek bitmeden tekrar basılmasın

            var kaynak = (Dil)cmbKaynak.SelectedItem!;
            var hedef = (Dil)cmbHedef.SelectedItem!;

            btnCevir.Enabled = false;
            Durum("⏳ Çevriliyor...", Color.DarkOrange);
            var sure = Stopwatch.StartNew();

            try
            {
                // await: istek sürerken pencere donmaz
                string sonuc = await servis.CevirAsync(txtKaynak.Text.Trim(), kaynak.Kod, hedef.Kod);

                txtHedef.Text = sonuc;
                Durum($"✓ {kaynak.Ad} → {hedef.Ad} çevrildi ({sure.ElapsedMilliseconds} ms)", Color.SeaGreen);
            }
            catch (ArgumentException ex)
            {
                // Kullanıcı girdisi hatası: boş metin, aynı dil...
                Durum("⚠ " + ex.Message, Color.DarkOrange);
            }
            catch (CeviriException ex)
            {
                // Ağ / servis hatası
                Durum("✖ " + ex.Message, Color.Firebrick);
                MessageBox.Show(ex.Message, "Çeviri Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnCevir.Enabled = true;
            }
        }

        private void DilleriDegistir()
        {
            int kaynakIndex = cmbKaynak.SelectedIndex;
            cmbKaynak.SelectedIndex = cmbHedef.SelectedIndex;
            cmbHedef.SelectedIndex = kaynakIndex;

            // Çeviri varsa metinleri de yer değiştir
            if (txtHedef.TextLength > 0)
            {
                string gecici = txtKaynak.Text;
                txtKaynak.Text = txtHedef.Text;
                txtHedef.Text = gecici;
            }

            Durum("Diller yer değiştirdi.", Color.SlateGray);
        }

        private void Kopyala()
        {
            if (txtHedef.TextLength == 0)
            {
                Durum("⚠ Kopyalanacak çeviri yok.", Color.DarkOrange);
                return;
            }

            Clipboard.SetText(txtHedef.Text);
            Durum("📋 Çeviri panoya kopyalandı.", Color.SeaGreen);
        }

        private void Temizle()
        {
            txtKaynak.Clear();
            txtHedef.Clear();
            txtKaynak.Focus();
            Durum("Temizlendi.", Color.SlateGray);
        }

        private void Durum(string mesaj, Color renk)
        {
            lblDurum.Text = mesaj;
            lblDurum.BackColor = renk;
        }
    }
}