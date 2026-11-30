using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.Markers
{
	public class ProgressMarkerModel : IMarkerModel
	{
		[CompilerGenerated]
		private readonly Marker _003CMarker_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		private readonly Func<float> _progress;

		public Marker Marker
		{
			[CompilerGenerated]
			get
			{
				return _003CMarker_003Ek__BackingField;
			}
		}

		public Vector3 Position
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _003CPosition_003Ek__BackingField;
			}
		}

		public bool ForceRemove { get; set; }

		public bool Loop
		{
			get
			{
				return false;
			}
		}

		public float Progress
		{
			get
			{
				return 0f;
			}
		}

		public ProgressMarkerModel(Marker marker, Vector3 position, Func<float> progress)
		{
		}
	}
}
