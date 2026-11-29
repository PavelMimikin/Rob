using System;
using System.Collections.Generic;
using Core.Updater;
using Game.Global.Models.Screens;
using Game.Shared.Models.Screens;

namespace Game.Screens;

public class ScreensUpdater : IUpdater
{
	private readonly FactoriesModel _model;

	private readonly ScreensModel _screensModel;

	private readonly Dictionary<IScreenModel, (IUpdater Updater, IDisposable Disposable)> _disposeModels;

	public ScreensUpdater(FactoriesModel model, ScreensModel screensModel)
	{
	}

	public void Update()
	{
	}

	private void ApplyIntentions()
	{
	}

	private void OpenScreen(IScreenFactory factory, IScreenModel model)
	{
	}

	private void CloseScreen(IScreenModel model)
	{
	}
}
