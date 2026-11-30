using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Stats
{
	public struct QueryStatsOptions
	{
		public ProductUserId LocalUserId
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

		public Utf8String[] StatNames
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId TargetUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
