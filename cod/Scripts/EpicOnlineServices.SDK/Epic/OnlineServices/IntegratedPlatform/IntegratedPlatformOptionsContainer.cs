using System;

namespace Epic.OnlineServices.IntegratedPlatform
{
	public sealed class IntegratedPlatformOptionsContainer : Handle
	{
		public IntegratedPlatformOptionsContainer()
		{
		}

		public IntegratedPlatformOptionsContainer(IntPtr innerHandle)
		{
		}

		public Result Add(ref IntegratedPlatformOptionsContainerAddOptions inOptions)
		{
			return Result.Success;
		}

		public void Release()
		{
		}

		public Result Add(ref WindowsSteamIntegratedPlatformOptionsContainerAddOptions inOptions)
		{
			return Result.Success;
		}
	}
}
