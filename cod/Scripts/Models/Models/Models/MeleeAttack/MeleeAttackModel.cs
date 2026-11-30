using Framework.Replication.Data.Primitive;

namespace Models.Models.MeleeAttack
{
	public class MeleeAttackModel
	{
		private readonly IPrimitiveData<long> _hitTs;

		private readonly IPrimitiveData<byte> _surfaceHit;

		public long HitTs
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public byte SurfaceHit
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public long EndTs
		{
			get
			{
				return 0L;
			}
		}

		public bool IsActive
		{
			get
			{
				return false;
			}
		}

		public MeleeAttackModel(IPrimitiveData<long> hitTs, IPrimitiveData<byte> surfaceHit)
		{
		}
	}
}
