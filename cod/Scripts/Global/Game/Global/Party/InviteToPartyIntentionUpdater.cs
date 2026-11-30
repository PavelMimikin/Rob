using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ClientCore.Models.DelayedResponsesModel;
using Core.Updater;
using Game.Global.Localization;
using Game.Global.Party.Dialog;
using Game.Shared.Models;
using Models.Models.PublicId;
using Network.Connection;
using UnityEngine.Localization;

namespace Game.Global.Party
{
	public class InviteToPartyIntentionUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CInviteToParty_003Ed__13 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public InviteToPartyIntentionUpdater _003C_003E4__this;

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

		private readonly InviteToPartyIntentionModel _inviteToPartyIntentionModel;

		private readonly PartyModel _partyModel;

		private readonly PartyManagerDialogModel _partyManagerDialogModel;

		private readonly IRoomConnection _roomConnectionsRegionUser;

		private readonly GlobalUISoundModel _globalModelUISoundModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly PartyLocalization _partyLocalization;

		private readonly RealmBattleStateModel _realmBattleStateModel;

		private readonly PublicIdModel _publicIdModel;

		private readonly IDelayedResponsesModel _delayedResponsesModel;

		private bool _haveIntention;

		public InviteToPartyIntentionUpdater(GlobalModel globalModel, InviteToPartyIntentionModel inviteToPartyIntentionModel, PartyManagerDialogModel partyManagerDialogModel, IRoomConnection roomConnectionsRegionUser, PartyLocalization partyLocalization)
		{
		}

		public void Update()
		{
		}

		[AsyncStateMachine(typeof(_003CInviteToParty_003Ed__13))]
		private void InviteToParty()
		{
		}

		private void ParseResponse(string value)
		{
		}

		private void Notify(LocalizedString localizedString)
		{
		}
	}
}
