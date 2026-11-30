using UnityEngine;
using UnityEngine.UI;

namespace Game.Battle.Map
{
	public class MapCollectionContentView : MonoBehaviour
	{
		[SerializeField]
		private RectTransform contentRect;

		[SerializeField]
		private ScrollRect _scrollRect;

		[field: SerializeField]
		public MapCollectionItemView[] MapCollectionItemViews { get; private set; }

		public void DiscardPosition()
		{
		}
	}
}
