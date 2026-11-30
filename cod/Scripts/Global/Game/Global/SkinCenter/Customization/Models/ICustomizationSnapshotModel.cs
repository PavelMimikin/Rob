using System.Collections.Generic;
using Content.ContentWrappers;
using Models.Models.CustomizationModel;

namespace Game.Global.SkinCenter.Customization.Models
{
	public interface ICustomizationSnapshotModel
	{
		void Set(ICustomizationModel customizationModel, int version, CharacterCustomizationModel characterCustomizationModel);

		bool IsEquals(int version, CharacterCustomizationModel characterCustomizationModel);

		IEnumerable<ILoadedContent> GetContentToLoad();
	}
}
