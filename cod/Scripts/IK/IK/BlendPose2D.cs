using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace IK
{
	public abstract class BlendPose2D<T> : PoseBone<T>, ISerializationCallbackReceiver, IBlendingPose<T>, IBlendingPose where T : struct
	{
		private const int _itemSize = 3;

		private const float _eps = 0.0001f;

		[SerializeField]
		private List<PoseBone<T>> _poseBones;

		[SerializeField]
		private List<Vector2> _positions;

		[SerializeField]
		private BlendArg _arg1;

		[SerializeField]
		private BlendArg _arg2;

		private readonly List<IBlendingPose<T>> _underlyingBlendingPoses;

		private float[] _distancesBetweenPoints;

		private float[] _weights;

		private int _count;

		private Thread _mainThread;

		private void CalculateDistances()
		{
		}

		private void OnValidate()
		{
		}

		private void ExtractBlendingComponents()
		{
		}

		private void CalculateWeights(float px, float py)
		{
		}

		protected abstract T Multiply(T data, float multiplier);

		protected abstract T Sum(T x, T y);

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		T IBlendingPose<T>.GetData(BlendArgs blendArgs)
		{
			return default(T);
		}

		bool IBlendingPose.RecalculateData(BlendArgs blendArgs)
		{
			return false;
		}

		private T RecalculateOwnData(BlendArgs blendArgs)
		{
			return default(T);
		}

		private T GetDataFromSource(int index, BlendArgs blendArgs)
		{
			return default(T);
		}

		private bool IsArgsChanged(BlendArgs blendArgs, int instanceId, out float x, out float y, out int hash)
		{
			x = default(float);
			y = default(float);
			hash = default(int);
			return false;
		}
	}
}
