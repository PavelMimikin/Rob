using UnityEngine;
using Utils.Geometry;

namespace Utils.LightProbesManager;

public class LightProbesManager : LightProbesManagerBase
{
	private bool _cameraWasDisabled;

	protected override LightProbesManagerData Data => null;

	protected override LightProbesManagerDataCustomLightProbes DataCustomLightProbes => null;

	protected override CameraPlanes CameraPlanes => null;

	public void SetData(OrientedBoundingBoxData[] roomsObBsDatas)
	{
	}

	[RuntimeInitializeOnLoadMethod(/*Could not decode attribute arguments.*/)]
	private static void ResetForceAmbientProbe()
	{
	}

	protected override bool MaterialSettingsDebugSupport()
	{
		return false;
	}
}
