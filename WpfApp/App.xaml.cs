using Core.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using ViewModels;

namespace WpfApp
{
	public partial class App : Application
	{
		public static IServiceProvider ServiceProvider { get; private set; }

		protected override void OnStartup(StartupEventArgs e)
		{
			base.OnStartup(e);

			var serviceCollection = new ServiceCollection();

			ConfigureServices(serviceCollection);

			ServiceProvider = serviceCollection.BuildServiceProvider();

			var mainWindow = ServiceProvider.GetRequiredService<MainWindow>();

			mainWindow.Show();
		}

		private void ConfigureServices(IServiceCollection services)
		{
			services.AddTransient<IArchiver, ZipArchiver>();
			services.AddTransient<FileSystemService>();

			services.AddTransient<MainViewModel>();

			services.AddTransient<MainWindow>();
		}
	}
}
