using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UI
{
	[RequireComponent(typeof(TMP_Text))]
	[DefaultExecutionOrder(5)]
	public class TextHyperlinkView : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerMoveHandler, IPointerExitHandler
	{
		private TMP_Text _linkTMP;

		private UnderlineRenderer _externalRenderer;

		private UnderlineRenderer _innerRenderer;

		private PointerEventData _cachedPointer;

		private bool _isPointerInside;

		private int _currentLinkIndex;

		public string ClickedLink { get; private set; }

		private UnderlineRenderer Renderer
		{
			get
			{
				return null;
			}
		}

		private void Awake()
		{
		}

		public void SetRenderer(UnderlineRenderer underlineRenderer)
		{
		}

		private void LateUpdate()
		{
		}

		private void OnDisable()
		{
		}

		void IPointerClickHandler.OnPointerClick(PointerEventData eventData)
		{
		}

		void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)
		{
		}

		void IPointerMoveHandler.OnPointerMove(PointerEventData eventData)
		{
		}

		private void UpdateHighlight(PointerEventData eventData)
		{
		}

		void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
		{
		}

		private void OnDestroy()
		{
		}

		private void DrawUnderline(TMP_LinkInfo linkInfo)
		{
		}
	}
}
