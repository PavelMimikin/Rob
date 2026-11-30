using Framework.Replication.Data.Primitive;

namespace Models.Models.CarParking
{
	public class CarParkingModel
	{
		private readonly IPrimitiveData<long> _parkingOverTs;

		public long ParkingOverTs
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public CarParkingModel(IPrimitiveData<long> parkingOverTs)
		{
		}
	}
}
