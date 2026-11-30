using Models.Models.Realm;
using Models.References.ClanBattle;

namespace Models.Utils.Extensions
{
	public static class ClanConquestObjectTypeDescriptionExtensions
	{
		public static bool IsEnabled(this ClanConquestObjectTypeDescription description, RealmVersion realmVersion)
		{
			return false;
		}
	}
}
