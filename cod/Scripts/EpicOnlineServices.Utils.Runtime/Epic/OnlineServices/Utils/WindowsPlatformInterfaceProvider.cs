using Epic.OnlineServices.IntegratedPlatform;
using Epic.OnlineServices.Platform;

namespace Epic.OnlineServices.Utils
{
	public class WindowsPlatformInterfaceProvider : IEosPlatformInterfaceProvider
	{
		private PlatformInterface _platformInterface;

		public bool Provide(string productId, string sandboxId, string deploymentId, string clientId, string clientSecret, out PlatformInterface platformInterface)
		{
			platformInterface = null;
			return false;
		}

		public void Release()
		{
		}

		private WindowsOptions CreatePlatformOptions(string productId, string sandboxId, string deploymentId, string clientId, string clientSecret, out IntegratedPlatformOptionsContainer integratedPlatformOptionsContainer)
		{
			integratedPlatformOptionsContainer = null;
			return default(WindowsOptions);
		}
	}
}
