using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Leaderboards
{
	public struct QueryLeaderboardUserScoresOptions
	{
		public ProductUserId[] UserIds
		{
			[IsReadOnly]
			get;
			set; }

		public UserScoresQueryStatInfo[] StatInfo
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

		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
