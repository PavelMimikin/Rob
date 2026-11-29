using System.Collections.Generic;
using Game.Rendering.SDFEffects.SDFs;
using UnityEngine;

namespace Game.Rendering.SDFEffects;

[ExecuteInEditMode]
public class SDFEffectView : MonoBehaviour
{
	[field: SerializeField]
	public List<SphereSdf> Spheres { get; private set; }

	[field: SerializeField]
	public List<CapsuleSdf> Capsules { get; private set; }

	[field: SerializeField]
	public List<CylinderSdf> Cylinders { get; private set; }

	[field: SerializeField]
	public List<BoxSdf> Boxes { get; private set; }

	[field: SerializeField]
	public bool RenderWhenNotMoving { get; private set; }

	[field: SerializeField]
	[field: Range(0f, 1f)]
	public float RenderWhenNotMovingEmissionIntensity { get; private set; }

	[field: SerializeField]
	public SDFEffectType Type { get; private set; }

	[field: SerializeField]
	[field: Tooltip("Water emitters only. Unregister after one water simulation update; box effect type overrides are ignored.")]
	public bool RenderOnlyOneFrame { get; private set; }

	public bool IsOneShotWaterEmitter => false;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	public void GetWorldSphere(SphereSdf sphere, out Vector3 center, out float radius)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		center = default;
		radius = default;
	}

	public void GetWorldCapsule(CapsuleSdf capsule, out Vector3 center, out Vector3 axis, out float halfSegment, out float radius)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		center = default;
		axis = default;
		halfSegment = default;
		radius = default;
	}

	public void GetWorldCylinder(CylinderSdf cylinder, out Vector3 center, out Vector3 axis, out float halfHeight, out float radius)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		center = default;
		axis = default;
		halfHeight = default;
		radius = default;
	}

	public void GetWorldBox(BoxSdf box, out Vector3 center, out Vector3 halfExtents, out Quaternion rotation, out Vector3 boundsExtent)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		center = default;
		halfExtents = default;
		rotation = default;
		boundsExtent = default;
	}

	private Matrix4x4 GetShapeMatrix(Transform relativeTransform, Vector3 localCenter, Vector3 localRotation, Vector3 localScale, out Quaternion rotation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		rotation = default;
		return default;
	}

	private void OnDrawGizmosSelected()
	{
	}

	private static void DrawWireCylinder(Vector3 center, Vector3 axis, float halfHeight, float radius)
	{
	}
}
