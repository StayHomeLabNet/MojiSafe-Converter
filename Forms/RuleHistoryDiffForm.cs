using System.ComponentModel;
using MojiSafe_Converter.Models;
using MojiSafe_Converter.Services;

namespace MojiSafe_Converter.Forms;

public partial class RuleHistoryDiffForm : Form
{
    private readonly LocalizationService _localization = LocalizationService.LoadFromSettings();

    public RuleHistoryDiffForm(string oldName, string newName, IReadOnlyList<RuleHistoryDiffEntry> entries)
    {
        InitializeComponent();
        ApplyLocalization(oldName, newName, entries.Count);
        gridDiff.AutoGenerateColumns = false;
        gridDiff.DataSource = new BindingList<RuleHistoryDiffEntry>(entries.ToList());
    }

    private void ApplyLocalization(string oldName, string newName, int entryCount)
    {
        Text = _localization.Text("RuleHistoryDiff.Title");
        colChangeType.HeaderText = _localization.Text("RuleHistoryDiff.Column.Change");
        colOldTarget.HeaderText = _localization.Text("RuleHistoryDiff.Column.OldTarget");
        colNewTarget.HeaderText = _localization.Text("RuleHistoryDiff.Column.NewTarget");
        colOldPriority.HeaderText = _localization.Text("RuleHistoryDiff.Column.OldPriority");
        colNewPriority.HeaderText = _localization.Text("RuleHistoryDiff.Column.NewPriority");
        colOldEnabled.HeaderText = _localization.Text("RuleHistoryDiff.Column.OldEnabled");
        colNewEnabled.HeaderText = _localization.Text("RuleHistoryDiff.Column.NewEnabled");
        btnClose.Text = _localization.Text("Common.Close");
        lblStatus.Text = _localization.Format("RuleHistoryDiff.Status", oldName, newName, entryCount);
    }

    private void BtnClose_Click(object? sender, EventArgs e)
    {
        Close();
    }
}
