using Models.Models.CharacterSlotsModel;
using Models.Models.WorldEntities;
using Models.References.Battle;

namespace Models.Utils.Extensions.Vehicles
{
	public static class VehicleOwnerExtensions
	{
		public static void GetCharacterOwnerData(ICharacterSlotsModel characterSlotsModel, WorldEntitiesModel worldEntitiesModel, int vehicleEntityId, out int vehicleOwnerEntityId, out PlayerRoleDescription vehicleOwnerRole)
		{
			vehicleOwnerEntityId = default(int);
			vehicleOwnerRole = null;
		}
	}
}
