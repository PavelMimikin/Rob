using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Global.Inputs;
using Game.Global.Localization;
using Game.Global.ModalDialog;
using Game.Global.Settings;
using Game.Global.Settings.VoiceChat;
using Game.Shared.Models;
using UI;
using UnityEngine.InputSystem;

namespace Game.Global.SettingsDialog
{
	public class KeyboardInputControlBinderUpdater : UpdaterPoolItem, IUpdater
	{
		private const string _isHoldPrefix = "Hold ";

		private const int _bindingState = 1;

		private const int _bindedState = 0;

		private const int _checkAllBindingGroup = -1;

		private readonly Dictionary<string, string> _cacheHumanReadableBindingName;

		private readonly List<IUpdater> _updaters;

		private readonly HashSet<ControlActionBinderView> _emptyActions;

		private readonly List<InputActionBinderData> _inputActionBinders;

		private readonly List<InputActionBindingPair> _inputActionBindingPairs;

		[TupleElementNames(new string[] { "action", "binderIndex", "subAction", "subActionBinderIndex" })]
		private readonly Dictionary<ValueTuple<InputAction, int>, ValueTuple<InputAction, int>> _relatedActions;

		private ControlBinderPanelView _controlBinderPanelView;

		private ModalDialogModel _modalDialogModel;

		private GameSetting _gameSetting;

		private GlobalLocalizationKeys _globalLocalizationKeys;

		private IRegisterDisposable _disposable;

		private UpdaterPool _updaterPool;

		private InputActionBinder _inputActionBinder;

		private InputControl _cancelRebindControl;

		private Text<string> _cancelRebindDescription;

		private InputActions.BattleActions _battleActions;

		private InputActions.CharacterControlActions _characterControlActions;

		private Text<string> _matchingActionFoundDialogDescription;

		private bool _isBindingNow;

		private float _dirtyChangeTs;

		private InputActionBinderData _bindingParams;

		private ModalDialogData _openedDialogData;

		private string _bindingOldOverrideValue;

		private readonly List<InputActionBinderData> _needChangeParams;

		private readonly Action _updateAllInputTextValue;

		public KeyboardInputControlBinderUpdater Init(ControlBinderPanelView controlBinderPanelView, ModalDialogModel modalDialogModel, InputsEnabledModel inputsEnabledModel, InputActions inputActions, GameSetting gameSetting, GlobalLocalizationKeys globalLocalizationKeys, GlobalUISoundModel soundModel, UpdaterPool updaterPool, IRegisterDisposable disposable)
		{
			return null;
		}

		public void AddVoiceChatBinding(ControlActionBinderView voiceChatBinding, IChangeBufferValue<VoiceChatMode> voiceChatMode)
		{
		}

		protected override void Dispose()
		{
		}

		private void CancelOpenedDialog()
		{
		}

		private void UpdateAllInputTextValue()
		{
		}

		private void CheckWarningActions()
		{
		}

		private void UpdateInputText(ControlActionBinderButton view, InputAction valueAction, int valueBinderIndex, bool isHold)
		{
		}

		private string GetHumanReadableBindingName(bool isEmptyAction, InputBinding binder)
		{
			return null;
		}

		protected override void OnUpdate()
		{
		}

		private void OnCompleteRebindingAction(bool complete)
		{
		}

		private void FindRelativeActions(InputAction bindingParamsAction, int bindingParamsBinderIndex)
		{
		}

		private bool FindMatchingKeyBindings(InputAction valueAction, int valueBinderIndex)
		{
			return false;
		}

		private void ConfirmDialogAction()
		{
		}

		private void CancelDialogAction()
		{
		}

		private void InitInputActionBindingPairs()
		{
		}

		private void InitInputActionBinders()
		{
		}

		private void InitRelatedActions()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
