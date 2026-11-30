using Content.ContentWrappers;
using Game.Battle.BreakableCollider;
using UnityEngine;

namespace Game.Battle.EntityModel.BreakableColliderSet
{
	public abstract class BreakableBaseView : MonoBehaviour, IComponentContent
	{
		private static int _startTimeProperty;

		private static int _centerProperty;

		private static int _frameBoxProperty;

		private static int _hitDirectionProperty;

		private static int _hitVectorProperty;

		private static int _spreadPowerProperty;

		private static int _spreadRadius;

		private static int _pushPower;

		private static int _pushPowerRadius;

		private static int _additionalPushPower;

		private static int _additionalPushPowerRadius;

		private static int _gradientPush;

		private static int _gradientPushRandomMin;

		private static int _gradientPushRandomMax;

		private static int _minRotation;

		private static int _maxRotation;

		private static int _gradientPushRotation;

		private static int _gradientPushRotationFalloff;

		private static int _pushFalloff;

		private static int _gradientPushAxisRotation;

		private static int _slowMotionWidth;

		private static int _slowMotionOffset;

		private static int _slowMotionAmplitude;

		private static int _animationIndex;

		private Vector3 _center;

		private float _direction;

		protected abstract Material Material { get; }

		public abstract void SetProbeUsage(MeshRenderer[] viewRenderers);

		public abstract void SetEnabledMeshRenderer(bool isEnabled);

		public abstract void SetLocalBounds(float size);

		public abstract void ResetOnDisposeContent();

		public void SetTime(float time)
		{
		}

		public void SetFrameBox(Vector3 frame)
		{
		}

		public void SetHit(Vector3 center, float direction, BreakableColliderHitTypeViewDescription breakableHitTypeDescription)
		{
		}

		public void SetAnimationIndex(BreakableColliderHitTypeViewDescription breakableHitTypeDescription)
		{
		}

		private void SetHitSettings(BreakableColliderHitTypeViewDescription breakableHitTypeDescription)
		{
		}

		public void SetHitVector(Vector3 normal)
		{
		}

		protected static void UpdateMeshRendererParams(MeshRenderer meshRenderer, int index, MeshRenderer[] viewRenderers)
		{
		}

		private void SetHitInShader(Vector3 point, float direction)
		{
		}
	}
}
