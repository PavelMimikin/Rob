using Models.Models.CargoChargeWorkbench;
using Models.Models.CargoExchangeWorkbench;
using Models.Models.CargoOpenWorkbench;
using Models.Models.SettlementBonus;
using Models.References.CargoChargeWorkbench;
using Models.References.CargoOpenWorkbench;
using Models.References.CargoProductionWorkbench;

namespace Models.Utils.Extensions
{
	public static class WorkbenchSpeedupExtensions
	{
		public static long CalculateDurationWithSpeedup(double baseDuration, float speedupPercent)
		{
			return 0L;
		}

		public static float GetSpeedupModifiers(CargoOpenWorkbenchModel cargoOpenWorkbenchModel, SettlementBonusModel settlementBonusModel)
		{
			return 0f;
		}

		public static float GetSpeedupModifiers(CargoExchangeWorkbenchModel cargoExchangeWorkbenchModel)
		{
			return 0f;
		}

		public static float GetSpeedupModifiers(CargoChargeWorkbenchModel cargoChargeWorkbenchModel, SettlementBonusModel settlementBonusModel)
		{
			return 0f;
		}

		public static float GetUpgradesSpeedupModifiers(CargoChargeWorkbenchModel cargoChargeWorkbenchModel)
		{
			return 0f;
		}

		public static float GetSpeedupModifiers(CargoProductionWorkbenchDescription cargoProductionWorkbenchDescription, SettlementBonusModel settlementBonusModel)
		{
			return 0f;
		}

		public static float GetSpeedupModifiers(CargoWorkbenchTypeDescription cargoOpenWorkbenchType, SettlementBonusModel settlementBonusModel)
		{
			return 0f;
		}

		public static float GetSpeedupModifiers(CargoChargeWorkbenchTypeDescription cargoChargeWorkbenchType, SettlementBonusModel settlementBonusModel)
		{
			return 0f;
		}

		public static long CalculateNewEndTsWhenSpeedupChanged(float oldSpeedupPercent, float newSpeedupPercent, long now, long oldEndTs, CargoWorkbenchTypeDescription cargoOpenWorkbenchType, SettlementBonusModel settlementBonusModel)
		{
			return 0L;
		}

		public static long CalculateNewEndTsWhenSpeedupChanged(float oldSpeedupPercent, float newSpeedupPercent, long now, long oldEndTs)
		{
			return 0L;
		}
	}
}
