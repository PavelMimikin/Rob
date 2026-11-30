using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.Map
{
	public class TimerAlphaMapMarkerModel : IMapMarkerModel
	{
		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MapMarkerType _003CMarkerType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CFadeDelay_003Ek__BackingField;

		public Vector3 Position
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _003CPosition_003Ek__BackingField;
			}
		}

		public MapMarkerType MarkerType
		{
			[CompilerGenerated]
			get
			{
				return _003CMarkerType_003Ek__BackingField;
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

		public long Duration { get; private set; }

		public long MinimapDuration { get; private set; }

		public long StartTs { get; private set; }

		public TimerAlphaMapMarkerModel(MapMarkerType markerType, long fadeDelay, Vector3 position, long duration, long minimapDuration, long startTs)
		{
		}

		public void UpdateData(long duration, long minimapDuration, long startTs)
		{
		}
	}
}
