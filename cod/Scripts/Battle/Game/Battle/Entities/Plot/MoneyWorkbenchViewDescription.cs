using AK.Wwise;
using Game.Battle.Builder;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Plot
{
	[CreateAssetMenu(fileName = "MoneyWorkbenchViewDescription", menuName = "ScriptableObjects/ViewDescription/MoneyWorkbenchViewDescription")]
	public class MoneyWorkbenchViewDescription : ScriptableObject
	{
		[field: SerializeField]
		public Event LaunderingSound { get; private set; }

		[field: SerializeField]
		public Event FinishLaunderingSound { get; private set; }

		[field: SerializeField]
		public Sprite FastLaunderingSprite { get; private set; }

		[field: SerializeField]
		public LocalizedString Name { get; private set; }

		[field: SerializeField]
		public GroupsOrderList GroupsOrder { get; private set; }

		[field: SerializeField]
		public BuilderSlotViewDescription SpeedupSlot { get; private set; }

		private void OnValidate()
		{
		}
	}
}
