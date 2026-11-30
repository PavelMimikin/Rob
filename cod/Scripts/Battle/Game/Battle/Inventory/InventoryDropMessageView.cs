using UnityEngine;
using UnityEngine.Localization.Components;

namespace Game.Battle.Inventory
{
	public class InventoryDropMessageView : MonoBehaviour
	{
		[field: SerializeField]
		public LocalizeStringEvent MessageText { get; private set; }
	}
}
