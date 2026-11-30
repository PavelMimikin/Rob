using System;
using Content;
using Core;
using Framework.Core.Identified;
using Game.Global.Prison;
using Game.Global.SkinCenter.ViewDescriptions.Base;
using Game.Global.UI.SkinCenter;
using Models.References.Character.Customizer;
using Models.Utils.Collections;
using UnityEngine;

namespace Game.Global.SkinCenter.ViewDescriptions.Character
{
	public class CustomizerViewDescription : ScriptableObject
	{
		private ReadOnlyDictionaryNonAlloc<CharacterTabDescription, ReadOnlyDictionaryNonAlloc<string, ISkinCenterCellViewDescription>> _cells;

		private ReadOnlyDictionaryNonAlloc<CharacterTabDescription, ISkinCenterCellViewDescription> _emptyCells;

		private ReadOnlyDictionaryNonAlloc<CharacterColorTabDescription, ReadOnlyDictionaryNonAlloc<string, ISkinCenterCellColorViewDescription>> _colorCells;

		[NonSerialized]
		private bool _inited;

		[NonSerialized]
		private CharacterHairViewDescription _baldHairViewDescription;

		[NonSerialized]
		private CharacterFHairViewDescription _baldFHairViewDescription;

		[field: SerializeField]
		public CharacterBeardsViewDescription BeardsViewDescription { get; private set; }

		[field: SerializeField]
		public CharacterBodiesViewDescription BodiesViewDescription { get; private set; }

		[field: SerializeField]
		public CharacterHairsViewDescription HairsViewDescription { get; private set; }

		[field: SerializeField]
		public CharacterHeadsViewDescription HeadsViewDescription { get; private set; }

		[field: SerializeField]
		public CharacterBagsViewDescription BagsViewDescription { get; private set; }

		[field: SerializeField]
		public CharacterMasksViewDescription MasksViewDescription { get; private set; }

		[field: SerializeField]
		public CharacterFMasksViewDescription FMasksViewDescription { get; private set; }

		[field: SerializeField]
		public CharacterHairColorsViewDescription HairColorsViewDescription { get; private set; }

		[field: SerializeField]
		public CharacterEyesColorsViewDescription EyesColorsViewDescription { get; private set; }

		[field: SerializeField]
		public CharacterMarksViewDescription MarksViewDescription { get; private set; }

		[field: SerializeField]
		public CharacterKeychainsViewDescription KeychainsViewDescription { get; private set; }

		[field: SerializeField]
		public CharacterTattooGradeViewDescriptions TattooGradeViewDescriptions { get; private set; }

		[field: SerializeField]
		public CharacterTattooViewDescriptions TattooViewDescriptions { get; private set; }

		[field: SerializeField]
		public CharacterFTattooViewDescriptions FTattooViewDescriptions { get; private set; }

		[field: SerializeField]
		public CharacterFBodiesViewDescription FBodiesViewDescription { get; private set; }

		[field: SerializeField]
		public CharacterFHairsViewDescription FHairsViewDescription { get; private set; }

		[field: SerializeField]
		public CharacterFHeadsViewDescription FHeadsViewDescription { get; private set; }

		[field: SerializeField]
		public IdentifiedProperty<CharacterHairDescription> BaldHair { get; private set; }

		[field: SerializeField]
		public IdentifiedProperty<CharacterFHairDescription> BaldFHair { get; private set; }

		[field: SerializeField]
		public CharacterPoliceBodiesViewDescription CopViewDescriptions { get; private set; }

		[field: SerializeField]
		public CharacterViewDescription PrisonerViewDescriptions { get; private set; }

		[field: SerializeField]
		public CharacterViewDescription NakedViewDescriptions { get; private set; }

		[field: SerializeField]
		public CharacterFMakeupsViewDescription FMakeupsViewDescription { get; private set; }

		[field: SerializeField]
		public CharacterFMakeupEyesColorsViewDescription FMakeupEyesColorsViewDescription { get; private set; }

		[field: SerializeField]
		public CharacterFMakeupLipsColorsViewDescription FMakeupLipsColorsViewDescription { get; private set; }

		[field: SerializeField]
		public CharacterFMarksViewDescription FMarksViewDescription { get; private set; }

		[field: SerializeField]
		public CharacterFMakeupViewDescription NoMakeup { get; private set; }

		[field: SerializeField]
		public Sprite SetEmptyIcon { get; private set; }

		[field: SerializeField]
		public SpriteAtlasContent CarsSpriteAtlasGroup { get; private set; }

		[field: SerializeField]
		public SpriteAtlasContent BagsSpriteAtlasGroup { get; private set; }

		[field: SerializeField]
		public SpriteAtlasContent FBagsSpriteAtlasGroup { get; private set; }

		[field: SerializeField]
		public SpriteAtlasContent BeardsSpriteAtlasGroup { get; private set; }

		[field: SerializeField]
		public SpriteAtlasContent BodiesSpriteAtlasGroup { get; private set; }

		[field: SerializeField]
		public SpriteAtlasContent FBodiesSpriteAtlasGroup { get; private set; }

		[field: SerializeField]
		public SpriteAtlasContent HeadsSpriteAtlasGroup { get; private set; }

		[field: SerializeField]
		public SpriteAtlasContent FHeadsSpriteAtlasGroup { get; private set; }

		[field: SerializeField]
		public SpriteAtlasContent HairsSpriteAtlasGroup { get; private set; }

		[field: SerializeField]
		public SpriteAtlasContent FHairsSpriteAtlasGroup { get; private set; }

		[field: SerializeField]
		public SpriteAtlasContent FMakeupsSpriteAtlasGroup { get; private set; }

		[field: SerializeField]
		public SpriteAtlasContent MarksSpriteAtlasGroup { get; private set; }

		[field: SerializeField]
		public SpriteAtlasContent FMarksSpriteAtlasGroup { get; private set; }

		[field: SerializeField]
		public SpriteAtlasContent MasksSpriteAtlasGroup { get; private set; }

		[field: SerializeField]
		public SpriteAtlasContent FMasksSpriteAtlasGroup { get; private set; }

		[field: SerializeField]
		public SpriteAtlasContent KeychainsSpriteAtlasGroup { get; private set; }

		[field: SerializeField]
		public SpriteAtlasContent WeaponsSpriteAtlasGroup { get; private set; }

		[field: SerializeField]
		public SpriteAtlasContent TattooSpriteAtlasGroup { get; private set; }

		public CharacterHairViewDescription BaldHairViewDescription
		{
			get
			{
				return null;
			}
		}

		public CharacterFHairViewDescription BaldFHairViewDescription
		{
			get
			{
				return null;
			}
		}

		public ReadOnlyDictionaryNonAlloc<string, ISkinCenterCellViewDescription> GetCells(CharacterTabDescription type)
		{
			return null;
		}

		public ISkinCenterCellViewDescription GetEmptyCell(CharacterTabDescription type)
		{
			return null;
		}

		public ReadOnlyDictionaryNonAlloc<string, ISkinCenterCellColorViewDescription> GetColorCells(CharacterColorTabDescription type)
		{
			return null;
		}

		private void TryInit()
		{
		}

		private ReadOnlyDictionaryNonAlloc<string, ISkinCenterCellViewDescription> GetReadonlyDictionary<TKey, TValue>(SkinCenterCellViewDescriptions<TKey, TValue> viewDescriptions) where TKey : IIdentified where TValue : ISkinCenterCellViewDescription
		{
			return null;
		}

		private ReadOnlyDictionaryNonAlloc<string, ISkinCenterCellColorViewDescription> GetReadonlyDictionary<TKey, TValue>(ViewDescriptions<TKey, TValue> viewDescriptions) where TKey : IIdentified where TValue : ISkinCenterCellColorViewDescription
		{
			return null;
		}
	}
}
