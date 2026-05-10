using System.Diagnostics;
using MojiSafe_Converter.Models;
using MojiSafe_Converter.Services;

namespace MojiSafe_Converter.Forms;

public partial class BackupHistoryForm : Form
{
    private readonly RuleBackupService _ruleBackupService = new();
    private readonly RuleHistoryDiffService _ruleHistoryDiffService = new();
    private readonly LocalizationService _localization = LocalizationService.LoadFromSettings();

    public BackupHistoryEntry? SelectedEntry => gridHistory.CurrentRow?.DataBoundItem as BackupHistoryEntry;
    private List<BackupHistoryEntry> SelectedEntries => gridHistory.SelectedRows
        .Cast<DataGridViewRow>()
        .Select(row => row.DataBoundItem)
        .OfType<BackupHistoryEntry>()
        .ToList();
    public BackupHistoryAction SelectedAction { get; private set; }

    public BackupHistoryForm(IReadOnlyList<BackupHistoryEntry> entries)
    {
        InitializeComponent();
        ModernUiTheme.Apply(this);
        ApplyLocalization(entries.Count);
        gridHistory.AutoGenerateColumns = false;
        gridHistory.DataSource = entries;
    }

    private void ApplyLocalization(int entryCount)
    {
        Text = _localization.Text("BackupHistory.Title");
        btnRestoreDictionary.Text = _localization.Text("BackupHistory.RestoreDictionary");
        btnRestoreSettings.Text = _localization.Text("BackupHistory.RestoreSettings");
        btnCompareDictionary.Text = _localization.Text("BackupHistory.CompareDictionary");
        btnOpenLocation.Text = _localization.Text("BackupHistory.OpenLocation");
        btnClose.Text = _localization.Text("Common.Close");
        lblStatus.Text = _localization.Format("BackupHistory.Status", entryCount);
    }

    private void BtnRestoreDictionary_Click(object? sender, EventArgs e)
    {
        if (SelectedEntry is not { IsDictionaryBackup: true })
        {
            MessageBox.Show(_localization.Text("BackupHistory.SelectDictionary"), _localization.Text("BackupHistory.Title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        SelectedAction = BackupHistoryAction.RestoreDictionary;
        DialogResult = DialogResult.OK;
        Close();
    }

    private void BtnRestoreSettings_Click(object? sender, EventArgs e)
    {
        if (SelectedEntry is not { IsSettingsBackup: true })
        {
            MessageBox.Show(_localization.Text("BackupHistory.SelectSettings"), _localization.Text("BackupHistory.Title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        SelectedAction = BackupHistoryAction.RestoreSettings;
        DialogResult = DialogResult.OK;
        Close();
    }

    private void BtnCompareDictionary_Click(object? sender, EventArgs e)
    {
        var selected = SelectedEntries
            .Where(entry => entry.IsDictionaryBackup)
            .OrderBy(entry => entry.CreatedAt, StringComparer.Ordinal)
            .ThenBy(entry => entry.Target, StringComparer.Ordinal)
            .ToList();

        if (selected.Count != 2)
        {
            MessageBox.Show(_localization.Text("BackupHistory.SelectTwoDictionary"), _localization.Text("BackupHistory.CompareDictionary"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            var oldEntry = selected[0];
            var newEntry = selected[1];
            var oldRules = _ruleBackupService.LoadBackup(oldEntry.Path);
            var newRules = _ruleBackupService.LoadBackup(newEntry.Path);
            var diff = _ruleHistoryDiffService.Compare(oldRules, newRules);
            using var form = new RuleHistoryDiffForm(oldEntry.Target, newEntry.Target, diff);
            form.ShowDialog(this);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, _localization.Text("BackupHistory.CompareDictionary"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnOpenLocation_Click(object? sender, EventArgs e)
    {
        if (SelectedEntry is null)
        {
            MessageBox.Show(_localization.Text("BackupHistory.SelectHistory"), _localization.Text("BackupHistory.Title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var path = SelectedEntry.IsDictionaryBackup
            ? Path.GetDirectoryName(SelectedEntry.Path)
            : SelectedEntry.Path;
        if (!string.IsNullOrWhiteSpace(path) && Directory.Exists(path))
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = path,
                UseShellExecute = true
            });
        }
    }

    private void BtnClose_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
