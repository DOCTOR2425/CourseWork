using Core.Services;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows.Input;
using ViewModels.Commands;

namespace ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly IArchiver _archiver;

        private readonly FileSystemService _fileSystem;

        private string _currentPath;

        private string _currentValidPath;

        private FileSystemInfo? _selectedFile;

        private ObservableCollection<FileSystemInfo> _files;

        public MainViewModel(IArchiver archiver, FileSystemService fileSystemService)
        {
            _archiver = archiver;
            _fileSystem = fileSystemService;

            OpenItemCommand = new RelayCommand(OnOpenItemCommandExecute);
            GoBackInPathCommand = new RelayCommand(OnGoBackInPathCommandExecute);

            string docPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            _currentValidPath = docPath;
            CurrentPath = docPath;
        }

        public ObservableCollection<FileSystemInfo> Files
        {
            get => _files;
            set => SetProperty(ref _files, value);
        }

        public ICommand OpenItemCommand { get; }

        public ICommand GoBackInPathCommand { get; }

        public FileSystemInfo? SelectedFile
        {
            get => _selectedFile;
            set => SetProperty(ref _selectedFile, value);
        }

        public string CurrentPath
        {
            get => _currentPath;
            set
            {
                try
                {
                    Files = new ObservableCollection<FileSystemInfo>(_fileSystem.GetCurrentDirectoryObjects(value));
                    SetProperty(ref _currentPath, value);
                    _currentValidPath = value;
                }
                catch
                {
                    Files = new ObservableCollection<FileSystemInfo>(_fileSystem.GetCurrentDirectoryObjects(_currentValidPath));
                    CurrentPath = _currentValidPath;
                }
            }
        }

        private void OnOpenItemCommandExecute()
        {
            if (SelectedFile == null)
            {
                return;
            }

            if (SelectedFile is DirectoryInfo directory)
            {
                CurrentPath = directory.FullName;
            }
        }

        private void OnGoBackInPathCommandExecute()
        {
            if (Directory.GetParent(CurrentPath) is var parentDirectory &&
                parentDirectory is not null &&
                string.IsNullOrEmpty(parentDirectory.ToString()) == false)
            {
                if (Directory.Exists(parentDirectory.ToString()))
                {
                    CurrentPath = parentDirectory.ToString();
                }
            }
        }
    }
}
