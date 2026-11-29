namespace Tripolygon.UModeler.Models;

public class ItemReleasedEventArgs<T> : ItemEventArgs<T>
{
	public bool IsDestroyed { get; }

	public ItemReleasedEventArgs(T item, bool isDestroyed)
		: base(default(T))
	{
	}
}
