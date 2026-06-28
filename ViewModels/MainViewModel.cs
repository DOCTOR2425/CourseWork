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
		public MainViewModel(IArchiver archiver, FileSystemService fileSystemService)
		{
			_archiver = archiver;
			_fileSystem = fileSystemService;

			OpenItemCommand = new RelayCommand(OnOpenItem);

			_currentValidPath = "D:\\Education\\БГУИР";
			Path = "D:\\Education\\БГУИР";
		}

		private ObservableCollection<FileSystemInfo> _files;
		public ObservableCollection<FileSystemInfo> Files
		{
			get => _files;
			set => SetProperty(ref _files, value);
		}

		private FileSystemInfo _selectedFile;
		public FileSystemInfo SelectedFile
		{
			get => _selectedFile;
			set => SetProperty(ref _selectedFile, value);
		}

		private string _path;
		private string _currentValidPath;
		public string Path
		{
			get => _path;
			set
			{
				try
				{
					Files = new ObservableCollection<FileSystemInfo>(_fileSystem.GetCurrentDirectoryObjects(value));
					SetProperty(ref _path, value);
					_currentValidPath = value;
				}
				catch
				{
					Files = new ObservableCollection<FileSystemInfo>(_fileSystem.GetCurrentDirectoryObjects(_currentValidPath));
					Path = _currentValidPath;
				}
			}
		}

		public ICommand OpenItemCommand { get; }

		private void OnOpenItem()
		{
			if (SelectedFile == null)
				return;

			if (SelectedFile is DirectoryInfo directory)
			{
				Path = directory.FullName;
			}
		}

		public ICommand GoBackInPathCommand { get; }

		private void OnGoBackInPath()
		{
			if (SelectedFile == null)
				return;

			if (SelectedFile is DirectoryInfo directory)
			{
				Path = directory.FullName;
			}
		}
	}
}
