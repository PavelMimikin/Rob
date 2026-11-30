using System;
using Core;
using Framework.Core.Identified;
using Game.Global.SkinCenter.ViewDescriptions.Character;
using Models.References.Cop;
using UnityEngine;

namespace Game.Global.SkinCenter.ViewDescriptions
{
	[Serializable]
	public class CharacterPoliceBodyViewDescription : IIdentified
	{
		[field: SerializeField]
		public IdentifiedProperty<CopCustomizeDescription> Identified { get; private set; }

		[field: SerializeField]
		public CharacterBodyViewDescription ManPoliceBody { get; private set; }

		[field: SerializeField]
		public CharacterMaskViewDescription ManPoliceMask { get; private set; }

		[field: SerializeField]
		public CharacterFBodyViewDescription WomanPoliceBody { get; private set; }

		[field: SerializeField]
		public CharacterFMaskViewDescription WomanPoliceMask { get; private set; }

		[field: SerializeField]
		public bool HasMask { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}
	}
}
