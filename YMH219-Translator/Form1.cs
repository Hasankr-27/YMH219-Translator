using System.Diagnostics;

namespace YMH219_Translator
{
    public partial class Form1 : Form
    {
        private readonly CeviriServisi servis = new CeviriServisi();
        private readonly GecmisYoneticisi gecmis = new GecmisYoneticisi();
        private SesliOkuyucu? okuyucu;

        private readonly ComboBox cmbKaynak;
        private readonly ComboBox cmbHedef;
        private readonly Button btnDegistir;
        private readonly TextBox txtKaynak;
        private readonly TextBox txtHedef;
        private readonly Label lblKarakter;
        private readonly Button btnCevir;
        private readonly Button btnKopyala;
        private readonly Button btnOku;
        private readonly Button btnTemizle;
        private readonly GroupBox grpGecmis;
        private readonly ListBox lstGecmis;
        private readonly Button btnGecmisTemizle;
        private readonly Label lblDurum;

        public Form1()
        {
            InitializeComponent();

            Text = "Çeviri Uygulaması";
            ClientSize = new Size(780, 650);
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
            cmbKaynak.SelectedIndex = 0;
            cmbHedef.SelectedIndex = 1;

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
            btnKopyala = new Button { Text = "📋 Kopyala", Location = new Point(400, 355), Size = new Size(115, 45) };
            btnOku = new Button { Text = "🔊 Oku", Location = new Point(525, 355), Size = new Size(115, 45) };
            btnTemizle = new Button { Text = "Temizle", Location = new Point(650, 355), Size = new Size(110, 45) };

            // ----- Geçmiş -----
            grpGecmis = new GroupBox { Text = "Çeviri Geçmişi (0)", Location = new Point(20, 410), Size = new Size(740, 185) };
            lstGecmis = new ListBox { Location = new Point(10, 25), Size = new Size(600, 150) };
            btnGecmisTemizle = new Button { Text = "🗑 Geçmişi\nTemizle", Location = new Point(620, 25), Size = new Size(110, 55) };
            var lblIpucu = new Label
            {
                Text = "Tıklayınca çeviri\ntekrar açılır.",
                AutoSize = true,
                Location = new Point(620, 90),
                ForeColor = Color.DimGray,
                Font = new Font("Segoe UI", 8)
            };
            grpGecmis.Controls.AddRange(new Control[] { lstGecmis, btnGecmisTemizle, lblIpucu });

            // ----- Durum çubuğu -----
            lblDurum = new Label
            {
                AutoSize = false,
                Location = new Point(20, 605),
                Size = new Size(740, 30),
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.White,
                Padding = new Padding(8, 0, 0, 0)
            };

            Controls.AddRange(new Control[]
            {
                lblKaynak, cmbKaynak, btnDegistir, lblHedef, cmbHedef,
                txtKaynak, txtHedef, lblKarakter,
                btnCevir, btnKopyala, btnOku, btnTemizle,
                grpGecmis, lblDurum
            });

            // ----- Olaylar -----
            btnCevir.Click += async (s, e) => await CevirAsync();
            btnDegistir.Click += (s, e) => DilleriDegistir();
            btnKopyala.Click += (s, e) => Kopyala();
            btnOku.Click += (s, e) => SesliOku();
            btnTemizle.Click += (s, e) => Temizle();
            btnGecmisTemizle.Click += (s, e) => GecmisiTemizle();
            lstGecmis.SelectedIndexChanged += (s, e) => GecmistenAc();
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

            FormClosed += (s, e) => okuyucu?.Dispose();

            SesliOkuyucuyuBaslat();
            GecmisiYukle();
        }

        // ================= Çeviri =================

        private async Task CevirAsync()
        {
            if (!btnCevir.Enabled) return;

            var kaynak = (Dil)cmbKaynak.SelectedItem!;
            var hedef = (Dil)cmbHedef.SelectedItem!;
            string metin = txtKaynak.Text.Trim();

            btnCevir.Enabled = false;
            Durum("⏳ Çevriliyor...", Color.DarkOrange);
            var sure = Stopwatch.StartNew();

            try
            {
                string sonuc = await servis.CevirAsync(metin, kaynak.Kod, hedef.Kod);
                txtHedef.Text = sonuc;

                // Geçmişe ekle ve dosyaya kaydet
                gecmis.Ekle(kaynak.Kod, hedef.Kod, metin, sonuc);
                GecmisListesiniYenile();
                bool kaydedildi = GecmisiKaydet();

                Durum($"✓ {kaynak.Ad} → {hedef.Ad} çevrildi ({sure.ElapsedMilliseconds} ms)" +
                      (kaydedildi ? "" : "  •  geçmiş dosyaya yazılamadı!"),
                      kaydedildi ? Color.SeaGreen : Color.DarkOrange);
            }
            catch (ArgumentException ex)
            {
                Durum("⚠ " + ex.Message, Color.DarkOrange);
            }
            catch (CeviriException ex)
            {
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
            okuyucu?.Durdur();
            txtKaynak.Clear();
            txtHedef.Clear();
            lstGecmis.ClearSelected();
            txtKaynak.Focus();
            Durum("Temizlendi.", Color.SlateGray);
        }

        // ================= Sesli okuma =================

        private void SesliOkuyucuyuBaslat()
        {
            try
            {
                okuyucu = new SesliOkuyucu();
                okuyucu.DurumDegisti += () => RunOnUi(() =>
                    btnOku.Text = okuyucu.Okuyor ? "⏹ Durdur" : "🔊 Oku");
            }
            catch (Exception)
            {
                okuyucu = null;
                btnOku.Enabled = false;   // ses aygıtı yoksa butonu kapat, program yine çalışsın
            }
        }

        private void SesliOku()
        {
            if (okuyucu == null) return;

            if (okuyucu.Okuyor)
            {
                okuyucu.Durdur();
                return;
            }

            var hedef = (Dil)cmbHedef.SelectedItem!;
            try
            {
                bool uygunSesVar = okuyucu.Oku(txtHedef.Text, hedef.Kod);
                Durum(uygunSesVar
                        ? $"🔊 {hedef.Ad} okunuyor..."
                        : $"🔊 Bilgisayarda {hedef.Ad} ses yüklü değil, varsayılan sesle okunuyor.",
                      Color.SteelBlue);
            }
            catch (ArgumentException ex)
            {
                Durum("⚠ " + ex.Message, Color.DarkOrange);
            }
        }

        // ================= Geçmiş =================

        private void GecmisiYukle()
        {
            try
            {
                bool vardi = gecmis.Yukle();
                Durum(vardi
                        ? $"Hazır. Geçmişten {gecmis.Kayitlar.Count} çeviri yüklendi."
                        : "Hazır. Metni yazıp Çevir'e basın.",
                      Color.SlateGray);
            }
            catch (InvalidDataException ex)
            {
                MessageBox.Show(ex.Message, "Geçmiş Dosyası Bozuk", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Durum("Bozuk geçmiş dosyası yedeklendi, boş geçmişle devam ediliyor.", Color.DarkOrange);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Durum("✖ Geçmiş yüklenemedi: " + ex.Message, Color.Firebrick);
            }

            GecmisListesiniYenile();
        }

        private bool GecmisiKaydet()
        {
            try
            {
                gecmis.Kaydet();
                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                return false;   // çeviri yine gösterilir, sadece geçmiş kaydedilemez
            }
        }

        private void GecmisListesiniYenile()
        {
            lstGecmis.Items.Clear();
            foreach (var kayit in gecmis.EnYenidenEskiye())
                lstGecmis.Items.Add(kayit);

            grpGecmis.Text = $"Çeviri Geçmişi ({gecmis.Kayitlar.Count})";
        }

        private void GecmistenAc()
        {
            if (lstGecmis.SelectedItem is not CeviriKaydi kayit)
                return;

            var kaynak = Dil.Bul(kayit.KaynakKod);
            var hedef = Dil.Bul(kayit.HedefKod);
            if (kaynak != null) cmbKaynak.SelectedItem = kaynak;
            if (hedef != null) cmbHedef.SelectedItem = hedef;

            txtKaynak.Text = kayit.KaynakMetin;
            txtHedef.Text = kayit.CeviriMetni;
            Durum($"Geçmişten açıldı ({kayit.Zaman:dd.MM.yyyy HH:mm}).", Color.SlateGray);
        }

        private void GecmisiTemizle()
        {
            if (gecmis.Kayitlar.Count == 0)
            {
                Durum("Geçmiş zaten boş.", Color.SlateGray);
                return;
            }

            var cevap = MessageBox.Show("Tüm çeviri geçmişi silinsin mi?", "Onay",
                                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes)
                return;

            gecmis.Temizle();
            GecmisiKaydet();
            GecmisListesiniYenile();
            Durum("Geçmiş temizlendi.", Color.SlateGray);
        }

        // ================= Yardımcılar =================

        private void Durum(string mesaj, Color renk)
        {
            lblDurum.Text = mesaj;
            lblDurum.BackColor = renk;
        }

        private void RunOnUi(Action action)
        {
            if (InvokeRequired)
                BeginInvoke(action);
            else
                action();
        }
    }
}