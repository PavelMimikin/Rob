using UI;
using UnityEngine;
using Utils.TweenAnimation;

namespace Game.Realm.SettlementBuilding
{
	public class RealmBuildingsMarkerView : MonoBehaviour
	{
		private static int _BaseMap;

		private static int _BaseColor;

		[SerializeField]
		private MeshRenderer _renderer;

		[SerializeField]
		private ColorStyleViewDescription _style;

		private bool? _burned;

		[field: SerializeField]
		public TweenGroup DetailAnimation { get; private set; }

		public void SetIcon(Texture icon)
		{
		}

		public void SetBurned(bool burned)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
