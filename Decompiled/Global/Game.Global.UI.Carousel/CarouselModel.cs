using System.Collections.Generic;

namespace Game.Global.UI.Carousel;

public class CarouselModel<T> where T : class, ICarouselItem
{
	private readonly List<T> _items;

	public IReadOnlyList<T> Items => null;

	public int Index { get; private set; }

	public T Current => null;

	public T Next => null;

	public void Add(T item)
	{
	}

	public void Remove(T item)
	{
	}

	public void SelectNext()
	{
	}
}
