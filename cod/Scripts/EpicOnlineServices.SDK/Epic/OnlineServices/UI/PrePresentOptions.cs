using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UI
{
	public struct PrePresentOptions
	{
		public IntPtr PlatformSpecificData
		{
			[IsReadOnly]
			get;
			set; }
	}
}
