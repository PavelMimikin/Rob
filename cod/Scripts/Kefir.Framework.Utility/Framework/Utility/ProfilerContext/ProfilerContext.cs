using System;
using System.Runtime.CompilerServices;
using System.Text;
using Framework.Utility.ProfilerConsumer;

namespace Framework.Utility.ProfilerContext
{
	[NullableContext(1)]
	[Nullable(0)]
	public class ProfilerContext : IEquatable<ProfilerContext>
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

		public IProfilerConsumer Consumer { get; set; }

		public bool IsEnabled { get; set; }

		public ProfilerContext(IProfilerConsumer Consumer, bool IsEnabled)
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

		[NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(ProfilerContext left, ProfilerContext right)
		{
			return false;
		}

		[NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(ProfilerContext left, ProfilerContext right)
		{
			return false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return 0;
		}

		[NullableContext(2)]
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return false;
		}

		[NullableContext(2)]
		[CompilerGenerated]
		public virtual bool Equals(ProfilerContext other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ProfilerContext(ProfilerContext original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out IProfilerConsumer Consumer, out bool IsEnabled)
		{
			Consumer = null;
			IsEnabled = default(bool);
		}
	}
}
