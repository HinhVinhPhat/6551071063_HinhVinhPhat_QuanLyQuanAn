using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanAn.Forms;

partial class FormBan
{
    private System.ComponentModel.IContainer components = null;

    private Label _lblTitle;
    private Label _lblTen;
    private TextBox _txtTen;
    private Label _lblKhuVuc;
    private ComboBox _cboKhuVuc;
    private Label _lblSoCho;
    private NumericUpDown _numSoCho;
    private Button _btnHuy;
    private Button _btnLuu;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        _lblTitle = new Label();
        _lblTen = new Label();
        _txtTen = new TextBox();
        _lblKhuVuc = new Label();
        _cboKhuVuc = new ComboBox();
        _lblSoCho = new Label();
        _numSoCho = new NumericUpDown();
        _btnHuy = new Button();
        _btnLuu = new Button();
        ((System.ComponentModel.ISupportInitialize)_numSoCho).BeginInit();
        SuspendLayout();

        _lblTitle.AutoSize = true;
        _lblTitle.BackColor = Color.Transparent;
        _lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
        _lblTitle.Location = new Point(24, 20);
        _lblTitle.Name = "_lblTitle";
        _lblTitle.Text = "Thêm bàn";

        _lblTen.AutoSize = true;
        _lblTen.BackColor = Color.Transparent;
        _lblTen.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        _lblTen.ForeColor = Color.FromArgb(100, 116, 139);
        _lblTen.Location = new Point(24, 62);
        _lblTen.Name = "_lblTen";
        _lblTen.Text = "Tên bàn";

        _txtTen.BackColor = Color.White;
        _txtTen.BorderStyle = BorderStyle.FixedSingle;
        _txtTen.Font = new Font("Segoe UI", 10F);
        _txtTen.ForeColor = Color.FromArgb(15, 23, 42);
        _txtTen.Location = new Point(24, 84);
        _txtTen.Name = "_txtTen";
        _txtTen.Size = new Size(372, 30);
        _txtTen.TabIndex = 2;

        _lblKhuVuc.AutoSize = true;
        _lblKhuVuc.BackColor = Color.Transparent;
        _lblKhuVuc.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        _lblKhuVuc.ForeColor = Color.FromArgb(100, 116, 139);
        _lblKhuVuc.Location = new Point(24, 126);
        _lblKhuVuc.Name = "_lblKhuVuc";
        _lblKhuVuc.Text = "Khu vực";

        _cboKhuVuc.DropDownStyle = ComboBoxStyle.DropDown;
        _cboKhuVuc.Font = new Font("Segoe UI", 10F);
        _cboKhuVuc.FormattingEnabled = true;
        _cboKhuVuc.Location = new Point(24, 148);
        _cboKhuVuc.Name = "_cboKhuVuc";
        _cboKhuVuc.Size = new Size(372, 31);
        _cboKhuVuc.TabIndex = 4;

        _lblSoCho.AutoSize = true;
        _lblSoCho.BackColor = Color.Transparent;
        _lblSoCho.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        _lblSoCho.ForeColor = Color.FromArgb(100, 116, 139);
        _lblSoCho.Location = new Point(24, 190);
        _lblSoCho.Name = "_lblSoCho";
        _lblSoCho.Text = "Số chỗ";

        _numSoCho.Font = new Font("Segoe UI", 10F);
        _numSoCho.Location = new Point(24, 212);
        _numSoCho.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
        _numSoCho.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        _numSoCho.Name = "_numSoCho";
        _numSoCho.Size = new Size(120, 30);
        _numSoCho.TabIndex = 6;
        _numSoCho.Value = new decimal(new int[] { 4, 0, 0, 0 });

        _btnHuy.BackColor = Color.White;
        _btnHuy.Cursor = Cursors.Hand;
        _btnHuy.DialogResult = DialogResult.Cancel;
        _btnHuy.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
        _btnHuy.FlatAppearance.MouseOverBackColor = Color.FromArgb(248, 250, 252);
        _btnHuy.FlatStyle = FlatStyle.Flat;
        _btnHuy.Font = new Font("Segoe UI", 9.5F);
        _btnHuy.ForeColor = Color.FromArgb(30, 41, 59);
        _btnHuy.Location = new Point(210, 258);
        _btnHuy.Name = "_btnHuy";
        _btnHuy.Size = new Size(90, 40);
        _btnHuy.TabIndex = 7;
        _btnHuy.Text = "Hủy";

        _btnLuu.BackColor = Color.FromArgb(249, 115, 22);
        _btnLuu.Cursor = Cursors.Hand;
        _btnLuu.FlatAppearance.BorderSize = 0;
        _btnLuu.FlatAppearance.MouseDownBackColor = Color.FromArgb(194, 65, 12);
        _btnLuu.FlatAppearance.MouseOverBackColor = Color.FromArgb(234, 88, 12);
        _btnLuu.FlatStyle = FlatStyle.Flat;
        _btnLuu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnLuu.ForeColor = Color.White;
        _btnLuu.Location = new Point(306, 258);
        _btnLuu.Name = "_btnLuu";
        _btnLuu.Size = new Size(90, 40);
        _btnLuu.TabIndex = 8;
        _btnLuu.Text = "Lưu bàn";
        _btnLuu.UseVisualStyleBackColor = false;
        _btnLuu.Click += BtnLuu_Click;

        AcceptButton = _btnLuu;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        CancelButton = _btnHuy;
        ClientSize = new Size(420, 310);
        Controls.Add(_lblTitle);
        Controls.Add(_lblTen);
        Controls.Add(_txtTen);
        Controls.Add(_lblKhuVuc);
        Controls.Add(_cboKhuVuc);
        Controls.Add(_lblSoCho);
        Controls.Add(_numSoCho);
        Controls.Add(_btnHuy);
        Controls.Add(_btnLuu);
        Font = new Font("Segoe UI", 9.5F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FormBan";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Thêm bàn";

        ((System.ComponentModel.ISupportInitialize)_numSoCho).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
