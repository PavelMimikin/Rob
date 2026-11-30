using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;

namespace Tripolygon.UModelerX.Runtime
{
	public static class UMXParallel
	{
		internal static OrderablePartitioner<Tuple<int, int>> GetPartitioner(int fromInclusive, int toExclusive)
		{
			return null;
		}

		internal static void ForEach(int fromInclusive, int toExclusive, Action<Tuple<int, int>, ParallelLoopState> body)
		{
		}

		internal static void ForEach<TSource>(Partitioner<TSource> source, Action<TSource, ParallelLoopState> body)
		{
		}
	}
}
