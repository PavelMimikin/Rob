using Game.Global.UI;
using UI;
using UnityEngine;

namespace Game.Battle.Inventory
{
	public class InventoryItemDurabilityView : MonoBehaviour, IItemDurabilityView
	{
		[SerializeField]
		private ImageExtend[] _brokenIcons;

		public void SetBroken(bool value)
		{
		}
	}
}
