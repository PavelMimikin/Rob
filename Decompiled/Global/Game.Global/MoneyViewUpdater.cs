using System;
using System.Collections.Generic;
using Content;
using Content.Disposable;
using Core;
using Core.Updater;
using Game.Global.UI;
using Game.Global.Ui;

namespace Game.Global;

public class MoneyViewUpdater : IStoppedUpdater
{
	private readonly struct FlyingPopup(IDisposableContent<ResourcePopupView> content, int delta)
	{
		public readonly IDisposableContent<ResourcePopupView> Content = null;

		public readonly int Delta = 0;
	}

	private readonly Func<(int value, int? popup)> _getValue;

	private readonly MoneyView _view;

	private readonly Currency _currency;

	private readonly IComponentInstantiateContent<ResourcePopupView> _popupContent;

	private readonly List<FlyingPopup> _popups;

	private bool _wasStarted;

	private int _wasValue;

	private int _flyingAmount;

	public MoneyViewUpdater(Func<(int value, int? popup)> getValue, MoneyView view, Currency currency, IComponentInstantiateContent<ResourcePopupView> popupContent, IRegisterDisposable registerDisposable)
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
