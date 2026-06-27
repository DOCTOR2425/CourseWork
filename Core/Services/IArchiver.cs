namespace Core.Services
{
	public interface IArchiver
	{
		void CreateArchive(string[] paths, string targetDirectoryName);
		void DecompressArchive(string sourceDirectoryName, string targetDirectoryName);
	}
}