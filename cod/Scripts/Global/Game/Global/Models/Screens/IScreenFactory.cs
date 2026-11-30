using System;
using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Shared.Models.Screens;

namespace Game.Global.Models.Screens
{
	public interface IScreenFactory
	{
		Dictionary<IScreenModel, Func<ValueTuple<IUpdater, IRegisterDisposable>>>.KeyCollection Models { get; }

		ValueTuple<IUpdater, IRegisterDisposable> Generate(IScreenModel model);

		bool Contains(IScreenModel key);
	}
}
