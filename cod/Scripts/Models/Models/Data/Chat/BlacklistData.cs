using System;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;
using Framework.Replication.PrimitiveSerializer;

namespace Models.Data.Chat
{
	public class BlacklistData : DictionaryData<long, IPrimitiveData<string>>
	{
		public BlacklistData()
			: base(0, (IPrimitiveSerializer<long>)null, (Func<long, IPrimitiveData<string>>)null)
		{
		}
	}
}
