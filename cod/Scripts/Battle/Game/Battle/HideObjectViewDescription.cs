using System;
using AK.Wwise;
using Core;
using Framework.Core.Identified;
using Models.References.HideObject;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle
{
	[Serializable]
	public class HideObjectViewDescription : IIdentified
	{
		[field: SerializeField]
		public IdentifiedProperty<HideObjectDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public Event HideEvent { get; private set; }

		[field: SerializeField]
		public Event HideClapEvent { get; private set; }

		[field: SerializeField]
		public Event SearchEvent { get; private set; }

		[field: SerializeField]
		public LocalizedString Name { get; private set; }

		[field: SerializeField]
		public float CharacterNicknameOffset { get; private set; }
	}
}
