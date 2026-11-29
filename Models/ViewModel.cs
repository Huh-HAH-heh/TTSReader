using System.Windows.Input;

namespace BookReader.Models;

internal sealed class ViewModel
{
    public string LibraryPath { get; set; } = string.Empty;
    public string FolderStatus { get; set; } = string.Empty;
    public string LastScan { get; set; } = string.Empty;
    public string BookCount { get; set; } = string.Empty;

    // The legacy model has no command owner yet, so commands remain explicitly optional.
    public ICommand? PickFolderCommand { get; set; }
    public ICommand? ScanCommand { get; set; }
}
