using System.Numerics;

namespace Models.Models.VelocityDamage;

public class VelocityDamageModel
{
	public bool HasLastBodyVelocity { get; private set; }

	public Vector3 LastBodyVelocity { get; private set; }

	public void SetLastBodyVelocity(in Vector3 value)
	{
	}

	public void ClearLastBodyVelocity()
	{
	}
}
