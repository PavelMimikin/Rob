using System.Collections.Generic;
using Models.Utils.Collections;

namespace Game.Global
{
	public class RegionsInfoModel
	{
		private readonly ReadOnlyDictionaryNonAlloc<string, RegionInfo> _regionInfosByRegionId;

		private readonly List<RegionInfo> _regionInfos;

		public bool NeedUpdate { get; set; }

		public Dictionary<string, RegionInfo>.ValueCollection Infos
		{
			get
			{
				return null;
			}
		}

		public RegionsInfoModel(IReadOnlyDictionary<string, IReadOnlyList<string>> regionUrls)
		{
		}

		public bool AllRegionPingWasAttempted()
		{
			return false;
		}

		public bool AllRegionsPinged()
		{
			return false;
		}

		public RegionInfo FindRegionWithLowestPing()
		{
			return null;
		}
	}
}
