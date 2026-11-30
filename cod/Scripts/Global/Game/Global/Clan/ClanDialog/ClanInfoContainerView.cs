using UI;
using UnityEngine;

namespace Game.Global.Clan.ClanDialog
{
	public class ClanInfoContainerView : MonoBehaviour
	{
		[SerializeField]
		private TextLabel<int> _launderingSpeed;

		[field: SerializeField]
		public ClanAnnouncementView Announcement { get; private set; }

		public void SetBonuses(int launderingSpeed)
		{
		}
	}
}
