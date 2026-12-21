using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanAn.Forms;

partial class FormChonBan
{
    private System.ComponentModel.IContainer components = null;

    private Label _lblTitle;
    private Label _lblMoTa;
    private ComboBox _cbo;
    private Button _btnHuy;
    private Button _btnDongY;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        _lblTitle = new Label();
        _lblMoTa = new Label();
        _cbo = new ComboBox();
        _btnHuy = new Button();
        _btnDongY = new Button();
        SuspendLayout();

        _lblTitle.AutoSize = true;
        _lblTitle.BackColor = Color.Transparent;
        _lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
        _lblTitle.Location = new Point(24, 20);
        _lblTitle.Name = "_lblTitle";
        _lblTitle.Text = "Chọn bàn";

        _lblMoTa.AutoSize = true;
        _lblMoTa.BackColor = Color.Transparent;
        _lblMoTa.Font = new Font("Segoe UI", 9F);
        _lblMoTa.ForeColor = Color.FromArgb(100, 116, 139);
        _lblMoTa.Location = new Point(24, 56);
        _lblMoTa.MaximumSize = new Size(372, 40);
        _lblMoTa.Name = "_lblMoTa";
        _lblMoTa.Text = "";

        _cbo.DropDownStyle = ComboBoxStyle.DropDownList;
        _cbo.Font = new Font("Segoe UI", 10F);
        _cbo.FormattingEnabled = true;
        _cbo.Location = new Point(24, 96);
        _cbo.Name = "_cbo";
        _cbo.Size = new Size(372, 31);
        _cbo.TabIndex = 2;

        _btnHuy.BackColor = Color.White;
        _btnHuy.Cursor = Cursors.Hand;
        _btnHuy.DialogResult = DialogResult.Cancel;
        _btnHuy.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
        _btnHuy.FlatAppearance.MouseOverBackColor = Color.FromArgb(248, 250, 252);
        _btnHuy.FlatStyle = FlatStyle.Flat;
        _btnHuy.Font = new Font("Segoe UI", 9.5F);
        _btnHuy.ForeColor = Color.FromArgb(30, 41, 59);
        _btnHuy.Location = new Point(210, 168);
        _btnHuy.Name = "_btnHuy";
        _btnHuy.Size = new Size(90, 40);
        _btnHuy.TabIndex = 3;
        _btnHuy.Text = "Hủy";

        _btnDongY.BackColor = Color.FromArgb(249, 115, 22);
        _btnDongY.Cursor = Cursors.Hand;
        _btnDongY.FlatAppearance.BorderSize = 0;
        _btnDongY.FlatAppearance.MouseDownBackColor = Color.FromArgb(194, 65, 12);
        _btnDongY.FlatAppearance.MouseOverBackColor = Color.FromArgb(234, 88, 12);
        _btnDongY.FlatStyle = FlatStyle.Flat;
        _btnDongY.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnDongY.ForeColor = Color.White;
        _btnDongY.Location = new Point(306, 168);
        _btnDongY.Name = "_btnDongY";
        _btnDongY.Size = new Size(90, 40);
        _btnDongY.TabIndex = 4;
        _btnDongY.Text = "Đồng ý";
        _btnDongY.UseVisualStyleBackColor = false;
        _btnDongY.Click += BtnDongY_Click;

        AcceptButton = _btnDongY;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        CancelButton = _btnHuy;
        ClientSize = new Size(420, 230);
        Controls.Add(_lblTitle);
        Controls.Add(_lblMoTa);
        Controls.Add(_cbo);
        Controls.Add(_btnHuy);
        Controls.Add(_btnDongY);
        Font = new Font("Segoe UI", 9.5F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FormChonBan";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Chọn bàn";

        ResumeLayout(false);
        PerformLayout();
    }
}
