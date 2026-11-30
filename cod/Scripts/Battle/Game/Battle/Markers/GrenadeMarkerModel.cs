using System.Runtime.CompilerServices;
using Models.References.Grenade;
using UnityEngine;

namespace Game.Battle.Markers
{
	public class GrenadeMarkerModel : IMarkerModel
	{
		[CompilerGenerated]
		private readonly bool _003CLoop_003Ek__BackingField;

		[CompilerGenerated]
		private readonly GrenadeDescription _003CGrenadeDescription_003Ek__BackingField;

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

		public GrenadeDescription GrenadeDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CGrenadeDescription_003Ek__BackingField;
			}
		}

		public bool IsFar { get; set; }

		public GrenadeMarkerModel(Vector3 position, GrenadeDescription grenadeDescription, bool isFar)
		{
		}
	}
}
