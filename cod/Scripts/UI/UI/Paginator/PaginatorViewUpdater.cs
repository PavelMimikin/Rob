using Core.Updater;

namespace UI.Paginator
{
	public class PaginatorViewUpdater : IUpdater
	{
		private readonly IPaginatorModel _model;

		private readonly PaginatorView _view;

		private int _totalPages;

		private int _currentPageIndex;

		public PaginatorViewUpdater(IPaginatorModel model, PaginatorView view)
		{
		}

		public void Update()
		{
		}
	}
}
