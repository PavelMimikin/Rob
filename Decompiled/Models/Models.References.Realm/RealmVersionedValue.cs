using Models.Models.Realm;

namespace Models.References.Realm;

public class RealmVersionedValue<T> : IRealmVersionedValue
{
	public RealmVersion RealmVersion { get; }

	public T Value { get; }

	public RealmVersionedValue(RealmVersion realmVersion, T value)
	{
	}
}
