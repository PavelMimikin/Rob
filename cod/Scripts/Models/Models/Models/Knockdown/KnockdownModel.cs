using Framework.Replication.Data.Primitive;

namespace Models.Models.Knockdown
{
	public class KnockdownModel
	{
		private readonly IPrimitiveData<long> _endTs;

		private readonly IPrimitiveData<bool> _isKnockedForward;

		public bool IsActive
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

		public long EnterStateEndTs
		{
			get
			{
				return 0L;
			}
		}

		public long IdleStateEndTs
		{
			get
			{
				return 0L;
			}
		}

		public long EndTs
		{
			get
			{
				return 0L;
			}
		}

		public bool IsKnockedForward
		{
			get
			{
				return false;
			}
		}

		public KnockdownModel(IPrimitiveData<long> endTs, IPrimitiveData<bool> isKnockedForward)
		{
		}

		public bool IsEnterState(long now)
		{
			return false;
		}

		public bool IsIdleState(long now)
		{
			return false;
		}

		public bool IsLeaveState(long now)
		{
			return false;
		}

		public void Start(long now, bool isKnockedForward)
		{
		}

		public void Stop()
		{
		}
	}
}
