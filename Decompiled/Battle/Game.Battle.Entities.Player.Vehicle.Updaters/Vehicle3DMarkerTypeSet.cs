using System;
using System.Runtime.CompilerServices;
using System.Text;
using Game.Battle.Map;

namespace Game.Battle.Entities.Player.Vehicle.Updaters;

public record Vehicle3DMarkerTypeSet(MapMarkerType Own, MapMarkerType Party, MapMarkerType Clan)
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

	public MapMarkerType Own { get; set; }

	public MapMarkerType Party { get; set; }

	public MapMarkerType Clan { get; set; }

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
	public virtual bool Equals(Vehicle3DMarkerTypeSet? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected Vehicle3DMarkerTypeSet(Vehicle3DMarkerTypeSet original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out MapMarkerType Own, out MapMarkerType Party, out MapMarkerType Clan)
	{
		Own = default;
		Party = default;
		Clan = default;
	}
}
