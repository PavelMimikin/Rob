using System;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.PrimitiveSerializer;
using Models.Models.LocationBounds;

namespace Models.Data.Party
{
	public class PartyVehiclesData : DictionaryData<long, PartyVehicleData>
	{
		public PartyVehiclesData(LocationBoundsModel locationBoundsModel)
			: base(0, (IPrimitiveSerializer<long>)null, (Func<long, PartyVehicleData>)null)
		{
		}
	}
}
