using Framework.Replication.EnumItem;
using Models.Models.PrimitiveModel;

namespace Core
{
	public class EnumValue<T> : IPrimitiveModel<T> where T : EnumItem
	{
		public T Value { get; set; }
	}
}
