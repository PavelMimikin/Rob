using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class HotspotRule
	{
		[NonReorderable]
		public HotspotLayout parentLayoutData;

		[SerializeField]
		public bool enableRule;

		public virtual HotspotRule Clone()
		{
			return null;
		}

		public virtual void Copy(HotspotRule source)
		{
		}

		public virtual HotspotRule InitRule(UModelerXHotspot ActiveHotspot, HotspotLayout hotspotLayout)
		{
			return null;
		}
	}
}
