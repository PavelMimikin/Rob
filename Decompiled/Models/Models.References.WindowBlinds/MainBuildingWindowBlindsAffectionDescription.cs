using System;
using System.Collections.Generic;
using Models.References.Door;
using References.Attributes;

namespace Models.References.WindowBlinds;

[BinarySerializable]
public class MainBuildingWindowBlindsAffectionDescription
{
	public Lazy<IReadOnlyList<MainBuildingDoorSlotDescription>> DoorsLazy { get; }

	public IReadOnlyList<MainBuildingDoorSlotDescription> Doors => null;

	public IReadOnlyList<int> StaticColliders { get; }

	public MainBuildingWindowBlindsAffectionDescription(Lazy<IReadOnlyList<MainBuildingDoorSlotDescription>> doorsLazy, IReadOnlyList<int> staticColliders)
	{
	}

	public static MainBuildingWindowBlindsAffectionDescription New(IReadOnlyList<MainBuildingDoorSlotDescription> doors, IReadOnlyList<int> staticColliders)
	{
		return null;
	}
}
