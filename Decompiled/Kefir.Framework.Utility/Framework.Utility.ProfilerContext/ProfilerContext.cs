using System;
using System.Runtime.CompilerServices;
using System.Text;
using Framework.Utility.ProfilerConsumer;

namespace Framework.Utility.ProfilerContext;

public record ProfilerContext(IProfilerConsumer Consumer, bool IsEnabled)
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
	public virtual bool Equals(ProfilerContext? other)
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
		IsEnabled = default;
	}
}
