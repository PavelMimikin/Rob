using Core.Updater;
using Game.Global.PlayerPrefsFile;
using Game.Global.SkinCenter.UI.Views;
using Game.Global.UI;

namespace Game.Global.SkinCenter.UI.ViewUpdaters
{
	public class SkinCenterNewlyUnlockedSkinsOnNavigationBarUpdater : IUpdater
	{
		private readonly UnlockedSkinsPrefsModel _unlockedSkinsPrefsModel;

		private readonly NewContentIndicatorView _characterWithEmotions;

		private readonly NewContentIndicatorView _vehicles;

		private readonly NewContentIndicatorView _weaponSkins;

		private int _wasCharacters;

		private int _wasVehicles;

		private int _wasWeapons;

		public SkinCenterNewlyUnlockedSkinsOnNavigationBarUpdater(SkinCenterDialogView view, UnlockedSkinsPrefsModel unlockedSkinsPrefsModel)
		{
		}

		public void Update()
		{
		}

		private void ResolveIndicator(int count, ref int wasCount, NewContentIndicatorView indicator)
		{
		}
	}
}
