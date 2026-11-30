using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.MoneyWorkbench;

namespace Models.Data.Settlement.MoneyWorkbench
{
	public class MoneyWorkbenchUpgradesData : CompositeData
	{
		[CompilerGenerated]
		private readonly ReferenceMapData<MoneyWorkbenchSpeedupUpgradeSlotDescription, IPrimitiveData<MoneyWorkbenchSpeedupUpgradeDescription>> _003CSpeedupSlots_003Ek__BackingField;

		public ReferenceMapData<MoneyWorkbenchSpeedupUpgradeSlotDescription, IPrimitiveData<MoneyWorkbenchSpeedupUpgradeDescription>> SpeedupSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CSpeedupSlots_003Ek__BackingField;
			}
		}
	}
}
