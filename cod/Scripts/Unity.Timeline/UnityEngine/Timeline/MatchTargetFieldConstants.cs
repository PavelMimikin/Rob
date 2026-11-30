namespace UnityEngine.Timeline
{
	internal static class MatchTargetFieldConstants
	{
		public const MatchTargetFields All = MatchTargetFields.PositionX | MatchTargetFields.PositionY | MatchTargetFields.PositionZ | MatchTargetFields.RotationX | MatchTargetFields.RotationY | MatchTargetFields.RotationZ;

		public const MatchTargetFields None = (MatchTargetFields)0;

		public const MatchTargetFields Position = MatchTargetFields.PositionX | MatchTargetFields.PositionY | MatchTargetFields.PositionZ;

		public const MatchTargetFields Rotation = MatchTargetFields.RotationX | MatchTargetFields.RotationY | MatchTargetFields.RotationZ;

		public static bool HasAny(this MatchTargetFields me, MatchTargetFields fields)
		{
			return false;
		}

		public static MatchTargetFields Toggle(this MatchTargetFields me, MatchTargetFields flag)
		{
			return (MatchTargetFields)0;
		}
	}
}
