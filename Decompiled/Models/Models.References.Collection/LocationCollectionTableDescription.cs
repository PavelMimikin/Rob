using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Models.MathUtils;
using Models.References.Builder;
using Models.References.Interact;

namespace Models.References.Collection;

public record LocationCollectionTableDescription(CollectionTableDescription Description, CollectionTableEntityIds EntityIds, Vector3 Position, Quaternion Orientation, Vector3 InteractPoint, InteractDescription InteractDescription, Vector3 RewardPosition, Vector3 RewardInteractPoint, Vector3 LootSpawnPosition, IReadOnlyList<OBB> Obbs, AABB Aabb)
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

	public CollectionTableDescription Description { get; set; }

	public CollectionTableEntityIds EntityIds { get; set; }

	public Vector3 Position { get; set; }

	public Quaternion Orientation { get; set; }

	public Vector3 InteractPoint { get; set; }

	public InteractDescription InteractDescription { get; set; }

	public Vector3 RewardPosition { get; set; }

	public Vector3 RewardInteractPoint { get; set; }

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
	public virtual bool Equals(LocationCollectionTableDescription? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected LocationCollectionTableDescription(LocationCollectionTableDescription original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out CollectionTableDescription Description, out CollectionTableEntityIds EntityIds, out Vector3 Position, out Quaternion Orientation, out Vector3 InteractPoint, out InteractDescription InteractDescription, out Vector3 RewardPosition, out Vector3 RewardInteractPoint, out Vector3 LootSpawnPosition, out IReadOnlyList<OBB> Obbs, out AABB Aabb)
	{
		Description = null;
		EntityIds = null;
		Position = default;
		Orientation = default;
		InteractPoint = default;
		InteractDescription = null;
		RewardPosition = default;
		RewardInteractPoint = default;
		LootSpawnPosition = default;
		Obbs = null;
		Aabb = default;
	}
}
