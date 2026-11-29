using System;
using System.Collections.Generic;
using System.Numerics;
using Framework.Replication.EnumItem;
using Models.References.Interact;
using References.Attributes;

namespace Models.References.Plot;

[BinarySerializable]
public class PlotGarageDescription<T> where T : class, IEnumItem
{
	public Vector3 Position { get; }

	public Vector3 SpawnLootPoint { get; }

	public Vector3 InteractPoint { get; }

	public InteractDescription InteractDescription { get; }

	public Lazy<IReadOnlyDictionary<T, PlotGarageSlotDescription>> SlotsLazy { get; }

	public IReadOnlyDictionary<T, PlotGarageSlotDescription> Slots => null;

	public PlotGarageDescription(Vector3 position, Vector3 spawnLootPoint, Vector3 interactPoint, InteractDescription interactDescription, Lazy<IReadOnlyDictionary<T, PlotGarageSlotDescription>> slotsLazy)
	{
	}

	public static PlotGarageDescription<T> New(Vector3 position, Vector3 spawnLootPoint, Vector3 interactPoint, InteractDescription interactDescription, IReadOnlyDictionary<T, PlotGarageSlotDescription> slots)
	{
		return null;
	}
}
