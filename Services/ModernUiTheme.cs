using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;

namespace MojiSafe_Converter.Services;

public static class ModernUiTheme
{
    private static readonly Color FormBackColor = Color.FromArgb(245, 247, 251);
    private static readonly Color SurfaceColor = Color.White;
    private static readonly Color SurfaceMutedColor = Color.FromArgb(249, 250, 252);
    private static readonly Color BorderColor = Color.FromArgb(214, 219, 228);
    private static readonly Color TextColor = Color.FromArgb(34, 42, 53);
    private static readonly Color MutedTextColor = Color.FromArgb(96, 108, 123);
    private static readonly Color AccentColor = Color.FromArgb(56, 118, 255);
    private static readonly Color AccentHoverColor = Color.FromArgb(39, 98, 228);
    private static readonly Color AccentPressedColor = Color.FromArgb(31, 84, 202);

    public static void Apply(Form form)
    {
        form.BackColor = FormBackColor;
        form.ForeColor = TextColor;
        form.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);

        ApplyToControls(form.Controls);
    }

    private static void ApplyToControls(Control.ControlCollection controls)
    {
        foreach (Control control in controls)
        {
            switch (control)
            {
                case Button button:
                    StyleButton(button);
                    break;
                case TextBox textBox:
                    StyleTextBox(textBox);
                    break;
                case RichTextBox richTextBox:
                    StyleRichTextBox(richTextBox);
                    break;
                case ComboBox comboBox:
                    StyleComboBox(comboBox);
                    break;
                case NumericUpDown numeric:
                    StyleNumericUpDown(numeric);
                    break;
                case CheckBox checkBox:
                    checkBox.ForeColor = TextColor;
                    checkBox.BackColor = Color.Transparent;
                    break;
                case Label label:
                    StyleLabel(label);
                    break;
                case DataGridView grid:
                    StyleDataGridView(grid);
                    break;
                case TabControl tabControl:
                    StyleTabControl(tabControl);
                    break;
                case TabPage tabPage:
                    tabPage.BackColor = SurfaceColor;
                    tabPage.ForeColor = TextColor;
                    break;
                case SplitContainer splitContainer:
                    splitContainer.BackColor = BorderColor;
                    break;
                case ProgressBar progressBar:
                    progressBar.BackColor = SurfaceMutedColor;
                    break;
            }

            if (control.HasChildren)
            {
                ApplyToControls(control.Controls);
            }
        }
    }

    private static void StyleButton(Button button)
    {
        var primary = IsPrimaryButton(button);
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.BorderColor = primary ? AccentColor : BorderColor;
        button.UseVisualStyleBackColor = false;
        button.BackColor = primary ? AccentColor : SurfaceColor;
        button.ForeColor = primary ? Color.White : TextColor;
        button.Padding = new Padding(10, 3, 10, 3);
        button.TextAlign = ContentAlignment.MiddleCenter;
        button.MinimumSize = new Size(button.MinimumSize.Width, Math.Max(button.MinimumSize.Height, 46));
        if (button.Height < 46)
        {
            button.Height = 46;
        }
        button.Cursor = Cursors.Hand;
        button.FlatAppearance.MouseOverBackColor = primary ? AccentHoverColor : SurfaceMutedColor;
        button.FlatAppearance.MouseDownBackColor = primary ? AccentPressedColor : Color.FromArgb(238, 241, 246);
    }

    private static bool IsPrimaryButton(Button button)
    {
        var name = button.Name ?? string.Empty;
        return name is "btnRun" or "btnSave" or "btnOk" or "btnApprove" or "btnPreview" or "btnCheck" or "btnRunAll";
    }

    private static void StyleTextBox(TextBox textBox)
    {
        textBox.BorderStyle = BorderStyle.FixedSingle;
        textBox.BackColor = SurfaceColor;
        textBox.ForeColor = TextColor;
    }

    private static void StyleRichTextBox(RichTextBox richTextBox)
    {
        richTextBox.BorderStyle = BorderStyle.FixedSingle;
        richTextBox.BackColor = SurfaceColor;
        richTextBox.ForeColor = TextColor;
    }

    private static void StyleComboBox(ComboBox comboBox)
    {
        comboBox.FlatStyle = FlatStyle.Flat;
        comboBox.BackColor = SurfaceColor;
        comboBox.ForeColor = TextColor;
    }

    private static void StyleNumericUpDown(NumericUpDown numeric)
    {
        numeric.BackColor = SurfaceColor;
        numeric.ForeColor = TextColor;
        numeric.BorderStyle = BorderStyle.FixedSingle;
    }

    private static void StyleLabel(Label label)
    {
        label.ForeColor = label.Name.StartsWith("lblResult", StringComparison.Ordinal)
            ? TextColor
            : MutedTextColor;
        label.BackColor = Color.Transparent;
    }

    private static void StyleDataGridView(DataGridView grid)
    {
        grid.BackgroundColor = SurfaceColor;
        grid.BorderStyle = BorderStyle.None;
        grid.EnableHeadersVisualStyles = false;
        grid.GridColor = BorderColor;
        grid.RowTemplate.Height = Math.Max(grid.RowTemplate.Height, 28);
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        grid.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        grid.ColumnHeadersDefaultCellStyle.BackColor = SurfaceMutedColor;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = TextColor;
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = SurfaceMutedColor;
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = TextColor;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
        grid.DefaultCellStyle.BackColor = SurfaceColor;
        grid.DefaultCellStyle.ForeColor = TextColor;
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(226, 236, 255);
        grid.DefaultCellStyle.SelectionForeColor = TextColor;
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(252, 253, 255);
        grid.RowHeadersDefaultCellStyle.BackColor = SurfaceMutedColor;
        grid.RowHeadersDefaultCellStyle.SelectionBackColor = SurfaceMutedColor;
        grid.RowHeadersDefaultCellStyle.ForeColor = MutedTextColor;
        grid.DefaultCellStyle.Padding = new Padding(4, 1, 4, 1);
        TryEnableDoubleBuffer(grid);
    }

    private static void StyleTabControl(TabControl tabControl)
    {
        tabControl.DrawMode = TabDrawMode.OwnerDrawFixed;
        tabControl.Padding = new Point(18, 6);
        tabControl.ItemSize = new Size(132, 30);
        tabControl.SizeMode = TabSizeMode.Fixed;
        tabControl.DrawItem -= DrawTab;
        tabControl.DrawItem += DrawTab;
        tabControl.BackColor = FormBackColor;
    }

    private static void DrawTab(object? sender, DrawItemEventArgs e)
    {
        if (sender is not TabControl tabControl)
        {
            return;
        }

        var graphics = e.Graphics;
        var bounds = e.Bounds;
        var selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
        var fill = selected ? SurfaceColor : Color.FromArgb(235, 239, 246);
        var border = selected ? AccentColor : BorderColor;
        var textColor = selected ? AccentColor : MutedTextColor;

        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = CreateRoundRect(new Rectangle(bounds.X + 2, bounds.Y + 4, bounds.Width - 4, bounds.Height - 6), 7);
        using var backBrush = new SolidBrush(fill);
        using var borderPen = new Pen(border);
        using var textBrush = new SolidBrush(textColor);
        using var font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
        using var stringFormat = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };

        graphics.FillPath(backBrush, path);
        graphics.DrawPath(borderPen, path);
        graphics.DrawString(tabControl.TabPages[e.Index].Text, font, textBrush, bounds, stringFormat);
    }

    private static GraphicsPath CreateRoundRect(Rectangle bounds, int radius)
    {
        var diameter = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }

    private static void TryEnableDoubleBuffer(DataGridView grid)
    {
        var property = typeof(DataGridView).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
        property?.SetValue(grid, true);
    }
}
