using System;
using Core;
using Framework.Core.Identified;
using Models.References.Character;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle
{
	[Serializable]
	public class DeathReasonViewDescription : IIdentified
	{
		[field: SerializeField]
		public IdentifiedProperty<DeathReasonDescription> Identified { get; private set; }

		[field: SerializeField]
		public LocalizedString Description { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}
	}
}
