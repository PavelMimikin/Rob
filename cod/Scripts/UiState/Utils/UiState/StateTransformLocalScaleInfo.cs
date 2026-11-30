using System;
using UnityEngine;

namespace Utils.UiState
{
	[Serializable]
	public class StateTransformLocalScaleInfo : StateInfo<Transform>
	{
		[SerializeField]
		private Vector2 _localScale;

		public override void Apply(Transform target)
		{
		}

		public override void Take(Transform target)
		{
		}
	}
}
