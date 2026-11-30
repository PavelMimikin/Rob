using Game.Battle.Trunk.Cargo;
using Game.Battle.Ui;
using UnityEngine;

namespace Game.Battle.Entities.Shelving
{
	public class CargoCollectionDialogView : InventoryInfoDialogView
	{
		[field: SerializeField]
		public CargoInventoryTabView CargoInventoryTabView { get; private set; }
	}
}
