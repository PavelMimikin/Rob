using Framework.Replication.Data.Primitive;

namespace Models.Models.Turning
{
	public class TurningModel
	{
		private readonly IPrimitiveData<long> _turningStartTs;

		private readonly IPrimitiveData<bool> _turningToLeftSide;

		private readonly IPrimitiveData<float> _turningOriginYaw;

		public bool InProcessState
		{
			get
			{
				return false;
			}
		}

		public long StartTs
		{
			get
			{
				return 0L;
			}
		}

		public bool IsLeftSide
		{
			get
			{
				return false;
			}
		}

		public float OriginYaw
		{
			get
			{
				return 0f;
			}
		}

		public TurningModel(IPrimitiveData<long> turningStartTs, IPrimitiveData<bool> turningToLeftSide, IPrimitiveData<float> turningOriginYaw)
		{
		}

		public bool InProcess(long now, long duration)
		{
			return false;
		}

		public void Start(long now, bool isLeftSide, float originYaw)
		{
		}

		public void SetYaw(float originYaw)
		{
		}

		public void Stop()
		{
		}

		private void Set(long now, bool isLeftSide, float originYaw)
		{
		}
	}
}
