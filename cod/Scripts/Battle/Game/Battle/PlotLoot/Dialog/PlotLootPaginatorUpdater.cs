using System.Collections.Generic;
using Content;
using Content.Disposable;
using Core.Pool;
using Core.Updater;
using Game.Shared.Models;
using UI.Paginator;

namespace Game.Battle.PlotLoot.Dialog
{
	public class PlotLootPaginatorUpdater : UpdaterPoolItem, IUpdater
	{
		private PlotLootDialogModel _model;

		private GlobalUISoundModel _uiSoundModel;

		private PaginatorView _view;

		private IComponentInstantiateContent<PageIndicatorView> _pageIndicatorInstantiateContent;

		private int _currentTab;

		private int _totalPages;

		private int _currentPage;

		private readonly List<IDisposableContent<PageIndicatorView>> _additionalIndicatorViews;

		public PlotLootPaginatorUpdater Init(PlotLootDialogModel model, GlobalUISoundModel uiSoundModel, PaginatorView view, IComponentInstantiateContent<PageIndicatorView> pageIndicatorInstantiateContent)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void SelectPage(int currentPage, int totalPages, List<int> filledPages)
		{
		}

		private void TryCreateAdditionalIndicators(int totalPages)
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
