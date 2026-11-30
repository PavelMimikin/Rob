using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Content;
using Content.Disposable;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global.Clan.Model;
using Game.Global.Localization;
using Game.Global.Sectors;
using Game.Global.Settings;
using Game.UI;
using Models.References.Clan;
using UnityEngine;

namespace Game.Global.Clan.ClanDialog
{
	public class ClanParticipantsContainerUpdater : IUpdater
	{
		private class ClanComparer : IComparer<ClanMemberModel>
		{
			private const int _offlineOffset = 1000;

			private int GetPriority(ClanMemberModel model)
			{
				return 0;
			}

			public int Compare(ClanMemberModel a, ClanMemberModel b)
			{
				return 0;
			}
		}

		private readonly ClanDialogModel _dialogModel;

		private readonly ClanParticipantsContainerView _view;

		private readonly IComponentInstantiateContent<ClanParticipantLineView> _clanParticipantLineContent;

		private readonly ClanRankViewDescriptions _clanRankViewDescriptions;

		private readonly ClanModel _clanModel;

		private readonly ClanLocalization _clanLocalization;

		private readonly ClickableItemsModel<EnumValue<ClanMemberSlotDescription>> _participantsClickableModel;

		private readonly ClickableListModel _leaveClickableModel;

		private readonly LocationNameViewDescriptions _locationNameViewDescriptions;

		private readonly SectorsViewDescription _sectorsViewDescription;

		private readonly ISetNow _serverNow;

		[TupleElementNames(new string[] { "content", "slot" })]
		private readonly List<ValueTuple<IDisposableContent<ClanParticipantLineView>, EnumValue<ClanMemberSlotDescription>>> _items;

		private Vector2 _wasContextPosition;

		private ClanMembersTabs _previousClanMembersTabsValue;

		private readonly ClanMemberModel[] _clanMemberModes;

		private readonly ClanComparer _clanComparer;

		private readonly List<IUpdater> _updaters;

		private readonly IUpdater _updater;

		private readonly RealmInfoModel _realmInfoModel;

		private readonly IChangeBufferValue<bool> _streamerMode;

		private readonly GlobalLocalizationKeys _localizationKeys;

		public ClanParticipantsContainerUpdater(ClanDialogModel dialogModel, ClanParticipantsContainerView view, IComponentInstantiateContent<ClanParticipantLineView> clanParticipantLineContent, IRegisterDisposable registerDisposable, GlobalModel globalModel, ClickableItemsModel<EnumValue<ClanMemberSlotDescription>> participantsClickableModel, ClickableListModel leaveClickableModel, GlobalScreenContent globalScreenContent)
		{
		}

		public void Update()
		{
		}

		private void UpdateClanMembers()
		{
		}

		private void UpdatePosition(ClanParticipantLineView participantForContext)
		{
		}
	}
}
