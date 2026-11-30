using Game.Battle.Equipment.Weapon;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Ui.Aim.Sights
{
	public class AimSightsUiView : MonoBehaviour
	{
		private const int ActiveState = 0;

		private const int DisabledState = 1;

		[SerializeField]
		private StateGroup _sightTypeState;

		[SerializeField]
		private StateGroup _activeState;

		private bool _isVisibleByOptic;

		private bool _isVisibleByFullscreen;

		public void SetVisibleByOptic(bool isVisible)
		{
		}

		public void SetVisibleByFullscreen(bool isVisible)
		{
		}

		private void UpdateVisible()
		{
		}

		public void SetSightType(SightsType sightsType)
		{
		}
	}
}
