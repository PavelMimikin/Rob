using System.Runtime.CompilerServices;
using Game.Battle.Map;
using Game.Battle.Markers.Components;
using UnityEngine;

namespace Game.Battle.Markers.Markers3D.Models
{
	public sealed class Marker3DNpcModel : Marker3DModel
	{
		[CompilerGenerated]
		private readonly FlagComponent _003CIsVigilant_003Ek__BackingField;

		[CompilerGenerated]
		private readonly FlagComponent _003CIsDead_003Ek__BackingField;

		public FlagComponent IsVigilant
		{
			[CompilerGenerated]
			get
			{
				return _003CIsVigilant_003Ek__BackingField;
			}
		}

		public FlagComponent IsDead
		{
			[CompilerGenerated]
			get
			{
				return _003CIsDead_003Ek__BackingField;
			}
		}

		public Marker3DNpcModel(MapMarkerType markerType, Vector3 position, bool isVigilant)
			: base(MapMarkerType.Player, default(Vector3))
		{
		}//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)

	}
}
