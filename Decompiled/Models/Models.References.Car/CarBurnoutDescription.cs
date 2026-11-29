using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Car;

[BinarySerializable]
public class CarBurnoutDescription : MyEnumItem
{
	public float BurnoutStartMaxLinearVelocity { get; }

	public float BurnoutStartMaxAngularVelocity { get; }

	public float BurnoutMaxLinearVelocity { get; }

	public float BurnoutMaxAngularVelocity { get; }

	public float BurnoutStartMaxLinearVelocitySqr { get; }

	public float BurnoutStartMaxAngularVelocitySqr { get; }

	public float BurnoutMaxLinearVelocitySqr { get; }

	public float BurnoutMaxAngularVelocitySqr { get; }

	public float TorqueAcceleration { get; }

	public float RotationAxisPairFrictionStiffness { get; }

	public float OuterFrictionStiffness { get; }

	public CarBurnoutDescription(string id, int index, float burnoutStartMaxLinearVelocity, float burnoutStartMaxAngularVelocity, float burnoutMaxLinearVelocity, float burnoutMaxAngularVelocity, float torqueAcceleration, float rotationAxisPairFrictionStiffness, float outerFrictionStiffness)
		: base(null, 0)
	{
	}
}
