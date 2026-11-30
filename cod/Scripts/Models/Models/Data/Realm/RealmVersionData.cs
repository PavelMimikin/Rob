using Framework.Replication.Data.Primitive;
using Framework.Replication.PrimitiveSerializer;
using Models.Models.Realm;

namespace Models.Data.Realm
{
	public class RealmVersionData : PrimitiveData<RealmVersion>
	{
		public RealmVersionData()
			: base((IPrimitiveSerializer<RealmVersion>)null, default(RealmVersion))
		{
		}
	}
}
