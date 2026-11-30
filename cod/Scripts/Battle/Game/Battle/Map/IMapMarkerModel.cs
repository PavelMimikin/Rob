using UnityEngine;

namespace Game.Battle.Map
{
	public interface IMapMarkerModel
	{
		Vector3 Position { get; }

		MapMarkerType MarkerType { get; }
	}
}
