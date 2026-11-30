using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.CargoProductionWorkbench;

namespace Models.Data.Settlement.CargoProductionWorkbench
{
	public class CargoProductionWorkbenchUpgradesData : CompositeData
	{
		[CompilerGenerated]
		private readonly ReferenceMapData<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription, IPrimitiveData<CargoProductionWorkbenchResultWeightsUpgradeDescription>> _003CResultWeights_003Ek__BackingField;

		public ReferenceMapData<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription, IPrimitiveData<CargoProductionWorkbenchResultWeightsUpgradeDescription>> ResultWeights
		{
			[CompilerGenerated]
			get
			{
				return _003CResultWeights_003Ek__BackingField;
			}
		}
	}
}
