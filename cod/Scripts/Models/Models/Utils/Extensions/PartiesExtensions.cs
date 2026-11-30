using Models.Models.Parties;
using Models.Models.Vehicle;

namespace Models.Utils.Extensions
{
	public static class PartiesExtensions
	{
		public const int PartySizeWhenNotInParty = 1;

		public static bool IsSameParty(this IParties parties, int entityId1, int entityId2)
		{
			return false;
		}

		public static int GetPartySize(this IParties parties, int entityId)
		{
			return 0;
		}

		public static bool IsVehicleHeldByParty(this IParties parties, int characterEntityId, VehicleModel vehicle)
		{
			return false;
		}
	}
}
