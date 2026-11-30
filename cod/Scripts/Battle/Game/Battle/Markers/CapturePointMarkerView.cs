using Content.ContentWrappers;
using UnityEngine;
using UnityEngine.UI;
using Utils.UiState;

namespace Game.Battle.Markers
{
	public class CapturePointMarkerView : MonoBehaviour, IComponentContent
	{
		[SerializeField]
		private Image _progressImage;

		[SerializeField]
		private StateElementBase _visualState;

		[field: SerializeField]
		public PingMarkerView PingMarkerView { get; private set; }

		public void SetClanBattleFlagState(ClanBattleFlagState state)
		{
		}

		public void SetProgress(float value)
		{
		}

		public void ResetOnDisposeContent()
		{
		}
	}
}
