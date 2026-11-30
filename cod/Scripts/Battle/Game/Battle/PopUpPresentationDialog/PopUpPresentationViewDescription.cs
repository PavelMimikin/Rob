using UnityEngine;

namespace Game.Battle.PopUpPresentationDialog
{
	[CreateAssetMenu(fileName = "PopUpPresentationViewDescription", menuName = "ScriptableObjects/ViewDescription/PopUpPresentationViewDescription")]
	public class PopUpPresentationViewDescription : ScriptableObject
	{
		[field: SerializeField]
		public Sprite CarIcon { get; private set; }

		[field: SerializeField]
		public Sprite HelicopterIcon { get; private set; }

		[field: SerializeField]
		public Sprite MainBuildingIcon { get; private set; }

		[field: SerializeField]
		public Sprite OutbuildingIcon { get; private set; }

		[field: SerializeField]
		public Sprite CompoundWallIcon { get; private set; }
	}
}
