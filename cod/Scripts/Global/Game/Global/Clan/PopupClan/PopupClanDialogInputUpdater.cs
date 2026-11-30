using System;
using System.Runtime.CompilerServices;
using Core.Updater;
using Game.Common;
using Inputs;
using Models.Models.Coins;
using UnityEngine.Localization;

namespace Game.Global.Clan.PopupClan
{
	public class PopupClanDialogInputUpdater : IInputHandler
	{
		private readonly LocalizedString _needBankAccountNotify;

		private readonly PopupClanDialogModel _dialogModel;

		private readonly GlobalModel _globalModel;

		private readonly CoinsAccessModel _coinsAccessModel;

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

		public PopupClanDialogInputUpdater(PopupClanDialogView dialogView, InputActions inputActions, PopupClanDialogModel dialogModel, GlobalModel globalModel, GlobalScreenContent globalScreenContent, CoinsAccessModel coinsAccessModel)
		{
		}

		private void OnJoin()
		{
		}

		private void OnCreate()
		{
		}

		private void OnClose()
		{
		}
	}
}
