using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using References.Attributes;

namespace Models.References.Location.LocationVehiclesSpawnPoints;

[BinarySerializable]
public record LocationVehicleSpawnDescription(IReadOnlyList<LocationVehicleSpawnPointDescription> Points)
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

	public IReadOnlyList<LocationVehicleSpawnPointDescription> Points { get; set; }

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
	public virtual bool Equals(LocationVehicleSpawnDescription? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected LocationVehicleSpawnDescription(LocationVehicleSpawnDescription original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out IReadOnlyList<LocationVehicleSpawnPointDescription> Points)
	{
		Points = null;
	}
}
