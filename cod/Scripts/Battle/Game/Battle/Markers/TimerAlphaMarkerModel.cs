using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.Markers
{
	public class TimerAlphaMarkerModel : IMarkerModel
	{
		[CompilerGenerated]
		private readonly Marker _003CMarker_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CFadeDelay_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		public Marker Marker
		{
			[CompilerGenerated]
			get
			{
				return _003CMarker_003Ek__BackingField;
			}
		}

		public long FadeDelay
		{
			[CompilerGenerated]
			get
			{
				return _003CFadeDelay_003Ek__BackingField;
			}
		}

		public Vector3 Position
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _003CPosition_003Ek__BackingField;
			}
		}

		public bool ForceRemove { get; set; }

		public long Duration { get; private set; }

		public long StartTs { get; private set; }

		public bool Loop
		{
			get
			{
				return false;
			}
		}

		public TimerAlphaMarkerModel(Marker marker, long fadeDelay, Vector3 position, long duration, long startTs)
		{
		}

		public void UpdateData(long duration, long startTs)
		{
		}
	}
}
