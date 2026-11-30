using Core;
using Core.Updater;
using Game.Global;
using Game.Global.Checkers;
using UnityEngine;

namespace Game.Battle.Ui
{
	public class RaiseBuffCanvasSortOrderWhileClickableDialogIsOpenedUpdater : IUpdater
	{
		private const int _decreaseSortingOrderOffset = 2;

		private readonly Canvas _canvas;

		private readonly ScreenOpenChecker _screenChecker;

		private readonly int _raisedSortingOrder;

		public RaiseBuffCanvasSortOrderWhileClickableDialogIsOpenedUpdater(Canvas canvas, GlobalModel globalModel, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private void SetRaised(bool isRaised)
		{
		}
	}
}
