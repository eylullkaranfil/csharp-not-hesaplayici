using System.Globalization;

namespace not_hesaplayici
{
    public class Ogrenci
    {
        private string ad = "";
        private double vize;
        private double finalNotu;

        public string Ad
        {
            get { return ad; }
            set { ad = value; }
        }

        public double Vize
        {
            get { return vize; }
            set { vize = value; }
        }

        public double FinalNotu
        {
            get { return finalNotu; }
            set { finalNotu = value; }
        }

        public double OrtalamaHesapla()
        {
            return (vize * 0.4) + (finalNotu * 0.6);
        }

        public string HarfNotuGetir()
        {
            double ortalama = OrtalamaHesapla();

            if (ortalama >= 85) return "AA";
            if (ortalama >= 75) return "BA";
            if (ortalama >= 65) return "BB";
            if (ortalama >= 50) return "CC";
            return "FF";
        }

        public string DurumGetir()
        {
            return OrtalamaHesapla() >= 50 ? "Geçti" : "Kaldı";
        }

        public static bool NotGecerliMi(string girdi, out double not)
        {
            string normalize = (girdi ?? "").Trim().Replace(',', '.');

            if (double.TryParse(normalize, NumberStyles.Any, CultureInfo.InvariantCulture, out not)
                && not >= 0
                && not <= 100)
            {
                return true;
            }

            not = 0;
            return false;
        }
    }
}
