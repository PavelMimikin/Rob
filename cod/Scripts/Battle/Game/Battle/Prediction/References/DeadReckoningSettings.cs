namespace Game.Battle.Prediction.References
{
	public static class DeadReckoningSettings
	{
		public const long ErrorCorrectionTime = 250L;

		public const float SmallErrorCorrectionSpeed = 0.4f;

		public const float MediumWithCollisionErrorCorrectionSpeed = 0.1f;

		public const float PositionMediumErrorRangeMin = 0.3f;

		public const float PositionMediumErrorRangeMax = 5f;

		public const float PositionMediumErrorRangeMinSqr = 0.09f;

		public const float PositionMediumErrorRangeMaxSqr = 25f;

		public const float RotationMediumErrorRangeMin = 0.3f;

		public const float RotationMediumErrorRangeMax = 1.8f;

		public const float LinearVelocityMediumErrorRangeMin = 5f;

		public const float LinearVelocityMediumErrorRangeMinSqr = 25f;

		public const float AngularVelocityMediumErrorRangeMin = 0.5f;

		public const float AngularVelocityMediumErrorRangeMinSqr = 0.25f;

		public const float ExtrapolationSmallErrorCorrectionSpeed = 0.7f;
	}
}
