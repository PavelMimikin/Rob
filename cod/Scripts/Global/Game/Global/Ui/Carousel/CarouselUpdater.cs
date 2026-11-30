using System.Collections.Generic;
using Content;
using Content.Disposable;
using Core;
using Core.Updater;
using UI.Paginator;

namespace Game.Global.UI.Carousel
{
	public class CarouselUpdater<T> : IUpdater where T : class, ICarouselItem
	{
		private readonly CarouselModel<T> _model;

		private readonly CarouselView _view;

		private readonly CarouselDurations _durations;

		private readonly IComponentInstantiateContent<PageIndicatorView> _pageIndicatorContent;

		private readonly List<IDisposableContent<PageIndicatorView>> _pageIndicators;

		private T _shownItem;

		private float _showTime;

		private float _switchProgress;

		public CarouselUpdater(CarouselModel<T> model, CarouselView view, CarouselDurations durations, IComponentInstantiateContent<PageIndicatorView> pageIndicatorContent, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private void Show(T item)
		{
		}

		private void SyncPageIndicators()
		{
		}
	}
}
