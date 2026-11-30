using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Game.Global.UI.Camera
{
	[DefaultExecutionOrder(-100)]
	public class CameraDragInputView : MonoBehaviour, IPointerUpHandler, IEventSystemHandler, IPointerDownHandler, IBeginDragHandler, IEndDragHandler, IDragHandler
	{
		[TupleElementNames(new string[] { "pointerId", "position" })]
		private ValueTuple<int, Vector2> _firstTap;

		[TupleElementNames(new string[] { "pointerId", "position" })]
		private ValueTuple<int, Vector2> _secondTap;

		public Vector2 ScreenPosition { get; private set; }

		public Vector2 FirstTapPosition
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector2);
			}
		}

		public Vector2 SecondTapPosition
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector2);
			}
		}

		public bool HasSecondTap
		{
			get
			{
				return false;
			}
		}

		public bool IsDragged { get; private set; }

		public void OnPointerUp(PointerEventData eventData)
		{
		}

		public void OnPointerDown(PointerEventData eventData)
		{
		}

		public void OnBeginDrag(PointerEventData eventData)
		{
		}

		public void OnEndDrag(PointerEventData eventData)
		{
		}

		public void OnDrag(PointerEventData eventData)
		{
		}

		private void UpdateTaps(PointerEventData eventData)
		{
		}

		private void UpdateScreenPosition()
		{
		}
	}
}
