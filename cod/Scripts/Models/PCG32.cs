using System.Runtime.CompilerServices;

public static class PCG32
{
	private const ulong _mult = 6364136223846793005uL;

	private const ulong _inc = 1442695040888963407uL;

	public static ulong GenerateState(ulong seed)
	{
		return 0uL;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static ulong Step(ulong state, ulong inc)
	{
		return 0uL;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static uint Next(ulong state, out ulong nextState)
	{
		nextState = default(ulong);
		return 0u;
	}

	public static uint GetNextUInt(ulong state, out ulong nextState)
	{
		nextState = default(ulong);
		return 0u;
	}

	public static int GetNextInt(ulong state, out ulong nextState)
	{
		nextState = default(ulong);
		return 0;
	}

	public static ulong GetNextULong(ulong state, out ulong nextState)
	{
		nextState = default(ulong);
		return 0uL;
	}

	public static long GetNextLong(ulong state, out ulong nextState)
	{
		nextState = default(ulong);
		return 0L;
	}

	public static float GetNextFloat(ulong state, out ulong nextState)
	{
		nextState = default(ulong);
		return 0f;
	}

	public static double GetNextDouble(ulong state, out ulong nextState)
	{
		nextState = default(ulong);
		return 0.0;
	}
}
