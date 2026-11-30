using System.Collections.Generic;
using Content;
using Content.Disposable;
using Core.Pool;
using Core.Updater;
using Game.Global.UI;
using Game.Global.Ui;
using Models.Models.Coins;
using UI;
using UnityEngine;

namespace Game.Battle.Entities.Plot.Dialog
{
	public class MoneyLaunderingCleanCashUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly HashSet<IDisposableContent<ResourcePopupView>> _contents;

		private readonly List<IDisposableContent<ResourcePopupView>> _removed;

		private MoneyView _view;

		private CoinsModel _coinsModel;

		private RectTransform _parent;

		private IComponentInstantiateContent<ResourcePopupView> _popupContent;

		private bool _wasInit;

		private int _currentValue;

		public MoneyLaunderingCleanCashUpdater Init(CoinsModel coinsModel, MoneyView view, IComponentInstantiateContent<ResourcePopupView> popupContent)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void Play(Money money)
		{
		}

		private void UpdatePopups()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
