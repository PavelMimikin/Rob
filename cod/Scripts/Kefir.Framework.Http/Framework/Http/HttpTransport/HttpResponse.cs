using System;
using System.Runtime.CompilerServices;
using System.Text;
using Framework.Http.HttpHeaders;

namespace Framework.Http.HttpTransport
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class HttpResponse : IEquatable<HttpResponse>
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

		public HttpResponse(int StatusCode, byte[] Data, IHttpHeaders Headers)
		{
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

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(HttpResponse left, HttpResponse right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(HttpResponse left, HttpResponse right)
		{
			return false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return 0;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public virtual bool Equals(HttpResponse other)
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
			StatusCode = default(int);
			Data = null;
			Headers = null;
		}
	}
}
