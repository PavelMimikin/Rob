using References.Attributes;

namespace Models.References.Realm
{
	[BinarySerializable]
	public class RealmVersionedBoolValues : RealmVersionedValues<RealmVersionedBoolValue>
	{
		public RealmVersionedBoolValues(RealmVersionedBoolValue[] values)
			: base((RealmVersionedBoolValue[])null)
		{
		}
	}
}
