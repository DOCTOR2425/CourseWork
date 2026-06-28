namespace Core.Services
{
	public class FileSystemService
	{
		public List<FileSystemInfo> GetCurrentDirectoryObjects(string path)
		{
			string[] files = Directory.GetFiles(path);
			string[] directories = Directory.GetDirectories(path);
			List<FileSystemInfo> infos = new List<FileSystemInfo>(files.Length + directories.Length);

			for (int i = 0; i < files.Length; i++)
				infos.Add(new FileInfo(files[i]));

			for (int i = 0; i < directories.Length; i++)
				infos.Add(new DirectoryInfo(directories[i]));

			return infos;
		}
	}
}
