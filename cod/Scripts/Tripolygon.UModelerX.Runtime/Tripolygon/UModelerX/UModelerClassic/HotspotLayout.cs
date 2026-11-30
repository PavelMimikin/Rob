using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.UModelerClassic
{
	public class HotspotLayout : ScriptableObject
	{
		public Texture2D texture;

		public List<Hotspot> hotspotList;

		public int selectedHotspotIndex;
	}
}
