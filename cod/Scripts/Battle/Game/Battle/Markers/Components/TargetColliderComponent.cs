using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.Markers.Components
{
	public sealed class TargetColliderComponent
	{
		[CompilerGenerated]
		private readonly HashSet<Collider> _003CColliders_003Ek__BackingField;

		public HashSet<Collider> Colliders
		{
			[CompilerGenerated]
			get
			{
				return _003CColliders_003Ek__BackingField;
			}
		}

		public TargetColliderComponent(HashSet<Collider> colliders)
		{
		}
	}
}
