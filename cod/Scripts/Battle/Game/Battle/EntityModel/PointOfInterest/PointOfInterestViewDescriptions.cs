using AK.Wwise;
using Core;
using Kefir.InspectorAttributes;
using Models.References.PointOfInterest;
using UnityEngine;

namespace Game.Battle.EntityModel.PointOfInterest
{
	public class PointOfInterestViewDescriptions : ViewDescriptions<PointOfInterestDescription, PointOfInterestViewDescription>
	{
		[field: Header("Звуки по умолчанию")]
		[field: TooltipIcon("Получение урона в результате взаимодействия с точкой интереса.", null)]
		[field: SerializeField]
		public Event DamageHit { get; private set; }

		[field: TooltipIcon("Получение предмета с точкой интереса.", null)]
		[field: SerializeField]
		public Event GiveItem { get; private set; }

		[field: TooltipIcon("Начало использования точки интереса.", null)]
		[field: SerializeField]
		public Event UseStart { get; private set; }

		[field: TooltipIcon("Прерывание использования точки интереса.", null)]
		[field: SerializeField]
		public Event Interrupted { get; private set; }
	}
}
