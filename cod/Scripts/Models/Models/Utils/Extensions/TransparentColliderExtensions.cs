using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Models.PhysicsBodies;
using Models.Physics.Utils;

namespace Models.Utils.Extensions
{
	public static class TransparentColliderExtensions
	{
		public static bool IsHitTransparentViewCollider(PhysicsBodiesModel physicsBodiesModel, [In][IsReadOnly] ref RaycastHit hit)
		{
			return false;
		}
	}
}
