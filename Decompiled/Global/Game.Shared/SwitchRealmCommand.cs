using System;
using System.Runtime.CompilerServices;
using System.Text;
using Game.Global;

namespace Game.Shared;

public record SwitchRealmCommand(RealmEntry DestinationRealm) : INetworkCommand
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

	public RealmEntry DestinationRealm { get; set; }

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
	public virtual bool Equals(SwitchRealmCommand? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected SwitchRealmCommand(SwitchRealmCommand original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out RealmEntry DestinationRealm)
	{
		DestinationRealm = null;
	}
}
