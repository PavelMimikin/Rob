using Game.Realm.Map.Camera;
using UnityEngine;

namespace Game.Realm
{
	public class RealmScreenView : MonoBehaviour
	{
		[field: SerializeField]
		public GameObject UiEventObject { get; private set; }

		[field: SerializeField]
		public Camera Camera { get; private set; }

		[field: SerializeField]
		public MapCameraView MapCameraView { get; private set; }

		[field: SerializeField]
		public Transform RealmGridViewContainer { get; private set; }

		public void SetShow(bool needShow)
		{
		}
	}
}
