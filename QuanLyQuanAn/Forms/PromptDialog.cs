namespace QuanLyQuanAn.Forms;

/// <summary>
/// Hộp thoại nhập một dòng văn bản (dùng cho ghi chú món).
/// </summary>
public static class PromptDialog
{
    public static string? Show(IWin32Window? owner, string title, string label, string value)
    {
        using var form = new Form
        {
            Text = title,
            Size = new Size(430, 210),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            ShowInTaskbar = false,
            BackColor = Theme.Background,
            Font = Theme.FontBase
        };

        var lbl = Theme.CreateLabel(label, Theme.FontBold, Theme.Text);
        lbl.SetBounds(20, 18, 380, 24);

        var txt = new TextBox
        {
            Text = value,
            Font = new Font("Segoe UI", 10.5F),
            Location = new Point(20, 48),
            Width = 374
        };
        txt.SelectAll();

        var ok = Theme.CreateButton("Đồng ý", Theme.Accent, Color.White, 36, 8);
        ok.SetBounds(214, 108, 86, 36);
        ok.DialogResult = DialogResult.OK;

        var cancel = Theme.CreateButton("Hủy", Color.White, Theme.Text, 36, 8, Theme.Border);
        cancel.SetBounds(308, 108, 86, 36);
        cancel.DialogResult = DialogResult.Cancel;

        form.Controls.Add(lbl);
        form.Controls.Add(txt);
        form.Controls.Add(ok);
        form.Controls.Add(cancel);
        form.AcceptButton = ok;
        form.CancelButton = cancel;
        form.Shown += (_, _) => txt.Focus();

        return form.ShowDialog(owner) == DialogResult.OK ? txt.Text.Trim() : null;
    }
}
