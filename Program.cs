using snake_nazimova;
using System;
using System.Windows.Forms;

namespace snakeK
{
    /// <summary>Точка входа приложения.</summary>
    static class Program
    {
        /// <summary>Главный метод запуска.</summary>
        [STAThread]
        static void Main()
        {
            try
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new MainForm());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка запуска: " + ex.Message);
            }
        }
    }
}