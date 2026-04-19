using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using Microsoft.VisualBasic;
using MojiSafe_Converter.Models;
using MojiSafe_Converter.Services;

namespace MojiSafe_Converter.Forms;

public partial class MainForm : Form
{
    private readonly ProfileRepository _profileRepository = new();
    private readonly FileProcessor _fileProcessor = new();
    private readonly RulePresetService _rulePresetService = new();
    private readonly OutputNamePresetRepository _outputNamePresetRepository = new();
    private readonly AppSettingsRepository _appSettingsRepository = new();
    private readonly SettingsPackageService _settingsPackageService = new();
    private readonly BatchOutputPathService _batchOutputPathService = new();
    private readonly BackupHistoryService _backupHistoryService = new();
    private readonly RuleBackupService _ruleBackupService = new();
    private readonly EncodingDetector _encodingDetector = new();
    private readonly LocalizationService _localization = new();
    private AppSettings _appSettings = new();
    private RuleRepository _ruleRepository = new();
    private List<ProcessingProfile> _profiles = [];
    private ProcessingProfile? _currentProfile;
    private bool _loadingProfile;
    private List<ReplacementRule> _rules = [];
    private List<ReplacementRule> _activeRules = [];
    private List<ReplacementLogEntry> _allLogs = [];
    private BindingList<ReplacementLogEntry> _logs = [];
    private BindingList<UnmappableSummaryEntry> _summary = [];
    private BindingList<BatchSummaryEntry> _batchSummary = [];
    private bool _refreshingLogFilters;
    private bool _loadingLanguage;
    private CancellationTokenSource? _processingCancellation;

    public MainForm()
    {
        InitializeComponent();
        var appIcon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        if (appIcon is not null)
        {
            Icon = appIcon;
        }

        InitializeEncodingCombos();
        LoadAppSettings();
        LoadProfiles();
    }

    private void LoadAppSettings()
    {
        _appSettings = _appSettingsRepository.Load();
        _localization.Load(_appSettings.Language);
        InitializeLanguageCombo();
        ApplyLocalization();
        chkConfirmBeforeRun.Checked = _appSettings.ConfirmBeforeRun;
    }

    private void InitializeLanguageCombo()
    {
        _loadingLanguage = true;
        try
        {
            cmbLanguage.DataSource = null;
            cmbLanguage.DisplayMember = nameof(LanguageItem.DisplayName);
            cmbLanguage.ValueMember = nameof(LanguageItem.Code);
            cmbLanguage.DataSource = _localization.SupportedLanguages
                .Select(language => new LanguageItem(language.Code, language.DisplayName))
                .ToList();
            cmbLanguage.SelectedValue = _localization.CurrentLanguage;
        }
        finally
        {
            _loadingLanguage = false;
        }
    }

    private void ApplyLocalization()
    {
        Text = _localization.Text("App.Title");
        lblInput.Text = _localization.Text("Main.InputFile");
        lblOutput.Text = _localization.Text("Main.OutputFile");
        lblInputEncoding.Text = _localization.Text("Main.InputEncoding");
        lblOutputEncoding.Text = _localization.Text("Main.OutputEncoding");
        lblFallback.Text = _localization.Text("Main.Fallback");
        lblProfile.Text = _localization.Text("Main.Profile");
        lblLanguage.Text = _localization.Text("Main.Language");
        btnBrowseInput.Text = _localization.Text("Common.Select");
        btnBrowseOutput.Text = _localization.Text("Common.Select");
        btnDetectInputEncoding.Text = _localization.Text("Main.DetectEncoding");
        btnChangeOutputName.Text = _localization.Text("Main.ChangeOutputName");
        btnRun.Text = _localization.Text("Main.Run");
        btnPreview.Text = _localization.Text("Main.Preview");
        btnBatchRun.Text = _localization.Text("Main.BatchRun");
        btnSaveProfile.Text = _localization.Text("Main.SaveProfile");
        btnCloneProfile.Text = _localization.Text("Main.CloneProfile");
        btnReloadRules.Text = _localization.Text("Main.ReloadRules");
        btnEditRules.Text = _localization.Text("Main.EditRules");
        btnExportSettings.Text = _localization.Text("Main.ExportSettings");
        btnImportSettings.Text = _localization.Text("Main.ImportSettings");
        btnBackupHistory.Text = _localization.Text("Main.BackupHistory");
        btnOpenProfileLocation.Text = _localization.Text("Main.OpenProfileLocation");
        btnCancelProcessing.Text = _localization.Text("Common.Cancel");
        chkConfirmBeforeRun.Text = _localization.Text("Main.ConfirmBeforeRun");
        btnAddFromSummary.Text = _localization.Text("Main.AddRuleFromSummary");
        btnBatchAddFromSummary.Text = _localization.Text("Main.BatchAddRuleFromSummary");
        btnExportSummaryCsv.Text = _localization.Text("Common.ExportCsv");
        btnClearLogFilters.Text = _localization.Text("Common.Clear");
        btnExportLogsCsv.Text = _localization.Text("Common.ExportCsv");
        tabLogs.Text = _localization.Text("Main.Tab.Logs");
        tabSummary.Text = _localization.Text("Main.Tab.Summary");
        tabDiff.Text = _localization.Text("Main.Tab.Diff");
        tabBatchSummary.Text = _localization.Text("Main.Tab.BatchSummary");
        lblDiffOriginal.Text = _localization.Text("Main.Diff.Original");
        lblDiffReplaced.Text = _localization.Text("Main.Diff.Replaced");
        lblLogSearch.Text = _localization.Text("Main.LogFilter.Original");
        lblLogStatus.Text = _localization.Text("Main.LogFilter.Status");
        lblLogRuleType.Text = _localization.Text("Main.LogFilter.RuleType");
        lblLogCategory.Text = _localization.Text("Main.LogFilter.RuleCategory");
        lblLogFilterStatus.Text = _localization.Format("Main.LogFilter.StatusText", _logs.Count, _allLogs.Count);
        lblResult.Text = _localization.Text("Main.Waiting");
        if (_rules.Count == 0)
        {
            lblRuleStatus.Text = _localization.Text("Main.RuleStatus.Empty");
        }
    }

    private void LoadProfiles()
    {
        _loadingProfile = true;
        try
        {
            _profiles = _profileRepository.Load();
            cmbProfile.DataSource = null;
            cmbProfile.DisplayMember = nameof(ProcessingProfile.Name);
            cmbProfile.DataSource = _profiles;
            cmbProfile.SelectedIndex = 0;
        }
        finally
        {
            _loadingProfile = false;
        }

        ApplyProfile(_profiles[0]);
    }

    private void ApplyProfile(ProcessingProfile profile)
    {
        _currentProfile = profile;
        _ruleRepository.SetRuleFile(profile.RuleFileName);
        SelectComboValue(cmbInputEncoding, profile.InputEncodingName);
        SelectComboValue(cmbOutputEncoding, profile.OutputEncodingName);
        SelectComboValue(cmbFallback, profile.FallbackMode);
        LoadRules();
    }

    private void LoadRules()
    {
        _rules = _ruleRepository.Load();
        RefreshActiveRules();
    }

    private void RefreshActiveRules()
    {
        var inputEncoding = cmbInputEncoding.SelectedItem?.ToString() ?? "UTF-8";
        var outputEncoding = cmbOutputEncoding.SelectedItem?.ToString() ?? "shift_jis";
        _activeRules = _rulePresetService.MergePresetAndUserRules(outputEncoding, _rules);
        var profileName = _currentProfile?.Name ?? "Default";
        lblRuleStatus.Text = _localization.Format("Main.RuleStatus.EncodingFormat", profileName, inputEncoding, outputEncoding, _rules.Count, _activeRules.Count);
    }

    private void CmbOutputEncoding_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_rules.Count > 0)
        {
            RefreshActiveRules();
        }
    }

    private void CmbInputEncoding_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_rules.Count > 0)
        {
            RefreshActiveRules();
        }
    }

    private void CmbProfile_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_loadingProfile || cmbProfile.SelectedItem is not ProcessingProfile profile)
        {
            return;
        }

        ApplyProfile(profile);
    }

    private void CmbLanguage_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_loadingLanguage || cmbLanguage.SelectedValue is not string language)
        {
            return;
        }

        _appSettings.Language = language;
        _appSettingsRepository.Save(_appSettings);
        _localization.Load(language);
        ApplyLocalization();
        if (_rules.Count > 0)
        {
            RefreshActiveRules();
        }

        RefreshLogFilters();
        ApplyLogFilters();
    }

    private void BtnSaveProfile_Click(object? sender, EventArgs e)
    {
        if (_currentProfile is null)
        {
            return;
        }

        _currentProfile.InputEncodingName = cmbInputEncoding.SelectedItem?.ToString() ?? "UTF-8";
        _currentProfile.OutputEncodingName = cmbOutputEncoding.SelectedItem?.ToString() ?? "shift_jis";
        _currentProfile.PresetName = EncodingCatalog.PresetNameForOutputEncoding(_currentProfile.OutputEncodingName);
        _currentProfile.FallbackMode = cmbFallback.SelectedItem?.ToString() ?? "[U+XXXX]";
        _currentProfile.RuleFileName = _ruleRepository.RuleFileName;
        _profileRepository.Save(_profiles);
        MessageBox.Show(_localization.Text("Main.Profile.Saved"), _localization.Text("Main.Profile.Title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void BtnCloneProfile_Click(object? sender, EventArgs e)
    {
        if (_currentProfile is null)
        {
            return;
        }

        var name = Interaction.InputBox(_localization.Text("Main.Profile.ClonePrompt"), _localization.Text("Main.Profile.CloneTitle"), $"{_currentProfile.Name} Copy").Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            return;
        }

        if (_profiles.Any(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase)))
        {
            MessageBox.Show(_localization.Text("Main.Profile.Duplicate"), _localization.Text("Main.Profile.Title"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var newProfile = new ProcessingProfile
        {
            Name = name,
            RuleFileName = _profileRepository.CreateRuleFileName(name),
            InputEncodingName = cmbInputEncoding.SelectedItem?.ToString() ?? _currentProfile.InputEncodingName,
            OutputEncodingName = cmbOutputEncoding.SelectedItem?.ToString() ?? _currentProfile.OutputEncodingName,
            PresetName = EncodingCatalog.PresetNameForOutputEncoding(cmbOutputEncoding.SelectedItem?.ToString() ?? _currentProfile.OutputEncodingName),
            FallbackMode = cmbFallback.SelectedItem?.ToString() ?? _currentProfile.FallbackMode
        };

        var newRuleRepository = new RuleRepository(newProfile.RuleFileName);
        newRuleRepository.Save(_rules);
        _profiles.Add(newProfile);
        _profileRepository.Save(_profiles);

        _loadingProfile = true;
        try
        {
            cmbProfile.DataSource = null;
            cmbProfile.DisplayMember = nameof(ProcessingProfile.Name);
            cmbProfile.DataSource = _profiles;
            cmbProfile.SelectedItem = newProfile;
        }
        finally
        {
            _loadingProfile = false;
        }

        ApplyProfile(newProfile);
        MessageBox.Show(_localization.Text("Main.Profile.Cloned"), _localization.Text("Main.Profile.Title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private static void SelectComboValue(ComboBox comboBox, string value)
    {
        for (var i = 0; i < comboBox.Items.Count; i++)
        {
            if (string.Equals(comboBox.Items[i]?.ToString(), value, StringComparison.OrdinalIgnoreCase))
            {
                comboBox.SelectedIndex = i;
                return;
            }
        }
    }

    private void InitializeEncodingCombos()
    {
        cmbInputEncoding.Items.Clear();
        cmbInputEncoding.Items.AddRange(EncodingCatalog.DisplayNames);
        cmbOutputEncoding.Items.Clear();
        cmbOutputEncoding.Items.AddRange(EncodingCatalog.DisplayNames);
        cmbOutputEncoding.SelectedIndexChanged += CmbOutputEncoding_SelectedIndexChanged;
        SelectComboValue(cmbInputEncoding, "UTF-8");
        SelectComboValue(cmbOutputEncoding, "shift_jis");
    }

    private void BtnBrowseInput_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Filter = _localization.Text("Main.Dialog.TxtCsvFilter"),
            Title = _localization.Text("Main.Dialog.InputTitle")
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            SetInputFile(dialog.FileName);
        }
    }

    private void TxtInput_DragEnter(object? sender, DragEventArgs e)
    {
        e.Effect = e.Data?.GetDataPresent(DataFormats.FileDrop) == true
            ? DragDropEffects.Copy
            : DragDropEffects.None;
    }

    private void TxtInput_DragDrop(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetData(DataFormats.FileDrop) is not string[] files || files.Length == 0)
        {
            return;
        }

        var filePath = files[0];
        var extension = Path.GetExtension(filePath).ToLowerInvariant();
        if (extension is not ".txt" and not ".csv")
        {
            MessageBox.Show(_localization.Text("Main.Input.DropTxtCsvOnly"), _localization.Text("Main.InputFile"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        SetInputFile(filePath);
    }

    private void SetInputFile(string filePath)
    {
        txtInput.Text = filePath;
        if (string.IsNullOrWhiteSpace(txtOutput.Text))
        {
            var directory = Path.GetDirectoryName(filePath) ?? string.Empty;
            var extension = Path.GetExtension(filePath);
            txtOutput.Text = Path.Combine(directory, GetDefaultOutputFileName(filePath, extension));
        }
    }

    private string GetDefaultOutputFileName(string inputFilePath, string extension)
    {
        var preset = _outputNamePresetRepository.Load().FirstOrDefault();
        if (!string.IsNullOrWhiteSpace(preset))
        {
            return preset + extension;
        }

        var fileName = Path.GetFileNameWithoutExtension(inputFilePath);
        return $"{fileName}_converted{extension}";
    }

    private void BtnBrowseOutput_Click(object? sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog
        {
            Filter = _localization.Text("Main.Dialog.TxtCsvFilter"),
            Title = _localization.Text("Main.Dialog.OutputTitle"),
            FileName = string.IsNullOrWhiteSpace(txtOutput.Text) ? "converted.txt" : Path.GetFileName(txtOutput.Text),
            InitialDirectory = Path.GetDirectoryName(txtOutput.Text)
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            txtOutput.Text = dialog.FileName;
        }
    }

    private void BtnDetectInputEncoding_Click(object? sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(txtInput.Text))
            {
                MessageBox.Show(
                    _localization.Text("Message.EncodingDetect.SelectInput"),
                    _localization.Text("Message.EncodingDetect.Title"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            var result = _encodingDetector.Detect(txtInput.Text);
            var apply = MessageBox.Show(
                _localization.Format("Message.EncodingDetect.Apply", result.DisplayName, result.Confidence, result.Reason),
                _localization.Text("Message.EncodingDetect.Title"),
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information);
            if (apply != DialogResult.Yes)
            {
                return;
            }

            SelectComboValue(cmbInputEncoding, result.DisplayName);
            MessageBox.Show(
                _localization.Format("Message.EncodingDetect.Applied", result.DisplayName),
                _localization.Text("Message.EncodingDetect.Title"),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, _localization.Text("Message.EncodingDetect.ErrorTitle"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnChangeOutputName_Click(object? sender, EventArgs e)
    {
        var currentBaseName = string.IsNullOrWhiteSpace(txtOutput.Text)
            ? ""
            : Path.GetFileNameWithoutExtension(txtOutput.Text);
        using var form = new OutputNameForm(currentBaseName);
        if (form.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        var directory = GetOutputDirectoryForRename();
        var extension = GetOutputExtensionForRename();
        txtOutput.Text = Path.Combine(directory, form.OutputBaseName + extension);
    }

    private string GetOutputDirectoryForRename()
    {
        if (!string.IsNullOrWhiteSpace(txtOutput.Text))
        {
            var outputDirectory = Path.GetDirectoryName(txtOutput.Text);
            if (!string.IsNullOrWhiteSpace(outputDirectory))
            {
                return outputDirectory;
            }
        }

        if (!string.IsNullOrWhiteSpace(txtInput.Text))
        {
            var inputDirectory = Path.GetDirectoryName(txtInput.Text);
            if (!string.IsNullOrWhiteSpace(inputDirectory))
            {
                return inputDirectory;
            }
        }

        return Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
    }

    private string GetOutputExtensionForRename()
    {
        if (!string.IsNullOrWhiteSpace(txtOutput.Text))
        {
            var outputExtension = Path.GetExtension(txtOutput.Text);
            if (!string.IsNullOrWhiteSpace(outputExtension))
            {
                return outputExtension;
            }
        }

        if (!string.IsNullOrWhiteSpace(txtInput.Text))
        {
            var inputExtension = Path.GetExtension(txtInput.Text);
            if (!string.IsNullOrWhiteSpace(inputExtension))
            {
                return inputExtension;
            }
        }

        return ".txt";
    }

    private async void BtnRun_Click(object? sender, EventArgs e)
    {
        await RunProcessingAsync(previewOnly: false);
    }

    private void ChkConfirmBeforeRun_CheckedChanged(object? sender, EventArgs e)
    {
        _appSettings.ConfirmBeforeRun = chkConfirmBeforeRun.Checked;
        _appSettingsRepository.Save(_appSettings);
    }

    private async void BtnPreview_Click(object? sender, EventArgs e)
    {
        await RunProcessingAsync(previewOnly: true);
    }

    private async void BtnBatchRun_Click(object? sender, EventArgs e)
    {
        using var inputDialog = new FolderBrowserDialog
        {
            Description = _localization.Text("Main.Folder.InputDescription")
        };
        if (inputDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        using var outputDialog = new FolderBrowserDialog
        {
            Description = _localization.Text("Main.Folder.OutputDescription")
        };
        if (outputDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        using var namingDialog = new BatchOutputNamingForm();
        if (namingDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        await RunBatchProcessingAsync(inputDialog.SelectedPath, outputDialog.SelectedPath, namingDialog.NamingOptions);
    }

    private async Task RunBatchProcessingAsync(string inputFolderPath, string outputFolderPath, BatchOutputNamingOptions namingOptions)
    {
        try
        {
            var duplicateOutputFiles = GetDuplicateBatchOutputFiles(inputFolderPath, outputFolderPath, namingOptions);
            if (duplicateOutputFiles.Count > 0)
            {
                MessageBox.Show(_localization.Format("Main.Batch.DuplicateOutput", duplicateOutputFiles.Count, string.Join(Environment.NewLine, duplicateOutputFiles.Take(10).Select(Path.GetFileName))), _localization.Text("Main.Batch.OutputNamingTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var existingOutputFiles = GetExistingBatchOutputFiles(inputFolderPath, outputFolderPath, namingOptions);
            RefreshActiveRules();
            if (_appSettings.ConfirmBeforeRun && !ConfirmBatchRun(inputFolderPath, outputFolderPath, namingOptions, existingOutputFiles.Count))
            {
                return;
            }

            if (existingOutputFiles.Count > 0 && !ConfirmOverwrite(existingOutputFiles))
            {
                return;
            }

            var baseOptions = new ProcessingOptions
            {
                InputEncodingName = cmbInputEncoding.SelectedItem?.ToString() ?? "UTF-8",
                OutputEncodingName = cmbOutputEncoding.SelectedItem?.ToString() ?? "shift_jis",
                FallbackMode = cmbFallback.SelectedItem?.ToString() ?? "[U+XXXX]"
            };

            var rules = _activeRules.ToList();
            _processingCancellation = new CancellationTokenSource();
            var progress = new Progress<ProcessingProgress>(ReportProcessingProgress);
            BeginProcessingUi(_localization.Text("Main.Batch.Starting"), indeterminate: false);

            var result = await Task.Run(
                () => _fileProcessor.ProcessFolder(inputFolderPath, outputFolderPath, baseOptions, rules, namingOptions, progress, _processingCancellation.Token));
            SetLogs(result.Logs);
            _summary = new BindingList<UnmappableSummaryEntry>(result.Summary);
            _batchSummary = new BindingList<BatchSummaryEntry>(result.BatchSummary);
            gridSummary.DataSource = _summary;
            gridBatchSummary.DataSource = _batchSummary;
            RenderDiff(result.DiffLines);
            var errorFileText = string.IsNullOrWhiteSpace(result.BatchErrorFilePath)
                ? string.Empty
                : _localization.Format("Main.Batch.ErrorList", result.BatchErrorFilePath);
            lblResult.Text = _localization.Format("Main.Batch.Completed", result.SuccessFileCount, result.FailedFileCount, CountRuleReplacements(result.Logs), CountUnmappableLogs(result.Logs), outputFolderPath, errorFileText);
            tabControl.SelectedTab = tabBatchSummary;
        }
        catch (OperationCanceledException)
        {
            lblResult.Text = _localization.Text("Main.Batch.Canceled");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, _localization.Text("Main.Batch.ErrorTitle"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            EndProcessingUi();
        }
    }

    private bool ConfirmBatchRun(string inputFolderPath, string outputFolderPath, BatchOutputNamingOptions namingOptions, int overwriteCount)
    {
        var inputFileCount = CountBatchInputFiles(inputFolderPath);
        var items = new Dictionary<string, string>
        {
            [_localization.Text("Confirmation.Process")] = _localization.Text("Confirmation.BatchProcess"),
            [_localization.Text("Confirmation.Input")] = inputFolderPath,
            [_localization.Text("Confirmation.Output")] = outputFolderPath,
            [_localization.Text("Confirmation.OutputNamingRule")] = namingOptions.Pattern,
            [_localization.Text("Confirmation.OutputNamePreset")] = string.IsNullOrWhiteSpace(namingOptions.PresetName) ? _localization.Text("Confirmation.NotUsed") : namingOptions.PresetName,
            [_localization.Text("Confirmation.InputFileCount")] = _localization.Format("Confirmation.Count", inputFileCount),
            [_localization.Text("Confirmation.InputEncoding")] = cmbInputEncoding.SelectedItem?.ToString() ?? "UTF-8",
            [_localization.Text("Confirmation.OutputEncoding")] = cmbOutputEncoding.SelectedItem?.ToString() ?? "shift_jis",
            [_localization.Text("Confirmation.Profile")] = _currentProfile?.Name ?? _localization.Text("Confirmation.NotSelected"),
            [_localization.Text("Confirmation.UserRules")] = _localization.Format("Confirmation.Count", _rules.Count),
            [_localization.Text("Confirmation.ActiveRules")] = _localization.Format("Confirmation.Count", _activeRules.Count),
            [_localization.Text("Confirmation.Overwrite")] = overwriteCount > 0 ? _localization.Format("Confirmation.YesCount", overwriteCount) : _localization.Text("Confirmation.None")
        };

        using var form = new RunConfirmationForm(items);
        return form.ShowDialog(this) == DialogResult.OK;
    }

    private static int CountBatchInputFiles(string inputFolderPath)
    {
        if (!Directory.Exists(inputFolderPath))
        {
            return 0;
        }

        return Directory
            .EnumerateFiles(inputFolderPath)
            .Count(path => Path.GetExtension(path).Equals(".txt", StringComparison.OrdinalIgnoreCase)
                           || Path.GetExtension(path).Equals(".csv", StringComparison.OrdinalIgnoreCase));
    }

    private async Task RunProcessingAsync(bool previewOnly)
    {
        try
        {
            var options = CreateOptions(requireOutput: !previewOnly);
            RefreshActiveRules();
            if (!previewOnly && _appSettings.ConfirmBeforeRun && !ConfirmRun(options))
            {
                return;
            }

            if (!previewOnly && File.Exists(options.OutputFilePath) && !ConfirmOverwrite([options.OutputFilePath]))
            {
                return;
            }

            var rules = _activeRules.ToList();
            _processingCancellation = new CancellationTokenSource();
            var progress = new Progress<ProcessingProgress>(ReportProcessingProgress);
            BeginProcessingUi(previewOnly ? _localization.Text("Main.Processing.PreviewStarting") : _localization.Text("Main.Processing.RunStarting"), indeterminate: true);

            var result = await Task.Run(() => previewOnly
                ? _fileProcessor.Preview(options, rules, progress, _processingCancellation.Token)
                : _fileProcessor.Process(options, rules, progress, _processingCancellation.Token));

            SetLogs(result.Logs);
            _summary = new BindingList<UnmappableSummaryEntry>(result.Summary);
            _batchSummary = new BindingList<BatchSummaryEntry>(result.BatchSummary);
            gridSummary.DataSource = _summary;
            gridBatchSummary.DataSource = _batchSummary;
            RenderDiff(result.DiffLines);
            lblResult.Text = result.IsPreview
                ? _localization.Format("Main.Processing.PreviewDone", result.Logs.Count, result.Summary.Count)
                : _localization.Format("Main.Processing.RunDone", result.Logs.Count, result.Summary.Count, result.LogFilePath);
            tabControl.SelectedTab = result.DiffLines.Count > 0 ? tabDiff : tabLogs;
        }
        catch (OperationCanceledException)
        {
            lblResult.Text = previewOnly ? _localization.Text("Main.Processing.PreviewCanceled") : _localization.Text("Main.Processing.RunCanceled");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, _localization.Text("Main.Processing.ErrorTitle"), MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            EndProcessingUi();
        }
    }

    private void BtnCancelProcessing_Click(object? sender, EventArgs e)
    {
        btnCancelProcessing.Enabled = false;
        lblResult.Text = _localization.Text("Main.Processing.CancelRequested");
        _processingCancellation?.Cancel();
    }

    private void BeginProcessingUi(string message, bool indeterminate)
    {
        btnRun.Enabled = false;
        btnPreview.Enabled = false;
        btnBatchRun.Enabled = false;
        btnCancelProcessing.Enabled = true;
        btnCancelProcessing.Visible = true;
        progressProcessing.Visible = true;
        progressProcessing.Style = indeterminate ? ProgressBarStyle.Marquee : ProgressBarStyle.Blocks;
        progressProcessing.Minimum = 0;
        progressProcessing.Value = 0;
        progressProcessing.Maximum = 100;
        Cursor = Cursors.WaitCursor;
        lblResult.Text = message;
    }

    private void EndProcessingUi()
    {
        _processingCancellation?.Dispose();
        _processingCancellation = null;
        Cursor = Cursors.Default;
        btnRun.Enabled = true;
        btnPreview.Enabled = true;
        btnBatchRun.Enabled = true;
        btnCancelProcessing.Enabled = false;
        btnCancelProcessing.Visible = false;
        progressProcessing.Visible = false;
        progressProcessing.Style = ProgressBarStyle.Blocks;
        progressProcessing.Value = 0;
    }

    private void ReportProcessingProgress(ProcessingProgress progress)
    {
        if (_processingCancellation is null)
        {
            return;
        }

        if (progress.Total > 0)
        {
            progressProcessing.Style = ProgressBarStyle.Blocks;
            progressProcessing.Maximum = progress.Total;
            progressProcessing.Value = Math.Min(progress.Current, progress.Total);
            var fileName = string.IsNullOrWhiteSpace(progress.CurrentFilePath)
                ? string.Empty
                : $" / {Path.GetFileName(progress.CurrentFilePath)}";
            lblResult.Text = _localization.Format("Main.Progress.BatchCount", progress.Stage, progress.Total, progress.Current, fileName);
            return;
        }

        progressProcessing.Style = progress.IsIndeterminate ? ProgressBarStyle.Marquee : ProgressBarStyle.Blocks;
        var lineText = progress.Current > 0 ? $" / {progress.Current} 行" : string.Empty;
        var currentFile = string.IsNullOrWhiteSpace(progress.CurrentFilePath)
            ? string.Empty
            : $" / {Path.GetFileName(progress.CurrentFilePath)}";
        lblResult.Text = $"{progress.Stage}{lineText}{currentFile}";
    }

    private void SetLogs(IReadOnlyList<ReplacementLogEntry> logs)
    {
        _allLogs = logs.ToList();
        RefreshLogFilters();
        ApplyLogFilters();
    }

    private void RefreshLogFilters()
    {
        _refreshingLogFilters = true;
        try
        {
            RefreshLogFilterCombo(cmbLogStatusFilter, _allLogs.Select(l => l.Status));
            RefreshLogFilterCombo(cmbLogRuleTypeFilter, _allLogs.Select(l => l.RuleType));
            RefreshLogFilterCombo(cmbLogCategoryFilter, _allLogs.Select(l => l.RuleCategory));
        }
        finally
        {
            _refreshingLogFilters = false;
        }
    }

    private void RefreshLogFilterCombo(ComboBox comboBox, IEnumerable<string> values)
    {
        var allText = _localization.Text("Main.LogFilter.All");
        var selected = comboBox.SelectedItem?.ToString() ?? allText;
        if (IsAllLogFilter(selected))
        {
            selected = allText;
        }

        comboBox.Items.Clear();
        comboBox.Items.Add(allText);
        foreach (var value in values.Where(v => !string.IsNullOrWhiteSpace(v)).Distinct().OrderBy(v => v))
        {
            comboBox.Items.Add(value);
        }

        var index = comboBox.Items.IndexOf(selected);
        comboBox.SelectedIndex = index >= 0 ? index : 0;
    }

    private void ApplyLogFilters()
    {
        if (_refreshingLogFilters)
        {
            return;
        }

        var searchText = txtLogSearch.Text.Trim();
        var allText = _localization.Text("Main.LogFilter.All");
        var status = cmbLogStatusFilter.SelectedItem?.ToString() ?? allText;
        var ruleType = cmbLogRuleTypeFilter.SelectedItem?.ToString() ?? allText;
        var category = cmbLogCategoryFilter.SelectedItem?.ToString() ?? allText;
        var filtered = _allLogs
            .Where(log => MatchesLogFilter(log, searchText, status, ruleType, category, allText))
            .ToList();

        _logs = new BindingList<ReplacementLogEntry>(filtered);
        gridLogs.DataSource = _logs;
        lblLogFilterStatus.Text = _localization.Format("Main.LogFilter.StatusText", _logs.Count, _allLogs.Count);
    }

    private static bool MatchesLogFilter(ReplacementLogEntry log, string searchText, string status, string ruleType, string category, string allText)
    {
        return MatchesComboFilter(log.Status, status, allText)
               && MatchesComboFilter(log.RuleType, ruleType, allText)
               && MatchesComboFilter(log.RuleCategory, category, allText)
               && MatchesLogSearch(log, searchText);
    }

    private static bool MatchesComboFilter(string value, string selected, string allText)
    {
        return selected == allText || IsAllLogFilter(selected) || string.Equals(value, selected, StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsAllLogFilter(string value)
    {
        return value is "(すべて)" or "(All)" or "(縺吶∋縺ｦ)";
    }

    private static bool MatchesLogSearch(ReplacementLogEntry log, string searchText)
    {
        return string.IsNullOrWhiteSpace(searchText)
               || log.Original.Contains(searchText, StringComparison.OrdinalIgnoreCase)
               || log.OriginalDisplay.Contains(searchText, StringComparison.OrdinalIgnoreCase);
    }

    private void TxtLogSearch_TextChanged(object? sender, EventArgs e)
    {
        ApplyLogFilters();
    }

    private void CmbLogFilter_SelectedIndexChanged(object? sender, EventArgs e)
    {
        ApplyLogFilters();
    }

    private void BtnClearLogFilters_Click(object? sender, EventArgs e)
    {
        txtLogSearch.Clear();
        cmbLogStatusFilter.SelectedIndex = cmbLogStatusFilter.Items.Count > 0 ? 0 : -1;
        cmbLogRuleTypeFilter.SelectedIndex = cmbLogRuleTypeFilter.Items.Count > 0 ? 0 : -1;
        cmbLogCategoryFilter.SelectedIndex = cmbLogCategoryFilter.Items.Count > 0 ? 0 : -1;
        ApplyLogFilters();
    }

    private void BtnExportLogsCsv_Click(object? sender, EventArgs e)
    {
        if (_logs.Count == 0)
        {
            MessageBox.Show("出力できる変換ログがありません。", "CSV エクスポート", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
            FileName = $"filtered_replacement_logs_{DateTime.Now:yyyyMMdd_HHmmss}.csv",
            Title = "表示中の変換ログを CSV 出力"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        WriteLogsCsv(dialog.FileName, _logs);
        MessageBox.Show($"表示中の変換ログを CSV 出力しました。{Environment.NewLine}{dialog.FileName}", "CSV エクスポート", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void BtnExportSummaryCsv_Click(object? sender, EventArgs e)
    {
        if (_summary.Count == 0)
        {
            MessageBox.Show("出力できる未対応文字一覧がありません。", "CSV エクスポート", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
            FileName = $"unmappable_summary_{DateTime.Now:yyyyMMdd_HHmmss}.csv",
            Title = "未対応文字一覧を CSV 出力"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        WriteSummaryCsv(dialog.FileName, _summary);
        MessageBox.Show($"未対応文字一覧を CSV 出力しました。{Environment.NewLine}{dialog.FileName}", "CSV エクスポート", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private static void WriteLogsCsv(string filePath, IEnumerable<ReplacementLogEntry> logs)
    {
        using var writer = new StreamWriter(filePath, false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        writer.WriteLine("FilePath,LineNumber,ColumnIndex,CharIndex,Original,OriginalDisplay,Replacement,ReplacementDisplay,UnicodeCodePoint,ContextBefore,ContextAfter,Status,RuleType,RuleSource,RuleCategory,RuleNote,MatchType,Priority");
        foreach (var log in logs)
        {
            writer.WriteLine(string.Join(",", new[]
            {
                EscapeCsv(log.FilePath),
                log.LineNumber.ToString(),
                log.ColumnIndex.ToString(),
                log.CharIndex.ToString(),
                EscapeCsv(log.Original),
                EscapeCsv(log.OriginalDisplay),
                EscapeCsv(log.Replacement),
                EscapeCsv(log.ReplacementDisplay),
                EscapeCsv(log.UnicodeCodePoint),
                EscapeCsv(log.ContextBefore),
                EscapeCsv(log.ContextAfter),
                EscapeCsv(log.Status),
                EscapeCsv(log.RuleType),
                EscapeCsv(log.RuleSource),
                EscapeCsv(log.RuleCategory),
                EscapeCsv(log.RuleNote),
                EscapeCsv(log.MatchType),
                log.Priority.ToString()
            }));
        }
    }

    private static void WriteSummaryCsv(string filePath, IEnumerable<UnmappableSummaryEntry> summary)
    {
        using var writer = new StreamWriter(filePath, false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        writer.WriteLine("Character,CharacterDisplay,UnicodeCodePoint,Count,FirstFilePath,FirstLineNumber,FirstColumnIndex,SuggestedReplacement");
        foreach (var entry in summary)
        {
            writer.WriteLine(string.Join(",", new[]
            {
                EscapeCsv(entry.Character),
                EscapeCsv(entry.CharacterDisplay),
                EscapeCsv(entry.UnicodeCodePoint),
                entry.Count.ToString(),
                EscapeCsv(entry.FirstFilePath),
                entry.FirstLineNumber.ToString(),
                entry.FirstColumnIndex.ToString(),
                EscapeCsv(entry.SuggestedReplacement)
            }));
        }
    }

    private static string EscapeCsv(string value)
    {
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }

    private static int CountRuleReplacements(IReadOnlyList<ReplacementLogEntry> logs)
    {
        return logs.Count(l => l.Status == "ReplacedByRule");
    }

    private static int CountUnmappableLogs(IReadOnlyList<ReplacementLogEntry> logs)
    {
        return logs.Count(l => l.Status is "UnmappableFallback" or "Dropped");
    }

    private bool ConfirmRun(ProcessingOptions options)
    {
        var items = new Dictionary<string, string>
        {
            [_localization.Text("Confirmation.Input")] = options.InputFilePath,
            [_localization.Text("Confirmation.Output")] = options.OutputFilePath,
            [_localization.Text("Confirmation.InputEncoding")] = options.InputEncodingName,
            [_localization.Text("Confirmation.OutputEncoding")] = options.OutputEncodingName,
            [_localization.Text("Confirmation.Profile")] = _currentProfile?.Name ?? _localization.Text("Confirmation.NotSelected"),
            [_localization.Text("Confirmation.UserRules")] = _localization.Format("Confirmation.Count", _rules.Count),
            [_localization.Text("Confirmation.ActiveRules")] = _localization.Format("Confirmation.Count", _activeRules.Count),
            [_localization.Text("Confirmation.Overwrite")] = File.Exists(options.OutputFilePath) ? _localization.Format("Confirmation.YesCount", 1) : _localization.Text("Confirmation.None")
        };

        using var form = new RunConfirmationForm(items);
        return form.ShowDialog(this) == DialogResult.OK;
    }

    private bool ConfirmOverwrite(IReadOnlyList<string> filePaths)
    {
        if (filePaths.Count == 0)
        {
            return true;
        }

        var preview = string.Join(Environment.NewLine, filePaths.Take(10).Select(Path.GetFileName));
        if (filePaths.Count > 10)
        {
            preview += Environment.NewLine + $"...ほか {filePaths.Count - 10} 件";
        }

        var message = filePaths.Count == 1
            ? $"出力ファイルが既に存在します。上書きしますか？{Environment.NewLine}{preview}"
            : $"出力ファイルが既に {filePaths.Count} 件存在します。まとめて上書きしますか？{Environment.NewLine}{preview}";

        return MessageBox.Show(message, "上書き確認", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes;
    }

    private List<string> GetExistingBatchOutputFiles(string inputFolderPath, string outputFolderPath, BatchOutputNamingOptions namingOptions)
    {
        return GetBatchInputFiles(inputFolderPath)
            .Select(path => _batchOutputPathService.CreateOutputPath(outputFolderPath, path, namingOptions))
            .Where(File.Exists)
            .OrderBy(path => path)
            .ToList();
    }

    private List<string> GetDuplicateBatchOutputFiles(string inputFolderPath, string outputFolderPath, BatchOutputNamingOptions namingOptions)
    {
        return GetBatchInputFiles(inputFolderPath)
            .Select(path => _batchOutputPathService.CreateOutputPath(outputFolderPath, path, namingOptions))
            .GroupBy(path => path, StringComparer.OrdinalIgnoreCase)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .OrderBy(path => path)
            .ToList();
    }

    private static List<string> GetBatchInputFiles(string inputFolderPath)
    {
        if (!Directory.Exists(inputFolderPath))
        {
            return [];
        }

        return Directory
            .EnumerateFiles(inputFolderPath)
            .Where(path => Path.GetExtension(path).Equals(".txt", StringComparison.OrdinalIgnoreCase)
                           || Path.GetExtension(path).Equals(".csv", StringComparison.OrdinalIgnoreCase))
            .OrderBy(path => path)
            .ToList();
    }

    private ProcessingOptions CreateOptions(bool requireOutput)
    {
        if (string.IsNullOrWhiteSpace(txtInput.Text))
        {
            throw new InvalidOperationException("入力ファイルを指定してください。");
        }

        if (requireOutput && string.IsNullOrWhiteSpace(txtOutput.Text))
        {
            throw new InvalidOperationException("出力ファイルを指定してください。");
        }

        return new ProcessingOptions
        {
            InputFilePath = txtInput.Text,
            OutputFilePath = txtOutput.Text,
            InputEncodingName = cmbInputEncoding.SelectedItem?.ToString() ?? "UTF-8",
            OutputEncodingName = cmbOutputEncoding.SelectedItem?.ToString() ?? "shift_jis",
            FallbackMode = cmbFallback.SelectedItem?.ToString() ?? "[U+XXXX]"
        };
    }

    private void BtnReloadRules_Click(object? sender, EventArgs e)
    {
        LoadRules();
        MessageBox.Show("辞書を再読込しました。", "辞書", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void BtnEditRules_Click(object? sender, EventArgs e)
    {
        using var form = new RuleEditorForm(_rules);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            _rules = form.Rules.ToList();
            _ruleRepository.Save(_rules);
            LoadRules();
        }
    }

    private void BtnExportSettings_Click(object? sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "ZIP files (*.zip)|*.zip|All files (*.*)|*.*",
            Title = "処理設定をエクスポート",
            FileName = $"mojisafe_converter_settings_{DateTime.Now:yyyyMMdd_HHmmss}.zip"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            _settingsPackageService.Export(dialog.FileName);
            MessageBox.Show($"処理設定をエクスポートしました。{Environment.NewLine}{dialog.FileName}", "設定エクスポート", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "設定エクスポートエラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
    private void BtnImportSettings_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Filter = "ZIP files (*.zip)|*.zip|All files (*.*)|*.*",
            Title = "処理設定をインポート"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            var preview = _settingsPackageService.PreviewImport(dialog.FileName);
            var previewResult = MessageBox.Show(
                BuildSettingsImportPreview(preview),
                "設定インポートのプレビュー",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (previewResult != DialogResult.Yes)
            {
                return;
            }

            var importResult = _settingsPackageService.Import(dialog.FileName);
            LoadAppSettings();
            LoadProfiles();
            MessageBox.Show(BuildSettingsImportSummary(importResult), "設定インポート", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "設定インポートエラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
    private void BtnBackupHistory_Click(object? sender, EventArgs e)
    {
        var entries = _backupHistoryService.ListEntries();
        using var form = new BackupHistoryForm(entries);
        if (form.ShowDialog(this) != DialogResult.OK || form.SelectedEntry is null)
        {
            return;
        }

        try
        {
            switch (form.SelectedAction)
            {
                case BackupHistoryAction.RestoreDictionary:
                    RestoreDictionaryBackup(form.SelectedEntry);
                    break;
                case BackupHistoryAction.RestoreSettings:
                    RestoreSettingsBackup(form.SelectedEntry);
                    break;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "繝舌ャ繧ｯ繧｢繝・・蠕ｩ蜈・お繝ｩ繝ｼ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void RestoreDictionaryBackup(BackupHistoryEntry entry)
    {
        var result = MessageBox.Show(
            $"選択した辞書バックアップを現在のプロファイルの辞書へ復元しますか？{Environment.NewLine}{entry.Target}",
            "辞書復元",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);
        if (result != DialogResult.Yes)
        {
            return;
        }

        var restoredRules = _ruleBackupService.LoadBackup(entry.Path);
        _ruleRepository.Save(restoredRules);
        LoadRules();
        MessageBox.Show($"辞書を復元しました。{Environment.NewLine}復元ルール数: {restoredRules.Count} 件", "辞書復元", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
    private void RestoreSettingsBackup(BackupHistoryEntry entry)
    {
        var result = MessageBox.Show(
            $"選択した設定インポート退避を現在の設定へ復元しますか？{Environment.NewLine}{entry.Target}{Environment.NewLine}現在の設定は再度退避してから上書きします。",
            "設定復元",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);
        if (result != DialogResult.Yes)
        {
            return;
        }

        var currentBackupDirectory = _backupHistoryService.RestoreSettingsBackup(entry.Path);
        LoadAppSettings();
        LoadProfiles();
        MessageBox.Show($"設定を復元しました。{Environment.NewLine}復元前の設定退避先: {currentBackupDirectory}", "設定復元", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
    private static string BuildSettingsImportPreview(SettingsPackageImportResult preview)
    {
        var lines = new List<string>
        {
            "以下の内容を取り込みます。",
            string.Empty,
            $"プロファイル: {preview.ProfileNames.Count} 件",
            FormatList(preview.ProfileNames),
            string.Empty,
            $"辞書ファイル: {preview.RuleFileNames.Count} 件",
            FormatList(preview.RuleFileNames),
            string.Empty,
            $"出力名プリセット: {preview.OutputNamePresetCount} 件",
            $"アプリ設定: {(preview.ImportedAppSettings ? "あり" : "なし")}",
            $"対象ファイル: {preview.ImportedFileCount} 件",
            string.Empty,
            "現在の設定をバックアップしてから上書きします。",
            "続行しますか？"
        };

        return string.Join(Environment.NewLine, lines);
    }
    private static string BuildSettingsImportSummary(SettingsPackageImportResult result)
    {
        var lines = new List<string>
        {
            "処理設定をインポートしました。",
            string.Empty,
            $"取り込みファイル: {result.ImportedFileCount} 件",
            $"プロファイル: {result.ProfileNames.Count} 件",
            FormatList(result.ProfileNames),
            $"辞書ファイル: {result.RuleFileNames.Count} 件",
            FormatList(result.RuleFileNames),
            $"出力名プリセット: {result.OutputNamePresetCount} 件",
            $"アプリ設定: {(result.ImportedAppSettings ? "あり" : "なし")}",
            string.Empty,
            $"インポート前の設定退避先: {result.BackupDirectory}"
        };

        return string.Join(Environment.NewLine, lines.Where(line => line is not null));
    }
    private static string FormatList(IReadOnlyList<string> values)
    {
        if (values.Count == 0)
        {
            return "  (なし)";
        }

        var preview = values.Take(8).Select(value => $"  - {value}").ToList();
        if (values.Count > 8)
        {
            preview.Add($"  ...ほか {values.Count - 8} 件");
        }

        return string.Join(Environment.NewLine, preview);
    }
    private void BtnOpenProfileLocation_Click(object? sender, EventArgs e)
    {
        var profileDirectory = Path.GetDirectoryName(_profileRepository.FilePath);
        if (string.IsNullOrWhiteSpace(profileDirectory))
        {
            return;
        }

        Directory.CreateDirectory(profileDirectory);
        Process.Start(new ProcessStartInfo
        {
            FileName = profileDirectory,
            UseShellExecute = true
        });
    }

    private void BtnAddFromSummary_Click(object? sender, EventArgs e)
    {
        if (gridSummary.CurrentRow?.DataBoundItem is not UnmappableSummaryEntry entry)
        {
            MessageBox.Show("未対応文字一覧から追加する文字を選択してください。", "辞書追加", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var rule = new ReplacementRule
        {
            Source = entry.Character,
            Target = entry.SuggestedReplacement,
            Category = "ユーザー追加",
            Note = $"未対応一覧から追加: {entry.UnicodeCodePoint}",
            Enabled = true,
            RuleType = RuleTypes.Character,
            MatchType = MatchTypes.Contains,
            Priority = 100
        };

        using var form = new AddRuleForm(rule, "RuleForm.AddTitle");
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            _rules.Add(form.Rule);
            _ruleRepository.Save(_rules);
            LoadRules();
        }
    }
    private void BtnBatchAddFromSummary_Click(object? sender, EventArgs e)
    {
        var entries = GetSelectedSummaryEntries();
        if (entries.Count == 0)
        {
            MessageBox.Show("未対応文字一覧から追加する文字を選択してください。", "一括辞書追加", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var form = new BatchAddRulesForm(entries);
        if (form.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        var addedCount = 0;
        var skippedCount = 0;
        foreach (var rule in form.Rules)
        {
            if (RuleExists(rule))
            {
                skippedCount++;
                continue;
            }

            _rules.Add(rule);
            addedCount++;
        }

        if (addedCount > 0)
        {
            _ruleRepository.Save(_rules);
            LoadRules();
        }

        MessageBox.Show(
            $"一括追加完了: 追加 {addedCount} 件 / 既存のためスキップ {skippedCount} 件。再実行すると反映されます。",
            "一括辞書追加",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }
    private List<UnmappableSummaryEntry> GetSelectedSummaryEntries()
    {
        var entries = new List<UnmappableSummaryEntry>();
        foreach (DataGridViewRow row in gridSummary.SelectedRows)
        {
            if (row.DataBoundItem is UnmappableSummaryEntry entry && !entries.Contains(entry))
            {
                entries.Add(entry);
            }
        }

        if (entries.Count == 0 && gridSummary.CurrentRow?.DataBoundItem is UnmappableSummaryEntry current)
        {
            entries.Add(current);
        }

        return entries
            .OrderByDescending(e => e.Count)
            .ThenBy(e => e.UnicodeCodePoint)
            .ToList();
    }

    private bool RuleExists(ReplacementRule rule)
    {
        return _rules.Any(existing => existing.RuleType == rule.RuleType && existing.Source == rule.Source);
    }

    private void RenderDiff(IReadOnlyList<DiffLineEntry> diffLines)
    {
        rtbDiffOriginal.Clear();
        rtbDiffReplaced.Clear();

        if (diffLines.Count == 0)
        {
            rtbDiffOriginal.Text = "変更はありません。";
            rtbDiffReplaced.Text = "変更はありません。";
            return;
        }

        rtbDiffOriginal.SuspendLayout();
        rtbDiffReplaced.SuspendLayout();
        try
        {
            foreach (var line in diffLines)
            {
                var (originalRanges, replacedRanges) = BuildChangedRanges(line.OriginalText, line.ReplacedText);
                AppendDiffLine(rtbDiffOriginal, line.FilePath, line.LineNumber, line.OriginalText, originalRanges, Color.MistyRose);
                AppendDiffLine(rtbDiffReplaced, line.FilePath, line.LineNumber, line.ReplacedText, replacedRanges, Color.Honeydew);
            }
        }
        finally
        {
            rtbDiffOriginal.SelectionStart = 0;
            rtbDiffOriginal.SelectionLength = 0;
            rtbDiffReplaced.SelectionStart = 0;
            rtbDiffReplaced.SelectionLength = 0;
            rtbDiffOriginal.ResumeLayout();
            rtbDiffReplaced.ResumeLayout();
        }
    }

    private static void AppendDiffLine(RichTextBox box, int lineNumber, string text, IReadOnlyList<TextRange> changedRanges, Color highlightColor)
    {
        AppendDiffLine(box, string.Empty, lineNumber, text, changedRanges, highlightColor);
    }

    private static void AppendDiffLine(RichTextBox box, string filePath, int lineNumber, string text, IReadOnlyList<TextRange> changedRanges, Color highlightColor)
    {
        var fileLabel = string.IsNullOrEmpty(filePath) ? string.Empty : $"{Path.GetFileName(filePath)} ";
        var header = $"{fileLabel}L{lineNumber:000000}: ";
        var lineStart = box.TextLength;
        box.AppendText(header + text + Environment.NewLine);

        box.Select(lineStart, header.Length);
        box.SelectionColor = Color.DimGray;

        foreach (var range in changedRanges)
        {
            if (range.Length <= 0)
            {
                continue;
            }

            box.Select(lineStart + header.Length + range.Start, range.Length);
            box.SelectionBackColor = highlightColor;
        }
    }

    private static (List<TextRange> Original, List<TextRange> Replaced) BuildChangedRanges(string original, string replaced)
    {
        if (original.Length == 0 && replaced.Length == 0)
        {
            return ([], []);
        }

        if ((long)original.Length * replaced.Length > 250000)
        {
            return BuildChangedRangesByPrefixSuffix(original, replaced);
        }

        var dp = new int[original.Length + 1, replaced.Length + 1];
        for (var i = original.Length - 1; i >= 0; i--)
        {
            for (var j = replaced.Length - 1; j >= 0; j--)
            {
                dp[i, j] = original[i] == replaced[j]
                    ? dp[i + 1, j + 1] + 1
                    : Math.Max(dp[i + 1, j], dp[i, j + 1]);
            }
        }

        var originalUnchanged = new bool[original.Length];
        var replacedUnchanged = new bool[replaced.Length];
        var oi = 0;
        var rj = 0;
        while (oi < original.Length && rj < replaced.Length)
        {
            if (original[oi] == replaced[rj])
            {
                originalUnchanged[oi] = true;
                replacedUnchanged[rj] = true;
                oi++;
                rj++;
            }
            else if (dp[oi + 1, rj] >= dp[oi, rj + 1])
            {
                oi++;
            }
            else
            {
                rj++;
            }
        }

        return (ToChangedRanges(originalUnchanged), ToChangedRanges(replacedUnchanged));
    }

    private static (List<TextRange> Original, List<TextRange> Replaced) BuildChangedRangesByPrefixSuffix(string original, string replaced)
    {
        var prefixLength = 0;
        while (prefixLength < original.Length &&
               prefixLength < replaced.Length &&
               original[prefixLength] == replaced[prefixLength])
        {
            prefixLength++;
        }

        var suffixLength = 0;
        while (suffixLength < original.Length - prefixLength &&
               suffixLength < replaced.Length - prefixLength &&
               original[original.Length - 1 - suffixLength] == replaced[replaced.Length - 1 - suffixLength])
        {
            suffixLength++;
        }

        return (
            MiddleRange(original.Length, prefixLength, suffixLength),
            MiddleRange(replaced.Length, prefixLength, suffixLength)
        );
    }

    private static List<TextRange> MiddleRange(int length, int prefixLength, int suffixLength)
    {
        var changedLength = length - prefixLength - suffixLength;
        return changedLength > 0 ? [new TextRange(prefixLength, changedLength)] : [];
    }

    private static List<TextRange> ToChangedRanges(bool[] unchanged)
    {
        var ranges = new List<TextRange>();
        var start = -1;
        for (var i = 0; i < unchanged.Length; i++)
        {
            if (!unchanged[i] && start < 0)
            {
                start = i;
            }
            else if (unchanged[i] && start >= 0)
            {
                ranges.Add(new TextRange(start, i - start));
                start = -1;
            }
        }

        if (start >= 0)
        {
            ranges.Add(new TextRange(start, unchanged.Length - start));
        }

        return ranges;
    }

    private readonly record struct TextRange(int Start, int Length);

    private sealed record LanguageItem(string Code, string DisplayName);
}







