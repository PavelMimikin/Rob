using System;
using Models.References.Prison;

namespace Models.Utils.Extensions
{
	public static class ImprisonmentYearsExtensions
	{
		public static int CalculateYearsForRealmSession(PrisonEnterTypeDescription prisonEnterType, int realmAssetsTotalValue)
		{
			return 0;
		}

		public static ValueTuple<int, int, int> CalculateGrantedYears(int sessionYears, int bonusYears, int dailyEarnedYears, int currentYears)
		{
			return default(ValueTuple<int, int, int>);
		}

		public static int CalculatePrisonEnterTypeYears(PrisonEnterTypeDescription prisonEnterType)
		{
			return 0;
		}

		public static int CalculateRealmAssetsYears(int realmAssetsTotalValue)
		{
			return 0;
		}
	}
}
