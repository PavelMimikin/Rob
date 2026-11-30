using System.Collections.Generic;
using ClientCore.CharacterSlotsModel;
using Core;
using Core.Updater;
using Models.Models.ClanBattle;
using Models.Models.ClanBattleMember;
using Models.Models.ClanBattleMembers;
using Models.Models.PublicId;
using Models.References;
using Models.References.ClanBattle;

namespace Game.Battle
{
	public class ClanBattleTeamCacheUpdater : IUpdater
	{
		private readonly ClanBattleTeamsCacheModel _clanBattleTeamsCacheModel;

		private readonly ClanBattleModel _clanBattleModel;

		private readonly ClientCharacterSlotsModel _characterSlotsModel;

		private readonly PublicIdModel _publicIdModel;

		private static readonly List<BattleCharacterSlotDescription> _removeList;

		public ClanBattleTeamCacheUpdater(ClanBattleTeamsCacheModel clanBattleTeamsCacheModel, ClanBattleModel clanBattleModel, ClientCharacterSlotsModel characterSlotsModel, PublicIdModel publicIdModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateMyTeam()
		{
		}

		private bool TryFindPlayer(BattleCharacterSlotDescription battleCharacterSlotDescription, HashSet<ClanBattleMemberModel> memberModels, ClanBattleTeamDescription teamDescription)
		{
			return false;
		}

		private static void UpdateTeam(ClanBattleTeamMembersModel membersModel, ClanBattleMembersModel teamModel)
		{
		}
	}
}
