using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class SynchronizedRandomValuesFactory : RandomValuesFactory
	{
		private static readonly AsyncLocal<Random> LocalRandom;

		private static Random Random
		{
			get
			{
				return null;
			}
		}

		public override int NextInt()
		{
			return 0;
		}

		public override int NextInt(int minValue, int maxValue)
		{
			return 0;
		}

		public override double NextDouble()
		{
			return 0.0;
		}

		public override void NextBytes(byte[] bytes)
		{
		}
	}
}
