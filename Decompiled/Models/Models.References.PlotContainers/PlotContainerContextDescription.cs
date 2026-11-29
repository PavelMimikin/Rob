using System.Numerics;
using Models.References.Colliders;
using Models.References.Interact;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.PlotContainers;

[BinarySerializable]
public class PlotContainerContextDescription : MyEnumItem
{
	public CollidersDescription Colliders { get; }

	public Vector3 InteractPoint { get; }

	public InteractDescription InteractDescription { get; }

	public PlotContainerContextDescription(string id, int index, CollidersDescription colliders, Vector3 interactPoint, InteractDescription interactDescription)
		: base(null, 0)
	{
	}
}
