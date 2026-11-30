using Framework.Replication.Data.Primitive;

namespace Models.Models.Surrender
{
	public class SurrenderStateModel
	{
		private readonly IPrimitiveData<long> _ts;

		public bool IsActive
		{
			get
			{
				return false;
			}
		}

		public long Ts
		{
			get
			{
				return 0L;
			}
		}

		public SurrenderStateModel(IPrimitiveData<long> ts)
		{
		}

		public SurrenderState GetState(long now)
		{
			return SurrenderState.Entering;
		}

		public void Start(long now)
		{
		}

		public void Stop(long now)
		{
		}

		public void Clear()
		{
		}
	}
}
