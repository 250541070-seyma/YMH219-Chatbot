namespace YMH219_Chatbot
{
    internal static class Program
    {
        /// <summary>
        /// Uygulamanin ana giris noktasidir.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (_, args) =>
            {
                MessageBox.Show(
                    $"Beklenmeyen bir arayüz hatası oluştu:\n{args.Exception.Message}",
                    "Uygulama Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            };

            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}
