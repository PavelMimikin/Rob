using Framework.Core.Collections;
using UnityEngine;

namespace Game.Battle.Markers
{
	public interface IFirstLookMarkerModel : IMarkerModel
	{
		ReadOnly.HashSet<Collider> TargetColliders { get; }

		Vector3 TargetColliderPosition { get; }

		float RaycastLength { get; }

		bool HasSeenMarker { get; set; }

		long StartTs { get; }

		bool UseGlowAnimation { get; }
	}
}
