using QuanLyQuanAn.Models;

namespace QuanLyQuanAn;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        try
        {
            using var db = new QuanLyQuanAnContext();

            MessageBox.Show(
                $"Bàn: {db.BanAns.Count()}\n" +
                $"Món: {db.MonAns.Count()}\n" +
                $"Hóa đơn: {db.HoaDons.Count()}");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.ToString(), "Lỗi kết nối SQL");
        }
    }
}