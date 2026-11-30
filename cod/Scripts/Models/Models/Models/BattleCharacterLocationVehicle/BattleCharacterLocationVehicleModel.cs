using Framework.Replication.Data.Primitive;
using Models.References.Vehicle;

namespace Models.Models.BattleCharacterLocationVehicle
{
	public class BattleCharacterLocationVehicleModel
	{
		private readonly IPrimitiveData<VehicleTypeDescription> _vehicleType;

		public bool HasVehicle
		{
			get
			{
				return false;
			}
		}

		public VehicleTypeDescription VehicleType
		{
			get
			{
				return null;
			}
		}

		public BattleCharacterLocationVehicleModel(IPrimitiveData<VehicleTypeDescription> vehicleType)
		{
		}

		public void Set(VehicleTypeDescription vehicleType)
		{
		}

		public void Unset()
		{
		}
	}
}
