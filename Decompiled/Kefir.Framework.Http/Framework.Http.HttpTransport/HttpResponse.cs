using System;
using System.Runtime.CompilerServices;
using System.Text;
using Framework.Http.HttpHeaders;

namespace Framework.Http.HttpTransport;

public record HttpResponse(int StatusCode, byte[] Data, IHttpHeaders Headers)
{
	[CompilerGenerated]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return null;
		}
	}

	public int StatusCode { get; set; }

	public byte[] Data { get; set; }

	public IHttpHeaders Headers { get; set; }

	[CompilerGenerated]
	public override string ToString()
	{
		return null;
	}

	[CompilerGenerated]
	protected virtual bool PrintMembers(StringBuilder builder)
	{
		return false;
	}

	[CompilerGenerated]
	public virtual bool Equals(HttpResponse? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected HttpResponse(HttpResponse original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out int StatusCode, out byte[] Data, out IHttpHeaders Headers)
	{
		StatusCode = default;
		Data = null;
		Headers = null;
	}
}
