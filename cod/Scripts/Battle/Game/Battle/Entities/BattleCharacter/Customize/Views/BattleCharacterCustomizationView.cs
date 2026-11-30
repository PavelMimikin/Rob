using System;
using System.Collections.Generic;
using Game.Global.SkinCenter.Customization.Views;
using UnityEngine;
using Utils.LightProbesManager;

namespace Game.Battle.Entities.BattleCharacter.Customize.Views
{
	public class BattleCharacterCustomizationView : MonoBehaviour, ISharedMaterialsProvider
	{
		[SerializeField]
		private CharacterCustomizationView _view;

		event Action ISharedMaterialsProvider.MaterialsUpdated
		{
			add
			{
			}
			remove
			{
			}
		}

		public void GetRenderers()
		{
		}

		List<Material> ISharedMaterialsProvider.GetMaterials()
		{
			return null;
		}
	}
}
