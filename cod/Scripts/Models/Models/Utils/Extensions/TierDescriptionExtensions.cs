using Models.Models.Realm;
using Models.References.Realm;

namespace Models.Utils.Extensions
{
	public static class TierDescriptionExtensions
	{
		public static bool TryGetParams(this TierDescription tier, RealmVersion realmVersion, out TierParams tierParams)
		{
			tierParams = null;
			return false;
		}

		public static TierParams GetParams(this TierDescription tier, RealmVersion realmVersion)
		{
			return null;
		}

		public static bool IsEnabled(this TierDescription tier, RealmVersion realmVersion)
		{
			return false;
		}
	}
}
