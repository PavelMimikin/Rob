using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.Ui.HUD.Compass
{
	public sealed class CompassAlarmMarkerModel : CompassMarkerModel
	{
		[CompilerGenerated]
		private readonly long _003CFadeDelay_003Ek__BackingField;

		public long FadeDelay
		{
			[CompilerGenerated]
			get
			{
				return _003CFadeDelay_003Ek__BackingField;
			}
		}

		public long Duration { get; private set; }

		public long StartTs { get; private set; }

		public CompassAlarmMarkerModel(Vector3 worldPosition, long fadeDelay, long duration, long startTs)
		{
		}

		public void UpdateData(long duration, long startTs)
		{
		}
	}
}
