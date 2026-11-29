using UnityEngine;

[RequireComponent(typeof(Camera))]
public class SkyboxGenerator : MonoBehaviour
{
	public enum SkyboxResolution
	{
		Res128 = 0x80,
		Res256 = 0x100,
		Res512 = 0x200,
		Res1024 = 0x400,
		Res2048 = 0x800,
		Res4096 = 0x1000
	}

	[Header("Resolution & Quality")]
	public SkyboxResolution resolution;

	public bool useHDR;

	[Header("Camera Settings")]
	public CameraClearFlags clearFlags;

	public Color backgroundColor;

	[Header("Transform & Scene")]
	public bool flipFacesY;

	public bool forceLOD0;

	private void SetupCamera(Camera cam)
	{
	}

	private void SetLODOverride(bool enabled)
	{
	}
}
