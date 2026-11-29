using AK.Wwise;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Global.Clan.ClanSettings;
using Game.Global.ModalDialog;
using Inputs;
using UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.MainMenu;

public class MainMenuInputActionUpdater : IInputHandler
{
	private readonly ModalDialogModel _modalDialogModel;

	private readonly GlobalScreenContent _globalScreenContent;

	private readonly PlayerInput _playerInput;

	private readonly Event _mainClick;

	private readonly GameObject _objectEventView;

	private readonly DropdownView _dropdown;

	private readonly CompositeButtonView _findCityButtonView;

	private readonly InputFieldWithErrorView _textFieldCoinsViewWithError;

	private readonly EndGameModel _endGameModel;

	public (InputMask, IUpdater)[] Handlers { get; }

	public InputHandlerPriority Priority => InputHandlerPriority.Common;

	public MainMenuInputActionUpdater(GlobalModel globalModel, MainMenuModalDialogFactory mainMenuModalDialogFactory, InputActions inputActions, GameObject objectEventView, MainMenuScreenContent mainMenuContent, GlobalScreenContent globalScreenContent)
	{
	}
}
