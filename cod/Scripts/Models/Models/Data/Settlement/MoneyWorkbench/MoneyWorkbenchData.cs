using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.List;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Settlement.MoneyWorkbench
{
	public class MoneyWorkbenchData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CDirtyAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CCleanAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CLastTickTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsLaunderingActive_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MoneyWorkbenchUpgradesData _003CUpgrades_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ListData<PublicIdData> _003CPoopPilePlacers_003Ek__BackingField;

		public IPrimitiveData<int> DirtyAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CDirtyAmount_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> CleanAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CCleanAmount_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> LastTickTs
		{
			[CompilerGenerated]
			get
			{
				return _003CLastTickTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsLaunderingActive
		{
			[CompilerGenerated]
			get
			{
				return _003CIsLaunderingActive_003Ek__BackingField;
			}
		}

		public MoneyWorkbenchUpgradesData Upgrades
		{
			[CompilerGenerated]
			get
			{
				return _003CUpgrades_003Ek__BackingField;
			}
		}

		public ListData<PublicIdData> PoopPilePlacers
		{
			[CompilerGenerated]
			get
			{
				return _003CPoopPilePlacers_003Ek__BackingField;
			}
		}
	}
}
