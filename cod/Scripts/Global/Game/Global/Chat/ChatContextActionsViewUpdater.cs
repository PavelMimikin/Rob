using System.Collections.Generic;
using Content;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Global.Chat.BlackList;
using Game.Global.Clan.Model;
using Game.Global.ContextActions;
using Game.Global.ModalDialog.Button;
using Game.Global.Party;
using Game.UI;
using Models.Models.PublicId;
using Models.Models.RegionUserBattleRoom;
using Models.Models.RegionUserRealm;
using UI;

namespace Game.Global.Chat
{
	public class ChatContextActionsViewUpdater : IUpdater
	{
		private readonly ClickableItemsModel<ContextAction> _clickableContextActions;

		private readonly GeneralContextActionRules _contextActionRules;

		private readonly IComponentInstantiateContent<ButtonView> _actionViewTemplate;

		private readonly ChatDialogModel _chatDialogModel;

		private readonly ChatContextView _contextView;

		private readonly ContextLocalization _contextLocalization;

		private readonly ChatLocalization _chatLocalization;

		private readonly PartyModel _partyModel;

		private readonly ClanModel _clanModel;

		private readonly RegionUserRealmModel _realmModel;

		private readonly RegionUserBattleRoomModel _battleRoomModel;

		private readonly PublicIdModel _publicIdModel;

		private readonly BlackListModel _blackListModel;

		private readonly INow _now;

		private ChatContext _wasContext;

		private IRegisterDisposable _disposable;

		private readonly List<IUpdater> _updaters;

		public ChatContextActionsViewUpdater(GlobalModel globalModel, ChatDialogModel chatDialogModel, ChatContextView contextView, ChatViewDescription chatViewDescription, ContextLocalization contextLocalization, IComponentInstantiateContent<ButtonView> template, ClickableItemsModel<ContextAction> clickableContextActions, GeneralContextActionRules contextActionRules, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private bool CanInviteToParty(ChatContext context)
		{
			return false;
		}

		private bool CanKickFromParty(ChatContext context)
		{
			return false;
		}

		private bool CanInviteToClan(ChatContext context)
		{
			return false;
		}

		private void AttachAction(ContextAction contextAction, IText text, IRegisterDisposable disposable)
		{
		}

		private void AttachAction(ContextAction contextAction, GeneralContextActionRules contextActionRules, IText text, Text<long>.ReadOnly textWithTimer, IRegisterDisposable disposable)
		{
		}
	}
}
