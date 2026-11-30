using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Game.Battle.BattleScreenContentModels;
using Game.Battle.EntityModel.Player;
using Game.Global;
using Game.UI;
using Models.Models.InventoryModel;
using Models.Models.Roulette;
using Models.References.Roulette;
using Network.Connections;
using UI;
using UI.NumberSuffix;

namespace Game.Battle.EntityModel.Roulette.RouletteDialog
{
	public class RouletteDialogInputHandler : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COnApplyBet_003Ed__17 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public RouletteDialogInputHandler _003C_003E4__this;

			public RouletteBetDescription betDescription;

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
		private struct _003COnRevokeAllBets_003Ed__18 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public RouletteDialogInputHandler _003C_003E4__this;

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
		private struct _003COnRevokeBet_003Ed__19 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public RouletteDialogInputHandler _003C_003E4__this;

			public RouletteBetDescription betDescription;

			private RouletteChipDescription _003CmaxChip_003E5__2;

			private RouletteChipDescription _003CselectedChip_003E5__3;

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

		private readonly RouletteDialogModel _dialogModel;

		private readonly BattleModel _battleModel;

		private readonly GlobalModel _globalModel;

		private readonly IRoomConnections _roomConnections;

		private readonly RouletteDialogView _view;

		private readonly RouletteViewDescriptions _rouletteViewDescriptions;

		private readonly CharacterRouletteRewardModel _rouletteRewardModel;

		private readonly IInventoryModel _playerInventory;

		private readonly NotificationError _notificationError;

		private readonly Text<Money> _betLimitReachedNotification;

		private readonly List<IUpdater> _updaters;

		private bool _isInProgress;

		private const int BetChipsAmount = 1;

		public RouletteDialogInputHandler(RouletteDialogModel dialogModel, BattleModel battleModel, GlobalModel globalModel, InputActions inputActions, IRoomConnections roomConnections, RouletteDialogView view, ClickableItemsModel<RouletteChipDescription> selectionClickableItemsModel, BattleScreenContent battleScreenContent, NumberSuffixViewDescriptions numberSuffixViewDescriptions)
		{
		}

		private void OpenInventory()
		{
		}

		private void OnBetClicked(RouletteBetDescription betDescription, bool isAddBet)
		{
		}

		private void ShowNeedToTakeRewardNotification()
		{
		}

		[AsyncStateMachine(typeof(_003COnApplyBet_003Ed__17))]
		private void OnApplyBet(RouletteBetDescription betDescription)
		{
		}

		[AsyncStateMachine(typeof(_003COnRevokeAllBets_003Ed__18))]
		private void OnRevokeAllBets()
		{
		}

		[AsyncStateMachine(typeof(_003COnRevokeBet_003Ed__19))]
		private void OnRevokeBet(RouletteBetDescription betDescription)
		{
		}

		private bool HasSpaceToRevokeBet(RouletteBetDescription betDescription, int playerId)
		{
			return false;
		}

		private bool HasSpaceToRevokeAllBets(int playerId)
		{
			return false;
		}

		private bool TryGetPlayerMaxBet(PlayerEntityModel player, RouletteBetDescription betDescription, out RouletteChipDescription maxChip)
		{
			maxChip = null;
			return false;
		}

		private void OnChipSelectionClicked(RouletteChipDescription chipDescription)
		{
		}

		private void OnEmptySelectionClicked()
		{
		}

		private void CloseDialog()
		{
		}

		public void Update()
		{
		}
	}
}
