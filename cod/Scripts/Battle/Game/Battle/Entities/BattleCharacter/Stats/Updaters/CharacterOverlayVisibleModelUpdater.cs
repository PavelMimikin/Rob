using Cinemachine;
using Core;
using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.Equipment.Weapon;
using Game.Battle.Role;
using Game.Battle.VoiceChat;
using Game.Global.Clan.Model;
using Game.Global.Party;
using Game.Global.VoiceChat;
using Models.Models.BattleCharacter;
using Models.Models.BattleCharacterSlots;
using Models.References;
using Models.References.Battle;

namespace Game.Battle.Entities.BattleCharacter.Stats.Updaters
{
	public class CharacterOverlayVisibleModelUpdater : IUpdater
	{
		private const float _nicknameFromAlpha = 1f;

		private const float _nicknameToAlpha = 0.5f;

		private readonly PartyModel _partyModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly CharacterInVehiclesModel _charactersInVehiclesModel;

		private readonly ClanBattleTeamsCacheModel _clanBattleTeamsCacheModel;

		private readonly BattleCharacterSlotsModel _battleCharacterSlotsModel;

		private readonly OverlayModel _overlayModel;

		private readonly AimTargetModel _aimTargetModel;

		private readonly BattleSettingsDescription _battleSettingsDescription;

		private readonly VoiceChatBattleRoomModel _voiceChatBattleRoomModel;

		private readonly CinemachineBrain _cinemachineBrain;

		private readonly WeaponViewDescriptions _weaponViewDescriptions;

		private readonly CharacterRoleViewDescriptions _characterRoleViewDescriptions;

		private readonly ClanModel _clanModel;

		public CharacterOverlayVisibleModelUpdater(BattleModel battleModel, IRegisterDisposable registerDisposable, PartyModel partyModel, IBattleEntitiesModel battleEntitiesModel, CinemachineBrain cinemachineBrain, WeaponViewDescriptions weaponViewDescriptions, CharacterRoleViewDescriptions characterRoleViewDescriptions, ClanModel clanModel)
		{
		}

		public void Update()
		{
		}

		private void UpdateOverlayModel(CharacterOverlayModel overlayModel, BattleCharacterSlotModel item)
		{
		}

		private bool GetOverlayIsVisible(CharacterOverlayModel overlayModel, BattleCharacterModel player, BattleCharacterEntityModel characterEntityModel, VoiceChatRoomParticipantModel voiceChatParticipantModel)
		{
			return false;
		}

		private bool IsClanBattleAlly(PlayerRoleDescription playerRole, BattleCharacterSlotDescription slot)
		{
			return false;
		}

		private bool IsClanMemberIndicatorVisible(CharacterOverlayModel overlayModel, BattleCharacterEntityModel characterEntityModel)
		{
			return false;
		}

		private bool IsInAimTarget(int characterId)
		{
			return false;
		}

		private bool IsHiddenFromPlayer(BattleCharacterEntityModel character)
		{
			return false;
		}

		private bool OverlayIsVisibleByStatus(CharacterStatus status, PlayerRoleDescription playerRole, PlayerRoleDescription targetRole, BattleCharacterSlotDescription targetSlot)
		{
			return false;
		}

		private bool CanShowStatusByKnockout(PlayerRoleDescription playerRole, PlayerRoleDescription targetRole, BattleCharacterSlotDescription targetSlot)
		{
			return false;
		}

		private bool IsVisibleThroughWall(BattleCharacterEntityModel battleCharacterEntityModel, PlayerRoleDescription playerRole)
		{
			return false;
		}

		private void UpdateDistanceVisibility(CharacterOverlayModel overlayModel, BattleCharacterModel player, BattleCharacterModel battleCharacterModel)
		{
		}

		private bool IsReachableByRaycast(BattleCharacterModel playerServerModel, BattleCharacterEntityModel characterEntityModel)
		{
			return false;
		}
	}
}
