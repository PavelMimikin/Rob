using System.Numerics;
using Models.References.Interact;
using References.Attributes;

namespace Models.References.Plot;

[BinarySerializable]
public class PlotWindowBlindsDescription
{
	public Vector3 InteractPoint { get; }

	public InteractDescription InteractDescription { get; }

	public PlotWindowBlindsDescription(Vector3 interactPoint, InteractDescription interactDescription)
	{
	}
}
