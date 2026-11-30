using System.Runtime.CompilerServices;
using Framework.Replication.EnumItem;

namespace Framework.Replication.Enum
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1 })]
	public class Enum<T> : ReadOnlyEnum<T> where T : class, IEnumItem
	{
		public void Add(T item)
		{
		}
	}
}
