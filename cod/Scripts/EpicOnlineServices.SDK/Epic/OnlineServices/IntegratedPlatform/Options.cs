using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.IntegratedPlatform
{
	public struct Options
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

		public IntPtr InitOptions
		{
			[IsReadOnly]
			get;
			set; }
	}
}
