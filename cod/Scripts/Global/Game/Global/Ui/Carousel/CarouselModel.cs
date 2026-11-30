using System.Collections.Generic;

namespace Game.Global.UI.Carousel
{
	public class CarouselModel<T> where T : class, ICarouselItem
	{
		private readonly List<T> _items;

		public IReadOnlyList<T> Items
		{
			get
			{
				return null;
			}
		}

		public int Index { get; private set; }

		public T Current
		{
			get
			{
				return null;
			}
		}

		public T Next
		{
			get
			{
				return null;
			}
		}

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
}
