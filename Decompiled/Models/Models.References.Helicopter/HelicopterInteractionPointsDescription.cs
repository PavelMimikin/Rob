using System.Numerics;
using Models.References.Interact;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Helicopter;

[BinarySerializable]
public class HelicopterInteractionPointsDescription : MyEnumItem
{
	public Vector3 LocalInteractPoint { get; }

	public InteractDescription InteractDescription { get; }

	public Vector3 TrunkLocalInteractPoint { get; }

	public InteractDescription TrunkInteractDescription { get; }

	public HelicopterInteractionPointsDescription(string id, int index, Vector3 localInteractPoint, InteractDescription interactDescription, Vector3 trunkLocalInteractPoint, InteractDescription trunkInteractDescription)
		: base(null, 0)
	{
	}
}
