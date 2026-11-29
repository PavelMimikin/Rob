namespace Models.References.Realm;

public class RealmVersionedValues<TValue> where TValue : IRealmVersionedValue
{
	public TValue[] Values { get; }

	public RealmVersionedValues(TValue[] values)
	{
	}
}
