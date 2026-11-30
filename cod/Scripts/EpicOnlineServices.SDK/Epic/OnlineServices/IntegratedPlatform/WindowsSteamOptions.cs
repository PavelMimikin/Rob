using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.IntegratedPlatform
{
	public struct WindowsSteamOptions
	{
		public Utf8String Type
		{
			[IsReadOnly]
			get;
			set; }

		public IntegratedPlatformManagementFlags Flags
		{
			[IsReadOnly]
			get;
			set; }

		public WindowsSteamOptionsInitOptions? InitOptions
		{
			[IsReadOnly]
			get;
			set; }
	}
}
