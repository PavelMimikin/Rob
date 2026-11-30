using System;
using System.Runtime.CompilerServices;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Inputs;
using Game.Common;
using Game.Global;
using Game.Global.Clan;
using Game.Realm.ConquestSector.Model;
using Game.Realm.ConquestSector.View;
using Game.Shared.Models;
using Inputs;
using Network.Connections;

namespace Game.Realm.ConquestSector.Updater
{
	public class ConquestSectorDialogInputHandler : IInputHandler
	{
		private readonly ConquestSectorDialogModel _model;

		private readonly ConquestSectorDialogView _view;

		private readonly ClanLocalization _clanLocalization;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _soundModel;

		private readonly IUpdater _clanBetClickUpdater;

		[CompilerGenerated]
		private readonly ValueTuple<InputMask, IUpdater>[] _003CHandlers_003Ek__BackingField;

		public ValueTuple<InputMask, IUpdater>[] Handlers
		{
			[CompilerGenerated]
			get
			{
				return _003CHandlers_003Ek__BackingField;
			}
		}

		public InputHandlerPriority Priority
		{
			get
			{
				return InputHandlerPriority.Common;
			}
		}

		public ConquestSectorDialogInputHandler(ConquestSectorDialogModel model, GlobalModel globalModel, IRoomConnections roomConnections, ConquestSectorDialogView view, InputActions inputActions, GlobalScreenContent globalScreenContent, PointerButtonDelayInputUpdater.TriggerMode scheduleTooltipTriggerMode, UpdaterPool updaterPool, IRegisterDisposable disposable)
		{
		}

		private void OnConquestClick()
		{
		}

		private void CloseDialog()
		{
		}
	}
}
