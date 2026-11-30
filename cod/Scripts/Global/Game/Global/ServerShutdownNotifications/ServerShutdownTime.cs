using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Game.Global.ServerShutdownNotifications
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public abstract class ServerShutdownTime : IEquatable<ServerShutdownTime>
	{
		[System.Runtime.CompilerServices.Nullable(0)]
		public class Dynamic : ServerShutdownTime, IEquatable<Dynamic>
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

			public long EndTs { get; set; }

			public Dynamic(long EndTs)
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
			public static bool operator !=(Dynamic left, Dynamic right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Dynamic left, Dynamic right)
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
			public sealed override bool Equals(ServerShutdownTime other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Dynamic other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Dynamic(Dynamic original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long EndTs)
			{
				EndTs = default(long);
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class Static : ServerShutdownTime, IEquatable<Static>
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

			public TimeSpan Time { get; set; }

			public long NotificationDuration { get; set; }

			public Static(TimeSpan Time, long NotificationDuration)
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
			public static bool operator !=(Static left, Static right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Static left, Static right)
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
			public sealed override bool Equals(ServerShutdownTime other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Static other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Static(Static original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out TimeSpan Time, out long NotificationDuration)
			{
				Time = default(TimeSpan);
				NotificationDuration = default(long);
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
		public static bool operator !=(ServerShutdownTime left, ServerShutdownTime right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(ServerShutdownTime left, ServerShutdownTime right)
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
		public virtual bool Equals(ServerShutdownTime other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ServerShutdownTime(ServerShutdownTime original)
		{
		}

		protected ServerShutdownTime()
		{
		}
	}
}
