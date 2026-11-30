using System.Collections.Generic;
using UnityEngine;

namespace IK
{
	public abstract class CartesianBlend2D<T>
	{
		private const int _itemSize = 3;

		private const float _eps = 0.0001f;

		private float[] _distancesBetweenPoints;

		private float[] _weights;

		private Vector2[] _positions;

		private int _count;

		private float? _lastPx;

		private float? _lastPy;

		public void RecalculateDistances(IReadOnlyList<Vector2> positions)
		{
		}

		public T CalculateData(IReadOnlyList<T> values, float px, float py)
		{
			return default(T);
		}

		private void TryRecalculateWeights(float px, float py)
		{
		}

		private void RecalculateWeightsFor(float px, float py)
		{
		}

		protected abstract T Multiply(T data, float multiplier);

		protected abstract T Sum(T x, T y);
	}
}
