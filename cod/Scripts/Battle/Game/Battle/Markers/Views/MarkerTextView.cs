using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.Markers.Views
{
	public abstract class MarkerTextView : MonoBehaviour
	{
		public abstract void SetText(string text);

		public abstract void SetText(LocalizedString localizedText);

		public abstract void SetColor(Color value);
	}
}
