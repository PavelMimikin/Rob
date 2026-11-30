namespace UnityEngine.Splines
{
	internal static class SplineTypeUtility
	{
		internal static TangentMode GetTangentMode(this SplineType splineType)
		{
			return TangentMode.AutoSmooth;
		}
	}
}
