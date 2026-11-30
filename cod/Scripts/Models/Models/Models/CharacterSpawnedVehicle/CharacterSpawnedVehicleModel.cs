using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.References.Car;
using Models.References.Helicopter;

namespace Models.Models.CharacterSpawnedVehicle
{
	public class CharacterSpawnedVehicleModel
	{
		private readonly IPrimitiveData<CarDescription> _car;

		private readonly IPrimitiveData<HelicopterDescription> _helicopter;

		private readonly IPrimitiveData<bool> _isRented;

		public bool IsRented
		{
			get
			{
				return false;
			}
		}

		public CharacterSpawnedVehicleModel(CharacterSpawnedVehicleData data)
		{
		}

		public bool HasSpawnedVehicle()
		{
			return false;
		}

		public bool TryGetSpawnedCar(out CarDescription car)
		{
			car = null;
			return false;
		}

		public bool TryGetSpawnedHelicopter(out HelicopterDescription helicopter)
		{
			helicopter = null;
			return false;
		}

		public void SetSpawnedVehicle(CarDescription car, HelicopterDescription helicopter, bool isRented)
		{
		}

		public void SetSpawnedCar(CarDescription car, bool isRented)
		{
		}

		public void SetSpawnedHelicopter(HelicopterDescription helicopter, bool isRented)
		{
		}

		public void UnsetSpawnedVehicle()
		{
		}
	}
}
