using System.Collections.Generic;

namespace Game.Global
{
	public class RealmsInfoModel
	{
		private readonly Dictionary<string, RegionRealms> _reamlsByRegion;

		public RealmEntry SearchResult { get; set; }

		public RealmEntry SelectedRealm { get; set; }

		public RealmsInfoModel(IEnumerable<string> regions)
		{
		}

		public RegionRealms GetRealmByRegion(string region)
		{
			return null;
		}
	}
}
