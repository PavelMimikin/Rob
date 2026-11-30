using System.Runtime.CompilerServices;
using Game.Battle.Map;
using UnityEngine;

namespace Game.Battle.LocationEvents
{
	public class LocationEventMapMarkerModel : IMapMarkerModel
	{
		[CompilerGenerated]
		private readonly MapMarkerType _003CMarkerType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CStartTimer_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CEndTimer_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsPreparing_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsCargoAtPosition_003Ek__BackingField;

		public Vector3 Position { get; set; }

		public MapMarkerType MarkerType
		{
			[CompilerGenerated]
			get
			{
				return _003CMarkerType_003Ek__BackingField;
			}
		}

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

		public LocationEventMapMarkerModel(Vector3 position, MapMarkerType markerType, bool isCargoAtPosition, bool isPreparing, long endTimer, long startTimer)
		{
		}
	}
}
