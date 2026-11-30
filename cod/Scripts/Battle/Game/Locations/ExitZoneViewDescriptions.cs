using UnityEngine;

namespace Game.Locations
{
	[CreateAssetMenu(fileName = "ExitZoneViewDescriptions", menuName = "ScriptableObjects/ViewDescription/ExitZoneViewDescriptions")]
	public class ExitZoneViewDescriptions : ScriptableObject
	{
		[field: SerializeField]
		public float GroundOffset { get; private set; }

		[field: SerializeField]
		public float DisplayLocationBorderDistance { get; private set; }
	}
}
