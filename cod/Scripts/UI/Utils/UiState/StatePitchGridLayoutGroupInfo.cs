using System;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Utils.UiState
{
	[Serializable]
	public class StatePitchGridLayoutGroupInfo : StateInfo<PitchGridLayoutGroup>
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
		private float _skewX;

		[SerializeField]
		private float _skewY;

		public override void Apply(PitchGridLayoutGroup target)
		{
		}

		public override void Take(PitchGridLayoutGroup target)
		{
		}
	}
}
