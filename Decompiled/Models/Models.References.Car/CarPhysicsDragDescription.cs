using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Car;

[BinarySerializable]
public class CarPhysicsDragDescription : MyEnumItem
{
	public float NotFullGroundedAngularDrag { get; }

	public float FullGroundedAngularDragZ { get; }

	public CarPhysicsDragDescription(string id, int index, float notFullGroundedAngularDrag, float fullGroundedAngularDragZ)
		: base(null, 0)
	{
	}
}
