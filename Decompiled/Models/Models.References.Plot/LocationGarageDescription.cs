using System.Collections.Generic;
using System.Numerics;
using Models.References.Interact;

namespace Models.References.Plot;

public class LocationGarageDescription<T>
{
	public int EntityId { get; }

	public Vector3 Position { get; }

	public Vector3 SpawnLootPoint { get; }

	public Vector3 InteractPoint { get; }

	public InteractDescription InteractDescription { get; }

	public IReadOnlyDictionary<T, LocationVehicleSlotDescription<T>> Slots { get; }

	public LocationGarageDescription(int entityId, Vector3 position, Vector3 spawnLootPoint, Vector3 interactPoint, InteractDescription interactDescription, IReadOnlyDictionary<T, LocationVehicleSlotDescription<T>> slots)
	{
	}
}
