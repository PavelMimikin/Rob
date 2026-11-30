using System;
using System.Collections.Generic;
using Core;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.UI.SkinCenter;
using Models.Utils.Collections;
using UnityEngine;

namespace Game.Global.SkinCenter.ViewDescriptions
{
	public class SkinCenterCellSizesViewDescription : ScriptableObject, ISerializationCallbackReceiver
	{
		[Serializable]
		private class WeaponCellSizesPair
		{
			[field: SerializeField]
			public SkinCenterWeaponType Type { get; private set; }

			[field: SerializeField]
			public Vector2 CellSize { get; private set; }
		}

		[Serializable]
		public class CellDescriptionPair
		{
			[field: SerializeField]
			public IdentifiedProperty<CharacterTabDescription> Type { get; private set; }

			[field: SerializeField]
			public CellDescription CellDescription { get; private set; }
		}

		[Serializable]
		public class CellDescription
		{
			[field: SerializeField]
			public Vector2 ImageSizeDelta { get; private set; }

			[field: SerializeField]
			public Vector2 ImagePivot { get; private set; }

			[field: SerializeField]
			public Vector2 ImageAnchoredPosition { get; private set; }
		}

		private readonly Dictionary<SkinCenterWeaponType, Vector2> _weaponCellSizes;

		private readonly Dictionary<SkinCenterWeaponType, Vector2> _weaponNavigationCellSizes;

		[Header("Cell Descriptions")]
		[SerializeField]
		private List<CellDescriptionPair> _cellSizes;

		[Header("Navigation Cell Descriptions")]
		[SerializeField]
		private List<CellDescriptionPair> _navigationCellSizes;

		private readonly Dictionary<CharacterTabDescription, CellDescription> _characterCell;

		private readonly Dictionary<CharacterTabDescription, CellDescription> _navigationCharacterCell;

		[field: Header("Cell Sizes")]
		[field: SerializeField]
		public Vector2 CharacterCellSize { get; private set; }

		[field: SerializeField]
		public Vector2 VehicleCellSize { get; private set; }

		[field: SerializeField]
		private List<WeaponCellSizesPair> WeaponCellSize { get; set; }

		[field: SerializeField]
		public Vector2 CharacterNavigationCellSize { get; private set; }

		[field: SerializeField]
		public Vector2 VehicleNavigationCellSize { get; private set; }

		[field: SerializeField]
		private List<WeaponCellSizesPair> WeaponNavigationCellSize { get; set; }

		public ReadOnlyDictionaryNonAlloc<SkinCenterWeaponType, Vector2> WeaponCellSizes { get; private set; }

		public ReadOnlyDictionaryNonAlloc<SkinCenterWeaponType, Vector2> WeaponNavigationCellSizes { get; private set; }

		[field: SerializeField]
		public CellDescription EmotionsCell { get; private set; }

		[field: SerializeField]
		public CellDescription CarCell { get; private set; }

		[field: SerializeField]
		public CellDescription HelicopterCell { get; private set; }

		[field: SerializeField]
		public CellDescription WeaponCell { get; private set; }

		[field: SerializeField]
		public CellDescription WeaponHandgunCell { get; private set; }

		[field: SerializeField]
		public CellDescription CryptoCoinsCell { get; private set; }

		[field: SerializeField]
		public CellDescription EmotionsNavigationCell { get; private set; }

		[field: SerializeField]
		public CellDescription CarNavigationCell { get; private set; }

		[field: SerializeField]
		public CellDescription HelicopterNavigationCell { get; private set; }

		[field: SerializeField]
		public CellDescription WeaponNavigationCell { get; private set; }

		[field: SerializeField]
		public CellDescription WeaponNavigationHandgunCell { get; private set; }

		public ReadOnlyDictionaryNonAlloc<CharacterTabDescription, CellDescription> CellSizes { get; private set; }

		public ReadOnlyDictionaryNonAlloc<CharacterTabDescription, CellDescription> NavigationCellSizes { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
