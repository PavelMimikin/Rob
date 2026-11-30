using System;
using System.Collections.Generic;
using UnityEngine;

namespace IK
{
	[Serializable]
	internal class TreeWeightSource : ISerializationCallbackReceiver
	{
		[SerializeField]
		private SourceType _sourceType;

		[SerializeField]
		private float _value;

		[SerializeField]
		private AnimationCurve _curve;

		[SerializeField]
		private Blend _blendType;

		[SerializeField]
		private string _blendParameterX;

		[SerializeField]
		private string _blendParameterY;

		[SerializeField]
		private List<float> _blendPositions1dim;

		[SerializeField]
		private List<Vector2> _blendPositions2dim;

		[SerializeField]
		private List<TreeWeightSource> _blendSources;

		private int _x;

		private int _y;

		private List<float> _values;

		private FloatCartesianBlend2D _blender2D;

		private FloatBlend1D _blender1D;

		public float GetWeight(Animator animator, float normalizedTime)
		{
			return 0f;
		}

		private void MapNodesIntoValues(List<float> values, List<TreeWeightSource> nodes, Animator animator, float normalizedTime)
		{
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
