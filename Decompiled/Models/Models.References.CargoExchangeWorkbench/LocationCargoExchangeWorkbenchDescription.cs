using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Models.MathUtils;
using Models.References.Builder;
using Models.References.Interact;

namespace Models.References.CargoExchangeWorkbench;

public record LocationCargoExchangeWorkbenchDescription(CargoExchangeWorkbenchDescription Description, CargoExchangeWorkbenchEntityIds EntityIds, Vector3 Position, Quaternion Orientation, Vector3 InteractPoint, InteractDescription InteractDescription, Vector3 LootSpawnPosition, IReadOnlyList<OBB> Obbs, AABB Aabb)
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

	public CargoExchangeWorkbenchDescription Description { get; set; }

	public CargoExchangeWorkbenchEntityIds EntityIds { get; set; }

	public Vector3 Position { get; set; }

	public Quaternion Orientation { get; set; }

	public Vector3 InteractPoint { get; set; }

	public InteractDescription InteractDescription { get; set; }

	public Vector3 LootSpawnPosition { get; set; }

	public IReadOnlyList<OBB> Obbs { get; set; }

	public AABB Aabb { get; set; }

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
	public virtual bool Equals(LocationCargoExchangeWorkbenchDescription? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected LocationCargoExchangeWorkbenchDescription(LocationCargoExchangeWorkbenchDescription original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out CargoExchangeWorkbenchDescription Description, out CargoExchangeWorkbenchEntityIds EntityIds, out Vector3 Position, out Quaternion Orientation, out Vector3 InteractPoint, out InteractDescription InteractDescription, out Vector3 LootSpawnPosition, out IReadOnlyList<OBB> Obbs, out AABB Aabb)
	{
		Description = null;
		EntityIds = null;
		Position = default;
		Orientation = default;
		InteractPoint = default;
		InteractDescription = null;
		LootSpawnPosition = default;
		Obbs = null;
		Aabb = default;
	}
}
