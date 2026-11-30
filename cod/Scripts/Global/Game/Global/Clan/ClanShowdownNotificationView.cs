using TMPro;
using UI;
using UnityEngine;

namespace Game.Global.Clan
{
	public class ClanShowdownNotificationView : MonoBehaviour, INotificationView
	{
		[SerializeField]
		private Animation _animation;

		[field: SerializeField]
		public TMP_Text TeamCapacityLabel { get; private set; }

		public bool IsActive
		{
			get
			{
				return false;
			}
		}

		public void Play()
		{
		}

		private void Update()
		{
		}

		private void OnDisable()
		{
		}

		public void Reset()
		{
		}
	}
}
