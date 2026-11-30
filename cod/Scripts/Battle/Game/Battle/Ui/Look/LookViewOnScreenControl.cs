using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.OnScreen;

namespace Game.Battle.Ui.Look
{
	public class LookViewOnScreenControl : OnScreenControl, IDragHandler, IEventSystemHandler
	{
		[InputControl(layout = "Vector2")]
		[SerializeField]
		private string _controlPath;

		[SerializeField]
		private float _scale;

		protected override string controlPathInternal
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		void IDragHandler.OnDrag(PointerEventData eventData)
		{
		}
	}
}
