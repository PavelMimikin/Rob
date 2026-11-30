using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.EntityModel.Player;
using Game.Common;
using Game.Global;
using Game.Global.Localization;
using Game.Global.Party;
using Game.Global.PlayerPrefsFile;
using Game.Global.UI;
using Game.Shared.Models;
using Inputs;
using Models.Models.InteractRaycast;
using Models.References.Cop;
using Network.Connection;

namespace Game.Battle.Entities.Building
{
	public class CopEquipDialogInputHandler : IInputHandler
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CResolveBecomeCop_003Ed__22 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public CopEquipDialogInputHandler _003C_003E4__this;

			public CopPresetDescription copPreset;

			private object _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CReviveAsCopWithPreset_003Ed__23 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public CopEquipDialogInputHandler _003C_003E4__this;

			public CopPresetDescription copPreset;

			private object _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSwitchCopPreset_003Ed__20 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public CopEquipDialogInputHandler _003C_003E4__this;

			public CopPresetDescription copPreset;

			private object _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly CopEquipDialogModel _dialogModel;

		private readonly IRoomConnection _battleRoom;

		private readonly BattleUISoundModel _battleUiSoundModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly GlobalModel _globalModel;

		private readonly BattleModel _battleModel;

		private readonly CopPresetViewDescriptions _copPresetViewDescriptions;

		private readonly GlobalLocalizationKeys _globalLocalizationKeys;

		private readonly PartyModel _partyModel;

		private readonly LocalizationKeys _localizationKeys;

		private readonly NotificationKeys _notificationKeys;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly PlayerPrefsModel _playerPrefsModel;

		private readonly InteractRaycastModel _interactRaycastModel;

		private bool _isInProgress;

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

		public CopEquipDialogInputHandler(GlobalModel globalModel, BattleModel battleModel, InputActions inputActions, IRoomConnection battleRoom, CopEquipDialogView dialogView, List<CopEquipmentCardView> equipCards, BattleUISoundModel battleUiSoundModel, PointerButtonsItemModel forTooltipModel, BattleScreenContent content, GlobalScreenContent globalScreenContent, InteractRaycastModel interactRaycastModel)
		{
		}

		private void OnClose()
		{
		}

		private void SwitchPreset(CopPresetDescription copPreset)
		{
		}

		private void ResolveManualSwitch(CopPresetDescription copPreset)
		{
		}

		[AsyncStateMachine(typeof(_003CSwitchCopPreset_003Ed__20))]
		private void SwitchCopPreset(CopPresetDescription copPreset)
		{
		}

		private void ResolveCopRevival(CopPresetDescription copPreset, PlayerEntityModel player)
		{
		}

		[AsyncStateMachine(typeof(_003CResolveBecomeCop_003Ed__22))]
		private void ResolveBecomeCop(CopPresetDescription copPreset)
		{
		}

		[AsyncStateMachine(typeof(_003CReviveAsCopWithPreset_003Ed__23))]
		private void ReviveAsCopWithPreset(CopPresetDescription copPreset)
		{
		}

		private CopPresetDescription GetCurrentPreset(CopPresetDescription preset)
		{
			return null;
		}
	}
}
