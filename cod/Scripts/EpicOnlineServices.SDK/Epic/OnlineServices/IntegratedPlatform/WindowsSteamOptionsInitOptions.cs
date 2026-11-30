using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.IntegratedPlatform
{
	public struct WindowsSteamOptionsInitOptions
	{
		public Utf8String OverrideLibraryPath
		{
			[IsReadOnly]
			get;
			set; }

		public uint SteamMajorVersion
		{
			[IsReadOnly]
			get;
			set; }

		public uint SteamMinorVersion
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String SteamApiInterfaceVersionsArray
		{
			[IsReadOnly]
			get;
			set; }

		public uint SteamApiInterfaceVersionsArrayBytes
		{
			[IsReadOnly]
			get;
			set; }
	}
}
