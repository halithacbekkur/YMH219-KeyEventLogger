using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace YMH219_KeyEventLogger
{
    /// <summary>
    /// Tek bir tuş olayını temsil eder.
    /// </summary>
    public class TusOlayi
    {
        public DateTime Zaman { get; }
        public string TusAdi { get; }
        public Keys TusKodu { get; }
        public int ScanKodu { get; }
        public string OlayTuru { get; }   // "Basıldı" veya "Bırakıldı"
        public bool Ctrl { get; }
        public bool Shift { get; }
        public bool Alt { get; }

        public TusOlayi(Keys tus, int scan, string tur, bool ctrl, bool shift, bool alt)
        {
            Zaman = DateTime.Now;
            TusKodu = tus;
            TusAdi = GetTusAdi(tus);
            ScanKodu = scan;
            OlayTuru = tur;
            Ctrl = ctrl;
            Shift = shift;
            Alt = alt;
        }

        private static string GetTusAdi(Keys tus)
        {
            // Özel tuşlar için Türkçe isimler
            return tus switch
            {
                Keys.Return => "Enter",
                Keys.Back => "Backspace",
                Keys.Tab => "Sekme (Tab)",
                Keys.Escape => "Escape",
                Keys.Space => "Boşluk",
                Keys.Delete => "Sil (Delete)",
                Keys.Insert => "Ekle (Insert)",
                Keys.Home => "Baş (Home)",
                Keys.End => "Son (End)",
                Keys.PageUp => "Sayfa Yukarı",
                Keys.PageDown => "Sayfa Aşağı",
                Keys.Up => "↑ Yukarı",
                Keys.Down => "↓ Aşağı",
                Keys.Left => "← Sol",
                Keys.Right => "→ Sağ",
                Keys.CapsLock => "Caps Lock",
                Keys.NumLock => "Num Lock",
                Keys.Scroll => "Scroll Lock",
                Keys.PrintScreen => "Print Screen",
                Keys.Pause => "Pause",
                Keys.LWin or Keys.RWin => "Windows",
                Keys.Apps => "Menü (Apps)",
                Keys.LShiftKey => "Sol Shift",
                Keys.RShiftKey => "Sağ Shift",
                Keys.LControlKey => "Sol Ctrl",
                Keys.RControlKey => "Sağ Ctrl",
                Keys.LMenu => "Sol Alt",
                Keys.RMenu => "Sağ Alt",
                _ => tus.ToString()
            };
        }

        public string ModDizesi()
        {
            var parts = new List<string>();
            if (Ctrl) parts.Add("Ctrl");
            if (Alt) parts.Add("Alt");
            if (Shift) parts.Add("Shift");
            return parts.Count > 0 ? string.Join("+", parts) + "+" : "";
        }

        /// <summary>
        /// Log satırı formatı: [HH:mm:ss.fff] BASIL/BIRAK  Tuş              Kod   Mod
        /// </summary>
        public string LogSatiri()
        {
            string tur = OlayTuru == "Basıldı" ? "▼ BASIL" : "▲ BIRAK";
            string mod = ModDizesi();
            return $"[{Zaman:HH:mm:ss.fff}]  {tur}   {mod}{TusAdi,-20}  Kod:{(int)TusKodu,3}  Scan:{ScanKodu,3}";
        }

        /// <summary>
        /// Dosyaya yazılacak sade format.
        /// </summary>
        public string DosyaSatiri()
        {
            string mod = ModDizesi();
            return $"{Zaman:yyyy-MM-dd HH:mm:ss.fff}\t{OlayTuru}\t{mod}{TusAdi}\t{(int)TusKodu}\t{ScanKodu}";
        }
    }

    /// <summary>
    /// Tuş olaylarını toplar ve yönetir. Yalnızca form aktifken kayıt yapılır.
    /// </summary>
    public class TusKaydedici
    {
        private readonly List<TusOlayi> _olaylar = new();
        private bool _kayitAktif = false;

        public bool KayitAktif => _kayitAktif;
        public int OlayAdedi => _olaylar.Count;
        public IReadOnlyList<TusOlayi> Olaylar => _olaylar.AsReadOnly();

        public event EventHandler<TusOlayi>? YeniOlay;
        public event EventHandler<bool>? KayitDurumDegisti;

        public void KaydiBas()
        {
            if (_kayitAktif) return;
            _kayitAktif = true;
            KayitDurumDegisti?.Invoke(this, true);
        }

        public void KaydiDurdur()
        {
            if (!_kayitAktif) return;
            _kayitAktif = false;
            KayitDurumDegisti?.Invoke(this, false);
        }

        public void Temizle()
        {
            _olaylar.Clear();
        }

        /// <summary>
        /// Tuş basma olayını ekler (yalnızca kayıt aktifse).
        /// </summary>
        public void TusBasildi(Keys tus, int scan, bool ctrl, bool shift, bool alt)
        {
            if (!_kayitAktif) return;
            var olay = new TusOlayi(tus, scan, "Basıldı", ctrl, shift, alt);
            _olaylar.Add(olay);
            YeniOlay?.Invoke(this, olay);
        }

        /// <summary>
        /// Tuş bırakma olayını ekler (yalnızca kayıt aktifse).
        /// </summary>
        public void TusBirakildi(Keys tus, int scan, bool ctrl, bool shift, bool alt)
        {
            if (!_kayitAktif) return;
            var olay = new TusOlayi(tus, scan, "Bırakıldı", ctrl, shift, alt);
            _olaylar.Add(olay);
            YeniOlay?.Invoke(this, olay);
        }

        /// <summary>
        /// Tüm log içeriğini .txt olarak kaydeder.
        /// </summary>
        public void DosyayaKaydet(string dosyaYolu)
        {
            var sb = new StringBuilder();
            sb.AppendLine("YMH219 Key Event Logger — Halid Hacbekkur (250541608)");
            sb.AppendLine($"Kayıt Tarihi : {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine($"Toplam Olay  : {_olaylar.Count}");
            sb.AppendLine(new string('-', 70));
            sb.AppendLine("Tarih\t\t\t\tOlay\t\tTuş\t\tKod\tScan");
            sb.AppendLine(new string('-', 70));
            foreach (var o in _olaylar)
                sb.AppendLine(o.DosyaSatiri());
            File.WriteAllText(dosyaYolu, sb.ToString(), Encoding.UTF8);
        }
    }
}
