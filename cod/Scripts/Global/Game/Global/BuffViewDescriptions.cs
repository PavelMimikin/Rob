using UnityEngine;

namespace Game.Global
{
	public class BuffViewDescriptions : ScriptableObject
	{
		[field: SerializeField]
		[field: Space(5f)]
		[field: Header("Процентный бонус к выручке в грязном кэше для грабителя за продажу лута скупщику. Скейлится от авторитета.")]
		public BuffViewDescription SellLootRevenueBonus { get; private set; }

		[field: SerializeField]
		[field: Space(5f)]
		[field: Header("Процентный бонус к выручке в грязном кэше для грабителя за сдачу грузов. Скейлится от авторитета.")]
		public BuffViewDescription CargoExchangeRevenueBonus { get; private set; }

		[field: SerializeField]
		[field: Space(5f)]
		[field: Header("Бонус к выпадению добычи. Скейлится от авторитета")]
		public BuffViewDescription FakeLootDropBonus { get; private set; }
	}
}
