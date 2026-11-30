using Framework.Replication.Data.Primitive;

namespace Models.Models.VehicleSleep
{
	public class VehicleSleepModel
	{
		private readonly IPrimitiveData<int> _sleepCounter;

		public int Counter
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public VehicleSleepModel(IPrimitiveData<int> sleepCounter)
		{
		}
	}
}
