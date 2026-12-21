using System.Globalization;
using QuanLyQuanAn.Forms;
using QuanLyQuanAn.Services;

namespace QuanLyQuanAn;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main(string[] args)
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();
        DataService.BaoDamSchemaXoaMem();

        var vi = new CultureInfo("vi-VN");
        CultureInfo.DefaultThreadCurrentCulture = vi;
        CultureInfo.DefaultThreadCurrentUICulture = vi;
        Thread.CurrentThread.CurrentCulture = vi;
        Thread.CurrentThread.CurrentUICulture = vi;
        Application.CurrentCulture = vi;

        Application.Run(new FormDangNhap());
    }
}
