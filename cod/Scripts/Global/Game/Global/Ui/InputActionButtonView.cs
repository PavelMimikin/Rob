using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.OnScreen;
using UnityEngine.UI;

namespace Game.Global.UI
{
	[RequireComponent(typeof(Button))]
	public class InputActionButtonView : OnScreenControl, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
	{
		[InputControl(layout = "Button")]
		[SerializeField]
		private string _inputControlPath;

		[SerializeField]
		private Button _button;

		[SerializeField]
		private bool _holdInteractionMode;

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

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		private void OnButtonClicked()
		{
		}

		public void OnPointerDown(PointerEventData eventData)
		{
		}

		public void OnPointerUp(PointerEventData eventData)
		{
		}

		private bool CanPress()
		{
			return false;
		}
	}
}
