using System;
using AK.Wwise;
using Core;
using Framework.Core.Identified;
using Game.Battle.Markers;
using Kefir.InspectorAttributes;
using Models.References.Access;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.AccessEntity
{
	[Serializable]
	public class AccessEntityViewDescription : IIdentified
	{
		[field: SerializeField]
		public IdentifiedProperty<AccessEntityDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public Switch WwiseSwitch { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Маркер прогресса взлома этого AccessEntity, показывается внутри здания во время взлома", null)]
		public Marker ProgressMarker { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Текст хинта получения доступа, {0} - количество предмета доступа в инвентаре игрока", null)]
		public Text<int>.ReadOnly GetAccessHint { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Иконка хинта получения доступа (как символ из UseHintViewDescription)", null)]
		public string GetAccessPictogram { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Текст в шкале прогресса ProlongedAction во время получения доступа (например \"Идёт установка джеммера...\")", null)]
		public LocalizedString GetAccessProlongedLabel { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Текст хинта сброса доступа", null)]
		public LocalizedString ResetAccessHint { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Иконка хинта сброса доступа (как символ из UseHintViewDescription)", null)]
		public string ResetAccessPictogram { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Текст в шкале прогресса ProlongedAction во время сброса доступа копом", null)]
		public LocalizedString ResetAccessProlongedLabel { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Текст хинта починки доступа", null)]
		public LocalizedString RepairAccessHint { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Иконка хинта починки доступа (как символ из UseHintViewDescription)", null)]
		public string RepairAccessPictogram { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Текст в шкале прогресса ProlongedAction во время починки доступа копом", null)]
		public LocalizedString RepairAccessProlongedLabel { get; private set; }
	}
}
