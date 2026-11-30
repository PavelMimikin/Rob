using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Content;
using Content.Disposable;
using Core;
using Core.Updater;
using Game.Global.UI;
using Game.Global.Ui;

namespace Game.Global
{
	public class MoneyViewUpdater : IStoppedUpdater
	{
		[IsReadOnly]
		private struct FlyingPopup
		{
			public readonly IDisposableContent<ResourcePopupView> Content;

			public readonly int Delta;

			public FlyingPopup(IDisposableContent<ResourcePopupView> content, int delta)
			{
				Content = null;
				Delta = 0;
			}
		}

		[TupleElementNames(new string[] { "value", "popup" })]
		private readonly Func<ValueTuple<int, int?>> _getValue;

		private readonly MoneyView _view;

		private readonly Currency _currency;

		private readonly IComponentInstantiateContent<ResourcePopupView> _popupContent;

		private readonly List<FlyingPopup> _popups;

		private bool _wasStarted;

		private int _wasValue;

		private int _flyingAmount;

		public MoneyViewUpdater([TupleElementNames(new string[] { "value", "popup" })] Func<ValueTuple<int, int?>> getValue, MoneyView view, Currency currency, IComponentInstantiateContent<ResourcePopupView> popupContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		public void Stop()
		{
		}

		private void PlayPopup(int delta)
		{
		}

		private void ReleaseFinishedPopups()
		{
		}
	}
}
