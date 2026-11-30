using Game.Global.UI.Camera;
using UnityEngine;

namespace Game.Realm.Map
{
	public class KeyboardRealmUiView : MonoBehaviour
	{
		[field: SerializeField]
		public CameraHoverInputView CameraHoverInput { get; private set; }

		[field: SerializeField]
		public RealmUiView RealmUiView { get; private set; }

		[field: SerializeField]
		public RectTransform SafeZone { get; private set; }
	}
}
