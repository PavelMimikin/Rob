using Game.Battle.Use;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Battle.Entities.Player.Talks
{
	public class TalkDialogView : MonoBehaviour
	{
		private PointerButtonView[] _pointerButtonViews;

		[SerializeField]
		private GameObject _variantsContainer;

		[SerializeField]
		private Image _fadeImage;

		[field: SerializeField]
		public GameObject VariantsHint { get; private set; }

		[field: SerializeField]
		public UseHintView[] Variants { get; private set; }

		[field: SerializeField]
		public TextMeshProUGUI Name { get; private set; }

		[field: SerializeField]
		public TextMeshProUGUI Phrase { get; private set; }

		[field: SerializeField]
		public ClickButtonView ManualSkipButton { get; private set; }

		[field: SerializeField]
		public GameObject ManualSkipArrow { get; private set; }

		public bool VariantContainerIsVisible { get; private set; }

		public PointerButtonView[] Hints
		{
			get
			{
				return null;
			}
		}

		public void ChangeVisibilityVariants(bool visible)
		{
		}

		public void SetPhraseSize(float size)
		{
		}

		public void SetFade(float alpha)
		{
		}

		private void Awake()
		{
		}
	}
}
