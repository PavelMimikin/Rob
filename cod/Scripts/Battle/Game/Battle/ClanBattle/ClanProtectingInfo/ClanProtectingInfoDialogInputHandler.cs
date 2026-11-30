using System;
using System.Runtime.CompilerServices;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Inputs;
using Game.Common;
using Game.Global;
using Inputs;
using Network.Connections;

namespace Game.Battle.ClanBattle.ClanProtectingInfo
{
	public class ClanProtectingInfoDialogInputHandler : IInputHandler
	{
		private readonly ClanProtectingInfoDialogModel _dialogModel;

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

		public ClanProtectingInfoDialogInputHandler(ClanProtectingInfoDialogModel dialogModel, GlobalModel globalModel, InputActions inputActions, ClanProtectingInfoDialogView dialogView, IRoomConnections roomConnections, GlobalScreenContent globalScreenContent, PointerButtonDelayInputUpdater.TriggerMode scheduleTooltipTriggerMode, UpdaterPool updaterPool, IRegisterDisposable disposable)
		{
		}

		private void CloseDialog()
		{
		}
	}
}
