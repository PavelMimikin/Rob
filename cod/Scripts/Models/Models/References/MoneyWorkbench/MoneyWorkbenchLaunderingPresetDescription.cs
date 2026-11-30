using System.Runtime.CompilerServices;

namespace Models.References.MoneyWorkbench
{
	public class MoneyWorkbenchLaunderingPresetDescription
	{
		[CompilerGenerated]
		private readonly long _003CPeriod_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CDirtyCashPerPeriodBase_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CDirtyToCleanCashModifier_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly MoneyWorkbenchLaunderingPresetDescription _003CDevelop_003Ek__BackingField;

		public long Period
		{
			[CompilerGenerated]
			get
			{
				return _003CPeriod_003Ek__BackingField;
			}
		}

		public int DirtyCashPerPeriodBase
		{
			[CompilerGenerated]
			get
			{
				return _003CDirtyCashPerPeriodBase_003Ek__BackingField;
			}
		}

		public float DirtyToCleanCashModifier
		{
			[CompilerGenerated]
			get
			{
				return _003CDirtyToCleanCashModifier_003Ek__BackingField;
			}
		}

		public static MoneyWorkbenchLaunderingPresetDescription Develop
		{
			[CompilerGenerated]
			get
			{
				return _003CDevelop_003Ek__BackingField;
			}
		}

		private MoneyWorkbenchLaunderingPresetDescription(long period, int dirtyCashPerPeriodBase, float dirtyToCleanCashModifier)
		{
		}
	}
}
