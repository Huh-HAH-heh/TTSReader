using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BookReader.Models
{
    internal class ViewModel
    {
        public string LibraryPath { get; set; }

        public string FolderStatus { get; set; }

        public string LastScan { get; set; }

        public string BookCount { get; set; }

        public ICommand PickFolderCommand { get; }

        public ICommand ScanCommand { get; }
    }

}
