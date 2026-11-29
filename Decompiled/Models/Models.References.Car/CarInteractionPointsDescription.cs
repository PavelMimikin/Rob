using System.Numerics;
using Models.References.Interact;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Car;

[BinarySerializable]
public class CarInteractionPointsDescription : MyEnumItem
{
	public Vector3 LocalInteractPoint { get; }

	public InteractDescription InteractDescription { get; }

	public Vector3 TrunkLocalInteractPoint { get; }

	public InteractDescription TrunkInteractDescription { get; }

	public Vector3 HoodLocalInteractPoint { get; }

	public InteractDescription HoodInteractDescription { get; }

	public Vector3 UndercarriageLocalInteractPoint { get; }

	public InteractDescription UndercarriageInteractDescription { get; }

	public CarInteractionPointsDescription(string id, int index, Vector3 localInteractPoint, InteractDescription interactDescription, Vector3 trunkLocalInteractPoint, InteractDescription trunkInteractDescription, Vector3 hoodLocalInteractPoint, InteractDescription hoodInteractDescription, Vector3 undercarriageLocalInteractPoint, InteractDescription undercarriageInteractDescription)
		: base(null, 0)
	{
	}
}
