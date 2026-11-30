using System.Runtime.InteropServices;

namespace UnityEngine.Splines.Interpolators
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct SmoothStepFloat : IInterpolator<float>
	{
		public float Interpolate(float a, float b, float t)
		{
			return 0f;
		}
	}
}
