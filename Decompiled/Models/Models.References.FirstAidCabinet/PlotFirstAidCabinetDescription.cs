using System;
using Models.References.Location;
using References.Attributes;

namespace Models.References.FirstAidCabinet;

[BinarySerializable]
public class PlotFirstAidCabinetDescription
{
	public Func<FirstAidCabinetSlotDescription> SlotDescriptionFunc { get; }

	public OrientedPoint Position { get; }

	public OrientedPoint PlayerSpawnPoint { get; }

	public FirstAidCabinetSlotDescription SlotDescription => null;

	public bool IsBuiltIn { get; }

	public PlotFirstAidCabinetDescription(Func<FirstAidCabinetSlotDescription> slotDescriptionFunc, OrientedPoint position, OrientedPoint playerSpawnPoint, bool isBuiltIn)
	{
	}
}
