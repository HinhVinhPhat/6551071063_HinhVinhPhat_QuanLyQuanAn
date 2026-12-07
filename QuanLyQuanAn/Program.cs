using System.Globalization;
using QuanLyQuanAn.Forms;
using QuanLyQuanAn.Services;

namespace QuanLyQuanAn;

internal static class Program
{
    /// <summary>
    /// Điểm khởi động của ứng dụng.
    /// </summary>
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.SetDefaultFont(new Font("Segoe UI", 9F));

        try
        {
            var vietNam = new CultureInfo("vi-VN");
            CultureInfo.DefaultThreadCurrentCulture = vietNam;
            CultureInfo.DefaultThreadCurrentUICulture = vietNam;

            DataService.Instance.Load();
            Application.Run(new MainForm());
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Không thể khởi động ứng dụng.\n\n" + ex.Message,
                "Lỗi khởi động",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
