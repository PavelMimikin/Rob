using System;
using Kefir.InspectorAttributes;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global
{
	[Serializable]
	public class BuffViewDescription
	{
		[field: SerializeField]
		[field: TooltipIcon("Иконка. Рисуется на бафе на панели статуса и фигурирует в уведомлении при получении игроком бонуса", null)]
		public Sprite Sprite { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Краткое описание бафа. Пишется в уведомлении при получении игроком бонуса", null)]
		public LocalizedString Name { get; private set; }
	}
}
