using System.Threading.Tasks;

namespace DevToDev.Core.External.Modules.Manage
{
	internal interface IManageModule
	{
		string SdkVersion { get; set; }

		string ExcludeMigrationVersion { get; set; }

		void SetTestProxyUrl(string url);

		Task<string> GetTestProxyUrl();

		void SetTestCustomUrl(string url);

		Task<string> GetTestCustomUrl();

		void SetFallbackProxyUrls(string[] urls);

		Task<string[]> GetFallbackProxyUrls();

		void TestLogs();

		void TestString(string value);
	}
}
