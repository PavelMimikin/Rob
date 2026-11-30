using Models.Models.BattleCharacter;
using Models.Models.PlotVehicleModel;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.VehicleBench
{
	public static class GarageVehicleSummonRules
	{
		public static bool CanSummon(IPlotVehicleModel plotVehicleModel, BattleModel battleModel, long publicId, float visibleDistanceSqr)
		{
			return false;
		}

		public static LocalizedString GetSummonBlockNotification(BattleCharacterModel character, long now, LocalizationKeys localizationKeys)
		{
			return null;
		}
	}
}
