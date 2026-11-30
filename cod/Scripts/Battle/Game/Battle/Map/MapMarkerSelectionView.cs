using Content.ContentWrappers;
using UnityEngine;

namespace Game.Battle.Map
{
	public class MapMarkerSelectionView : MonoBehaviour, IComponentContent
	{
		[SerializeField]
		private SpriteRenderer _topRightSelection;

		[SerializeField]
		private SpriteRenderer _botRightSelection;

		[SerializeField]
		private SpriteRenderer _botLeftSelection;

		[SerializeField]
		private SpriteRenderer _topLeftSelection;

		[SerializeField]
		private Transform _topRightSelectionTransform;

		[SerializeField]
		private Transform _botRightSelectionTransform;

		[SerializeField]
		private Transform _botLeftSelectionTransform;

		[SerializeField]
		private Transform _topLeftSelectionTransform;

		private Renderer[] _renderers;

		private bool _isEnabled;

		public Renderer[] Renderers
		{
			get
			{
				return null;
			}
		}

		public void UpdateSelectionPosition(Vector2 size)
		{
		}

		public void SetEnabled(bool isEnabled)
		{
		}

		public void SetSelectionLocalScale(float scale)
		{
		}

		public void ResetOnDisposeContent()
		{
		}
	}
}
