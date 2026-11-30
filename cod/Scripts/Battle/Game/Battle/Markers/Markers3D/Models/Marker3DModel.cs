using System.Runtime.CompilerServices;
using Game.Battle.Map;
using Game.Battle.Markers.Components;
using UnityEngine;

namespace Game.Battle.Markers.Markers3D.Models
{
	public abstract class Marker3DModel
	{
		[CompilerGenerated]
		private readonly MarkerTypeComponent _003CMarkerType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PositionComponent _003CPosition_003Ek__BackingField;

		public MarkerTypeComponent MarkerType
		{
			[CompilerGenerated]
			get
			{
				return _003CMarkerType_003Ek__BackingField;
			}
		}

		public PositionComponent Position
		{
			[CompilerGenerated]
			get
			{
				return _003CPosition_003Ek__BackingField;
			}
		}

		protected Marker3DModel(MapMarkerType markerType, Vector3 position)
		{
		}
	}
}
