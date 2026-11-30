using System.Runtime.CompilerServices;

namespace Sentry.Internal
{
	internal abstract class RandomValuesFactory
	{
		public abstract int NextInt();

		public abstract int NextInt(int minValue, int maxValue);

		public abstract double NextDouble();

		[NullableContext(1)]
		public abstract void NextBytes(byte[] bytes);

		public bool NextBool(double rate)
		{
			return false;
		}
	}
}
