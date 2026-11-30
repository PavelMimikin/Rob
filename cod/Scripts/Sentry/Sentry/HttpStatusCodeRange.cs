using System;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;

namespace Sentry
{
	[IsReadOnly]
	public struct HttpStatusCodeRange : IEquatable<HttpStatusCodeRange>
	{
		public int Start { get; set; }

		public int End { get; set; }

		public HttpStatusCodeRange(int statusCode)
		{
			Start = 0;
			End = 0;
		}

		public HttpStatusCodeRange(int start, int end)
		{
			Start = 0;
			End = 0;
		}

		public static implicit operator HttpStatusCodeRange([TupleElementNames(new string[] { "Start", "End" })] ValueTuple<int, int> range)
		{
			return default(HttpStatusCodeRange);
		}

		public static implicit operator HttpStatusCodeRange(int statusCode)
		{
			return default(HttpStatusCodeRange);
		}

		public static implicit operator HttpStatusCodeRange(HttpStatusCode statusCode)
		{
			return default(HttpStatusCodeRange);
		}

		public static implicit operator HttpStatusCodeRange([TupleElementNames(new string[] { "start", "end" })] ValueTuple<HttpStatusCode, HttpStatusCode> range)
		{
			return default(HttpStatusCodeRange);
		}

		public bool Contains(int statusCode)
		{
			return false;
		}

		public bool Contains(HttpStatusCode statusCode)
		{
			return false;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public static bool operator !=(HttpStatusCodeRange left, HttpStatusCodeRange right)
		{
			return false;
		}

		[CompilerGenerated]
		public static bool operator ==(HttpStatusCodeRange left, HttpStatusCodeRange right)
		{
			return false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return 0;
		}

		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return false;
		}

		[CompilerGenerated]
		public bool Equals(HttpStatusCodeRange other)
		{
			return false;
		}
	}
}
