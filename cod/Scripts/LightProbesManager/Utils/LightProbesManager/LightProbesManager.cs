using UnityEngine;
using Utils.Geometry;

namespace Utils.LightProbesManager
{
	public class LightProbesManager : LightProbesManagerBase
	{
		private bool _cameraWasDisabled;

		protected override LightProbesManagerData Data
		{
			get
			{
				return null;
			}
		}

		protected override LightProbesManagerDataCustomLightProbes DataCustomLightProbes
		{
			get
			{
				return null;
			}
		}

		protected override CameraPlanes CameraPlanes
		{
			get
			{
				return null;
			}
		}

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
}
