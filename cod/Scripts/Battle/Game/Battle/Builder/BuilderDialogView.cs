using Game.Battle.Inventory;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Battle.Builder
{
	public class BuilderDialogView : MonoBehaviour
	{
		[field: SerializeField]
		public InventoryDialogHeaderView Header { get; private set; }

		[field: SerializeField]
		public ScrollRect ScrollRect { get; private set; }

		[Tooltip("Зона видимости слотов, для эффекта должна быть меньше, чем ViewPort у ScrollRect, если Rect слота не попадает в эту зону, то при его наполнении происходит прокрутка элемента до зоны видимости")]
		[field: SerializeField]
		public RectTransform ScrollViewport { get; private set; }

		[field: SerializeField]
		public BuilderGroupView[] GroupViews { get; private set; }
	}
}
