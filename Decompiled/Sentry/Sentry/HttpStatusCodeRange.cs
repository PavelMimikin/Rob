using System.Net;
using System.Runtime.CompilerServices;
using System.Text;

namespace Sentry;

public readonly record struct HttpStatusCodeRange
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

	public static implicit operator HttpStatusCodeRange((int Start, int End) range)
	{
		return default;
	}

	public static implicit operator HttpStatusCodeRange(int statusCode)
	{
		return default;
	}

	public static implicit operator HttpStatusCodeRange(HttpStatusCode statusCode)
	{
		return default;
	}

	public static implicit operator HttpStatusCodeRange((HttpStatusCode start, HttpStatusCode end) range)
	{
		return default;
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
	public bool Equals(HttpStatusCodeRange other)
	{
		return false;
	}
}
