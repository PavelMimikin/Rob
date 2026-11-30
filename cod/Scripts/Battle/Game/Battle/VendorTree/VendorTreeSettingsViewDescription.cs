using Game.Global.UI.Map;
using Kefir.InspectorAttributes;
using UnityEngine;

namespace Game.Battle.VendorTree
{
	public class VendorTreeSettingsViewDescription : ScriptableObject
	{
		[field: SerializeField]
		public MapViewDescription VendorTreeZoomViewDescription { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Расстояние между нодами", null)]
		public Vector2 HalfDistanceBetweenNodes { get; private set; }
	}
}
