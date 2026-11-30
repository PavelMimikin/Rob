using Game.Locations;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Map
{
	public class KeyboardMouseMapDialogView : MapDialogView
	{
		[field: SerializeField]
		public RectTransform SafeZone { get; private set; }

		[field: SerializeField]
		public EnumStateElement<LocationViewDescription.VignetteStateType> VignetteState { get; private set; }
	}
}
