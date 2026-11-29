using Framework.Replication.Data.Primitive;
using Models.Data.Marks;
using Models.References;

namespace Models.Models.MarkModel;

public class EntityMarkModel : IMarkModel
{
	private readonly IPrimitiveData<int> _entityId;

	private readonly IPrimitiveData<long> _ts;

	public MarkDescription Description { get; }

	public int EntityId => 0;

	public long Ts => 0L;

	public bool IsActive => false;

	public EntityMarkModel(MarkDescription description, EntityMarkData data)
	{
	}

	public void Set(int entityId, long ts)
	{
	}

	public void Clear()
	{
	}
}
