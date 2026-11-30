using System.Runtime.CompilerServices;
using Framework.Replication.Data.Primitive;
using Models.Models.PrimitiveModel;
using Models.References.Cargo;
using Models.References.CargoProductionWorkbench;

namespace Models.Models.CargoProductionWorkbenchResultCargoSlot
{
	public class CargoProductionWorkbenchResultCargoSlotModel
	{
		[CompilerGenerated]
		private readonly CargoProductionWorkbenchResultCargoSlotDescription _003CSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<CargoDescription> _003CCargo_003Ek__BackingField;

		public CargoProductionWorkbenchResultCargoSlotDescription Slot
		{
			[CompilerGenerated]
			get
			{
				return _003CSlot_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<CargoDescription> Cargo
		{
			[CompilerGenerated]
			get
			{
				return _003CCargo_003Ek__BackingField;
			}
		}

		public CargoProductionWorkbenchResultCargoSlotModel(CargoProductionWorkbenchResultCargoSlotDescription slot, IPrimitiveData<CargoDescription> data)
		{
		}
	}
}
