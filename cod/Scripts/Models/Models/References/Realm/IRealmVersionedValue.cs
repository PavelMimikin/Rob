using Models.Models.Realm;

namespace Models.References.Realm
{
	public interface IRealmVersionedValue
	{
		RealmVersion RealmVersion { get; }
	}
}
