using System;
using UnityEngine.Rendering;

namespace OccaSoftware.MotionBlur.Runtime
{
	[Serializable]
	public sealed class QualityLevelParameter : VolumeParameter<QualityLevel>
	{
		public QualityLevelParameter(QualityLevel value, bool overrideState = false)
		{
		}
	}
}
