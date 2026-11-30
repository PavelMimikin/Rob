using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Leaderboards
{
	public struct QueryLeaderboardDefinitionsOptions
	{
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

		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
