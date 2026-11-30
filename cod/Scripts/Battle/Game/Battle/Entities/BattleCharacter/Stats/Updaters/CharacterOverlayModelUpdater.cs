using Core.Updater;
using Game.Battle.EntityModel;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Global;
using Game.Global.Party;
using Models.Models.BattleCharacter;
using Models.Models.BattleCharacterSlots;
using Models.Models.InVehicle;
using Models.Models.PositionModel;
using Models.References.Character;
using UnityEngine;

namespace Game.Battle.Entities.BattleCharacter.Stats.Updaters
{
	public class CharacterOverlayModelUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly BattleModel _battleModel;

		private readonly HideObjectViewDescriptions _hideObjectViewDescriptions;

		public CharacterOverlayModelUpdater(GlobalModel globalModel, BattleModel battleModel, HideObjectViewDescriptions hideObjectViewDescriptions)
		{
		}

		public void Update()
		{
		}

		private void UpdatePositionAndStatus(BattleCharacterSlotModel slotModel, CharacterOverlayModel model)
		{
		}

		private void UpdateUserType(BattleCharacterSlotModel slotModel, CharacterOverlayModel model)
		{
		}

		private void UpdatePositionAndStatusFromPartyMember(CharacterOverlayModel model, IMemberBattleDataModel characterInfo, PartyMemberModel partyMemberModel, IEntityModel entityModel)
		{
		}

		private void UpdatePositionAndStatusFromEntity(CharacterOverlayModel model, CharacterClientModel clientModel, BattleCharacterModel battleCharacterModel, InVehicleModel warpInVehicleModel)
		{
		}

		private static InVehicleModel GetWarpInVehicleModel(BattleCharacterEntityModel characterEntityModel)
		{
			return null;
		}

		private Vector3 GetOverlayPosition(IPositionModel positionModel, PhysicsCharacterConfig physicsCharacter, CharacterStatus status, bool isKnockedOut, float crouch, bool isInVehicle)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}
	}
}
