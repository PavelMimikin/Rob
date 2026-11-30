using System;
using System.Collections.Generic;
using AK.Wwise;
using Core;
using Framework.Core.Identified;
using Kefir.InspectorAttributes;
using Models.References.Inventory;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.Inventory
{
	[Serializable]
	public class InventoryItemViewDescription : IIdentified, ISerializationCallbackReceiver
	{
		[SerializeField]
		private Sprite _sprite;

		[SerializeField]
		private List<InventoryItemStackSprite> _stackSprites;

		[SerializeField]
		private string _pictogram;

		[field: SerializeField]
		public IdentifiedProperty<InventoryItemDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		public RarityItem Rarity
		{
			get
			{
				return RarityItem.NoRare;
			}
		}

		[field: SerializeField]
		public LocalizedString Name { get; private set; }

		[field: SerializeField]
		public LocalizedString Description { get; private set; }

		[field: SerializeField]
		public SelectedItemIconType SelectedItemIconType { get; private set; }

		[field: SerializeField]
		public int AnimatorItemIndex { get; private set; }

		[field: SerializeField]
		public NotificationIconType NotificationIconType { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Опционально. Текст на кнопке для превращаемого предмета.", null)]
		public LocalizedString ConsumableItemUseName { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Опционально. Звук использования превращаемого предмета.", null)]
		public Event ConsumableItemUseSound { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Опционально. Звук взятия предмета. Переопределяет DragEvent типа предмета.", null)]
		public Event OverrideDragEvent { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Опционально. Звук перемещения предмета. Переопределяет DropEvent типа предмета.", null)]
		public Event OverrideDropEvent { get; private set; }

		public string Pictogram { get; private set; }

		public Sprite GetSprite(int count)
		{
			return null;
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
