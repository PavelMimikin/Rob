using System;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;
using Framework.Replication.PrimitiveSerializer;

namespace Models.Data
{
	public class RouletteBetData : DictionaryData<int, LongData>
	{
		public RouletteBetData()
			: base(0, (IPrimitiveSerializer<int>)null, (Func<int, LongData>)null)
		{
		}
	}
}
