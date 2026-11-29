using System.Numerics;
using Models.References.Interact;
using References.Attributes;

namespace Models.References.Plot;

[BinarySerializable]
public class PlotLaunderingCableDescription
{
	public Vector3 InteractPoint { get; }

	public InteractDescription InteractDescription { get; }

	public PlotLaunderingCableDescription(Vector3 interactPoint, InteractDescription interactDescription)
	{
	}
}
