using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Leaderboards
{
	public struct Definition
	{
		public Utf8String LeaderboardId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String StatName
		{
			[IsReadOnly]
			get;
			set; }

		public LeaderboardAggregation Aggregation
		{
			[IsReadOnly]
			get;
			set; }

		public DateTimeOffset? StartTime
		{
			[IsReadOnly]
			get;
			set; }

		public DateTimeOffset? EndTime
		{
			[IsReadOnly]
			get;
			set; }
	}
}
