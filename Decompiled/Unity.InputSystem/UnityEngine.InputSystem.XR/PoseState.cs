using System.Runtime.InteropServices;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.XR;

namespace UnityEngine.InputSystem.XR;

[StructLayout(LayoutKind.Explicit, Size = 60)]
public struct PoseState : IInputStateTypeInfo
{
	internal const int kSizeInBytes = 60;

	internal static readonly FourCC s_Format;

	[FieldOffset(0)]
	[InputControl(displayName = "Is Tracked", layout = "Button", sizeInBits = 8u)]
	public bool isTracked = false;

	[FieldOffset(4)]
	[InputControl(displayName = "Tracking State", layout = "Integer")]
	public InputTrackingState trackingState = (InputTrackingState)0;

	[FieldOffset(8)]
	[InputControl(displayName = "Position", noisy = true)]
	public Vector3 position = default;

	[FieldOffset(20)]
	[InputControl(displayName = "Rotation", noisy = true)]
	public Quaternion rotation = default;

	[FieldOffset(36)]
	[InputControl(displayName = "Velocity", noisy = true)]
	public Vector3 velocity = default;

	[FieldOffset(48)]
	[InputControl(displayName = "Angular Velocity", noisy = true)]
	public Vector3 angularVelocity = default;

	public FourCC format => default;

	public PoseState(bool isTracked, InputTrackingState trackingState, Vector3 position, Quaternion rotation, Vector3 velocity, Vector3 angularVelocity)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
	}
}
