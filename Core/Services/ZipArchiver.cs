using System.IO.Compression;

namespace Core.Services
{
	public class ZipArchiver : IArchiver
	{
		public void CreateArchive(string[] paths, string targetDirectoryName)
		{
			using FileStream zipToOpen = new FileStream(targetDirectoryName, FileMode.Create);
			using ZipArchive archive = new ZipArchive(zipToOpen, ZipArchiveMode.Create);

			foreach (string path in paths)
			{
				if (Directory.Exists(path))
				{
					DirectoryInfo di = new DirectoryInfo(path);
					string rootName = di.Name;

					foreach (string filePath in Directory.GetFiles(path, "*.*", SearchOption.AllDirectories))
					{
						string relativePath = Path.GetRelativePath(di.Parent?.FullName ?? path, filePath);
						archive.CreateEntryFromFile(filePath, relativePath);
					}

					foreach (string dirPath in Directory.GetDirectories(path, "*", SearchOption.AllDirectories))
					{
						if (!Directory.EnumerateFileSystemEntries(dirPath).Any())
						{
							string relativeDir = Path.GetRelativePath(di.Parent?.FullName ?? path, dirPath);
							archive.CreateEntry(relativeDir + "/");
						}
					}
				}

				if (File.Exists(path))
					archive.CreateEntryFromFile(path, Path.GetFileName(path));
			}
		}

		public void DecompressArchive(string sourceDirectoryName, string targetDirectoryName)
		{

		}
	}
}
