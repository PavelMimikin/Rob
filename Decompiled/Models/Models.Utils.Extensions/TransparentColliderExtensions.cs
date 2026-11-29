using Models.Models.PhysicsBodies;
using Models.Physics.Utils;

namespace Models.Utils.Extensions;

public static class TransparentColliderExtensions
{
	public static bool IsHitTransparentViewCollider(PhysicsBodiesModel physicsBodiesModel, in RaycastHit hit)
	{
		return false;
	}
}
