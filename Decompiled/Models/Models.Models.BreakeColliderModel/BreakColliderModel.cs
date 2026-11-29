using Framework.Replication.Data.Primitive;
using Models.Models.Request;

namespace Models.Models.BreakeColliderModel;

public class BreakColliderModel
{
	private readonly IPrimitiveData<long> _hitTs;

	public RequestModel<int> Request { get; }

	public int EntityId { get; private set; }

	public bool IsActive => false;

	public long HitTs => 0L;

	public long CooldownEndTs => 0L;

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
