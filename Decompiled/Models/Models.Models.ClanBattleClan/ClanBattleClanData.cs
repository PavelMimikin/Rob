using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.Clan;

namespace Models.Models.ClanBattleClan;

public record ClanBattleClanData(string Id, string Name, string Tag, ClanEmblemDescription Emblem)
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

	public string Id { get; set; }

	public string Name { get; set; }

	public string Tag { get; set; }

	public ClanEmblemDescription Emblem { get; set; }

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
	public virtual bool Equals(ClanBattleClanData? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected ClanBattleClanData(ClanBattleClanData original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out string Id, out string Name, out string Tag, out ClanEmblemDescription Emblem)
	{
		Id = null;
		Name = null;
		Tag = null;
		Emblem = null;
	}
}
