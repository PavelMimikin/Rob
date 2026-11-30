using Content.ContentWrappers;
using UnityEngine;

namespace Game.Battle.Markers.Scream
{
	public class ScreamMarkerView : MonoBehaviour, IComponentContent
	{
		[SerializeField]
		private float scale;

		[SerializeField]
		private float playerScale;

		[SerializeField]
		private Animation _animation;

		private bool _isVisible;

		[field: SerializeField]
		public MarkerView MarkerView { get; private set; }

		public void SetCharacterScale()
		{
		}

		public void SetPlayerScale()
		{
		}

		public void SetVisible(bool isVisible)
		{
		}

		public void ResetOnDisposeContent()
		{
		}
	}
}
