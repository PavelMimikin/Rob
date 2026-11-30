using Epic.OnlineServices.Platform;

namespace Epic.OnlineServices.Utils
{
	public interface IEosPlatformInterfaceProvider
	{
		bool Provide(string productId, string sandboxId, string deploymentId, string clientId, string clientSecret, out PlatformInterface platformInterface);

		void Release();
	}
}
