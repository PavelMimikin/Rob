using Game.Battle.Markers.Views;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Markers.Markers3D.View
{
	public class IconWithTextMarker3DView : Marker3DView
	{
		public enum TextMarkerState
		{
			Name = 0,
			NameAndDescription = 1
		}

		[Space]
		[SerializeField]
		private EnumStateElement<TextMarkerState> _stateGroup;

		[field: SerializeField]
		public MarkerIconView IconView { get; private set; }

		[field: SerializeField]
		public MarkerAlphaView TextAlphaView { get; private set; }

		[field: SerializeField]
		public MarkerTextView NameView { get; private set; }

		[field: SerializeField]
		public MarkerTextView DescriptionView { get; private set; }

		public void SetState(TextMarkerState state)
		{
		}

		protected override void ResetContent()
		{
		}
	}
}
