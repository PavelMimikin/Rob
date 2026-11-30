using Framework.Replication.Data.Primitive;
using Models.References.Vehicle.Water;

namespace Models.Models.VehicleWater
{
	public class VehicleWaterModel
	{
		private readonly IPrimitiveData<bool> _isDrowned;

		private readonly IPrimitiveData<VehicleWaterStateDescription> _state;

		public bool IsDrowned
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public VehicleWaterStateDescription State
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public VehicleWaterModel(IPrimitiveData<bool> isDrowned, IPrimitiveData<VehicleWaterStateDescription> state)
		{
		}

		public void Clear()
		{
		}
	}
}
