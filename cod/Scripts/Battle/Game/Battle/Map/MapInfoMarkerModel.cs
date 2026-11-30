using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.Map
{
	public class MapInfoMarkerModel : IMapMarkerModel
	{
		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CMarkerPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MapMarkerType _003CMarkerType_003Ek__BackingField;

		public Vector3 Position
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _003CPosition_003Ek__BackingField;
			}
		}

		public Vector3 MarkerPosition
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _003CMarkerPosition_003Ek__BackingField;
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

		public MapInfoMarkerModel(MapMarkerType markerType, Vector3 position, Vector3 markerPosition)
		{
		}
	}
}
