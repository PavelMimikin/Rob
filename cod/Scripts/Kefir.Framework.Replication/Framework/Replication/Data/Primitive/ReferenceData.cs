using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Framework.Replication.PrimitiveSerializer;

namespace Framework.Replication.Data.Primitive
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1 })]
	public class ReferenceData<T> : NullablePrimitiveData<T> where T : class, IEnumItem
	{
		public ReferenceData(IEnum<T> @enum)
			: base((IPrimitiveSerializer<T>)null)
		{
		}
	}
}
