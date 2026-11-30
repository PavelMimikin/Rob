using System;
using Core;
using Framework.Core.Identified;
using Game.Global.SkinCenter.ViewDescriptions.Base;
using Models.References.Character.Customizer;
using UnityEngine;

namespace Game.Global.SkinCenter.ViewDescriptions.Character
{
	[Serializable]
	public class CharacterFMakeupEyesColorViewDescription : ISkinCenterCellColorViewDescription, IIdentified
	{
		[field: SerializeField]
		public IdentifiedProperty<CharacterFMakeupEyeColorDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public Color IconColor { get; private set; }

		[field: SerializeField]
		public Color Color { get; private set; }
	}
}
