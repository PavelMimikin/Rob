using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Game.Common;
using Game.Global.ImprisonmentYears;
using Game.Global.Localization;
using Game.Global.SkinCenter;
using Game.Global.Tattoo;
using Game.Global.UI.SkinCenter;
using Inputs;
using Models.Models.BattleCharacter;
using Network.Connection;
using UI;

namespace Game.Global.Reputation
{
	public class ReputationDialogInputHandler : IInputHandler
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COnApply_003Ed__25 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public ReputationDialogInputHandler _003C_003E4__this;

			private TaskAwaiter<bool> _003C_003Eu__1;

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

		private readonly GlobalModel _globalModel;

		private readonly ReputationViewModel _reputationViewModel;

		private readonly ReputationDialogModel _dialogModel;

		private readonly SkinCenterDialogModel _skinCenterDialogModel;

		private readonly CompositeButtonView _applyButton;

		private readonly ValueTuple<InputMask, IUpdater>[] _handler;

		private readonly ValueTuple<InputMask, IUpdater>[] _emptyHandler;

		private readonly ReputationSceneModel _reputationSceneModel;

		private readonly SkinCenterModel _skinCenterModel;

		private readonly IImprisonmentYearsReadonlyModel _claimedImprisonmentYearsModel;

		private readonly IImprisonmentYearsReadonlyModel _imprisonmentYearsModel;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly GlobalLocalizationKeys _globalLocalizationKeys;

		private readonly IRoomConnection _roomConnection;

		private bool _isUnlockAwardProgress;

		protected readonly List<IUpdater> _updaters;

		private readonly TattooUnlockInfoViewDescriptions _tattooUnlockInfoViewDescriptions;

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

		protected ReputationDialogInputHandler(GlobalModel globalModel, ReputationViewModel reputationViewModel, ReputationDialogModel dialogModel, ReputationSceneModel reputationSceneModel, ReputationDialogView view, SkinCenterModel skinCenterModel, IImprisonmentYearsReadonlyModel claimedImprisonmentYearsModel, GlobalScreenContent globalScreenContent, IRoomConnection roomConnection, InputActions inputActions, BattleCharacterModel playerServerModel, IImprisonmentYearsReadonlyModel imprisonmentYearsModel)
		{
		}

		private void OnInfo()
		{
		}

		private void OnFinalReward()
		{
		}

		private void OnPreviousSet()
		{
		}

		private void OnNextSet()
		{
		}

		private void TrySetAwardDescriptionIndex(int index)
		{
		}

		private void OnClose()
		{
		}

		private void OnSexSwitch()
		{
		}

		[AsyncStateMachine(typeof(_003COnApply_003Ed__25))]
		private void OnApply()
		{
		}

		private void OnSkinCenterDialog()
		{
		}
	}
}
