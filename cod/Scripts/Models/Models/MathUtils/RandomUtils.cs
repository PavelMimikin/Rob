namespace Models.MathUtils
{
	public static class RandomUtils
	{
		private static ulong _seed;

		public static ulong GenerateSeed()
		{
			return 0uL;
		}

		public static int GetNextInt(ulong seed, out ulong nextSeed)
		{
			nextSeed = default(ulong);
			return 0;
		}

		public static long GetNextLong(ulong seed, out ulong nextSeed)
		{
			nextSeed = default(ulong);
			return 0L;
		}

		public static float GetNextFloat(ulong seed, out ulong nextSeed)
		{
			nextSeed = default(ulong);
			return 0f;
		}

		public static double GetNextDouble(ulong seed, out ulong nextSeed)
		{
			nextSeed = default(ulong);
			return 0.0;
		}
	}
}
