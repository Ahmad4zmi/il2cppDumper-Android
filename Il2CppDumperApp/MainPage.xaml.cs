using System.Text;

namespace Il2CppDumperApp;

public partial class MainPage : ContentPage
{
    private string? _pickedFilePath;
    private string? _pickedBinaryPath;
    private string? _pickedMetadataPath;
    private string? _outputDir;

    public MainPage()
    {
        InitializeComponent();
        AbiPicker.SelectedIndex = 0;
        ModePicker.SelectedIndex = 0;
    }

    private bool IsManualMode => ModePicker.SelectedIndex == 1;

    private void OnModeChanged(object? sender, EventArgs e)
    {
        AutoModePanel.IsVisible = !IsManualMode;
        ManualModePanel.IsVisible = IsManualMode;
        RunButton.IsEnabled = IsManualMode
            ? _pickedBinaryPath is not null && _pickedMetadataPath is not null
            : _pickedFilePath is not null;
    }

    /// <summary>Copies a picked file into the app's private cache and returns the real path.</summary>
    private static async Task<string> CopyToCacheAsync(FileResult result)
    {
        var localCopyPath = Path.Combine(FileSystem.Current.CacheDirectory, result.FileName);
        await using var source = await result.OpenReadAsync();
        await using var dest = File.Create(localCopyPath);
        await source.CopyToAsync(dest);
        return localCopyPath;
    }

    private async void OnPickBinaryClicked(object? sender, EventArgs e)
    {
        try
        {
            var result = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Select libil2cpp.so"
            });
            if (result is null) return;

            _pickedBinaryPath = await CopyToCacheAsync(result);
            SelectedBinaryLabel.Text = $"Binary: {result.FileName}";
            RunButton.IsEnabled = _pickedBinaryPath is not null && _pickedMetadataPath is not null;
            ShareButton.IsVisible = false;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error picking file", ex.Message, "OK");
        }
    }

    private async void OnPickMetadataClicked(object? sender, EventArgs e)
    {
        try
        {
            var result = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Select global-metadata.dat"
            });
            if (result is null) return;

            _pickedMetadataPath = await CopyToCacheAsync(result);
            SelectedMetadataLabel.Text = $"Metadata: {result.FileName}";
            RunButton.IsEnabled = _pickedBinaryPath is not null && _pickedMetadataPath is not null;
            ShareButton.IsVisible = false;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error picking file", ex.Message, "OK");
        }
    }

    private async void OnPickFileClicked(object? sender, EventArgs e)
    {
        try
        {
            // FilePicker uses Android's Storage Access Framework under the hood,
            // so no storage permission dialog/runtime permission is needed for this part.
            var result = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Select APK / XAPK / ZIP",
                FileTypes = null // allow any type; APK/XAPK/ZIP MIME types are inconsistent across devices
            });

            if (result is null)
                return;

            // The content:// URI FilePicker hands back can't be passed straight to
            // File.Open-based code in Core, so copy it into the app's private cache
            // directory first and work from that real file path.
            _pickedFilePath = await CopyToCacheAsync(result);
            SelectedFileLabel.Text = $"Selected: {result.FileName}";
            RunButton.IsEnabled = true;
            ShareButton.IsVisible = false;
            LogLabel.Text = "Ready.";
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error picking file", ex.Message, "OK");
        }
    }

    private async void OnRunClicked(object? sender, EventArgs e)
    {
        if (IsManualMode && (_pickedBinaryPath is null || _pickedMetadataPath is null))
            return;
        if (!IsManualMode && _pickedFilePath is null)
            return;

        RunButton.IsEnabled = false;
        var log = new StringBuilder();
        LogLabel.Text = "Dumping...";

        try
        {
            _outputDir = Path.Combine(FileSystem.Current.AppDataDirectory, "dump_output");
            Directory.CreateDirectory(_outputDir);

            var abi = AbiPicker.SelectedItem as string ?? "all";
            void OnLine(string line)
            {
                log.AppendLine(line);
                // Keep the UI responsive to progress without flooding MainThread.
                MainThread.BeginInvokeOnMainThread(() => LogLabel.Text = log.ToString());
            }

            // Heavy lifting happens off the UI thread.
            var exitCode = IsManualMode
                ? await Task.Run(() => CoreDumperBridge.RunDumpManual(
                    _pickedBinaryPath!, _pickedMetadataPath!, _outputDir!, abi, OnLine))
                : await Task.Run(() => CoreDumperBridge.RunDump(
                    _pickedFilePath!, _outputDir!, abi, OnLine));

            log.AppendLine($"Finished with exit code {exitCode}");
            LogLabel.Text = log.ToString();
            ShareButton.IsVisible = exitCode == 0;
        }
        catch (Exception ex)
        {
            log.AppendLine("ERROR: " + ex);
            LogLabel.Text = log.ToString();
        }
        finally
        {
            RunButton.IsEnabled = true;
        }
    }

    private async void OnShareClicked(object? sender, EventArgs e)
    {
        if (_outputDir is null || !Directory.Exists(_outputDir))
            return;

        // Zip the output folder so a single file can be shared/saved via the
        // Android share sheet (sharing a whole folder isn't supported there).
        var zipPath = Path.Combine(FileSystem.Current.CacheDirectory, "dump_output.zip");
        if (File.Exists(zipPath))
            File.Delete(zipPath);

        System.IO.Compression.ZipFile.CreateFromDirectory(_outputDir, zipPath);

        await Share.Default.RequestAsync(new ShareFileRequest
        {
            Title = "Il2CppDumper output",
            File = new ShareFile(zipPath)
        });
    }
}
