using System.Collections.Generic;

namespace IK
{
	public abstract class Blend1D<T>
	{
		private float[] _positions;

		private int _count;

		public void SetPositions(IReadOnlyList<float> positions)
		{
		}

		public T CalculateData(IReadOnlyList<T> values, float px)
		{
			return default(T);
		}

		protected abstract T Multiply(T data, float multiplier);

		protected abstract T Sum(T x, T y);
	}
}
