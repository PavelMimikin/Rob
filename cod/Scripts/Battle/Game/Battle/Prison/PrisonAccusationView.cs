using Game.Global.UI.BlackScreen;
using UI;
using UnityEngine;

namespace Game.Battle.Prison
{
	public class PrisonAccusationView : MonoBehaviour
	{
		[field: SerializeField]
		public CompositeButtonView RunAwayButton { get; private set; }

		[field: SerializeField]
		public HoldPointerButtonView SurrenderButton { get; private set; }

		[field: SerializeField]
		public CompositeButtonView CancelAccusationButton { get; private set; }

		[field: SerializeField]
		public CompositeButtonView SubmitAccusationButton { get; private set; }

		[field: SerializeField]
		public CompositeButtonView SubmitDeviationButton { get; private set; }

		[field: SerializeField]
		public CompositeButtonView SubmitImprisonmentButton { get; private set; }

		[field: Space]
		[field: SerializeField]
		public GameObject RunAwayOrSurrenderScreen { get; private set; }

		[field: SerializeField]
		public GameObject AccusationScreen { get; private set; }

		[field: SerializeField]
		public BlackScreenView BlackScreen { get; private set; }

		[field: SerializeField]
		public GameObject ImprisonmentScreen { get; private set; }

		[field: SerializeField]
		public Animation ImprisonmentScreenAnimation { get; private set; }

		[field: Header("СУДЕБНЫЙ ПРИГОВОР")]
		[field: SerializeField]
		public PrisonAccusationDocumentView AccusationDocumentView { get; private set; }

		[field: Header("ОБЩИЙ СРОК ЗАКЛЮЧЕНИЯ")]
		[field: SerializeField]
		public PrisonImprisonmentView ImprisonmentView { get; private set; }

		public bool IsAnimationPlaying
		{
			get
			{
				return false;
			}
		}
	}
}
