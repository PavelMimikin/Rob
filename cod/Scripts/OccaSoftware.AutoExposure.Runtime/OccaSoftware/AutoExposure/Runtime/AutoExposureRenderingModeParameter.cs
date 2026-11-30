using System;
using UnityEngine.Rendering;

namespace OccaSoftware.AutoExposure.Runtime
{
	[Serializable]
	public sealed class AutoExposureRenderingModeParameter : VolumeParameter<AutoExposureRenderingMode>
	{
		public AutoExposureRenderingModeParameter(AutoExposureRenderingMode value, bool overrideState = false)
		{
		}
	}
}
