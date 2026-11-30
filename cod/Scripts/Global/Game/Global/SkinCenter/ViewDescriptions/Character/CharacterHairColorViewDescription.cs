using System;
using Core;
using Framework.Core.Identified;
using Game.Global.SkinCenter.ViewDescriptions.Base;
using Models.References.Character.Customizer;
using UnityEngine;

namespace Game.Global.SkinCenter.ViewDescriptions.Character
{
	[Serializable]
	public class CharacterHairColorViewDescription : ISkinCenterCellColorViewDescription, IIdentified
	{
		[field: SerializeField]
		public IdentifiedProperty<CharacterHairColorDescription> Identified { get; private set; }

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

		[field: SerializeField]
		public Color SecondColor { get; private set; }

		[field: SerializeField]
		public Color ColorHighlighted { get; private set; }

		[field: SerializeField]
		public Color SecondColorHighlighted { get; private set; }
	}
}
