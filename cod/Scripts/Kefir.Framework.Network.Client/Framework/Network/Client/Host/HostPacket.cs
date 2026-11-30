using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Framework.Network.Client.Host
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public abstract class HostPacket : IEquatable<HostPacket>
	{
		[System.Runtime.CompilerServices.Nullable(0)]
		public class StoppedHostPacket : HostPacket, IEquatable<StoppedHostPacket>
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
			public static bool operator !=(StoppedHostPacket left, StoppedHostPacket right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(StoppedHostPacket left, StoppedHostPacket right)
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
			public sealed override bool Equals(HostPacket other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(StoppedHostPacket other)
			{
				return false;
			}

			[CompilerGenerated]
			protected StoppedHostPacket(StoppedHostPacket original)
				: base(null)
			{
			}

			public StoppedHostPacket()
				: base(null)
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class ErrorHostPacket : HostPacket, IEquatable<ErrorHostPacket>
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

			public int ErrorCode { get; set; }

			public ErrorHostPacket(int ErrorCode)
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
			public static bool operator !=(ErrorHostPacket left, ErrorHostPacket right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(ErrorHostPacket left, ErrorHostPacket right)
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
			public sealed override bool Equals(HostPacket other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(ErrorHostPacket other)
			{
				return false;
			}

			[CompilerGenerated]
			protected ErrorHostPacket(ErrorHostPacket original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out int ErrorCode)
			{
				ErrorCode = default(int);
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class ExceptionHostPacket : HostPacket, IEquatable<ExceptionHostPacket>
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

			public Exception Exception { get; set; }

			public ExceptionHostPacket(Exception Exception)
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
			public static bool operator !=(ExceptionHostPacket left, ExceptionHostPacket right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(ExceptionHostPacket left, ExceptionHostPacket right)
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
			public sealed override bool Equals(HostPacket other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(ExceptionHostPacket other)
			{
				return false;
			}

			[CompilerGenerated]
			protected ExceptionHostPacket(ExceptionHostPacket original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out Exception Exception)
			{
				Exception = null;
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
		public static bool operator !=(HostPacket left, HostPacket right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(HostPacket left, HostPacket right)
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
		public virtual bool Equals(HostPacket other)
		{
			return false;
		}

		[CompilerGenerated]
		protected HostPacket(HostPacket original)
		{
		}

		protected HostPacket()
		{
		}
	}
}
