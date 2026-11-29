using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Game.Global.ServerShutdownNotifications;

public abstract record ServerShutdownTime
{
	public record Dynamic(long EndTs) : ServerShutdownTime(null)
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

		[CompilerGenerated]
		public virtual bool Equals(Dynamic? other)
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
			EndTs = default;
		}
	}

	public record Static(TimeSpan Time, long NotificationDuration) : ServerShutdownTime(null)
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

		[CompilerGenerated]
		public virtual bool Equals(Static? other)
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
			Time = default;
			NotificationDuration = default;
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
	public virtual bool Equals(ServerShutdownTime? other)
	{
		return false;
	}
}
