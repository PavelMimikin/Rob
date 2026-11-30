using System;
using Core;
using Framework.Core.Identified;
using Kefir.InspectorAttributes;
using Models.References;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.Tutorial
{
	[Serializable]
	public class TutorialStepViewDescription : IIdentified, ISerializationCallbackReceiver
	{
		[SerializeField]
		public LocalizedString QuestHint;

		[SerializeField]
		public Text[] SubQuestHints;

		[field: SerializeField]
		public IdentifiedProperty<TutorialStepDescription> Identified { get; private set; }

		[field: Space]
		[field: TooltipIcon("Отдельная локализация для отображения шага туториала на глобальной карте", null)]
		[field: SerializeField]
		public LocalizedString RealmQuestHint { get; private set; }

		[field: TooltipIcon("Подсвечивать маркер локации, на которую указывает шаг, на глобальной карте", null)]
		[field: SerializeField]
		public bool RealmMarkerHighlight { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		public int SubStepsCount { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
