using Framework.Replication.Data.Primitive;

namespace Models.Models.Surrender
{
	public class SurrenderModel
	{
		private readonly SurrenderStateModel _surrenderStateModel;

		private readonly IPrimitiveData<long> _cooldownTs;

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

		public long CooldownTs
		{
			get
			{
				return 0L;
			}
		}

		public SurrenderModel(SurrenderStateModel surrenderStateModel, IPrimitiveData<long> cooldownTs)
		{
		}

		public SurrenderState GetState(long now)
		{
			return SurrenderState.Entering;
		}

		public bool IsOnCooldown(long now)
		{
			return false;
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
