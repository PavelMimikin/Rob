using References.Attributes;

namespace Models.References.Physics;

[BinarySerializable]
public class PhysicsMaterialConfig
{
	public float PlayerRestitution { get; }

	public float PlayerFriction { get; }

	public float VehicleRestitution { get; }

	public float VehicleFriction { get; }

	public PhysicsMaterialConfig(float playerRestitution, float playerFriction, float vehicleRestitution, float vehicleFriction)
	{
	}
}
