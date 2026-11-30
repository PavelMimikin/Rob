using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.Markers
{
	public class TimerMarkerModel : IMarkerModel
	{
		[CompilerGenerated]
		private readonly long _003CEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Marker _003CMarker_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CLoop_003Ek__BackingField;

		public long EndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CEndTs_003Ek__BackingField;
			}
		}

		public Marker Marker
		{
			[CompilerGenerated]
			get
			{
				return _003CMarker_003Ek__BackingField;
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

		public bool Loop
		{
			[CompilerGenerated]
			get
			{
				return _003CLoop_003Ek__BackingField;
			}
		}

		public TimerMarkerModel(Marker marker, Vector3 position, long endTs)
		{
		}
	}
}
