using System.Runtime.CompilerServices;
using Game.Battle.Map;
using Game.Battle.Markers.Components;
using UnityEngine;

namespace Game.Battle.Markers.Markers3D.Models
{
	public class Marker3DCargoWorkbenchModel : Marker3DModel
	{
		[CompilerGenerated]
		private readonly TimerComponent _003CTimer_003Ek__BackingField;

		public TimerComponent Timer
		{
			[CompilerGenerated]
			get
			{
				return _003CTimer_003Ek__BackingField;
			}
		}

		public Marker3DCargoWorkbenchModel(MapMarkerType markerType, Vector3 position, long endTs)
			: base(MapMarkerType.Player, default(Vector3))
		{
		}//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)

	}
}
