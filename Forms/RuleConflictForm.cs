using MojiSafe_Converter.Models;
using MojiSafe_Converter.Services;

namespace MojiSafe_Converter.Forms;

public partial class RuleConflictForm : Form
{
    private readonly LocalizationService _localization = LocalizationService.LoadFromSettings();

    public RuleConflictForm(IReadOnlyList<RuleConflictEntry> conflicts)
    {
        InitializeComponent();
        ModernUiTheme.Apply(this);
        ApplyLocalization(conflicts.Count);
        gridConflicts.AutoGenerateColumns = true;
        gridConflicts.DataSource = conflicts.ToList();
    }

    private void ApplyLocalization(int conflictCount)
    {
        Text = _localization.Text("RuleConflict.Title");
        btnClose.Text = _localization.Text("Common.Close");
        lblSummary.Text = conflictCount == 0
            ? _localization.Text("RuleConflict.None")
            : _localization.Format("RuleConflict.Count", conflictCount);
    }

    private void BtnClose_Click(object? sender, EventArgs e)
    {
        Close();
    }
}
