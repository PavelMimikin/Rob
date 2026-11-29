using System;
using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Shared.Models.Screens;

namespace Game.Global.Models.Screens;

public class ScreenFactory : IScreenFactory
{
	protected readonly Dictionary<IScreenModel, Func<(IUpdater, IRegisterDisposable)>> _dialogFactory;

	Dictionary<IScreenModel, Func<(IUpdater, IRegisterDisposable)>>.KeyCollection IScreenFactory.Models => null;

	protected void Add(IScreenModel model, Func<(IUpdater, IRegisterDisposable)> action)
	{
	}

	(IUpdater, IRegisterDisposable) IScreenFactory.Generate(IScreenModel model)
	{
		return default;
	}

	public bool Contains(IScreenModel key)
	{
		return false;
	}
}
