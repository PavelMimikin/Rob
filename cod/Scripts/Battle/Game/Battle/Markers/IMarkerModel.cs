using UnityEngine;

namespace Game.Battle.Markers
{
	public interface IMarkerModel
	{
		Marker Marker { get; }

		Vector3 Position { get; }

		bool ForceRemove { get; set; }

		bool Loop { get; }
	}
}
