namespace UnityEngine.Splines
{
	internal struct SplineModificationData
	{
		public readonly Spline Spline;

		public readonly SplineModification Modification;

		public readonly int KnotIndex;

		public readonly float PrevCurveLength;

		public readonly float NextCurveLength;

		public SplineModificationData(Spline spline, SplineModification modification, int knotIndex, float prevCurveLength, float nextCurveLength)
		{
			Spline = null;
			Modification = SplineModification.Default;
			KnotIndex = 0;
			PrevCurveLength = 0f;
			NextCurveLength = 0f;
		}
	}
}
