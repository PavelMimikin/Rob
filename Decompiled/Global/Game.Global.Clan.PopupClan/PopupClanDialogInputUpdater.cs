using Core.Updater;
using Game.Common;
using Inputs;
using Models.Models.Coins;
using UnityEngine.Localization;

namespace Game.Global.Clan.PopupClan;

public class PopupClanDialogInputUpdater : IInputHandler
{
	private readonly LocalizedString _needBankAccountNotify;

	private readonly PopupClanDialogModel _dialogModel;

	private readonly GlobalModel _globalModel;

	private readonly CoinsAccessModel _coinsAccessModel;

	public (InputMask, IUpdater)[] Handlers { get; }

	public InputHandlerPriority Priority => InputHandlerPriority.Common;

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
