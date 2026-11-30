using System;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;
using Framework.Replication.PrimitiveSerializer;
using Models.References.Tattoo;

namespace Models.Data
{
	public class TattoosData : DictionaryData<TattooDescription, IPrimitiveData<int>>
	{
		public TattoosData()
			: base(0, (IPrimitiveSerializer<TattooDescription>)null, (Func<TattooDescription, IPrimitiveData<int>>)null)
		{
		}
	}
}
