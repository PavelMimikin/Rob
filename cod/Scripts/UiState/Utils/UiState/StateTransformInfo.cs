using System;
using UnityEngine;

namespace Utils.UiState
{
	[Serializable]
	public class StateTransformInfo : StateInfo<Transform>
	{
		[SerializeField]
		private Vector3 _localPosition;

		[SerializeField]
		private Vector3 _localVector3Rotation;

		[SerializeField]
		private Vector3 _localScale;

		public Vector3 LocalPosition
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
			set
			{
			}
		}

		public Vector3 LocalEulerAngles
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
			set
			{
			}
		}

		public Vector3 LocalScale
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
			set
			{
			}
		}

		public override void Apply(Transform target)
		{
		}

		public override void Take(Transform target)
		{
		}
	}
}
