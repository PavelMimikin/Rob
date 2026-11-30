using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Core.Updater;
using Game.Global.Models.Screens;
using Game.Shared.Models.Screens;

namespace Game.Screens
{
	public class ScreensUpdater : IUpdater
	{
		private readonly FactoriesModel _model;

		private readonly ScreensModel _screensModel;

		[TupleElementNames(new string[] { "Updater", "Disposable" })]
		private readonly Dictionary<IScreenModel, ValueTuple<IUpdater, IDisposable>> _disposeModels;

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
}
