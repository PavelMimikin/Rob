using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.CryptoFarm;

namespace Models.Data.Settlement.CryptoWorkbench
{
	public class CryptoWorkbenchDatabaseData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<CryptoWorkbenchDescription> _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003COutputCountData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<CryptoWorkbenchVideoCardSlotDescription, CryptoWorkbenchVideoCardData> _003CVideoCardsData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<CryptoWorkbenchEfficiencyUpgradeSlotDescription, IPrimitiveData<CryptoWorkbenchEfficiencyUpgradeDescription>> _003CEfficiencyUpgrades_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<CryptoWorkbenchSpeedupUpgradeSlotDescription, IPrimitiveData<CryptoWorkbenchSpeedupUpgradeDescription>> _003CSpeedupUpgrades_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CLastUpdateTs_003Ek__BackingField;

		public IPrimitiveData<CryptoWorkbenchDescription> Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> OutputCountData
		{
			[CompilerGenerated]
			get
			{
				return _003COutputCountData_003Ek__BackingField;
			}
		}

		public ReferenceMapData<CryptoWorkbenchVideoCardSlotDescription, CryptoWorkbenchVideoCardData> VideoCardsData
		{
			[CompilerGenerated]
			get
			{
				return _003CVideoCardsData_003Ek__BackingField;
			}
		}

		public ReferenceMapData<CryptoWorkbenchEfficiencyUpgradeSlotDescription, IPrimitiveData<CryptoWorkbenchEfficiencyUpgradeDescription>> EfficiencyUpgrades
		{
			[CompilerGenerated]
			get
			{
				return _003CEfficiencyUpgrades_003Ek__BackingField;
			}
		}

		public ReferenceMapData<CryptoWorkbenchSpeedupUpgradeSlotDescription, IPrimitiveData<CryptoWorkbenchSpeedupUpgradeDescription>> SpeedupUpgrades
		{
			[CompilerGenerated]
			get
			{
				return _003CSpeedupUpgrades_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> LastUpdateTs
		{
			[CompilerGenerated]
			get
			{
				return _003CLastUpdateTs_003Ek__BackingField;
			}
		}

		public CryptoWorkbenchDatabaseData()
		{
		}

		public CryptoWorkbenchDatabaseData(CryptoWorkbenchDatabaseData data)
		{
		}
	}
}
