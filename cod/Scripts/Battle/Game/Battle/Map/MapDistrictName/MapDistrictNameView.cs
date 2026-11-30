using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;

namespace Game.Battle.Map.MapDistrictName
{
	public class MapDistrictNameView : MonoBehaviour
	{
		[SerializeField]
		private Transform _transform;

		[SerializeField]
		private TextMeshProUGUI _textMeshPro;

		[SerializeField]
		private LocalizeStringEvent _localizeStringEvent;

		public void SetScale(float scale)
		{
		}

		public void SetAlpha(float alpha)
		{
		}

		public void SetText(LocalizedString localizedString)
		{
		}

		public void SetPosition(Vector3 position)
		{
		}
	}
}
