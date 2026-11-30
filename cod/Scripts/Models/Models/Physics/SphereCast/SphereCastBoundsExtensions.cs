using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.MathUtils;

namespace Models.Physics.SphereCast
{
	public static class SphereCastBoundsExtensions
	{
		public static AABB CalculateBounds([In][IsReadOnly] ref Vector3 castFrom, [In][IsReadOnly] ref Vector3 castDirection, float castLength, float castRadius)
		{
			return default(AABB);
		}
	}
}
