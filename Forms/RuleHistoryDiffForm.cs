using System.ComponentModel;
using MojiSafe_Converter.Models;
using MojiSafe_Converter.Services;

namespace MojiSafe_Converter.Forms;

public partial class RuleHistoryDiffForm : Form
{
    private readonly LocalizationService _localization = LocalizationService.LoadFromSettings();
    private readonly bool _requireApproval;
    private readonly string _oldName;
    private readonly string _newName;
    private readonly List<RuleHistoryDiffEntry> _allEntries;
    private readonly BindingList<RuleHistoryDiffEntry> _viewEntries = [];

    public RuleHistoryDiffForm(string oldName, string newName, IReadOnlyList<RuleHistoryDiffEntry> entries, bool requireApproval = false)
    {
        InitializeComponent();
        ModernUiTheme.Apply(this);
        _requireApproval = requireApproval;
        _oldName = oldName;
        _newName = newName;
        _allEntries = entries.ToList();
        gridDiff.AutoGenerateColumns = false;
        gridDiff.DataSource = _viewEntries;
        gridDiff.CellPainting += GridDiff_CellPainting;
        ApplyLocalization();
        LoadFilterOptions();
        ApplyFilter();
    }

    private void ApplyLocalization()
    {
        Text = _requireApproval
            ? _localization.Text("RuleHistoryDiff.ApproveTitle")
            : _localization.Text("RuleHistoryDiff.Title");
        lblFilter.Text = _localization.Text("RuleHistoryDiff.Filter");
        colChangeType.HeaderText = _localization.Text("RuleHistoryDiff.Column.Change");
        colOldTarget.HeaderText = _localization.Text("RuleHistoryDiff.Column.OldTarget");
        colNewTarget.HeaderText = _localization.Text("RuleHistoryDiff.Column.NewTarget");
        colOldPriority.HeaderText = _localization.Text("RuleHistoryDiff.Column.OldPriority");
        colNewPriority.HeaderText = _localization.Text("RuleHistoryDiff.Column.NewPriority");
        colOldEnabled.HeaderText = _localization.Text("RuleHistoryDiff.Column.OldEnabled");
        colNewEnabled.HeaderText = _localization.Text("RuleHistoryDiff.Column.NewEnabled");
        colDetails.HeaderText = _localization.Text("RuleHistoryDiff.Column.Details");
        btnApprove.Text = _localization.Text("RuleHistoryDiff.Approve");
        btnApprove.Visible = _requireApproval;
        btnClose.Text = _localization.Text("Common.Close");
        lblChangedCount.ForeColor = System.Drawing.Color.FromArgb(31, 91, 150);
        lblAddedCount.ForeColor = System.Drawing.Color.FromArgb(39, 122, 72);
        lblDeletedCount.ForeColor = System.Drawing.Color.FromArgb(168, 52, 52);
        UpdateCountsLabel();
    }

    private void LoadFilterOptions()
    {
        cmbFilter.Items.Clear();
        cmbFilter.Items.Add(_localization.Text("RuleHistoryDiff.Filter.All"));
        cmbFilter.Items.Add(_localization.Text("RuleHistoryDiff.Filter.Added"));
        cmbFilter.Items.Add(_localization.Text("RuleHistoryDiff.Filter.Deleted"));
        cmbFilter.Items.Add(_localization.Text("RuleHistoryDiff.Filter.Changed"));
        cmbFilter.SelectedIndex = 0;
    }

    private void ApplyFilter()
    {
        var filter = cmbFilter.SelectedItem?.ToString() ?? _localization.Text("RuleHistoryDiff.Filter.All");
        var filtered = _allEntries.Where(entry => MatchesFilter(entry, filter)).ToList();
        gridDiff.AutoGenerateColumns = false;
        lblStatus.Text = _requireApproval
            ? _localization.Format("RuleHistoryDiff.ApproveStatus", _oldName, _newName, filtered.Count)
            : _localization.Format("RuleHistoryDiff.Status", _oldName, _newName, filtered.Count);

        _viewEntries.RaiseListChangedEvents = false;
        _viewEntries.Clear();
        foreach (var entry in filtered)
        {
            _viewEntries.Add(entry);
        }

        _viewEntries.RaiseListChangedEvents = true;
        _viewEntries.ResetBindings();
        ApplyRowColors();
        UpdateCountsLabel();
    }

    private void UpdateCountsLabel()
    {
        var changedCount = _allEntries.Count(entry => string.Equals(entry.ChangeType, "変更", StringComparison.Ordinal));
        var addedCount = _allEntries.Count(entry => string.Equals(entry.ChangeType, "追加", StringComparison.Ordinal));
        var deletedCount = _allEntries.Count(entry => string.Equals(entry.ChangeType, "削除", StringComparison.Ordinal));
        lblChangedCount.Text = _localization.Format("RuleHistoryDiff.Counts.Changed", changedCount);
        lblAddedCount.Text = _localization.Format("RuleHistoryDiff.Counts.Added", addedCount);
        lblDeletedCount.Text = _localization.Format("RuleHistoryDiff.Counts.Deleted", deletedCount);
    }

    private void ApplyRowColors()
    {
        var changedBackColor = System.Drawing.Color.FromArgb(236, 244, 255);
        var addedBackColor = System.Drawing.Color.FromArgb(237, 249, 241);
        var deletedBackColor = System.Drawing.Color.FromArgb(253, 239, 239);

        foreach (DataGridViewRow row in gridDiff.Rows)
        {
            if (row.DataBoundItem is not RuleHistoryDiffEntry entry)
            {
                continue;
            }

            var backColor = entry.ChangeType switch
            {
                "追加" => addedBackColor,
                "削除" => deletedBackColor,
                "変更" => changedBackColor,
                _ => System.Drawing.Color.White
            };

            row.DefaultCellStyle.BackColor = backColor;
            row.DefaultCellStyle.SelectionBackColor = ControlPaint.Dark(backColor);
        }
    }

    private void GridDiff_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex != colDetails.Index)
        {
            return;
        }

        if (gridDiff.Rows[e.RowIndex].DataBoundItem is not RuleHistoryDiffEntry entry)
        {
            return;
        }

        e.Handled = true;
        e.PaintBackground(e.CellBounds, true);
        e.Paint(e.CellBounds, DataGridViewPaintParts.Border);

        var tags = entry.Details.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (tags.Length == 0)
        {
            return;
        }

        var graphics = e.Graphics;
        if (graphics is null)
        {
            return;
        }

        var cellStyle = e.CellStyle;
        var font = cellStyle?.Font ?? gridDiff.Font ?? Control.DefaultFont;
        var originalSmoothing = graphics.SmoothingMode;
        graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        var x = e.CellBounds.Left + 6;
        var y = e.CellBounds.Top + 4;
        var maxRight = e.CellBounds.Right - 6;
        var tagHeight = Math.Max(18, e.CellBounds.Height - 8);

        using var tagBack = new SolidBrush(System.Drawing.Color.FromArgb(244, 246, 248));
        using var tagBorder = new Pen(System.Drawing.Color.FromArgb(205, 210, 214));
        using var tagText = new SolidBrush(System.Drawing.Color.FromArgb(66, 74, 82));
        using var stringFormat = new StringFormat
        {
            LineAlignment = StringAlignment.Center,
            Trimming = StringTrimming.EllipsisCharacter
        };

        foreach (var tag in tags)
        {
            var availableWidth = maxRight - x;
            if (availableWidth < 40)
            {
                break;
            }

            var textSize = graphics.MeasureString(tag, font);
            var tagWidth = Math.Min((int)Math.Ceiling(textSize.Width) + 14, availableWidth);
            var rect = new Rectangle(x, y, tagWidth, tagHeight);
            using var path = CreateRoundRect(rect, 6);
            graphics.FillPath(tagBack, path);
            graphics.DrawPath(tagBorder, path);
            var textRect = Rectangle.Inflate(rect, -7, 0);
            graphics.DrawString(tag, font, tagText, textRect, stringFormat);
            x += tagWidth + 6;
        }

        graphics.SmoothingMode = originalSmoothing;
    }

    private static System.Drawing.Drawing2D.GraphicsPath CreateRoundRect(Rectangle bounds, int radius)
    {
        var diameter = radius * 2;
        var path = new System.Drawing.Drawing2D.GraphicsPath();
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }

    private bool MatchesFilter(RuleHistoryDiffEntry entry, string filter)
    {
        if (filter == _localization.Text("RuleHistoryDiff.Filter.Added"))
        {
            return string.Equals(entry.ChangeType, "追加", StringComparison.Ordinal);
        }

        if (filter == _localization.Text("RuleHistoryDiff.Filter.Deleted"))
        {
            return string.Equals(entry.ChangeType, "削除", StringComparison.Ordinal);
        }

        if (filter == _localization.Text("RuleHistoryDiff.Filter.Changed"))
        {
            return string.Equals(entry.ChangeType, "変更", StringComparison.Ordinal);
        }

        return true;
    }

    private void BtnClose_Click(object? sender, EventArgs e)
    {
        Close();
    }

    private void BtnApprove_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.OK;
        Close();
    }

    private void CmbFilter_SelectedIndexChanged(object? sender, EventArgs e)
    {
        ApplyFilter();
    }
}
