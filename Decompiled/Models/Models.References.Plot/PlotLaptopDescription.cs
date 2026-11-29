using System.Numerics;
using Models.References.Interact;
using References.Attributes;

namespace Models.References.Plot;

[BinarySerializable]
public class PlotLaptopDescription
{
	public Vector3 InteractPoint { get; }

	public InteractDescription InteractDescription { get; }

	public PlotLaptopDescription(Vector3 interactPoint, InteractDescription interactDescription)
	{
	}
}
