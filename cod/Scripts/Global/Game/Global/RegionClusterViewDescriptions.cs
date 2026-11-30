using System.Collections.Generic;
using Core;
using Models.References;
using UnityEngine;

namespace Game.Global
{
	public class RegionClusterViewDescriptions : ViewDescriptions<RegionClusterDescription, RegionClusterViewDescription>
	{
		private readonly Dictionary<string, string> _regionIdByCountry;

		[field: SerializeField]
		public IdentifiedProperty<RegionClusterDescription> FallbackRegion { get; private set; }

		[field: SerializeField]
		public int MaxPingWhenNotAllRegionsPinged { get; private set; }

		public string GetRegionIdByCountry(string country)
		{
			return null;
		}

		protected override void AfterDeserialize()
		{
		}
	}
}
