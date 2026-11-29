using System;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.UI;
using Utils.UiState;

namespace Game.Global.Clan.ClanDialog;

public class ClanProtectionLineView : MonoBehaviour
{
	[Serializable]
	private struct BonusView
	{
		public GameObject Container;

		public LocalizeStringEvent Label;

		public LocalizeStringEvent Value;
	}

	public enum AppointmentState
	{
		BattleInProgress,
		ChangeAppointmentDate,
		BetsPhase,
		AppointmentEstablished
	}

	public enum AppointmentCategory
	{
		Sector,
		Business
	}

	[SerializeField]
	private LocalizeStringEvent _categoryName;

	[SerializeField]
	private LocalizeStringEvent _conquestObjectName;

	[SerializeField]
	private Image _buildingIcon;

	[SerializeField]
	[Space]
	[EnumInfo(typeof(AppointmentCategory))]
	private EnumStateElement<AppointmentCategory> _stateProfitCategory;

	[SerializeField]
	[Space]
	private BonusView _firstBonus;

	[SerializeField]
	private BonusView _secondBonus;

	[SerializeField]
	private GameObject _divider;

	[field: SerializeField]
	[field: Space]
	public TextMeshProUGUI ProtectionTimeLabel { get; private set; }

	[field: SerializeField]
	[field: EnumInfo(typeof(AppointmentState))]
	public EnumStateElement<AppointmentState> Appointment { get; private set; }

	[field: SerializeField]
	public CompositeButtonView ChangeButton { get; private set; }

	public void SetObjectName(LocalizedString title)
	{
	}

	public void SetCategoryName(LocalizedString category)
	{
	}

	public void SetIcon(Sprite icon)
	{
	}

	public void SetAppointmentCategory(AppointmentCategory category)
	{
	}

	public void SetBonus(int bonusIndex, LocalizedString label, LocalizedString bonus)
	{
	}

	public void ClearBonus()
	{
	}
}
