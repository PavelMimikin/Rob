using System;
using UnityEngine;

namespace Utils.UiState
{
	[Serializable]
	public class StateRectTransformInfo : StateInfo<RectTransform>
	{
		[SerializeField]
		private Vector2 _anchorMin;

		[SerializeField]
		private Vector2 _anchorMax;

		[SerializeField]
		private Vector2 _anchoredPosition;

		[SerializeField]
		private Vector2 _sizeDelta;

		[SerializeField]
		private Vector2 _pivot;

		[SerializeField]
		private Quaternion _localRotation;

		[SerializeField]
		private Vector3 _localVector3Rotation;

		[SerializeField]
		private Vector3 _localScale;

		[SerializeField]
		private bool _useVectorRotation;

		public override void Apply(RectTransform target)
		{
		}

		public override void Take(RectTransform target)
		{
		}
	}
}
