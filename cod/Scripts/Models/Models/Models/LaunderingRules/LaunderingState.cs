using System.Runtime.CompilerServices;

namespace Models.Models.LaunderingRules
{
	[IsReadOnly]
	public struct LaunderingState
	{
		[CompilerGenerated]
		private readonly int _003CDirtyAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCleanAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CLastTickTs_003Ek__BackingField;

		public int DirtyAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CDirtyAmount_003Ek__BackingField;
			}
		}

		public int CleanAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CCleanAmount_003Ek__BackingField;
			}
		}

		public long LastTickTs
		{
			[CompilerGenerated]
			get
			{
				return _003CLastTickTs_003Ek__BackingField;
			}
		}

		public LaunderingState(int dirtyAmount, int cleanAmount, long lastTickTs)
		{
			_003CDirtyAmount_003Ek__BackingField = 0;
			_003CCleanAmount_003Ek__BackingField = 0;
			_003CLastTickTs_003Ek__BackingField = 0L;
		}
	}
}
