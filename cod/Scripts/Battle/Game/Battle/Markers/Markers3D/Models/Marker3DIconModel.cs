using Game.Battle.Map;
using UnityEngine;

namespace Game.Battle.Markers.Markers3D.Models
{
	public sealed class Marker3DIconModel : Marker3DModel
	{
		public bool HasNotification { get; set; }

		public Marker3DIconModel(MapMarkerType markerType, Vector3 position)
			: base(MapMarkerType.Player, default(Vector3))
		{
		}//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)

	}
}
