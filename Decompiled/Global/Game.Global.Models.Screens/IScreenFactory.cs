using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Shared.Models.Screens;

namespace Game.Global.Models.Screens;

public interface IScreenFactory
{
	Dictionary<IScreenModel, System.Func<(IUpdater, IRegisterDisposable)>>.KeyCollection Models { get; }

	(IUpdater, IRegisterDisposable) Generate(IScreenModel model);

	bool Contains(IScreenModel key);
}
