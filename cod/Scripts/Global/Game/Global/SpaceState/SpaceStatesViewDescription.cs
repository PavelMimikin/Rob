using AK.Wwise;
using Game.Global.Sounds;
using UnityEngine;

namespace Game.Global.SpaceState
{
	public class SpaceStatesViewDescription : ScriptableObject
	{
		[SerializeField]
		public Event InteractiveMusic;

		[Space]
		[SerializeField]
		private State None;

		[SerializeField]
		private State MainMenu;

		[SerializeField]
		private State Battle;

		[SerializeField]
		private State Realm;

		[SerializeField]
		private State SkinCenter;

		[SerializeField]
		private State Reputation;

		[SerializeField]
		private State SideMenu;

		[SerializeField]
		private State LoadingScreen;

		[SerializeField]
		private State GVG;

		[SerializeField]
		private State Roulette;

		public State GetState(SpaceSoundStates state)
		{
			return null;
		}
	}
}
