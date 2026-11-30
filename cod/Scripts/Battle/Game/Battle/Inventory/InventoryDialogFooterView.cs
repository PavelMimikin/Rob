using UI;
using UnityEngine;

namespace Game.Battle.Inventory
{
	public class InventoryDialogFooterView : MonoBehaviour
	{
		[SerializeField]
		private TextLabel<string, string> _owner;

		[field: SerializeField]
		public CompositeButtonView CompositeButton { get; private set; }

		public void SetOwner(string tag, string playerName)
		{
		}

		private void OnEnable()
		{
		}
	}
}
