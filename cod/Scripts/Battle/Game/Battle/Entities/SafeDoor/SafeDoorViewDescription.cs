using AK.Wwise;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.Entities.SafeDoor
{
	[CreateAssetMenu(fileName = "SafeDoorViewDescription", menuName = "ScriptableObjects/ViewDescription/SafeDoorViewDescription")]
	public class SafeDoorViewDescription : ScriptableObject
	{
		[field: SerializeField]
		public bool IsShowSafeDoorUnlockInProcessNotification { get; private set; }

		[field: SerializeField]
		public bool IsShowSafeDoorUnlockedNotification { get; private set; }

		[field: Space]
		[field: SerializeField]
		public LocalizedString SafeDoorTargetName { get; private set; }

		[field: SerializeField]
		public LocalizedString DrillTargetName { get; private set; }

		[field: SerializeField]
		public LocalizedString ClosePanelTargetName { get; private set; }

		[field: Space]
		[field: SerializeField]
		public int CompleteDrillDelay { get; private set; }

		[field: SerializeField]
		public float SqrDrillShowOverlayDistance { get; private set; }

		[field: Space]
		[field: SerializeField]
		public Event OpenEvent { get; private set; }

		[field: SerializeField]
		public Event CloseEvent { get; private set; }

		[field: Space]
		[field: SerializeField]
		public Event DrillEvent { get; private set; }

		[field: SerializeField]
		public Event SetEvent { get; private set; }

		[field: SerializeField]
		public Event StartRemoveEvent { get; private set; }

		[field: SerializeField]
		public Event FinishRemoveEvent { get; private set; }

		[field: Space]
		[field: SerializeField]
		public Event ClosePanelLoopEvent { get; private set; }
	}
}
