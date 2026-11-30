using System;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace Models.MathUtils
{
	public static class MathExtension
	{
		public const float Deg2Rad = (float)Math.PI / 180f;

		public const float Rad2Deg = 180f / (float)Math.PI;

		public const float Eps = 3.4028235E-38f;

		public static float DeltaAngle(float current, float target)
		{
			return 0f;
		}

		public static float DeltaAngleRad(float current, float target)
		{
			return 0f;
		}

		public static float Repeat(float t, float length)
		{
			return 0f;
		}

		public static float Clamp(float value, float min, float max)
		{
			return 0f;
		}

		public static int Clamp(int value, int min, int max)
		{
			return 0;
		}

		public static float LerpAngle(float a, float b, float t)
		{
			return 0f;
		}

		public static float LerpAngleRad(float a, float b, float t)
		{
			return 0f;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float Clamp01(float value)
		{
			return 0f;
		}

		public static float Clamp1(float value)
		{
			return 0f;
		}

		public static float MoveTowards(float current, float target, float maxDelta)
		{
			return 0f;
		}

		public static float MoveTowardsRad(float current, float target, float maxDelta)
		{
			return 0f;
		}

		public static long MoveTowards(long current, long target, long maxDelta)
		{
			return 0L;
		}

		public static float Sign(float f)
		{
			return 0f;
		}

		public static int NextPowerOfTwo(int n)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float Lerp(float a, float b, float t)
		{
			return 0f;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float LerpUnclamped(float a, float b, float t)
		{
			return 0f;
		}

		public static Vector2 Lerp(Vector2 a, Vector2 b, float t)
		{
			return default(Vector2);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float InverseLerp(float a, float b, float value)
		{
			return 0f;
		}

		public static bool Approximately(float a, float b)
		{
			return false;
		}
	}
}
