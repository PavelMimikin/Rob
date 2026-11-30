using System;
using UnityEngine;
using UnityEngine.UI;

namespace Utils.UiState
{
	[Serializable]
	public class StateGridLayoutGroupInfo : StateInfo<GridLayoutGroup>
	{
		[SerializeField]
		private RectOffset _padding;

		[SerializeField]
		private Vector2 _cellSize;

		[SerializeField]
		private Vector2 _spacing;

		[SerializeField]
		private GridLayoutGroup.Corner _startCorner;

		[SerializeField]
		private GridLayoutGroup.Axis _startAxis;

		[SerializeField]
		private TextAnchor _childAlignment;

		[SerializeField]
		private GridLayoutGroup.Constraint _constraint;

		[SerializeField]
		private int _constraintCount;

		public override void Apply(GridLayoutGroup target)
		{
		}

		public override void Take(GridLayoutGroup target)
		{
		}
	}
}
