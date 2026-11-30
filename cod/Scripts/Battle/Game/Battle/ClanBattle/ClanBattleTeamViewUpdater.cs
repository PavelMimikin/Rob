using System.Collections.Generic;
using Content.ContentWrappers;
using Content.Disposable;
using Core;
using Core.Updater;
using Game.Global.Clan;
using Game.Global.Clan.Model;
using Game.UI;
using Models.Models.ClanBattleMember;
using Models.Models.ClanBattlePhase;
using Models.Models.ClanBattleTeam;
using Models.References;
using Models.References.ClanBattle;
using UnityEngine;

namespace Game.Battle.ClanBattle
{
	public class ClanBattleTeamViewUpdater : IUpdater
	{
		private readonly ClanModel _clanModel;

		private readonly ClickableItemsModel<BattleCharacterSlotDescription> _kickOutItems;

		private readonly int _teamCapacity;

		private readonly ClanBattleTeamMembersModel _teamMembersModel;

		private readonly PooledLoadedComponentContent<ClanBattleMemberView> _memberTemplate;

		private readonly ClanBattleMemberSlotDescription _playerSlot;

		private readonly ClanRankViewDescriptions _clanRankViewDescriptions;

		private readonly ClanBattleTeamModel _clanBattleTeamModel;

		private readonly ClanBattleTeamView _view;

		private readonly ClanBattlePhaseModel _phase;

		private readonly Transform _parent;

		private readonly List<IDisposableContent<ClanBattleMemberView>> _memberViews;

		private readonly bool _isMyTeam;

		public ClanBattleTeamViewUpdater(ClanModel clanModel, bool isTeamAttacker, ClickableItemsModel<BattleCharacterSlotDescription> kickOutItems, int teamCapacity, ClanBattleTeamModel clanBattleTeamModel, ClanBattleTeamView view, ClanBattlePhaseModel phase, ClanEmblemViewDescriptions clanEmblemViewDescriptions, ClanBattleTeamMembersModel teamMembersModel, PooledLoadedComponentContent<ClanBattleMemberView> memberTemplate, IRegisterDisposable registerDisposable, ClanBattleMemberSlotDescription playerSlot, ClanRankViewDescriptions clanRankViewDescriptions)
		{
		}

		public void Update()
		{
		}

		private void UpdateMemberCount(bool isUndefined)
		{
		}

		private void UpdateMemberViews(bool isUndefined)
		{
		}

		private void SetMemberModelsToViews(int startIndex, HashSet<ClanBattleMemberModel> memberModels, out int finishIndex)
		{
			finishIndex = default(int);
		}

		private void SetMemberModelToView(ClanBattleMemberView view, ClanBattleMemberModel memberModel)
		{
		}

		private ClanCharacterStatus GetLeftStatus(ClanBattleMemberModel memberModel)
		{
			return ClanCharacterStatus.Alive;
		}

		private ClanNicknameStatus GetNicknameStatus(ClanBattleMemberModel memberModel)
		{
			return ClanNicknameStatus.Active;
		}
	}
}
