using System;
using System.Runtime.CompilerServices;
using System.Text;
using Framework.Http.HttpTransport;

namespace ClientCore.Http
{
	public abstract class HttpFail : IEquatable<HttpFail>
	{
		public sealed class NoResponse : HttpFail, IEquatable<NoResponse>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public string Message { get; set; }

			public NoResponse(string Url, string Message)
				: base((string)null)
			{
			}

			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(NoResponse left, NoResponse right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(NoResponse left, NoResponse right)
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
			public sealed override bool Equals(HttpFail other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public bool Equals(NoResponse other)
			{
				return false;
			}

			[CompilerGenerated]
			private NoResponse([System.Runtime.CompilerServices.Nullable(1)] NoResponse original)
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

		public sealed class UnexpectedStatus : HttpFail, IEquatable<UnexpectedStatus>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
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

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(UnexpectedStatus left, UnexpectedStatus right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(UnexpectedStatus left, UnexpectedStatus right)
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
			public sealed override bool Equals(HttpFail other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public bool Equals(UnexpectedStatus other)
			{
				return false;
			}

			[CompilerGenerated]
			private UnexpectedStatus([System.Runtime.CompilerServices.Nullable(1)] UnexpectedStatus original)
				: base((string)null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out string Url, out int StatusCode, out string Content)
			{
				Url = null;
				StatusCode = default(int);
				Content = null;
			}
		}

		private const int _maxContentBytes = 512;

		[System.Runtime.CompilerServices.Nullable(1)]
		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public string Url { get; set; }

		protected HttpFail(string Url)
		{
		}

		private static string ReadContent(byte[] data)
		{
			return null;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(HttpFail left, HttpFail right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(HttpFail left, HttpFail right)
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
		public virtual bool Equals(HttpFail other)
		{
			return false;
		}

		[CompilerGenerated]
		protected HttpFail([System.Runtime.CompilerServices.Nullable(1)] HttpFail original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out string Url)
		{
			Url = null;
		}
	}
}
