using System;
using System.Collections.Generic;

namespace IK
{
	public class BlendArgs : IDisposable
	{
		private readonly Dictionary<BlendArg, float> _floats;

		public static readonly BlendArgs Default;

		public float GetFloat(BlendArg parameter)
		{
			return 0f;
		}

		public void SetFloat(BlendArg parameter, float value)
		{
		}

		public void Dispose()
		{
		}

		internal static int GetHashCode(BlendArg blendArg, float x)
		{
			return 0;
		}

		internal static int GetHashcode(BlendArg blendArg, float x, float y)
		{
			return 0;
		}
	}
}
