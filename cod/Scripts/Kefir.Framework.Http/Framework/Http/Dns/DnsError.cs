using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Framework.Http.Dns
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public abstract class DnsError : IEquatable<DnsError>
	{
		[System.Runtime.CompilerServices.Nullable(0)]
		public class Timeout : DnsError, IEquatable<Timeout>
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

			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(Timeout left, Timeout right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Timeout left, Timeout right)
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
			public sealed override bool Equals(DnsError other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Timeout other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Timeout(Timeout original)
				: base(null)
			{
			}

			public Timeout()
				: base(null)
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class Exception : DnsError, IEquatable<Exception>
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

			public System.Exception Value { get; set; }

			public Exception(System.Exception Value)
				: base(null)
			{
			}

			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(Exception left, Exception right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Exception left, Exception right)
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
			public sealed override bool Equals(DnsError other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Exception other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Exception(Exception original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out System.Exception Value)
			{
				Value = null;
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
		public static bool operator !=(DnsError left, DnsError right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(DnsError left, DnsError right)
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
		public virtual bool Equals(DnsError other)
		{
			return false;
		}

		[CompilerGenerated]
		protected DnsError(DnsError original)
		{
		}

		protected DnsError()
		{
		}
	}
}
