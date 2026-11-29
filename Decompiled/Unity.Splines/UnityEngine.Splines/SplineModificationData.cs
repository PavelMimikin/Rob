namespace UnityEngine.Splines;

internal struct SplineModificationData(Spline spline, SplineModification modification, int knotIndex, float prevCurveLength, float nextCurveLength)
{
	public readonly Spline Spline = null;

	public readonly SplineModification Modification = SplineModification.Default;

	public readonly int KnotIndex = 0;

	public readonly float PrevCurveLength = 0f;

	public readonly float NextCurveLength = 0f;
}
