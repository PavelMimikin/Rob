using ClientCore.CharacterSlotsModel;
using Core.Updater;
using Game.Battle.Entities.Player.ProlongedActions;
using Game.Battle.Entities.Player.Spread;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.Equipment.Weapon;
using Game.Battle.Ui;
using Game.Global;
using Game.Global.Checkers;
using Game.Global.Cinematic;
using Game.Global.Clan.Model;
using Game.Global.Party;
using Game.Global.Settings;
using Models.Models.ArrestTarget;
using Models.Models.BattleCharacter;
using Models.Models.BattleCharacterStateModel;
using Models.Models.BlindedState;
using Models.Models.Emotion;
using Models.Models.EquipSlotsModel;
using Models.Models.PrimitiveModel;
using Models.Models.QuickSlotSelectProgress;
using Models.Models.RegionUserBattleRoom;
using Models.Models.SelectedQuickSlot;
using Models.Models.Sprint;
using Models.Models.WeaponReload;
using Models.References;
using Models.References.Weapon;

namespace Game.Battle.EntityModel.Player
{
	public class PlayerAimPointerUpdater : IUpdater
	{
		private readonly IBattleCharacterStateModel _stateModel;

		private readonly AimPointerView _view;

		private readonly SelectedQuickSlotModel _selectedQuickSlot;

		private readonly QuickSlotSelectProgressModel _quickSlotSelectProgress;

		private readonly WeaponViewDescriptions _weaponViewDescriptions;

		private readonly PlayerClientModel _playerClientModel;

		private readonly IEquipSlotsModel _equipSlots;

		private readonly AimTargetModel _aimTargetModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly PartyModel _partyModel;

		private readonly ClanModel _clanModel;

		private readonly RegionUserBattleRoomModel _battleRoomModel;

		private readonly ProlongedActionProcessModel _prolongedActionProcessModel;

		private readonly SprintModel _sprint;

		private readonly WeaponReloadModel _weaponReloadModel;

		private readonly ArrestTargetModel _arrestTargetModel;

		private readonly BlindedStateModel _blindedStateModel;

		private readonly EmotionModel _emotionModel;

		private readonly ClanBattleTeamsCacheModel _clanBattleTeamsCacheModel;

		private readonly ClientCharacterSlotsModel _characterSlotsModel;

		private readonly IPrimitiveModel<AimModeDescription> _aimModeModel;

		private readonly ScreenOpenChecker _checker;

		private readonly InBattleSettingsModel _inBattleSettingsModel;

		private readonly CharacterAimingModel _characterAimingModel;

		private readonly PlayerFakeSpreadModel _playerFakeSpreadModel;

		private readonly IntroCinematicModel _introCinematicModel;

		private AimType _aimType;

		public PlayerAimPointerUpdater(BattleModel battleModel, AimPointerView aimPointerView, WeaponViewDescriptions weaponViewDescriptions, PlayerClientModel playerClientModel, BattleCharacterModel serverModel, IBattleEntitiesModel battleEntitiesModel, GlobalModel globalModel)
		{
		}

		public void Update()
		{
		}

		private WeaponDescription GetSelectedWeapon()
		{
			return null;
		}

		private void SetDispersion(float aim, WeaponSpreadViewDescription spreadDescription)
		{
		}

		private AimTargetModel.DangerousLevel GetAimTargetDangerousLevel()
		{
			return AimTargetModel.DangerousLevel.Neutral;
		}
	}
}
