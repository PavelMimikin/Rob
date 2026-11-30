using System;

namespace Epic.OnlineServices.Stats
{
	public sealed class StatsInterface : Handle
	{
		public const int COPYSTATBYINDEX_API_LATEST = 1;

		public const int COPYSTATBYNAME_API_LATEST = 1;

		public const int GETSTATCOUNT_API_LATEST = 1;

		public const int GETSTATSCOUNT_API_LATEST = 1;

		public const int INGESTDATA_API_LATEST = 1;

		public const int INGESTSTAT_API_LATEST = 3;

		public const int MAX_INGEST_STATS = 3000;

		public const int MAX_QUERY_STATS = 1000;

		public const int QUERYSTATS_API_LATEST = 3;

		public const int STAT_API_LATEST = 1;

		public const int TIME_UNDEFINED = -1;

		public StatsInterface()
		{
		}

		public StatsInterface(IntPtr innerHandle)
		{
		}

		public Result CopyStatByIndex(ref CopyStatByIndexOptions options, out Stat? outStat)
		{
			outStat = null;
			return Result.Success;
		}

		public Result CopyStatByName(ref CopyStatByNameOptions options, out Stat? outStat)
		{
			outStat = null;
			return Result.Success;
		}

		public uint GetStatsCount(ref GetStatCountOptions options)
		{
			return 0u;
		}

		public void IngestStat(ref IngestStatOptions options, object clientData, OnIngestStatCompleteCallback completionDelegate)
		{
		}

		public void QueryStats(ref QueryStatsOptions options, object clientData, OnQueryStatsCompleteCallback completionDelegate)
		{
		}
	}
}
