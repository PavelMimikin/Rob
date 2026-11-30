using AK.Wwise;
using Game.Battle.Builder;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Plot.DefenseBlock
{
	public class DefenseBlockViewDescriptions : ScriptableObject
	{
		[field: Header("Sounds")]
		[field: SerializeField]
		public Event SingleBreakEvent { get; private set; }

		[field: SerializeField]
		public Event RaidedEvent { get; private set; }

		[field: SerializeField]
		public Event RaidedLoop { get; private set; }

		[field: SerializeField]
		public Event RepairedEvent { get; private set; }

		[field: SerializeField]
		public LocalizedString Name { get; private set; }

		[field: SerializeField]
		public GroupsOrderList GroupsOrder { get; private set; }

		[field: SerializeField]
		public BuilderSlotViewDescription SpecialModuleSlot { get; private set; }

		[field: SerializeField]
		public BuilderSlotViewDescription DefenseModuleSlot { get; private set; }

		private void OnValidate()
		{
		}
	}
}
