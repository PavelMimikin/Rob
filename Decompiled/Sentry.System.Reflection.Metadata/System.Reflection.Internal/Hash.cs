using System.Collections.Immutable;

namespace System.Reflection.Internal;

internal static class Hash
{
	internal const int FnvOffsetBias = -2128831035;

	internal const int FnvPrime = 16777619;

	internal static int Combine(int newKey, int currentKey)
	{
		return 0;
	}

	internal static int Combine(uint newKey, int currentKey)
	{
		return 0;
	}

	internal static int Combine(bool newKeyPart, int currentKey)
	{
		return 0;
	}

	internal static int GetFNVHashCode(byte[] data)
	{
		return 0;
	}

	internal static int GetFNVHashCode(ImmutableArray<byte> data)
	{
		return 0;
	}
}
