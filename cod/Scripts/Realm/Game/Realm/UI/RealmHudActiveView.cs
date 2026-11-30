using UnityEngine;

namespace Game.Realm.UI
{
	public class RealmHudActiveView : MonoBehaviour
	{
		[field: SerializeField]
		public GameObject ClanShowdownIconView { get; private set; }

		[field: SerializeField]
		public GameObject HudContainer { get; private set; }
	}
}
