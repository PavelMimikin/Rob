using System.Runtime.CompilerServices;
using Kefir.InspectorAttributes;
using UI;
using UnityEngine;

namespace Game.Battle.EntityModel.Roulette;

public class RouletteViewDescriptions : ScriptableObject
{
	[field: SerializeField]
	public Text RollPhaseNotification { get; private set; }

	[field: SerializeField]
	public Text NoWinnersNotification { get; private set; }

	[field: SerializeField]
	public Text NeedToTakeRewardNotification { get; private set; }

	[field: SerializeField]
	public Text<Money>.ReadOnly BetLimitReachedNotification { get; private set; }

	[field: SerializeField]
	public Text<Money> BigWinNotification { get; private set; }

	[field: SerializeField]
	public Text<Money>.ReadOnly MyBetLabel { get; private set; }

	[field: SerializeField]
	public Text<string, Money>.ReadOnly CharacterBetLabel { get; private set; }

	[field: Header("Настройки колеса")]
	[field: SerializeField]
	[field: TooltipIcon("Оставшееся время фазы кручения, когда мы начинаем показывать глобальную нотификацию выигрыша", null)]
	public float WinnerNumberTileLeftToShow { get; private set; }

	[field: SerializeField]
	[field: TooltipIcon("Отображение максимального количества игроков в списке на конкретной ставке", null)]
	public int ListOfBetsMaxRows { get; private set; }

	[field: Header("Настройки фишек")]
	[field: SerializeField]
	[field: TooltipIcon("Скорость изменения шума от фишки к фишке", null)]
	public float ChipNoiseChanging { get; private set; }

	[field: SerializeField]
	[field: TooltipIcon("Макс. размер стака", null)]
	public int ChipsStackCount { get; private set; }

	[field: SerializeField]
	[field: TooltipIcon("Макс. смещение фишки в стаке по шуму", null)]
	public Vector2 ChipsMaxOffset
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	[field: SerializeField]
	[field: TooltipIcon("Макс. поворот фишки в стаке по шуму", null)]
	public float ChipsMaxRotationOffset { get; private set; }

	[field: SerializeField]
	[field: TooltipIcon("Скейл шума для расчета смещения фишек", null)]
	public Vector3 ChipsNoiseScale
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}
}
