using System;
using Core;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.Builder
{
	[Serializable]
	public class BuilderSlotViewDescription
	{
		[field: SerializeField]
		public EnumViewDescriptionsProperty<BuilderGroupEnumViewDescriptions> Group { get; private set; }

		[field: SerializeField]
		public Sprite Sprite { get; private set; }

		[field: SerializeField]
		public LocalizedString MiniTooltipTitle { get; private set; }
	}
}
