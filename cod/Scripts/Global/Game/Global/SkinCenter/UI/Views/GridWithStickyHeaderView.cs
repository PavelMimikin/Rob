using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

namespace Game.Global.SkinCenter.UI.Views
{
	public class GridWithStickyHeaderView : UIBehaviour
	{
		private RectTransform _headerRect;

		private bool? _isActive;

		[field: SerializeField]
		public RectTransform Container { get; private set; }

		[field: SerializeField]
		private LocalizeStringEvent Header { get; set; }

		[field: SerializeField]
		private ScrollWithStickyHeadersView ScrollWithStickyHeaders { get; set; }

		[field: SerializeField]
		private GridLayoutGroup GridLayoutGroup { get; set; }

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnRectTransformDimensionsChange()
		{
		}

		private void OnScroll(Vector2 deltaPos)
		{
		}

		public void UpdateHeaderPosition()
		{
		}

		public void SetActive(bool value)
		{
		}

		public void SetHeader(LocalizedString value)
		{
		}

		public void SetGridCellSize(Vector2 value)
		{
		}
	}
}
