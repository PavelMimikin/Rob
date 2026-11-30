using Content.ContentWrappers;
using Framework.Core.Identified;
using Models.References.Character.Customizer;
using Models.References.Inventory;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.SkinCenter.ViewDescriptions.Base
{
	public interface ISkinCenterCellViewDescription : IIdentified
	{
		bool Empty { get; }

		RarityItem Rare { get; }

		LocalizedString Name { get; }

		LoadedContent<Sprite> GetIconBySexData(CharacterSexDescription sexData);

		bool CanInteractWithSkin();
	}
}
