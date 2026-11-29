using System.Collections.Generic;
using UnityEngine;

namespace Game.Battle.Markers.Components;

public sealed class TargetColliderComponent
{
	public HashSet<Collider> Colliders { get; }

	public TargetColliderComponent(HashSet<Collider> colliders)
	{
	}
}
