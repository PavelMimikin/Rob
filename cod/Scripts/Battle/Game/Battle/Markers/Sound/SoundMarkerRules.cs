using Game.Global;
using Models.Models.Vehicle;

namespace Game.Battle.Markers.Sound
{
	public static class SoundMarkerRules
	{
		public static bool CanSeeVehicleMarker(GlobalModel globalModel, BattleModel battleModel, VehicleModel vehicleModel)
		{
			return false;
		}

		public static bool CanSeeCharacterMarker(GlobalModel globalModel, BattleModel battleModel, int characterEntityId)
		{
			return false;
		}
	}
}
