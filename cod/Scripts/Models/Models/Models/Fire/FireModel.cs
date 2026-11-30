using Framework.Replication.Data.Primitive;

namespace Models.Models.Fire
{
	public class FireModel
	{
		private readonly IPrimitiveData<bool> _isFiring;

		private readonly IPrimitiveData<long> _shotEndTs;

		public bool IsInProcess
		{
			get
			{
				return false;
			}
		}

		public long ShotEndTs
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public int ShotTimeOffset { get; set; }

		public int ShotSimulatedTimeOffset { get; set; }

		public FireModel(IPrimitiveData<bool> isFiring, IPrimitiveData<long> shotEndTs)
		{
		}

		public void Start()
		{
		}

		public void Stop()
		{
		}
	}
}
