using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.Markers.Sound
{
	public class SoundMarkerModel : IMarkerModel
	{
		[CompilerGenerated]
		private readonly Marker _003CMarker_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CLoop_003Ek__BackingField;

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

		public float EndLifeTime { get; set; }

		public float ShowTime { get; set; }

		public SoundMarkerModel(Marker marker)
		{
		}
	}
}
