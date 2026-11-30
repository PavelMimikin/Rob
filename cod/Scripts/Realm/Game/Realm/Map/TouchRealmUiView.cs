using UI;
using UnityEngine;

namespace Game.Realm.Map
{
	public class TouchRealmUiView : MonoBehaviour
	{
		[field: SerializeField]
		public RealmUiView RealmUiView { get; private set; }

		[field: SerializeField]
		public ClickButtonView SideMenu { get; private set; }
	}
}
