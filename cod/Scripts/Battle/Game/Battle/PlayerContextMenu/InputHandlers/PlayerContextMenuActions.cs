using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Game.Battle.PlayerContextMenu.Enums;
using Game.Battle.PlayerContextMenu.View;
using Game.Common;
using Game.Global;
using Game.Global.Chat;
using Game.Global.Chat.BlackList;
using Game.Global.Clan.Model;
using Game.Global.ContextActions;
using Game.Global.Localization;
using Game.Shared.Models;
using Network.Connections;

namespace Game.Battle.PlayerContextMenu.InputHandlers
{
	public class PlayerContextMenuActions
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CAddToClan_003Ed__18 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public PlayerContextMenuActions _003C_003E4__this;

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

		private readonly PlayerContextMenuModel _playerContextMenuModel;

		private readonly IRoomConnections _roomConnections;

		private readonly Func<ContextMenuButtonType, bool> _getButtonActive;

		private readonly PlayerContextMenuView _view;

		private readonly GlobalLocalizationKeys _globalLocalization;

		private readonly ChatLocalization _chatLocalization;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly ClanModel _clanModel;

		private readonly BlackListModel _blackListModel;

		private readonly RealmBattleStateModel _battleStateModel;

		private readonly PrivateChatContext _privateChatContext;

		private readonly GeneralContextActionRules _contextActionRules;

		public PlayerContextMenuActions(GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, IRoomConnections roomConnections, Func<ContextMenuButtonType, bool> getButtonActive, PlayerContextMenuView view, GeneralContextActionRules contextActionRules)
		{
		}

		public Action GetActionBasedOnType(ContextMenuButtonType contextMenuButtonType)
		{
			return null;
		}

		private void AddToGroup()
		{
		}

		private void AddFriend()
		{
		}

		private void Report()
		{
		}

		private void Chat()
		{
		}

		[AsyncStateMachine(typeof(_003CAddToClan_003Ed__18))]
		private void AddToClan()
		{
		}

		private void AddToOrRemoveFromBlackList()
		{
		}

		public void CloseDialog()
		{
		}
	}
}
