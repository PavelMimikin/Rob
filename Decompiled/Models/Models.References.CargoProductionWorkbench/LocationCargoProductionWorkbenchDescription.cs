using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Models.MathUtils;
using Models.References.Builder;
using Models.References.Interact;

namespace Models.References.CargoProductionWorkbench;

public record LocationCargoProductionWorkbenchDescription(CargoProductionWorkbenchDescription Description, CargoProductionWorkbenchEntityIds EntityIds, Vector3 Position, Quaternion Orientation, Vector3 InputInteractPoint, InteractDescription InputInteractDescription, Vector3[] OutputInteractPointSlots, Vector3 LootSpawnPosition, IReadOnlyList<OBB> Obbs, AABB Aabb)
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

	public CargoProductionWorkbenchDescription Description { get; set; }

	public CargoProductionWorkbenchEntityIds EntityIds { get; set; }

	public Vector3 Position { get; set; }

	public Quaternion Orientation { get; set; }

	public Vector3 InputInteractPoint { get; set; }

	public InteractDescription InputInteractDescription { get; set; }

	public Vector3[] OutputInteractPointSlots { get; set; }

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
	public virtual bool Equals(LocationCargoProductionWorkbenchDescription? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected LocationCargoProductionWorkbenchDescription(LocationCargoProductionWorkbenchDescription original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out CargoProductionWorkbenchDescription Description, out CargoProductionWorkbenchEntityIds EntityIds, out Vector3 Position, out Quaternion Orientation, out Vector3 InputInteractPoint, out InteractDescription InputInteractDescription, out Vector3[] OutputInteractPointSlots, out Vector3 LootSpawnPosition, out IReadOnlyList<OBB> Obbs, out AABB Aabb)
	{
		Description = null;
		EntityIds = null;
		Position = default;
		Orientation = default;
		InputInteractPoint = default;
		InputInteractDescription = null;
		OutputInteractPointSlots = null;
		LootSpawnPosition = default;
		Obbs = null;
		Aabb = default;
	}
}
