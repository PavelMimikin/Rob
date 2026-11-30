using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Content;
using Content.Disposable;
using Game.Battle.BreakableCollider;
using Game.Battle.EntityModel.BreakableColliderSet;
using UnityEngine;

namespace Game.Battle.LocationEffects
{
	public static class LocationBreakableRule
	{
		public static IDisposableContent<CompositeBreakableAnimationView> CreatePostAnimation(Transform viewTransform, MeshRenderer[] viewRenderers, IComponentInstantiateContent<CompositeBreakableAnimationView> postAnimationPool, BreakableColliderHitTypeViewDescription hitTypeViewDescription)
		{
			return null;
		}

		public static IDisposableContent<CompositeBreakableAnimationView> CreateAnimation([In][IsReadOnly] ref LocationBreakableHit hitData, Transform viewTransform, MeshRenderer[] viewRenderers, IComponentInstantiateContent<CompositeBreakableAnimationView> animationPool, BreakableColliderHitTypeViewDescription hitTypeViewDescription)
		{
			return null;
		}

		private static void InitPostAnimation(Transform viewTransform, MeshRenderer[] viewRenderers, CompositeBreakableAnimationView animationBaseViewFrame, BreakableColliderHitTypeViewDescription hitTypeViewDescription)
		{
		}

		private static void InitAnimation([In][IsReadOnly] ref LocationBreakableHit hitData, Transform viewTransform, MeshRenderer[] viewRenderers, CompositeBreakableAnimationView animationBaseView, BreakableColliderHitTypeViewDescription hitTypeViewDescription)
		{
		}
	}
}
