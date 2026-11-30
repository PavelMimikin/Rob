using Framework.Replication.Data;

namespace Models.Replication.EntityDataBuilder
{
	public interface IEntityDataBuilder
	{
		IData Build(int id);
	}
}
