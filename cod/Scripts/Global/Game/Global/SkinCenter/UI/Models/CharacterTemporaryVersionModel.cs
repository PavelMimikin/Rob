using Models.Models.CustomizationVersionModel;

namespace Game.Global.SkinCenter.UI.Models
{
	public class CharacterTemporaryVersionModel : ICustomizationVersionModel
	{
		public int Version { get; private set; }

		public void Inc()
		{
		}

		public void Clear()
		{
		}
	}
}
