using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.Markers.Spectator
{
	public class SpectatorMarkerModel : IMarkerModel
	{
		[CompilerGenerated]
		private readonly bool _003CLoop_003Ek__BackingField;

		public Marker Marker
		{
			get
			{
				return Marker.Exit;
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

		public SpectatorState State { get; set; }

		public float Progress { get; set; }

		public bool IsProgressFinished { get; set; }

		public SpectatorMarkerModel(Vector3 position, SpectatorState state)
		{
		}
	}
}
