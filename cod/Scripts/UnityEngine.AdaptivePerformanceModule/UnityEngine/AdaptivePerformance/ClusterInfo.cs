using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace UnityEngine.AdaptivePerformance
{
	public struct ClusterInfo
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int _003CBigCore_003Ek__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int _003CMediumCore_003Ek__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int _003CLittleCore_003Ek__BackingField;

		public int BigCore
		{
			[IsReadOnly]
			[CompilerGenerated]
			get
			{
				return _003CBigCore_003Ek__BackingField;
			}
		}

		public int MediumCore
		{
			[IsReadOnly]
			[CompilerGenerated]
			get
			{
				return _003CMediumCore_003Ek__BackingField;
			}
		}

		public int LittleCore
		{
			[IsReadOnly]
			[CompilerGenerated]
			get
			{
				return _003CLittleCore_003Ek__BackingField;
			}
		}
	}
}
