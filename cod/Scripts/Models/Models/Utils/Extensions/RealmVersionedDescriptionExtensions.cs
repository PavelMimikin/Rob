using Models.Models.Realm;
using Models.References.Realm;

namespace Models.Utils.Extensions
{
	public static class RealmVersionedDescriptionExtensions
	{
		public static TValue GetValueByVersion<TValue>(this RealmVersionedValues<TValue> realmVersionedValues, RealmVersion realmVersion) where TValue : IRealmVersionedValue
		{
			return default(TValue);
		}

		private static TValue GetDescriptionByVersion<TValue>(TValue[] realmVersionedValues, RealmVersion realmVersion) where TValue : IRealmVersionedValue
		{
			return default(TValue);
		}
	}
}
