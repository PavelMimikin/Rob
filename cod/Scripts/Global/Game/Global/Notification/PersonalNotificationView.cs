using TMPro;
using UI;
using UnityEngine;

namespace Game.Global.Notification
{
	public class PersonalNotificationView : MonoBehaviour, INotificationView
	{
		[SerializeField]
		private TextMeshProUGUI _text;

		[SerializeField]
		private Animation _animation;

		private GameObject _gameObject;

		private Transform _transform;

		public GameObject GameObject
		{
			get
			{
				return null;
			}
		}

		public Transform Transform
		{
			get
			{
				return null;
			}
		}

		public bool IsActive
		{
			get
			{
				return false;
			}
		}

		public void SetMessage(string text)
		{
		}

		private void Update()
		{
		}

		public void Reset()
		{
		}

		private void OnDisable()
		{
		}
	}
}
