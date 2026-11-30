namespace Models.HitBox.Types
{
	public static class HitType
	{
		public const int Default = 0;

		public const int Character = 1;

		public const int Vehicle = 2;

		public const int Head = 4;

		public const int GrenadeHitCheck = 8;

		public const int GrenadeHitKnockoutCheck = 16;

		public const int Transparent = 32;

		public const int TransparentView = 64;

		public const int CanInteractThrough = 128;

		public const int TransparentForGrenadeEffects = 256;

		public const int Body = 512;

		public const int Legs = 1024;
	}
}
