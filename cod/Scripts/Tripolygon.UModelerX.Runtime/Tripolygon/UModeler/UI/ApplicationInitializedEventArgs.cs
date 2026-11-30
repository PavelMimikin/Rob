using System;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModeler.UI
{
	public sealed class ApplicationInitializedEventArgs : EventArgs
	{
		[CompilerGenerated]
		private readonly bool _003CIsReloading_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsPlaying_003Ek__BackingField;

		public bool IsReloading
		{
			[CompilerGenerated]
			get
			{
				return _003CIsReloading_003Ek__BackingField;
			}
		}

		public bool IsPlaying
		{
			[CompilerGenerated]
			get
			{
				return _003CIsPlaying_003Ek__BackingField;
			}
		}

		public ApplicationInitializedEventArgs()
		{
		}

		public ApplicationInitializedEventArgs(bool isReloading, bool isPlaying)
		{
		}
	}
}
