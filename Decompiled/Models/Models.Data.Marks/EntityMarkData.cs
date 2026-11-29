using Framework.Replication.Data.Primitive;

namespace Models.Data.Marks;

public class EntityMarkData : MarkData
{
	public IPrimitiveData<int> Reference { get; }
}
