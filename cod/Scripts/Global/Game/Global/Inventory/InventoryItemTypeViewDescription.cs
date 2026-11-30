using AK.Wwise;
using Kefir.InspectorAttributes;
using Models.References.Inventory;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.Inventory
{
	public abstract class InventoryItemTypeViewDescription : ScriptableObject
	{
		[field: SerializeField]
		public LocalizedString Name { get; private set; }

		public abstract InventoryItemType Type { get; }

		[field: SerializeField]
		[field: TooltipIcon("Опционально. Звук взятия предмета этого типа. Фолбэк для предметов без OverrideDragEvent.", null)]
		public Event DragEvent { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Опционально. Звук перемещения предмета этого типа. Фолбэк для предметов без OverrideDropEvent.", null)]
		public Event DropEvent { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Приоритет звука перемещения. При перемещении пачки предметов звук берётся у типа с наибольшим приоритетом.Если наибольший приоритет у нескольких типов, играет общий звук перемещения.", null)]
		public int DropSoundPriority { get; private set; }
	}
}
