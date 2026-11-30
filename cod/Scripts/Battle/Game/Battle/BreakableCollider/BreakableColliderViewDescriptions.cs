using Core;
using Models.References.BreakableCollider;
using UnityEngine;

namespace Game.Battle.BreakableCollider
{
	public class BreakableColliderViewDescriptions : ViewDescriptions<BreakableColliderDescription, BreakableColliderViewDescription>
	{
		[field: SerializeField]
		public int AnimatedTime { get; private set; }
	}
}
