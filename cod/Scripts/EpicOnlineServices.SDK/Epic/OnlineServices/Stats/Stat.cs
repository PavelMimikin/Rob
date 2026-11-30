using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Stats
{
	public struct Stat
	{
		public Utf8String Name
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

		public int Value
		{
			[IsReadOnly]
			get;
			set; }
	}
}
