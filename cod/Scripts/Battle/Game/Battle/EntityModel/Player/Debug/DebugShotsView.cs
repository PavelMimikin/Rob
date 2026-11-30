using Models.Models.ShotDebugInfoModel;
using UnityEngine;
using Utils.PhysicsHitBoxDebugRenderer;

namespace Game.Battle.EntityModel.Player.Debug
{
	public class DebugShotsView : MonoBehaviour
	{
		[SerializeField]
		private bool _enabled;

		[SerializeField]
		private bool _clear;

		[SerializeField]
		private long _shotsCount;

		[SerializeField]
		private string _renderedShotIndex;

		[SerializeField]
		private string _renderedTickIndex;

		[SerializeField]
		[Range(0f, 1f)]
		private float _tickProgress;

		[SerializeField]
		private bool _renderClient;

		[SerializeField]
		private bool _renderServer;

		private ShotDebugInfoPair _previous;

		private const float _gizmoDrawDuration = 0.01f;

		private readonly ColorScheme _clientColorScheme;

		private readonly ColorScheme _serverColorScheme;

		private readonly IPlayerHitBoxDebugRenderer _renderer;

		public bool IsEnabled
		{
			get
			{
				return false;
			}
		}

		public void UpdateWithModel(DebugShotsData debugShotsData)
		{
		}

		private void Clear(DebugShotsData debugShotsData)
		{
		}

		private bool TryGetShotToRender(DebugShotsData debugShotsData, out int shotIndex, out long tickIndex)
		{
			shotIndex = default(int);
			tickIndex = default(long);
			return false;
		}

		private void UpdateUi(DebugShotsData debugShotsData, bool hasShotToRender, long shotIndex, long tickIndex)
		{
		}

		private void RenderShotPair(ShotDebugInfoPair shotDebugInfoPair)
		{
		}

		private void SetShotGameObjectsActive(GameObject[] gameObjects, bool value)
		{
		}

		private void RenderShot(ShotDebugInfo shotDebugInfo, ColorScheme colorScheme)
		{
		}

		private void RenderShotPart(ShotPartDebugInfo shotPart, ColorScheme colorScheme)
		{
		}
	}
}
