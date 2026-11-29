using Game.Global.Inventory;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Battle.ItemType;

[CreateAssetMenu(fileName = "CargoProductionWorkbenchUpgradeItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/CargoProductionWorkbenchUpgradeItemTypeViewDescription")]
public class CargoProductionWorkbenchUpgradeItemTypeViewDescription : InventoryItemTypeViewDescription, ISerializationCallbackReceiver
{
	public override InventoryItemType Type => InventoryItemType.Ammo;

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
