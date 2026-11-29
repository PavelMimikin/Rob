using System;
using UnityEngine;

namespace Cinemachine;

[Serializable]
[DocumentationSorting(DocumentationSortingAttribute.Level.UserRef)]
public struct LensSettings
{
	public enum OverrideModes
	{
		None,
		Orthographic,
		Perspective,
		Physical
	}

	public static LensSettings Default;

	[Range(1f, 179f)]
	[Tooltip("This is the camera view in degrees. Display will be in vertical degress, unless the associated camera has its FOV axis setting set to Horizontal, in which case display will be in horizontal degress.  Internally, it is always vertical degrees.  For cinematic people, a 50mm lens on a super-35mm sensor would equal a 19.6 degree FOV")]
	public float FieldOfView = 0f;

	[Tooltip("When using an orthographic camera, this defines the half-height, in world coordinates, of the camera view.")]
	public float OrthographicSize = 0f;

	[Tooltip("This defines the near region in the renderable range of the camera frustum. Raising this value will stop the game from drawing things near the camera, which can sometimes come in handy.  Larger values will also increase your shadow resolution.")]
	public float NearClipPlane = 0f;

	[Tooltip("This defines the far region of the renderable range of the camera frustum. Typically you want to set this value as low as possible without cutting off desired distant objects")]
	public float FarClipPlane = 0f;

	[Range(-180f, 180f)]
	[Tooltip("Camera Z roll, or tilt, in degrees.")]
	public float Dutch = 0f;

	[Tooltip("Allows you to select a different camera mode to apply to the Camera component when Cinemachine activates this Virtual Camera.  The changes applied to the Camera component through this setting will remain after the Virtual Camera deactivation.")]
	public OverrideModes ModeOverride = OverrideModes.None;

	public Vector2 LensShift = default;

	public GateFitMode GateFit = (GateFitMode)0;

	public float FocusDistance = 0f;

	[SerializeField]
	private Vector2 m_SensorSize = default;

	private bool m_OrthoFromCamera = false;

	private bool m_PhysicalFromCamera = false;

	public bool Orthographic
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public Vector2 SensorSize
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
		set
		{
		}
	}

	public float Aspect => 0f;

	public bool IsPhysicalCamera
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public static LensSettings FromCamera(Camera fromCamera)
	{
		return default;
	}

	public void SnapshotCameraReadOnlyProperties(Camera camera)
	{
	}

	public void SnapshotCameraReadOnlyProperties(ref LensSettings lens)
	{
	}

	public LensSettings(float verticalFOV, float orthographicSize, float nearClip, float farClip, float dutch)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
	}

	public static LensSettings Lerp(LensSettings lensA, LensSettings lensB, float t)
	{
		return default;
	}

	public void Validate()
	{
	}
}
