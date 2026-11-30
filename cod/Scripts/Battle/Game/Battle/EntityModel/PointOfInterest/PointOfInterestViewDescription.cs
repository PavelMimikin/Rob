using System;
using AK.Wwise;
using Core;
using Framework.Core.Identified;
using Kefir.InspectorAttributes;
using Models.References.PointOfInterest;
using UnityEngine;

namespace Game.Battle.EntityModel.PointOfInterest
{
	[Serializable]
	public class PointOfInterestViewDescription : IIdentified
	{
		[field: SerializeField]
		public IdentifiedProperty<PointOfInterestDescription> Identified { get; private set; }

		[field: TooltipIcon("Получение урона в результате взаимодействия с точкой интереса.", null)]
		[field: SerializeField]
		public Event DamageHit { get; private set; }

		[field: TooltipIcon("Получение предмета с точкой интереса.", null)]
		[field: SerializeField]
		public Event GiveItem { get; private set; }

		[field: TooltipIcon("Начало использования точки интереса.", null)]
		[field: SerializeField]
		public Event OverrideUseStart { get; private set; }

		[field: TooltipIcon("Прерывание использования точки интереса.", null)]
		[field: SerializeField]
		public Event OverrideInterrupted { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}
	}
}
