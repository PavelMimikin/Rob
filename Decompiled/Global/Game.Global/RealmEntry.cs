using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.Models.Realm;

namespace Game.Global;

public record RealmEntry(string Region, int Realm, int Name1st, int Name2nd, int UserCount, long StartTs, RealmVersion Version)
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

	public string Region { get; set; }

	public int Realm { get; set; }

	public int Name1st { get; set; }

	public int Name2nd { get; set; }

	public int UserCount { get; set; }

	public long StartTs { get; set; }

	public RealmVersion Version { get; set; }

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
	public virtual bool Equals(RealmEntry? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected RealmEntry(RealmEntry original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out string Region, out int Realm, out int Name1st, out int Name2nd, out int UserCount, out long StartTs, out RealmVersion Version)
	{
		Region = null;
		Realm = default;
		Name1st = default;
		Name2nd = default;
		UserCount = default;
		StartTs = default;
		Version = default;
	}
}
