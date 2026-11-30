using References.Attributes;

namespace Models.References.Realm
{
	[BinarySerializable]
	public class RealmVersionedDescriptionValues : RealmVersionedValues<RealmVersionedDescriptionValue>
	{
		public RealmVersionedDescriptionValues(RealmVersionedDescriptionValue[] values)
			: base((RealmVersionedDescriptionValue[])null)
		{
		}
	}
}
