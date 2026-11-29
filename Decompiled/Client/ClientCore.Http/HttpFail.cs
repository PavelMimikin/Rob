using System;
using System.Runtime.CompilerServices;
using System.Text;
using Framework.Http.HttpTransport;

namespace ClientCore.Http;

public abstract record HttpFail(string Url)
{
	public sealed record NoResponse(string Url, string Message) : HttpFail((string)null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public string Message { get; set; }

		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public bool Equals(NoResponse? other)
		{
			return false;
		}

		[CompilerGenerated]
		private NoResponse(NoResponse original)
			: base((string)null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out string Url, out string Message)
		{
			Url = null;
			Message = null;
		}
	}

	public sealed record UnexpectedStatus : HttpFail
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public int StatusCode { get; set; }

		public string Content { get; set; }

		public UnexpectedStatus(string Url, int StatusCode, string Content)
			: base((string)null)
		{
		}

		public UnexpectedStatus(string url, HttpResponse response)
			: base((string)null)
		{
		}

		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public bool Equals(UnexpectedStatus? other)
		{
			return false;
		}

		[CompilerGenerated]
		private UnexpectedStatus(UnexpectedStatus original)
			: base((string)null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out string Url, out int StatusCode, out string Content)
		{
			Url = null;
			StatusCode = default;
			Content = null;
		}
	}

	[CompilerGenerated]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return null;
		}
	}

	public string Url { get; set; }

	private const int _maxContentBytes = 512;

	private static string ReadContent(byte[] data)
	{
		return null;
	}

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
	public virtual bool Equals(HttpFail? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected HttpFail(HttpFail original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out string Url)
	{
		Url = null;
	}
}
