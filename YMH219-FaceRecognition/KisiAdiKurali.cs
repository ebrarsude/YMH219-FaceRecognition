using System;
using System.Linq;

namespace YMH219_FaceRecognition
{
    /// <summary>
    /// Kişi adı (etiket) kuralları. Ad, örneklerin saklandığı klasörün adı da olduğundan dosya sisteminde
    /// sorun çıkaracak karakterlere izin verilmez.
    /// </summary>
    public static class KisiAdiKurali
    {
        public const int EnAz = 2;
        public const int EnCok = 30;

        private static readonly string[] AyrilmisAdlar =
        {
            "CON", "PRN", "AUX", "NUL",
            "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9",
            "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9"
        };

        /// <summary>Ad uygunsa null, değilse kullanıcıya gösterilecek açıklamayı döndürür.</summary>
        public static string? Denetle(string? ad)
        {
            string temiz = Temizle(ad ?? "");
            if (temiz.Length < EnAz || temiz.Length > EnCok)
                return "Kişi adı " + EnAz + "-" + EnCok + " karakter olmalıdır.";

            if (!temiz.All(c => char.IsLetterOrDigit(c) || c == ' ' || c == '-' || c == '_' || c == '.'))
                return "Kişi adında yalnızca harf, rakam, boşluk, nokta, tire ve alt çizgi kullanılabilir.";

            if (temiz.EndsWith(".", StringComparison.Ordinal) || !char.IsLetterOrDigit(temiz[0]))
                return "Kişi adı harf veya rakamla başlamalı, nokta ile bitmemelidir.";

            if (AyrilmisAdlar.Contains(temiz.ToUpperInvariant()))
                return "\"" + temiz + "\" Windows'ta ayrılmış bir addır; başka bir ad seçin.";

            return null;
        }

        public static string Temizle(string ad)
        {
            return string.Join(" ", ad.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));
        }
    }
}
