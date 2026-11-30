using UnityEngine;

namespace Game.MainMenu.FutureUpdates
{
	public class FutureUpdatesViewDescription : ScriptableObject
	{
		[field: SerializeField]
		public FutureUpdateAnnouncement[] Announcements { get; private set; }
	}
}
