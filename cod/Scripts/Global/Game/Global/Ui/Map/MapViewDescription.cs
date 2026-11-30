using UnityEngine;

namespace Game.Global.UI.Map
{
	[CreateAssetMenu(fileName = "MapViewDescription", menuName = "ScriptableObjects/ViewDescription/MapViewDescription")]
	public class MapViewDescription : ScriptableObject
	{
		[field: SerializeField]
		public float NormalizedZoomStep { get; private set; }

		[field: SerializeField]
		public float StartZoomNormalize { get; private set; }

		[field: SerializeField]
		public float MinZoomSize { get; private set; }

		[field: SerializeField]
		public float MaxZoomSize { get; private set; }
	}
}
