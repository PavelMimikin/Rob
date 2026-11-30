using Game.Global;
using Game.Global.Party;
using Game.Global.UserColor;
using JetBrains.Annotations;
using Models.References.Battle;

namespace Game.Battle.UserColor
{
	public static class UserColorTypeRules
	{
		public static UserColorType GetUserType(GlobalModel globalModel, BattleModel battleModel, long publicId, [CanBeNull] PlayerRoleDescription role)
		{
			return UserColorType.Player;
		}

		public static UserColorType GetCopVehicleUserType(PartyModel partyModel, IBattleEntitiesModel battleEntitiesModel, VehicleOwnersModel vehicleOwnersModel, int vehicleEntityId)
		{
			return UserColorType.Player;
		}
	}
}
