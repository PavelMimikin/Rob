using System.Runtime.CompilerServices;
using Framework.Replication.Data.Primitive;
using Models.Models.Request;

namespace Models.Models.BreakeColliderModel
{
	public class BreakColliderModel
	{
		private readonly IPrimitiveData<long> _hitTs;

		[CompilerGenerated]
		private readonly RequestModel<int> _003CRequest_003Ek__BackingField;

		public RequestModel<int> Request
		{
			[CompilerGenerated]
			get
			{
				return _003CRequest_003Ek__BackingField;
			}
		}

		public int EntityId { get; private set; }

		public bool IsActive
		{
			get
			{
				return false;
			}
		}

		public long HitTs
		{
			get
			{
				return 0L;
			}
		}

		public long CooldownEndTs
		{
			get
			{
				return 0L;
			}
		}

		public BreakColliderModel(IPrimitiveData<long> hitTs)
		{
		}

		public void Start(long now, int colliderEntityId)
		{
		}

		public void Stop()
		{
		}
	}
}
