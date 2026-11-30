using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.IntegratedPlatform
{
	public struct WindowsSteamIntegratedPlatformOptionsContainerAddOptions
	{
		public WindowsSteamOptions? Options
		{
			[IsReadOnly]
			get;
			set; }
	}
}
