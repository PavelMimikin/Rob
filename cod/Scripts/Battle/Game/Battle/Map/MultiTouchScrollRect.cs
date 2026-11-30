using Game.Global.UI.Map;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Game.Battle.Map
{
	public class MultiTouchScrollRect : ScrollRectClamp
	{
		private const int _minimumTouchCount = 1;

		private const int _maximumTouchCount = 2;

		private int _initialTouchCount;

		private Vector2 MultiTouchPosition
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector2);
			}
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		private void Update()
		{
		}

		public override void OnBeginDrag(PointerEventData eventData)
		{
		}

		public override void OnDrag(PointerEventData eventData)
		{
		}

		public override void OnEndDrag(PointerEventData eventData)
		{
		}
	}
}
