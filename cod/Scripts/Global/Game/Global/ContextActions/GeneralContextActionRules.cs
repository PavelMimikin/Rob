using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using ClientCore.Models.DelayedResponsesModel;
using Core.Updater;
using Framework.Core.Now;
using Framework.Core.Unit;
using Game.Common;
using Game.Global.Chat;
using Game.Global.Chat.BlackList;
using Game.Global.Clan;
using Game.Global.Clan.Model;
using Game.Global.Localization;
using Game.Global.ModalDialog;
using Game.Global.Models;
using Game.Global.Party;
using Game.Global.ReportUser;
using Game.Shared.Models;
using Models.References;
using Models.References.Ban;
using Models.References.Realm;
using Network.Connection;
using Network.Connections;
using UnityEngine.Localization;

namespace Game.Global.ContextActions
{
	public class GeneralContextActionRules
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CAddToBlackList_003Ed__41 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public GeneralContextActionRules _003C_003E4__this;

			public long publicId;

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
		private struct _003CInviteToClan_003Ed__49 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public GeneralContextActionRules _003C_003E4__this;

			public long publicId;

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
		private struct _003COnKickConfirm_003Ed__57 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public GeneralContextActionRules _003C_003E4__this;

			public long publicId;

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
		private struct _003COnKickFromPartyConfirm_003Ed__46 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public GeneralContextActionRules _003C_003E4__this;

			public long publicId;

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
		private struct _003COnSendMessage_003Ed__51 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public GeneralContextActionRules _003C_003E4__this;

			public IRoomConnection roomConnection;

			public long publicId;

			public ReportReasonDescription reason;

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
		private struct _003COnSendSettlementNameReport_003Ed__53 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public GeneralContextActionRules _003C_003E4__this;

			public SectorDescription sector;

			public SettlementDescription settlement;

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
		private struct _003CRemoveUserFromBlackList_003Ed__42 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public GeneralContextActionRules _003C_003E4__this;

			public long publicId;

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

		private readonly ChatDialogModel _chatDialog;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly IUpdater _updater;

		private readonly ChatViewDescription _chatViewDescription;

		private readonly IRoomConnections _roomConnections;

		private readonly InputActions _inputActions;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly PrivateChatChannelsModel _privateChatChannelsModel;

		private readonly SystemChatMessageSource _predictedPrivateChatInput;

		private readonly PrivateChatContext _privateChatContext;

		private readonly InviteToPartyIntentionModel _inviteIntention;

		private readonly RealmBattleStateModel _realmBattleStateModel;

		private readonly PartyLocalization _partyLocalization;

		private readonly ClanLocalization _clanLocalization;

		private readonly ContextLocalization _contextLocalization;

		private readonly PartyModel _partyModel;

		private readonly ModalDialogModel _modalDialogModel;

		private readonly IRoomConnection _regionUserRoom;

		private readonly IRoomConnection _userRoom;

		private readonly GlobalLocalizationKeys _globalLocalization;

		private readonly IDelayedResponsesModel _delayedResponsesModel;

		private readonly BlackListModel _blackListModel;

		private readonly ChatLocalization _chatLocalization;

		private readonly ReportReasonViewDescriptions _reportReasonViewDescriptions;

		private readonly LocalizedString[] _reportReasonsLabels;

		private readonly ReportReasonDescription[] _reportReasonsDescriptions;

		private readonly LocalizedString[] _settlementNameReportReasonsLabels;

		private readonly RegionUserModel _regionUserModel;

		private readonly ClanModel _clanModel;

		private readonly SystemChatMessageSource _systemChat;

		private readonly ISetNow _now;

		private TaskCompletionSource<Unit> _kickFromClan;

		private bool _isKickFromPartyRequesting;

		private bool _isAddUserInBlacklistRequesting;

		private bool _isRemoveUserFromBlacklistRequesting;

		private bool _isInviteClanRequesting;

		private bool _isSendReportRequesting;

		private bool _isKickClanRequesting;

		public GeneralContextActionRules(GlobalModel globalModel, IRoomConnections roomConnections, GlobalScreenContent globalScreenContent, InputActions inputActions)
		{
		}

		public void OpenPrivateChatWith(long publicId, string nickname)
		{
		}

		public void AddToOrRemoveFromBlackList(long publicId)
		{
		}

		[AsyncStateMachine(typeof(_003CAddToBlackList_003Ed__41))]
		public void AddToBlackList(long publicId)
		{
		}

		[AsyncStateMachine(typeof(_003CRemoveUserFromBlackList_003Ed__42))]
		public void RemoveUserFromBlackList(long publicId)
		{
		}

		public void SendInviteToParty(long publicId)
		{
		}

		public Task KickUserFromParty(long publicId)
		{
			return null;
		}

		private bool OnKickFromPartyCanConfirm()
		{
			return false;
		}

		[AsyncStateMachine(typeof(_003COnKickFromPartyConfirm_003Ed__46))]
		private void OnKickFromPartyConfirm(long publicId)
		{
		}

		private void OnClosedModalDialog()
		{
		}

		private void ParseKickResponse(string value)
		{
		}

		[AsyncStateMachine(typeof(_003CInviteToClan_003Ed__49))]
		public void InviteToClan(long publicId)
		{
		}

		public bool TrySendReport(IRoomConnection roomConnection, long publicId, string nickname)
		{
			return false;
		}

		[AsyncStateMachine(typeof(_003COnSendMessage_003Ed__51))]
		private void OnSendMessage(IRoomConnection roomConnection, long publicId, ReportReasonDescription reason)
		{
		}

		public void TrySendSettlementNameReport(SectorDescription sector, SettlementDescription settlement, string settlementName)
		{
		}

		[AsyncStateMachine(typeof(_003COnSendSettlementNameReport_003Ed__53))]
		private void OnSendSettlementNameReport(SectorDescription sector, SettlementDescription settlement)
		{
		}

		public bool IsReportAvailableByExpiringResource(out long cooldownEndTs)
		{
			cooldownEndTs = default(long);
			return false;
		}

		public void KickFromClan(long publicId, string nickname)
		{
		}

		public bool CanKickFromClan(long publicId)
		{
			return false;
		}

		[AsyncStateMachine(typeof(_003COnKickConfirm_003Ed__57))]
		private void OnKickConfirm(long publicId)
		{
		}
	}
}
