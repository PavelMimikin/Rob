using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Framework.Utility.AppInfo;

public record AppInfo(string Name, int Process, string Version, string Environment)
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

	public string Name { get; set; }

	public int Process { get; set; }

	public string Version { get; set; }

	public string Environment { get; set; }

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
	public virtual bool Equals(AppInfo? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected AppInfo(AppInfo original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out string Name, out int Process, out string Version, out string Environment)
	{
		Name = null;
		Process = default;
		Version = null;
		Environment = null;
	}
}
