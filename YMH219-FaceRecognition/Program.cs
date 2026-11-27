namespace YMH219_FaceRecognition
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // Arayüz, kamera ve yüz işleme sınıflarını arayüzler üzerinden kullanır; gerçek sınıflar burada verilir.
            Application.Run(new AnaForm(
                new KameraKaynagi(),
                () => new YuzIslemcisi(UygulamaKlasorleri.YuNetModeli),
                new OrnekDeposu(UygulamaKlasorleri.OrnekKlasoru),
                new YuzKaydedici(UygulamaKlasorleri.KayitKlasoru)));
        }
    }
}
