using UnityEngine;
using Utils.TweenAnimation;

namespace Game.Realm.Sectors
{
	public class RealmMapCanvas : MonoBehaviour
	{
		[field: SerializeField]
		public Transform Container { get; private set; }

		[field: SerializeField]
		public AlphaCanvasGroupTweenAnimation AlphaTween { get; private set; }

		[field: SerializeField]
		public CanvasGroup CanvasGroup { get; private set; }
	}
}
