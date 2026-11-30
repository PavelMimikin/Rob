using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ClientCore.CharacterSlotsModel;
using Core.Updater;
using Game.Shared.Models;
using Game.Shared.Models.Screens;
using Game.UI;
using Inputs;
using Models.References;
using Network.Connections;

namespace Game.Battle.ClanBattle
{
	public class ClanBattleInputHandler : IInputHandler
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CLeaveGvG_003Ed__13 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public ClanBattleInputHandler _003C_003E4__this;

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
		private struct _003COnKickOut_003Ed__14 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public ClanBattleInputHandler _003C_003E4__this;

			public BattleCharacterSlotDescription characterSlot;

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

		private readonly ScreenModel _clanBattleDialogModel;

		private readonly ClientCharacterSlotsModel _characterSlotsModel;

		private readonly IRoomConnections _roomConnections;

		private readonly GlobalUISoundModel _uiSoundModel;

		private bool _inProgress;

		private bool _inProgressLeave;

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

		public ClanBattleInputHandler(ClanBattleDialogView view, InputActions.BattleActions inputActionsBattle, ScreenModel clanBattleDialogModel, ClientCharacterSlotsModel characterSlotsModel, IRoomConnections roomConnections, ClickableItemsModel<BattleCharacterSlotDescription> kickOutItems, GlobalUISoundModel uiSoundModel)
		{
		}

		private void CloseDialog()
		{
		}

		[AsyncStateMachine(typeof(_003CLeaveGvG_003Ed__13))]
		private void LeaveGvG()
		{
		}

		[AsyncStateMachine(typeof(_003COnKickOut_003Ed__14))]
		private void OnKickOut(BattleCharacterSlotDescription characterSlot)
		{
		}
	}
}
