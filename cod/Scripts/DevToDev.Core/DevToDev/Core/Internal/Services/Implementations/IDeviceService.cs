using System.Threading.Tasks;
using DevToDev.Core.External.Tools.Inject;
using DevToDev.Core.Internal.Platforms;

namespace DevToDev.Core.Internal.Services.Implementations
{
	internal interface IDeviceService : IReleasable
	{
		void CoppaControlEnable();

		bool TryUpdateDeviceId();

		string GetDeviceId();

		string GetUuid();

		DeviceInfo GetDeviceInfo();

		Task<DisplayInfo> GetDisplayInfo();

		SdkVersions CheckSdkVersionChanges();
	}
}
