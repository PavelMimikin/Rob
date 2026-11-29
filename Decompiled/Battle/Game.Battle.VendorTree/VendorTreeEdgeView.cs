using UnityEngine;

namespace Game.Battle.VendorTree;

public class VendorTreeEdgeView : VendorTreeBaseEdgeView
{
	private (RectTransform childTransform, RectTransform parentTransform, bool hasData) _rebuildData;

	public void UpdateEdge(RectTransform childTransform, RectTransform parentTransform)
	{
	}

	private void LateUpdate()
	{
	}
}
