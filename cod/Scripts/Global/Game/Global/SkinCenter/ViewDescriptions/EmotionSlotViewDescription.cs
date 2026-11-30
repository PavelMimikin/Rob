using System;
using Core;
using Framework.Core.Identified;
using Models.References.Emotion;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.SkinCenter.ViewDescriptions
{
	[Serializable]
	public class EmotionSlotViewDescription : IIdentified
	{
		[field: SerializeField]
		public IdentifiedProperty<EmotionSlotDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public LocalizedString Name { get; private set; }
	}
}
