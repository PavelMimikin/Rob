using System;
using Content.ContentWrappers;
using Core;
using Core.Updater;
using Game.Common;
using Game.Global.Models.Screens;
using Game.Global.UI;
using Inputs;

namespace Game.Global
{
	public class GlobalScreenFactory : ScreenFactory
	{
		private readonly GlobalModel _globalModel;

		private readonly BuiltInScreenContent _builtInScreenContent;

		private readonly NotInstantiateLoadedContent<GlobalScreenContent> _globalScreenContent;

		private readonly UiContainersView _uiContainersView;

		private readonly InputHandlersManager _inputHandlersManager;

		public GlobalScreenFactory(GlobalModel globalModel, BuiltInScreenContent builtInScreenContent, NotInstantiateLoadedContent<GlobalScreenContent> globalScreenContent, UiContainersView uiContainersView, InputHandlersManager inputHandlersManager)
		{
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateServerShutdownNotificationDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		private ValueTuple<IUpdater, IRegisterDisposable> CreateProcessingDialog()
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}
	}
}
