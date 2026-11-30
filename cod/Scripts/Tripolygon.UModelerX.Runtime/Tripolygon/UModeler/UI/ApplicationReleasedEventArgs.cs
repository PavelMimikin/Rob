using System;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModeler.UI
{
	public sealed class ApplicationReleasedEventArgs : EventArgs
	{
		[CompilerGenerated]
		private readonly bool _003CIsReloading_003Ek__BackingField;

		public bool IsReloading
		{
			[CompilerGenerated]
			get
			{
				return _003CIsReloading_003Ek__BackingField;
			}
		}

		public ApplicationReleasedEventArgs()
		{
		}

		public ApplicationReleasedEventArgs(bool isReloading)
		{
		}
	}
}
