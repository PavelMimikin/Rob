using Models.Models.CargoExchanger;
using Models.Models.RobberAuthority;
using Models.References.Cargo;
using Models.References.Location;

namespace Models.Utils.Extensions
{
	public static class CargoExchangerExtensions
	{
		public static int CalculateReward(CargoExchangerModel cargoExchangerModel, RobberAuthorityModel robberAuthority, LocationDescription location)
		{
			return 0;
		}

		private static long GetCargoReward(CargoDescription cargoDescription, int count, params float[] bonusModifiers)
		{
			return 0L;
		}

		public static int CalculateArrestRewardCash(CargoExchangerModel cargoExchangerModel)
		{
			return 0;
		}

		public static int CalculateArrestRewardCargos(CargoExchangerModel cargoExchangerModel)
		{
			return 0;
		}
	}
}
