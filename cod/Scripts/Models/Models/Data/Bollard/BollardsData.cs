using System;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Enum;
using Models.References.Bollard;

namespace Models.Data.Bollard
{
	public class BollardsData : ReferenceMapData<LocationBollardDescription, BollardData>
	{
		public BollardsData(ReadOnlyEnum<LocationBollardDescription> descriptions)
			: base((IEnum<LocationBollardDescription>)null, (Func<LocationBollardDescription, BollardData>)null)
		{
		}
	}
}
