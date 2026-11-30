using System;
using Models.Models.Realm;
using Models.Models.SettlementHelperModel;
using Models.References.Realm;

namespace Models.Utils.Extensions
{
	public static class SettlementTaxExtensions
	{
		private static readonly Random _random;

		public static int CalculateTaxAmount(int clearCashAmountBeforeTax, float taxModifier)
		{
			return 0;
		}

		public static int CalculateSettlementTaxAmount(ISettlementHelperModel settlementHelperModel, SectorDescription sectorDescription, int clearCashAmount, RealmVersion realmVersion)
		{
			return 0;
		}

		public static float CalculateSettlementTaxModifier(ISettlementHelperModel settlementHelperModel, SectorDescription sectorDescription, RealmVersion realmVersion)
		{
			return 0f;
		}

		public static int CalculateSettlementPurchaseTaxAmount(SectorDescription sectorDescription, int purchasePrice, RealmVersion realmVersion)
		{
			return 0;
		}

		public static ValueTuple<int, int> RecalculateSettlementCashDataForTs(long ts, int cashLockedAmount, long cashLockEndTs, int cashAmount)
		{
			return default(ValueTuple<int, int>);
		}

		public static int GenerateSettlementTaxBonus(SectorDescription sectorDescription, RealmVersion realmVersion)
		{
			return 0;
		}
	}
}
