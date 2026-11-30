using System.Runtime.CompilerServices;

namespace Tripolygon.UModeler.Models
{
	public class ItemReleasedEventArgs<T> : ItemEventArgs<T>
	{
		[CompilerGenerated]
		private readonly bool _003CIsDestroyed_003Ek__BackingField;

		public bool IsDestroyed
		{
			[CompilerGenerated]
			get
			{
				return _003CIsDestroyed_003Ek__BackingField;
			}
		}

		public ItemReleasedEventArgs(T item, bool isDestroyed)
			: base(default(T))
		{
		}
	}
}
