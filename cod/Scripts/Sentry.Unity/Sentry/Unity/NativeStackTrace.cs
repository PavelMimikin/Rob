using System;
using System.Runtime.CompilerServices;

namespace Sentry.Unity
{
	[NullableContext(2)]
	[Nullable(0)]
	internal class NativeStackTrace
	{
		[Nullable(1)]
		[field: Nullable(1)]
		public IntPtr[] Frames
		{
			[NullableContext(1)]
			get;
			[NullableContext(1)]
			set;
		}

		public string ImageUuid { get; set; }

		public string ImageName { get; set; }
	}
}
