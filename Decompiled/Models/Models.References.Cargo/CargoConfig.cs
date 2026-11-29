using System.Numerics;
using References.Attributes;

namespace Models.References.Cargo;

[BinarySerializable]
public class CargoConfig
{
	public int RotationSectorCount { get; }

	public Vector3 DropOffset { get; }

	public float Gravity { get; }

	public float AirResistance { get; }

	public CargoConfig(int rotationSectorCount, Vector3 dropOffset, float gravity, float airResistance)
	{
	}
}
