using System.Runtime.CompilerServices;
using Models.Data;
using Models.Models.PrimitiveModel;
using Models.References.Vehicle.Trunk;

namespace Models.Models.CargoInventory
{
	public class CarCargoInventoryModel : CargoInventoryModel
	{
		private readonly int _startSlotsCount;

		private readonly IPrimitiveModel<int> _additionalSlotsCount;

		[CompilerGenerated]
		private readonly int _003CMaxSlotsCount_003Ek__BackingField;

		public override int MaxSlotsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxSlotsCount_003Ek__BackingField;
			}
		}

		public override int SlotsCount
		{
			get
			{
				return 0;
			}
		}

		public CarCargoInventoryModel(CargoInventoryData data, VehicleTrunkInventorySettingsDescription trunkSettings, IPrimitiveModel<int> additionalSlotsCount)
			: base(null)
		{
		}
	}
}
