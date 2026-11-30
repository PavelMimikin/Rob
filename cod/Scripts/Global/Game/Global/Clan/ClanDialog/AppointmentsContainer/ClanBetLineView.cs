using TMPro;
using UI;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.UI;
using Utils.UiState;

namespace Game.Global.Clan.ClanDialog.AppointmentsContainer
{
	public class ClanBetLineView : MonoBehaviour
	{
		[SerializeField]
		private LocalizeStringEvent _locationCity;

		[SerializeField]
		private LocalizeStringEvent _business;

		[SerializeField]
		private StateElementBase _emptyClan;

		[SerializeField]
		private Image _businessIcon;

		[field: SerializeField]
		public TextLabel<Money> Authority { get; private set; }

		[field: SerializeField]
		public TextLabel<string, string> ClanName { get; private set; }

		[field: SerializeField]
		public LocalizedDateView Date { get; private set; }

		[field: SerializeField]
		public CompositeButtonView Cancel { get; private set; }

		[field: SerializeField]
		public TMP_Text TeamCapacity { get; private set; }

		public void SetCity(LocalizedString title)
		{
		}

		public void SetConquestObject(LocalizedString businessName, Sprite businessIcon)
		{
		}

		public void SetEmptyClan(bool value)
		{
		}
	}
}
