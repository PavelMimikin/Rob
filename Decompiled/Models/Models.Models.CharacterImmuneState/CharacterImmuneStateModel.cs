using Framework.Replication.Data.Primitive;

namespace Models.Models.CharacterImmuneState;

public class CharacterImmuneStateModel
{
	private readonly IPrimitiveData<long> _endTs;

	public bool IsActive => false;

	public long EndTs => 0L;

	public CharacterImmuneStateModel(IPrimitiveData<long> endTs)
	{
	}

	public void Set(long endTs)
	{
	}

	public void Clear()
	{
	}
}
