using System;
using UnityEngine.Rendering;

namespace OccaSoftware.MotionBlur.Runtime
{
	[Serializable]
	public sealed class ModeParameter : VolumeParameter<Mode>
	{
		public ModeParameter(Mode value, bool overrideState = false)
		{
		}
	}
}
