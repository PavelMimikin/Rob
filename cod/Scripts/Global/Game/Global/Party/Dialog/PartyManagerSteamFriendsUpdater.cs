using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Content;
using Core;
using Core.Updater;
using Game.Global.Settings;
using Game.Global.UI.SliceScroll;
using Game.Shared.Models;
using Game.Steam;
using UI;

namespace Game.Global.Party.Dialog
{
	public class PartyManagerSteamFriendsUpdater : IUpdater
	{
		private readonly ISteamAdapter _steamAdapter;

		private readonly PartyModel _partyModel;

		private readonly InviteToPartyIntentionModel _inviteIntentionModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly PartyManagerDialogModel _dialogModel;

		private readonly KeyboardMousePartyManagerDialogView _dialogView;

		private readonly GameSettingsModel _gameSettings;

		private readonly Text _hiddenInfoLabel;

		private readonly List<SteamFriend> _filteredFriends;

		private readonly VerticalSliceScrollViewUpdater<PartyFriendLineView, SteamFriend> _sliceScrollViewUpdater;

		[TupleElementNames(new string[] { "Region", "RealmId" })]
		private readonly ValueTuple<string, int> _realmKey;

		private long _pendingPublicId;

		private int _steamFriendsVersion;

		private bool? _isStreamerMode;

		public PartyManagerSteamFriendsUpdater(GlobalModel globalModel, PartyManagerDialogModel dialogModel, KeyboardMousePartyManagerDialogView dialogView, IComponentInstantiateContent<PartyFriendLineView> lineContent, Text hiddenInfoLabel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateRealmLabel()
		{
		}

		private void UpdateRealmFriends()
		{
		}

		private void UpdateScrollView()
		{
		}

		private void UpdateFriendView(PartyFriendLineView line, SteamFriend friend)
		{
		}

		private void ClearFriendView(PartyFriendLineView line)
		{
		}

		private void UpdateInviteButton(PartyFriendLineView line, long publicId)
		{
		}

		private void Invite(long publicId)
		{
		}
	}
}
