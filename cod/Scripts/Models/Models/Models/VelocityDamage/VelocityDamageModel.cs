using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Models.Models.VelocityDamage
{
	public class VelocityDamageModel
	{
		public bool HasLastBodyVelocity { get; private set; }

		public Vector3 LastBodyVelocity { get; private set; }

		public void SetLastBodyVelocity([In][IsReadOnly] ref Vector3 value)
		{
		}

		public void ClearLastBodyVelocity()
		{
		}
	}
}
