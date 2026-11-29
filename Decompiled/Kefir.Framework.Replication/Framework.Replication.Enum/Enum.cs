using Framework.Replication.EnumItem;

namespace Framework.Replication.Enum;

public class Enum<T> : ReadOnlyEnum<T> where T : class, IEnumItem
{
	public void Add(T item)
	{
	}
}
