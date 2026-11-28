using System;
using System.Drawing;
using System.Windows.Forms;

namespace YMH219_KeyEventLogger
{
    public partial class Form1 : Form
    {
        // ── Mantık ──────────────────────────────────────────────────
        private readonly TusKaydedici _kaydedici = new();

        // ── Renkler ─────────────────────────────────────────────────
        private static readonly Color _arkaPlan    = Color.FromArgb(18, 18, 24);
        private static readonly Color _panel        = Color.FromArgb(28, 28, 38);
        private static readonly Color _kartRengi    = Color.FromArgb(38, 38, 52);
        private static readonly Color _vurgu        = Color.FromArgb(99, 102, 241);   // indigo
        private static readonly Color _yesil        = Color.FromArgb(52, 211, 153);
        private static readonly Color _kirmizi      = Color.FromArgb(239, 68, 68);
        private static readonly Color _yazi         = Color.FromArgb(240, 240, 255);
        private static readonly Color _yaziSoluk    = Color.FromArgb(140, 140, 170);
        private static readonly Color _basılıRenk   = Color.FromArgb(99, 102, 241);   // indigo
        private static readonly Color _birakildiRenk= Color.FromArgb(100, 116, 139);  // slate

        // ── Kontroller ───────────────────────────────────────────────
        private Panel _headerPanel = null!;
        private Label _baslikLabel = null!;
        private Label _durumLabel  = null!;
        private Label _sayacLabel  = null!;

        private Panel _tusPanel     = null!;
        private Label _buyukTusLabel = null!;  // son basılan tuş — büyük gösterim
        private Label _modLabel      = null!;

        private RichTextBox _logRtb = null!;

        private Button _baslatBtn   = null!;
        private Button _durdurBtn   = null!;
        private Button _temizleBtn  = null!;
        private Button _kaydetBtn   = null!;

        private Panel _statusBar    = null!;
        private Label _statusLabel  = null!;

        public Form1()
        {
            KeyPreview = true;   // ÖNEMLİ: klavye olayları önce forma gelir
            InitComponent();
            HookEvents();
            DurumGuncelle();
        }

        // ── UI İnşa ─────────────────────────────────────────────────

        private void InitComponent()
        {
            Text = "Tuş Olay Kaydedici — YMH219";
            Size = new Size(820, 640);
            MinimumSize = new Size(680, 520);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = _arkaPlan;
            Font = new Font("Segoe UI", 9f);

            // ── Header ──────────────────────────────────────────────
            _headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 64,
                BackColor = _panel,
                Padding = new Padding(16, 0, 16, 0)
            };

            _baslikLabel = new Label
            {
                Text = "⌨  Tuş Olay Kaydedici",
                Font = new Font("Segoe UI", 15f, FontStyle.Bold),
                ForeColor = _yazi,
                AutoSize = true,
                Location = new Point(16, 14)
            };

            _durumLabel = new Label
            {
                Text = "● DURDURULDU",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = _kirmizi,
                AutoSize = true,
                Location = new Point(300, 23)
            };

            _sayacLabel = new Label
            {
                Text = "Olay: 0",
                Font = new Font("Segoe UI", 9f),
                ForeColor = _yaziSoluk,
                AutoSize = true,
                Location = new Point(430, 23)
            };

            _headerPanel.Controls.AddRange(new Control[] { _baslikLabel, _durumLabel, _sayacLabel });

            // ── Son Tuş Göstergesi ───────────────────────────────────
            _tusPanel = new Panel
            {
                Height = 110,
                Dock = DockStyle.Top,
                BackColor = _kartRengi,
                Padding = new Padding(16, 10, 16, 10)
            };

            var sonTusBaslik = new Label
            {
                Text = "SON BASILAN TUŞ",
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                ForeColor = _yaziSoluk,
                AutoSize = true,
                Location = new Point(16, 10)
            };

            _buyukTusLabel = new Label
            {
                Text = "—",
                Font = new Font("Segoe UI", 32f, FontStyle.Bold),
                ForeColor = _vurgu,
                AutoSize = true,
                Location = new Point(16, 30)
            };

            _modLabel = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 10f),
                ForeColor = _yaziSoluk,
                AutoSize = true,
                Location = new Point(22, 78)
            };

            _tusPanel.Controls.AddRange(new Control[] { sonTusBaslik, _buyukTusLabel, _modLabel });

            // ── Log RichTextBox ──────────────────────────────────────
            var logPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12, 8, 12, 8),
                BackColor = _arkaPlan
            };

            _logRtb = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BackColor = _panel,
                ForeColor = _yazi,
                Font = new Font("Consolas", 9f),
                BorderStyle = BorderStyle.None,
                ScrollBars = RichTextBoxScrollBars.Vertical,
                WordWrap = false
            };

            _logRtb.Text = ""; 
            var logBaslik = new Label
            {
                Text = "OLAY KAYDI",
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                ForeColor = _yaziSoluk,
                Height = 20,
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = _arkaPlan,
                Padding = new Padding(0)
            };
            logPanel.Controls.Add(_logRtb);
            logPanel.Controls.Add(logBaslik);

            // ── Butonlar ─────────────────────────────────────────────
            var btnPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 56,
                BackColor = _panel,
                Padding = new Padding(12, 10, 12, 10)
            };

            _baslatBtn  = MkBtn("▶  Başlat",   _vurgu,   Color.White);
            _durdurBtn  = MkBtn("⏹  Durdur",   _kartRengi, _yaziSoluk);
            _temizleBtn = MkBtn("🗑  Temizle",  _kartRengi, _yaziSoluk);
            _kaydetBtn  = MkBtn("💾  TXT Kaydet", _kartRengi, _yaziSoluk);

            _baslatBtn.Location  = new Point(12, 10);
            _durdurBtn.Location  = new Point(136, 10);
            _temizleBtn.Location = new Point(260, 10);
            _kaydetBtn.Location  = new Point(384, 10);

            btnPanel.Controls.AddRange(new Control[] { _baslatBtn, _durdurBtn, _temizleBtn, _kaydetBtn });

            // ── Status Bar ───────────────────────────────────────────
            _statusBar = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 24,
                BackColor = Color.FromArgb(10, 10, 16)
            };
            _statusLabel = new Label
            {
                Text = "Hazır. 'Başlat' butonuna basarak veya F5 ile kaydı başlatın.",
                ForeColor = _yaziSoluk,
                Font = new Font("Segoe UI", 8f),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 0, 0)
            };
            _statusBar.Controls.Add(_statusLabel);

            // ── Ana yerleşim ─────────────────────────────────────────
            // Sıralama önemli: Fill olanlar ortayı alır
            Controls.Add(logPanel);        // Fill
            Controls.Add(_tusPanel);       // Top (alttan ekleniyor ama Dock Top ile çalışır)
            Controls.Add(_headerPanel);    // Top
            Controls.Add(btnPanel);        // Bottom
            Controls.Add(_statusBar);      // Bottom

            // Dock sırası için önce Bottom'ları ekle
            // WinForms: Controls koleksiyonuna eklenme sırası Dock sırasını belirler
        }

        private static Button MkBtn(string text, Color bg, Color fg)
        {
            return new Button
            {
                Text = text,
                Width = 112,
                Height = 36,
                BackColor = bg,
                ForeColor = fg,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
        }

        // ── Olay Bağlantıları ────────────────────────────────────────

        private void HookEvents()
        {
            // Form klavye olayları
            KeyDown += OnFormKeyDown;
            KeyUp   += OnFormKeyUp;

            // Butonlar
            _baslatBtn.Click  += (_, _) => KaydiBas();
            _durdurBtn.Click  += (_, _) => KaydiDurdur();
            _temizleBtn.Click += (_, _) => Temizle();
            _kaydetBtn.Click  += (_, _) => DosyayaKaydet();

            // Kaydedici olayları
            _kaydedici.YeniOlay           += OnYeniOlay;
            _kaydedici.KayitDurumDegisti  += (_, aktif) => DurumGuncelle();

            // Klavye kısayolları (F5 başlat, F6 durdur, F7 temizle)
            // Bunlar OnFormKeyDown içinde ele alınıyor
        }

        // ── Klavye Olayları ──────────────────────────────────────────

        private void OnFormKeyDown(object? sender, KeyEventArgs e)
        {
            // Kısayollar
            if (e.KeyCode == Keys.F5 && !_kaydedici.KayitAktif) { KaydiBas(); return; }
            if (e.KeyCode == Keys.F6 &&  _kaydedici.KayitAktif) { KaydiDurdur(); return; }
            if (e.KeyCode == Keys.F7) { Temizle(); return; }

            // Modifier-only tuşları kaydetme (Ctrl, Shift, Alt tek başına)
            if (e.KeyCode is Keys.ControlKey or Keys.ShiftKey or Keys.Menu
                or Keys.LControlKey or Keys.RControlKey
                or Keys.LShiftKey or Keys.RShiftKey
                or Keys.LMenu or Keys.RMenu)
                return;

            _kaydedici.TusBasildi(e.KeyCode, e.KeyValue, e.Control, e.Shift, e.Alt);
            e.Handled = true; // sistem seslerini engelle
        }

        private void OnFormKeyUp(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode is Keys.ControlKey or Keys.ShiftKey or Keys.Menu
                or Keys.LControlKey or Keys.RControlKey
                or Keys.LShiftKey or Keys.RShiftKey
                or Keys.LMenu or Keys.RMenu)
                return;

            _kaydedici.TusBirakildi(e.KeyCode, e.KeyValue, e.Control, e.Shift, e.Alt);
            e.Handled = true;
        }

        // ── Kaydedici Olayı ─────────────────────────────────────────

        private void OnYeniOlay(object? sender, TusOlayi olay)
        {
            if (InvokeRequired) { Invoke(() => OnYeniOlay(sender, olay)); return; }

            // Büyük tuş göstergesi güncelle
            if (olay.OlayTuru == "Basıldı")
            {
                _buyukTusLabel.Text    = olay.ModDizesi() + olay.TusAdi;
                _buyukTusLabel.ForeColor = _basılıRenk;
                _modLabel.Text = $"Kod: {(int)olay.TusKodu}  |  Scan: {olay.ScanKodu}  |  {olay.Zaman:HH:mm:ss.fff}";
            }

            // Log'a ekle (renkli)
            AppendLog(olay);

            // Sayaç güncelle
            _sayacLabel.Text = $"Olay: {_kaydedici.OlayAdedi}";
        }

        private void AppendLog(TusOlayi olay)
        {
            _logRtb.SuspendLayout();

            // Zaman
            _logRtb.SelectionColor = _yaziSoluk;
            _logRtb.AppendText($"[{olay.Zaman:HH:mm:ss.fff}]  ");

            // Olay türü
            if (olay.OlayTuru == "Basıldı")
            {
                _logRtb.SelectionColor = _basılıRenk;
                _logRtb.AppendText("▼ BASIL   ");
            }
            else
            {
                _logRtb.SelectionColor = _birakildiRenk;
                _logRtb.AppendText("▲ BIRAK   ");
            }

            // Mod
            string mod = olay.ModDizesi();
            if (!string.IsNullOrEmpty(mod))
            {
                _logRtb.SelectionColor = _yesil;
                _logRtb.AppendText(mod);
            }

            // Tuş adı
            _logRtb.SelectionColor = _yazi;
            _logRtb.AppendText($"{olay.TusAdi,-20}");

            // Kodlar
            _logRtb.SelectionColor = _yaziSoluk;
            _logRtb.AppendText($"  Kod:{(int)olay.TusKodu,3}  Scan:{olay.ScanKodu,3}\n");

            _logRtb.ResumeLayout();
            _logRtb.ScrollToCaret();
        }

        // ── Eylemler ─────────────────────────────────────────────────

        private void KaydiBas()
        {
            _kaydedici.KaydiBas();
            _statusLabel.Text = "Kayıt başladı. Form aktifken basılan tuşlar kaydedilecek.";
        }

        private void KaydiDurdur()
        {
            _kaydedici.KaydiDurdur();
            _statusLabel.Text = $"Kayıt durduruldu. Toplam {_kaydedici.OlayAdedi} olay kaydedildi.";
        }

        private void Temizle()
        {
            _kaydedici.Temizle();
            _logRtb.Clear();
            _buyukTusLabel.Text = "—";
            _buyukTusLabel.ForeColor = _vurgu;
            _modLabel.Text = "";
            _sayacLabel.Text = "Olay: 0";
            _statusLabel.Text = "Log temizlendi.";
        }

        private void DurumGuncelle()
        {
            if (_kaydedici.KayitAktif)
            {
                _durumLabel.Text      = "● KAYIT AKTIF";
                _durumLabel.ForeColor = _yesil;
                _baslatBtn.BackColor  = _kartRengi;
                _baslatBtn.ForeColor  = _yaziSoluk;
                _durdurBtn.BackColor  = _vurgu;
                _durdurBtn.ForeColor  = Color.White;
            }
            else
            {
                _durumLabel.Text      = "● DURDURULDU";
                _durumLabel.ForeColor = _kirmizi;
                _baslatBtn.BackColor  = _vurgu;
                _baslatBtn.ForeColor  = Color.White;
                _durdurBtn.BackColor  = _kartRengi;
                _durdurBtn.ForeColor  = _yaziSoluk;
            }
        }

        private void DosyayaKaydet()
        {
            if (_kaydedici.OlayAdedi == 0)
            {
                MessageBox.Show("Kaydedilecek olay yok.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dlg = new SaveFileDialog
            {
                Title = "Log Dosyasını Kaydet",
                Filter = "Metin Dosyası (*.txt)|*.txt|Tümü|*.*",
                FileName = $"tus-log-{DateTime.Now:yyyyMMdd-HHmmss}.txt"
            };

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    _kaydedici.DosyayaKaydet(dlg.FileName);
                    _statusLabel.Text = $"Log kaydedildi: {dlg.FileName}";
                    MessageBox.Show($"Log başarıyla kaydedildi.\n{dlg.FileName}", "Başarılı",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Kaydetme hatası:\n{ex.Message}", "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
