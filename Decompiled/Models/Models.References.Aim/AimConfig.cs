using References.Attributes;

namespace Models.References.Aim;

[BinarySerializable]
public class AimConfig
{
	public long CooldownAfterGrounded { get; }

	public AimConfig(long cooldownAfterGrounded)
	{
	}
}
