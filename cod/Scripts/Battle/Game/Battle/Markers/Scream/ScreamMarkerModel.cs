using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.Markers.Scream
{
	public class ScreamMarkerModel : IMarkerModel
	{
		[CompilerGenerated]
		private readonly Marker _003CMarker_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CLoop_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsPlayer_003Ek__BackingField;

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

		public bool Loop
		{
			[CompilerGenerated]
			get
			{
				return _003CLoop_003Ek__BackingField;
			}
		}

		public bool IsPlayer
		{
			[CompilerGenerated]
			get
			{
				return _003CIsPlayer_003Ek__BackingField;
			}
		}

		public ScreamMarkerModel(Marker marker, Vector3 position, bool isPlayer)
		{
		}
	}
}
