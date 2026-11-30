using UI.Layout;
using UnityEngine;

namespace Game.Battle.VendorTree
{
	public class VendorTreeNodeView : MonoBehaviour
	{
		private RectTransform _rectTransform;

		[field: SerializeField]
		public LayoutGroupElement LayoutGroupElement { get; private set; }

		[field: SerializeField]
		public LayoutGroupElement ChildrenLayoutGroupElement { get; private set; }

		[field: SerializeField]
		public VendorTreeItemView ItemView { get; private set; }

		[field: SerializeField]
		public RectTransform ChildrenContainer { get; private set; }

		public RectTransform RectTransform
		{
			get
			{
				return null;
			}
		}

		public void UpdateNode(Vector2 halfDistanceBetweenNodes, VendorTreeQuadrant quadrant, Vector2Int selfSlide, Vector2Int childrenSlide)
		{
		}
	}
}
