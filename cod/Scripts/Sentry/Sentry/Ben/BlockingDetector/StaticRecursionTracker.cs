using System;

namespace Sentry.Ben.BlockingDetector
{
	internal class StaticRecursionTracker : IRecursionTracker
	{
		[ThreadStatic]
		private static int RecursionCount;

		public void Recurse()
		{
		}

		public void Backtrack()
		{
		}

		public bool IsRecursive()
		{
			return false;
		}

		public bool IsFirstRecursion()
		{
			return false;
		}
	}
}
