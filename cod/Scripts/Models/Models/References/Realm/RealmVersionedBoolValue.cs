using Models.Models.Realm;
using References.Attributes;

namespace Models.References.Realm
{
	[BinarySerializable]
	public class RealmVersionedBoolValue : RealmVersionedValue<bool>
	{
		public RealmVersionedBoolValue(RealmVersion realmVersion, bool value)
			: base(default(RealmVersion), false)
		{
		}
	}
}
