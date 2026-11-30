using UnityEngine;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.SmartFormat.PersistentVariables;
using Utils.UiState;

namespace Game.Battle
{
	public class LocationBorderExitSnackbarView : MonoBehaviour
	{
		private const string _distanceKey = "distance";

		private const int _notVisible = 1;

		private const int _visible = 0;

		[SerializeField]
		private StateElementBase _visibleState;

		[SerializeField]
		private LocalizeStringEvent _text;

		[SerializeField]
		private Animation _showAnimation;

		private Variable<int> _distance;

		public void SetDistance(float distance)
		{
		}

		private void OnDisable()
		{
		}

		public void SetVisible(bool isVisible)
		{
		}

		private void StartAnimation()
		{
		}

		private void StopAnimation()
		{
		}
	}
}
