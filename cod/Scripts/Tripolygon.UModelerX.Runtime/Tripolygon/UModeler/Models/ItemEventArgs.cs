using System.Runtime.CompilerServices;

namespace Tripolygon.UModeler.Models
{
	public class ItemEventArgs<T>
	{
		[CompilerGenerated]
		private readonly T _003CItem_003Ek__BackingField;

		public T Item
		{
			[CompilerGenerated]
			get
			{
				return _003CItem_003Ek__BackingField;
			}
		}

		public ItemEventArgs(T item)
		{
		}
	}
}
