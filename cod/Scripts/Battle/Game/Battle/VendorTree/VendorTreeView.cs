using System.Collections.Generic;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Battle.VendorTree
{
	public class VendorTreeView : MonoBehaviour
	{
		[field: SerializeField]
		public ClickButtonView BackgroundButton { get; private set; }

		[field: SerializeField]
		public ScrollRect Scroll { get; private set; }

		[field: SerializeField]
		public RectTransform UnlockedEdgesContent { get; private set; }

		[field: SerializeField]
		public RectTransform LockedEdgesContent { get; private set; }

		[field: SerializeField]
		public RectTransform TreeViewCenter { get; private set; }

		[field: SerializeField]
		public List<VendorTreeCustomNode> CustomNodes { get; private set; }
	}
}
