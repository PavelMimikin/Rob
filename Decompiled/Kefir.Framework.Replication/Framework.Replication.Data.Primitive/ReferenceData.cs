using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Framework.Replication.PrimitiveSerializer;

namespace Framework.Replication.Data.Primitive;

public class ReferenceData<T> : NullablePrimitiveData<T> where T : class, IEnumItem
{
	public ReferenceData(IEnum<T> @enum)
		: base((IPrimitiveSerializer<T>)null)
	{
	}
}
