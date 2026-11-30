using TMPro;
using UnityEngine;

namespace Game.Realm.Map.ServerName
{
	public class RealmInfoView : MonoBehaviour
	{
		[field: SerializeField]
		public TextMeshProUGUI RealmIdLabel { get; private set; }

		[field: SerializeField]
		public TextMeshProUGUI RealmNameLabel { get; private set; }
	}
}
