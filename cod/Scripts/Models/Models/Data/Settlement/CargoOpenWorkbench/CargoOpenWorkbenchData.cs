using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.CargoOpenWorkbench;

namespace Models.Data.Settlement.CargoOpenWorkbench
{
	public class CargoOpenWorkbenchData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<CargoOpenWorkbenchDescription> _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<CargoOpenWorkbenchSlotDescription, CargoOpenWorkbenchSlotPublicData> _003CSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoOpenWorkbenchUpgradesData _003CUpgradesData_003Ek__BackingField;

		public IPrimitiveData<CargoOpenWorkbenchDescription> Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public ReferenceMapData<CargoOpenWorkbenchSlotDescription, CargoOpenWorkbenchSlotPublicData> Slots
		{
			[CompilerGenerated]
			get
			{
				return _003CSlots_003Ek__BackingField;
			}
		}

		public CargoOpenWorkbenchUpgradesData UpgradesData
		{
			[CompilerGenerated]
			get
			{
				return _003CUpgradesData_003Ek__BackingField;
			}
		}

		public CargoOpenWorkbenchData()
		{
		}

		public CargoOpenWorkbenchData(CargoOpenWorkbenchDatabaseData cargoOpenWorkbenchDatabaseData)
		{
		}
	}
}
