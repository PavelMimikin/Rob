namespace Models.Physics.BroadPhase.Utils
{
	public static class BroadPhaseContactFlags
	{
		public const int Trigger = 1;

		public const int UsePCM = 2;

		public const int HandledByNarrowPhase = 1073741824;

		public const int Used = int.MinValue;
	}
}
