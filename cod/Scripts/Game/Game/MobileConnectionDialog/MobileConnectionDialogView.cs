using UI;
using UnityEngine;
using UnityEngine.Localization.Components;

namespace Game.MobileConnectionDialog
{
	public class MobileConnectionDialogView : MonoBehaviour
	{
		[SerializeField]
		private LocalizeStringEvent _titleString;

		private GameObject _gameObject;

		[field: SerializeField]
		public ClickButtonView OkButton { get; private set; }

		[field: SerializeField]
		public ClickButtonView CancelButton { get; private set; }

		private GameObject CachedGameObject
		{
			get
			{
				return null;
			}
		}

		public void SetTitle(long sizeBytes)
		{
		}

		public void SetActive(bool isActive)
		{
		}
	}
}
