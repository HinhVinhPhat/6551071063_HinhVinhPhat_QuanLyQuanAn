using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanAn.Forms;

partial class FormThanhToan
{
    private System.ComponentModel.IContainer components = null;

    private Label _lblTitle;
    private Label _lblTamTinh;
    private Label _lblTamTinhGiaTri;
    private Label _lblGiamGia;
    private TextBox _txtGiamGia;
    private Label _lblGhiChuGiam;
    private Label _lblVat;
    private TextBox _txtVat;
    private Label _lblKhuyenMai;
    private ComboBox _cboKhuyenMai;
    private Label _lblKhuyenMaiInfo;
    private Label _lblHinhThuc;
    private RadioButton _rdTienMat;
    private RadioButton _rdChuyenKhoan;
    private Label _lblQrCanhBao;
    private Label _lblQrInfo;
    private Panel _pnlQr;
    private PictureBox _picQr;
    private Label _lblQrTitle;
    private Label _lblQrMoTa;
    private Panel _pnlLine;
    private Label _lblTongLabel;
    private Label _lblTong;
    private Button _btnHuy;
    private Button _btnXacNhan;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        _lblTitle = new Label();
        _lblTamTinh = new Label();
        _lblTamTinhGiaTri = new Label();
        _lblGiamGia = new Label();
        _txtGiamGia = new TextBox();
        _lblGhiChuGiam = new Label();
        _lblVat = new Label();
        _txtVat = new TextBox();
        _lblKhuyenMai = new Label();
        _cboKhuyenMai = new ComboBox();
        _lblKhuyenMaiInfo = new Label();
        _lblHinhThuc = new Label();
        _rdTienMat = new RadioButton();
        _rdChuyenKhoan = new RadioButton();
        _lblQrCanhBao = new Label();
        _lblQrInfo = new Label();
        _pnlQr = new Panel();
        _picQr = new PictureBox();
        _lblQrTitle = new Label();
        _lblQrMoTa = new Label();
        _pnlLine = new Panel();
        _lblTongLabel = new Label();
        _lblTong = new Label();
        _btnHuy = new Button();
        _btnXacNhan = new Button();
        _pnlQr.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_picQr).BeginInit();
        SuspendLayout();

        _lblTitle.AutoSize = true;
        _lblTitle.BackColor = Color.Transparent;
        _lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        _lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
        _lblTitle.Location = new Point(24, 18);
        _lblTitle.Name = "_lblTitle";
        _lblTitle.Text = "Thanh toán";

        _lblTamTinh.AutoSize = true;
        _lblTamTinh.BackColor = Color.Transparent;
        _lblTamTinh.Font = new Font("Segoe UI", 9F);
        _lblTamTinh.ForeColor = Color.FromArgb(100, 116, 139);
        _lblTamTinh.Location = new Point(24, 62);
        _lblTamTinh.Name = "_lblTamTinh";
        _lblTamTinh.Text = "Tạm tính";

        _lblTamTinhGiaTri.AutoSize = true;
        _lblTamTinhGiaTri.BackColor = Color.Transparent;
        _lblTamTinhGiaTri.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _lblTamTinhGiaTri.ForeColor = Color.FromArgb(15, 23, 42);
        _lblTamTinhGiaTri.Location = new Point(200, 59);
        _lblTamTinhGiaTri.Name = "_lblTamTinhGiaTri";
        _lblTamTinhGiaTri.Text = "0đ";

        _lblGiamGia.AutoSize = true;
        _lblGiamGia.BackColor = Color.Transparent;
        _lblGiamGia.Font = new Font("Segoe UI", 9F);
        _lblGiamGia.ForeColor = Color.FromArgb(51, 65, 85);
        _lblGiamGia.Location = new Point(24, 100);
        _lblGiamGia.Name = "_lblGiamGia";
        _lblGiamGia.Text = "Giảm giá (%)";

        _txtGiamGia.BackColor = Color.FromArgb(248, 250, 252);
        _txtGiamGia.BorderStyle = BorderStyle.FixedSingle;
        _txtGiamGia.Font = new Font("Segoe UI", 10F);
        _txtGiamGia.ForeColor = Color.FromArgb(15, 23, 42);
        _txtGiamGia.Location = new Point(200, 96);
        _txtGiamGia.Name = "_txtGiamGia";
        _txtGiamGia.ReadOnly = true;
        _txtGiamGia.Size = new Size(130, 28);
        _txtGiamGia.TabIndex = 4;
        _txtGiamGia.TabStop = false;
        _txtGiamGia.Text = "0";
        _txtGiamGia.TextAlign = HorizontalAlignment.Right;

        _lblVat.AutoSize = true;
        _lblVat.BackColor = Color.Transparent;
        _lblVat.Font = new Font("Segoe UI", 9F);
        _lblVat.ForeColor = Color.FromArgb(51, 65, 85);
        _lblVat.Location = new Point(24, 136);
        _lblVat.Name = "_lblVat";
        _lblVat.Text = "VAT (%)";

        _txtVat.BackColor = Color.FromArgb(248, 250, 252);
        _txtVat.BorderStyle = BorderStyle.FixedSingle;
        _txtVat.Font = new Font("Segoe UI", 10F);
        _txtVat.ForeColor = Color.FromArgb(15, 23, 42);
        _txtVat.Location = new Point(200, 132);
        _txtVat.Name = "_txtVat";
        _txtVat.ReadOnly = true;
        _txtVat.Size = new Size(130, 28);
        _txtVat.TabIndex = 6;
        _txtVat.TabStop = false;
        _txtVat.Text = "0";
        _txtVat.TextAlign = HorizontalAlignment.Right;

        _lblGhiChuGiam.AutoSize = true;
        _lblGhiChuGiam.BackColor = Color.Transparent;
        _lblGhiChuGiam.Font = new Font("Segoe UI", 8F);
        _lblGhiChuGiam.ForeColor = Color.FromArgb(100, 116, 139);
        _lblGhiChuGiam.Location = new Point(344, 100);
        _lblGhiChuGiam.Name = "_lblGhiChuGiam";
        _lblGhiChuGiam.Text = "Giảm giá và VAT được thiết lập khi gọi món.";

        _lblKhuyenMai.AutoSize = true;
        _lblKhuyenMai.BackColor = Color.Transparent;
        _lblKhuyenMai.Font = new Font("Segoe UI", 9F);
        _lblKhuyenMai.ForeColor = Color.FromArgb(51, 65, 85);
        _lblKhuyenMai.Location = new Point(24, 172);
        _lblKhuyenMai.Name = "_lblKhuyenMai";
        _lblKhuyenMai.Text = "Khuyến mãi";

        _cboKhuyenMai.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboKhuyenMai.Font = new Font("Segoe UI", 9.5F);
        _cboKhuyenMai.FormattingEnabled = true;
        _cboKhuyenMai.Location = new Point(24, 194);
        _cboKhuyenMai.Name = "_cboKhuyenMai";
        _cboKhuyenMai.Size = new Size(460, 31);
        _cboKhuyenMai.TabIndex = 8;
        _cboKhuyenMai.SelectedIndexChanged += CboKhuyenMai_SelectedIndexChanged;

        _lblKhuyenMaiInfo.AutoSize = true;
        _lblKhuyenMaiInfo.BackColor = Color.Transparent;
        _lblKhuyenMaiInfo.Font = new Font("Segoe UI", 8.5F);
        _lblKhuyenMaiInfo.ForeColor = Color.FromArgb(100, 116, 139);
        _lblKhuyenMaiInfo.Location = new Point(24, 232);
        _lblKhuyenMaiInfo.MaximumSize = new Size(460, 40);
        _lblKhuyenMaiInfo.Name = "_lblKhuyenMaiInfo";
        _lblKhuyenMaiInfo.Text = "";

        _lblHinhThuc.AutoSize = true;
        _lblHinhThuc.BackColor = Color.Transparent;
        _lblHinhThuc.Font = new Font("Segoe UI", 9F);
        _lblHinhThuc.ForeColor = Color.FromArgb(51, 65, 85);
        _lblHinhThuc.Location = new Point(24, 284);
        _lblHinhThuc.Name = "_lblHinhThuc";
        _lblHinhThuc.Text = "Hình thức thanh toán";

        _rdTienMat.Checked = true;
        _rdTienMat.Font = new Font("Segoe UI", 9.5F);
        _rdTienMat.Location = new Point(24, 308);
        _rdTienMat.Name = "_rdTienMat";
        _rdTienMat.Size = new Size(170, 26);
        _rdTienMat.TabIndex = 10;
        _rdTienMat.TabStop = true;
        _rdTienMat.Text = "Thu tiền mặt";
        _rdTienMat.CheckedChanged += RdPhuongThuc_CheckedChanged;

        _rdChuyenKhoan.Enabled = false;
        _rdChuyenKhoan.Font = new Font("Segoe UI", 9.5F);
        _rdChuyenKhoan.Location = new Point(210, 308);
        _rdChuyenKhoan.Name = "_rdChuyenKhoan";
        _rdChuyenKhoan.Size = new Size(190, 26);
        _rdChuyenKhoan.TabIndex = 11;
        _rdChuyenKhoan.Text = "Chuyển khoản QR";
        _rdChuyenKhoan.CheckedChanged += RdPhuongThuc_CheckedChanged;

        _lblQrCanhBao.AutoSize = true;
        _lblQrCanhBao.BackColor = Color.Transparent;
        _lblQrCanhBao.Font = new Font("Segoe UI", 8.5F);
        _lblQrCanhBao.ForeColor = Color.FromArgb(239, 68, 68);
        _lblQrCanhBao.Location = new Point(24, 342);
        _lblQrCanhBao.MaximumSize = new Size(460, 36);
        _lblQrCanhBao.Name = "_lblQrCanhBao";
        _lblQrCanhBao.Text = "Quản lý chưa cấu hình tài khoản ngân hàng để nhận chuyển khoản.";

        _lblQrInfo.AutoSize = true;
        _lblQrInfo.BackColor = Color.Transparent;
        _lblQrInfo.Font = new Font("Segoe UI", 8.5F);
        _lblQrInfo.ForeColor = Color.FromArgb(100, 116, 139);
        _lblQrInfo.Location = new Point(24, 368);
        _lblQrInfo.MaximumSize = new Size(460, 44);
        _lblQrInfo.Name = "_lblQrInfo";
        _lblQrInfo.Text = "";

        _pnlQr.BackColor = Color.FromArgb(248, 250, 252);
        _pnlQr.Controls.Add(_picQr);
        _pnlQr.Controls.Add(_lblQrTitle);
        _pnlQr.Controls.Add(_lblQrMoTa);
        _pnlQr.Location = new Point(520, 62);
        _pnlQr.Name = "_pnlQr";
        _pnlQr.Size = new Size(292, 400);
        _pnlQr.TabIndex = 15;

        _picQr.BackColor = Color.White;
        _picQr.Location = new Point(21, 15);
        _picQr.Name = "_picQr";
        _picQr.Size = new Size(250, 250);
        _picQr.SizeMode = PictureBoxSizeMode.Zoom;
        _picQr.TabIndex = 0;
        _picQr.TabStop = false;

        _lblQrTitle.AutoSize = true;
        _lblQrTitle.BackColor = Color.Transparent;
        _lblQrTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        _lblQrTitle.ForeColor = Color.FromArgb(51, 65, 85);
        _lblQrTitle.Location = new Point(16, 274);
        _lblQrTitle.Name = "_lblQrTitle";
        _lblQrTitle.Text = "QR chuyển khoản";

        _lblQrMoTa.AutoSize = true;
        _lblQrMoTa.BackColor = Color.Transparent;
        _lblQrMoTa.Font = new Font("Segoe UI", 8.5F);
        _lblQrMoTa.ForeColor = Color.FromArgb(100, 116, 139);
        _lblQrMoTa.Location = new Point(16, 298);
        _lblQrMoTa.MaximumSize = new Size(262, 92);
        _lblQrMoTa.Name = "_lblQrMoTa";
        _lblQrMoTa.Text = "Chưa có cấu hình tài khoản nhận tiền.\nVào Quản trị → Tài khoản nhận chuyển khoản để thiết lập.";

        _pnlLine.BackColor = Color.FromArgb(226, 232, 240);
        _pnlLine.Location = new Point(24, 482);
        _pnlLine.Name = "_pnlLine";
        _pnlLine.Size = new Size(788, 1);
        _pnlLine.TabIndex = 16;

        _lblTongLabel.AutoSize = true;
        _lblTongLabel.BackColor = Color.Transparent;
        _lblTongLabel.Font = new Font("Segoe UI", 10F);
        _lblTongLabel.ForeColor = Color.FromArgb(51, 65, 85);
        _lblTongLabel.Location = new Point(24, 500);
        _lblTongLabel.Name = "_lblTongLabel";
        _lblTongLabel.Text = "Tổng thanh toán";

        _lblTong.AutoSize = true;
        _lblTong.BackColor = Color.Transparent;
        _lblTong.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        _lblTong.ForeColor = Color.FromArgb(194, 65, 12);
        _lblTong.Location = new Point(24, 522);
        _lblTong.Name = "_lblTong";
        _lblTong.Text = "0đ";

        _btnHuy.BackColor = Color.White;
        _btnHuy.Cursor = Cursors.Hand;
        _btnHuy.DialogResult = DialogResult.Cancel;
        _btnHuy.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
        _btnHuy.FlatAppearance.MouseOverBackColor = Color.FromArgb(248, 250, 252);
        _btnHuy.FlatStyle = FlatStyle.Flat;
        _btnHuy.Font = new Font("Segoe UI", 9.5F);
        _btnHuy.ForeColor = Color.FromArgb(30, 41, 59);
        _btnHuy.Location = new Point(520, 588);
        _btnHuy.Name = "_btnHuy";
        _btnHuy.Size = new Size(130, 46);
        _btnHuy.TabIndex = 19;
        _btnHuy.Text = "Hủy";

        _btnXacNhan.BackColor = Color.FromArgb(249, 115, 22);
        _btnXacNhan.Cursor = Cursors.Hand;
        _btnXacNhan.FlatAppearance.BorderSize = 0;
        _btnXacNhan.FlatAppearance.MouseDownBackColor = Color.FromArgb(194, 65, 12);
        _btnXacNhan.FlatAppearance.MouseOverBackColor = Color.FromArgb(234, 88, 12);
        _btnXacNhan.FlatStyle = FlatStyle.Flat;
        _btnXacNhan.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnXacNhan.ForeColor = Color.White;
        _btnXacNhan.Location = new Point(662, 588);
        _btnXacNhan.Name = "_btnXacNhan";
        _btnXacNhan.Size = new Size(150, 46);
        _btnXacNhan.TabIndex = 20;
        _btnXacNhan.Text = "Xác nhận thanh toán";
        _btnXacNhan.UseVisualStyleBackColor = false;
        _btnXacNhan.Click += BtnXacNhan_Click;

        AcceptButton = _btnXacNhan;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        CancelButton = _btnHuy;
        ClientSize = new Size(840, 660);
        Controls.Add(_lblTitle);
        Controls.Add(_lblTamTinh);
        Controls.Add(_lblTamTinhGiaTri);
        Controls.Add(_lblGiamGia);
        Controls.Add(_txtGiamGia);
        Controls.Add(_lblGhiChuGiam);
        Controls.Add(_lblVat);
        Controls.Add(_txtVat);
        Controls.Add(_lblKhuyenMai);
        Controls.Add(_cboKhuyenMai);
        Controls.Add(_lblKhuyenMaiInfo);
        Controls.Add(_lblHinhThuc);
        Controls.Add(_rdTienMat);
        Controls.Add(_rdChuyenKhoan);
        Controls.Add(_lblQrCanhBao);
        Controls.Add(_lblQrInfo);
        Controls.Add(_pnlQr);
        Controls.Add(_pnlLine);
        Controls.Add(_lblTongLabel);
        Controls.Add(_lblTong);
        Controls.Add(_btnHuy);
        Controls.Add(_btnXacNhan);
        Font = new Font("Segoe UI", 9.5F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FormThanhToan";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Thanh toán";

        _pnlQr.ResumeLayout(false);
        _pnlQr.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)_picQr).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
