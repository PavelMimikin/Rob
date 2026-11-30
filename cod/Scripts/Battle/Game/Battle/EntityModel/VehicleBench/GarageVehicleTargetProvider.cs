using Framework.Core.Now;
using Game.Battle.Target;
using Game.Global.Party;
using Game.Targets;
using Models.Models.BattleCharacter;
using Models.Models.PublicId;
using Models.Models.SettlementHelperModel;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.VehicleBench
{
	public class GarageVehicleTargetProvider : TargetProvider
	{
		private readonly int _entityId;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly LocalizationKeys _localizationKeys;

		private readonly TargetAction _enterTargetAction;

		private readonly PartyModel _partyModel;

		private readonly ISettlementHelperModel _settlementHelperModel;

		private readonly PublicIdModel _publicIdModel;

		private readonly LocalizedString _lockedVehicleString;

		private readonly INow _now;

		public GarageVehicleTargetProvider(int entityId, TargetAction action, PartyModel partyModel, IBattleEntitiesModel battleEntitiesModel, LocalizationKeys localizationKeys, ISettlementHelperModel settlementHelperModel, PublicIdModel publicIdModel, LocalizedString lockedVehicleString, INow now)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}

		private bool IsCharacterAllowedToEnterVehicle()
		{
			return false;
		}

		private bool IsPartyTeammateVehicle()
		{
			return false;
		}

		private bool IsOwnVehicle(long publicId)
		{
			return false;
		}

		private bool CheckCooldown(BattleCharacterModel battleCharacter)
		{
			return false;
		}
	}
}
