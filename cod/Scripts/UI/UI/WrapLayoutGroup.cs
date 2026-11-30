using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
	[AddComponentMenu("Layout/Wrap Layout Group")]
	[ExecuteAlways]
	public class WrapLayoutGroup : LayoutGroup
	{
		[SerializeField]
		private Vector2 _spacing;

		private readonly List<float> _rowHeights;

		private readonly List<int> _rowChildCount;

		public override void CalculateLayoutInputVertical()
		{
		}

		public override void SetLayoutHorizontal()
		{
		}

		public override void SetLayoutVertical()
		{
		}
	}
}
