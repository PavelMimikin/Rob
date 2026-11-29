using Models.References.Utils;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Car;

[BinarySerializable]
public class CarSteeringDescription : MyEnumItem
{
	public float MaxSteeringAngle { get; }

	public Curve MaxSteeringAngleBySignedLinearVelocityAlongZRatioCurve { get; }

	public float SteeringAngleChangeSpeed { get; }

	public Curve SteeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve { get; }

	public CarSteeringDescription(string id, int index, float maxSteeringAngle, Curve maxSteeringAngleBySignedLinearVelocityAlongZRatioCurve, float steeringAngleChangeSpeed, Curve steeringAngleChangeSpeedBySignedLinearVelocityAlongZRatioCurve)
		: base(null, 0)
	{
	}
}
