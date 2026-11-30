using Models.Models.Realm;
using References.Attributes;

namespace Models.References.Realm
{
	[BinarySerializable]
	public class RealmVersionedDescriptionValue : RealmVersionedValue<RealmVersionDescription>
	{
		public RealmVersionedDescriptionValue(RealmVersion realmVersion, RealmVersionDescription value)
			: base(default(RealmVersion), (RealmVersionDescription)null)
		{
		}
	}
}
