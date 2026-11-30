using System;
using System.Threading.Tasks;
using DevToDev.Core.External.Tools.Inject;

namespace DevToDev.Core.Internal.Platforms
{
	internal interface IPlatform : IReleasable
	{
		event Action OnApplicationStart;

		event Action OnApplicationEnterForeground;

		event Action OnApplicationEnterBackground;

		event Action OnApplicationStop;

		bool ValidateReadinessForInitialization();

		void Initialize();

		ApplicationInfo GetApplicationInfo();

		DeviceInfo GetDeviceInfo();

		Task<DisplayInfo> GetDisplayInfo();

		void CoppaControlEnable();
	}
}
