using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Battle.Inventory
{
	public class EquipsUiView : MonoBehaviour, ISerializationCallbackReceiver
	{
		[SerializeField]
		private InventoryItemView _weaponFirstView;

		[SerializeField]
		private InventoryItemView _weaponSecondView;

		[SerializeField]
		private InventoryItemView _tacticalVestView;

		[SerializeField]
		private InventoryItemView _backpackView;

		[SerializeField]
		private InventoryItemView _beltView;

		[SerializeField]
		private DropAreaView _weaponFirstDropAreaView;

		[SerializeField]
		private DropAreaView _weaponSecondDropAreaView;

		[SerializeField]
		private DropAreaView _tacticalVestDropAreaView;

		[SerializeField]
		private DropAreaView _backpackDropAreaView;

		[SerializeField]
		private DropAreaView _beltDropAreaView;

		[TupleElementNames(new string[] { "view", "dropAreaView" })]
		private Dictionary<EquipSlotDescription, ValueTuple<InventoryItemView, DropAreaView>> _slots;

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}

		public InventoryItemView GetView(EquipSlotDescription description)
		{
			return null;
		}

		public DropAreaView GetDropAreaView(EquipSlotDescription description)
		{
			return null;
		}
	}
}
