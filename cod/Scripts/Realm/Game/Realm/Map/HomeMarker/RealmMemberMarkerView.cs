using ColorTheme;
using Game.Global.Party;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Realm.Map.HomeMarker
{
	public class RealmMemberMarkerView : MonoBehaviour
	{
		[SerializeField]
		private GameObject _gameObject;

		[SerializeField]
		private GraphicsPalette _imagePalette;

		[SerializeField]
		private Image _image;

		[SerializeField]
		private ColorPartyViewDescription _colorPartyViewDescription;

		private bool? _isActive;

		[field: SerializeField]
		public RectTransform RectTransform { get; private set; }

		public void SetActive(bool value)
		{
		}

		public void SetPartyColor(int partyIndex)
		{
		}

		public void SetSelfColor()
		{
		}
	}
}
