using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Models.MathUtils;
using Models.References.CargoInventory;
using Models.References.Interact;

namespace Models.References.Shelving;

public record LocationShelvingDescription(int EntityId, ShelvingDescription Description, Vector3 Position, Quaternion Orientation, Vector3 LootSpawnPosition, IReadOnlyDictionary<CargoInventorySlotDescription, int> SlotEntityIds, IReadOnlyList<OBB> Obbs, AABB Aabb, Vector3 InteractPoint, InteractDescription InteractDescription)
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

	public int EntityId { get; set; }

	public ShelvingDescription Description { get; set; }

	public Vector3 Position { get; set; }

	public Quaternion Orientation { get; set; }

	public Vector3 LootSpawnPosition { get; set; }

	public IReadOnlyDictionary<CargoInventorySlotDescription, int> SlotEntityIds { get; set; }

	public IReadOnlyList<OBB> Obbs { get; set; }

	public AABB Aabb { get; set; }

	public Vector3 InteractPoint { get; set; }

	public InteractDescription InteractDescription { get; set; }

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
	public virtual bool Equals(LocationShelvingDescription? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected LocationShelvingDescription(LocationShelvingDescription original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out int EntityId, out ShelvingDescription Description, out Vector3 Position, out Quaternion Orientation, out Vector3 LootSpawnPosition, out IReadOnlyDictionary<CargoInventorySlotDescription, int> SlotEntityIds, out IReadOnlyList<OBB> Obbs, out AABB Aabb, out Vector3 InteractPoint, out InteractDescription InteractDescription)
	{
		EntityId = default;
		Description = null;
		Position = default;
		Orientation = default;
		LootSpawnPosition = default;
		SlotEntityIds = null;
		Obbs = null;
		Aabb = default;
		InteractPoint = default;
		InteractDescription = null;
	}
}
