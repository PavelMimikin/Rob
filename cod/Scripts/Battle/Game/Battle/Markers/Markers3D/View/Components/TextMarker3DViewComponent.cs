using Game.Battle.Markers.Views;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;

namespace Game.Battle.Markers.Markers3D.View.Components
{
	public class TextMarker3DViewComponent : MarkerTextView
	{
		[SerializeField]
		private LocalizeStringEvent _textStringEvent;

		[SerializeField]
		private TMP_Text _text;

		public override void SetText(string text)
		{
		}

		public override void SetText(LocalizedString localizedText)
		{
		}

		public override void SetColor(Color value)
		{
		}
	}
}
