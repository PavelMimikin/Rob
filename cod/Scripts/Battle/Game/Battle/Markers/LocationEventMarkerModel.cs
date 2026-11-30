using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.Markers
{
	public class LocationEventMarkerModel : IMarkerModel
	{
		[CompilerGenerated]
		private readonly Marker _003CMarker_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CStartTimer_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CEndTimer_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsPreparing_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsCargoAtPosition_003Ek__BackingField;

		public Marker Marker
		{
			[CompilerGenerated]
			get
			{
				return _003CMarker_003Ek__BackingField;
			}
		}

		public Vector3 Position { get; set; }

		public bool ForceRemove { get; set; }

		public long StartTimer
		{
			[CompilerGenerated]
			get
			{
				return _003CStartTimer_003Ek__BackingField;
			}
		}

		public long EndTimer
		{
			[CompilerGenerated]
			get
			{
				return _003CEndTimer_003Ek__BackingField;
			}
		}

		public bool IsPreparing
		{
			[CompilerGenerated]
			get
			{
				return _003CIsPreparing_003Ek__BackingField;
			}
		}

		public bool IsCargoAtPosition
		{
			[CompilerGenerated]
			get
			{
				return _003CIsCargoAtPosition_003Ek__BackingField;
			}
		}

		public bool Loop
		{
			get
			{
				return false;
			}
		}

		public LocationEventMarkerModel(Marker marker, Vector3 position, bool isCargoAtPosition, bool isPreparing, long endTimer, long startTimer)
		{
		}
	}
}
