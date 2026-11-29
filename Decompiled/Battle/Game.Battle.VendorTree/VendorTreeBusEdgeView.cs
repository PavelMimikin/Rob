using UnityEngine;

namespace Game.Battle.VendorTree;

public class VendorTreeBusEdgeView : VendorTreeBaseEdgeView
{
	private (RectTransform parentPort, RectTransform leftChildPort, RectTransform rightChildPort, bool isTop, bool hasData) _rebuildData;

	[field: SerializeField]
	private RectTransform Bar { get; set; }

	public void UpdateBus(RectTransform parentPort, RectTransform leftChildPort, RectTransform rightChildPort, bool isTop)
	{
	}

	private void LateUpdate()
	{
	}
}
