using Game.Global.UI;
using UnityEngine;

namespace Game.Battle.Ui.HUD
{
	public abstract class HudActiveView : MonoBehaviour
	{
		[field: SerializeField]
		public GameObject BecomeRobber { get; private set; }

		[field: SerializeField]
		public GameObject Car { get; private set; }

		[field: SerializeField]
		public GameObject CarDriver { get; private set; }

		[field: SerializeField]
		public GameObject Helicopter { get; private set; }

		[field: SerializeField]
		public GameObject HelicopterDriver { get; private set; }

		[field: SerializeField]
		public GameObject Radio { get; private set; }

		[field: SerializeField]
		public GameObject Emotion { get; private set; }

		[field: SerializeField]
		public GameObject Siren { get; private set; }

		[field: SerializeField]
		public GameObject ButtonsGroup { get; private set; }

		[field: SerializeField]
		public GameObject Cry { get; private set; }

		[field: SerializeField]
		public GameObject Surrender { get; private set; }

		[field: SerializeField]
		public GameObject QuickSlots { get; private set; }

		[field: SerializeField]
		public GameObject ForceLeave { get; private set; }

		[field: SerializeField]
		public GameObject Inventory { get; private set; }

		[field: SerializeField]
		public GameObject Compass { get; private set; }

		[field: SerializeField]
		public GameObject ClanBattlePanel { get; private set; }

		[field: SerializeField]
		public GameObject ClanBattleTeamsProgressView { get; private set; }

		[field: SerializeField]
		public GameObject ClanShowdownIconView { get; private set; }

		[field: SerializeField]
		public GameObject ClanBattleFlagView { get; private set; }

		[field: SerializeField]
		public GameObject CodexView { get; private set; }

		[field: SerializeField]
		public NewContentIndicatorView CodexIndicatorView { get; private set; }

		[field: SerializeField]
		public GameObject KillLogsView { get; private set; }
	}
}
