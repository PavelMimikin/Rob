using UnityEngine;

namespace Game.Battle.Ui.HUD
{
	public class TouchHudActiveView : HudActiveView
	{
		[field: SerializeField]
		public GameObject Emotions { get; private set; }

		[field: SerializeField]
		public GameObject MeleeHit { get; private set; }

		[field: SerializeField]
		public GameObject Sneak { get; private set; }

		[field: SerializeField]
		public GameObject Jump { get; private set; }

		[field: SerializeField]
		public GameObject SideMenu { get; private set; }

		[field: SerializeField]
		public GameObject Ping { get; private set; }

		[field: SerializeField]
		public GameObject Shoot { get; private set; }

		[field: SerializeField]
		public GameObject Aiming { get; private set; }

		[field: SerializeField]
		public GameObject WeaponReload { get; private set; }

		[field: SerializeField]
		public GameObject GetOutUI { get; private set; }

		[field: SerializeField]
		public GameObject TeamsGvG { get; private set; }
	}
}
