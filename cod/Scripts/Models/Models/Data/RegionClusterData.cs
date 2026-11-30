using Framework.Replication.Data.Primitive;
using Framework.Replication.Enum;
using Models.References;

namespace Models.Data
{
	public class RegionClusterData : ReferenceData<RegionClusterDescription>
	{
		public RegionClusterData()
			: base((IEnum<RegionClusterDescription>)null)
		{
		}
	}
}
