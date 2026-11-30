using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.CargoChargeWorkbench;

namespace Models.Data.Settlement.CargoChargeWorkbench
{
	public class CargoChargeWorkbenchUpgradesData : CompositeData
	{
		[CompilerGenerated]
		private readonly ReferenceMapData<CargoChargeWorkbenchSpeedupUpgradeSlotDescription, IPrimitiveData<CargoChargeWorkbenchSpeedupUpgradeDescription>> _003CSpeedup_003Ek__BackingField;

		public ReferenceMapData<CargoChargeWorkbenchSpeedupUpgradeSlotDescription, IPrimitiveData<CargoChargeWorkbenchSpeedupUpgradeDescription>> Speedup
		{
			[CompilerGenerated]
			get
			{
				return _003CSpeedup_003Ek__BackingField;
			}
		}
	}
}
