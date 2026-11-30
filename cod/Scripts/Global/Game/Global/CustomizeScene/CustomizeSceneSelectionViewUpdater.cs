using Core.Updater;
using Models.Models.CustomizationModel;
using UnityEngine;

namespace Game.Global.CustomizeScene
{
	public class CustomizeSceneSelectionViewUpdater : IUpdater
	{
		private readonly ISexModel _sexModel;

		private readonly GameObject _selectMale;

		private readonly GameObject _selectFemale;

		private bool _isMaleSelected;

		public CustomizeSceneSelectionViewUpdater(ISexModel sexModel, GameObject selectMale, GameObject selectFemale)
		{
		}

		public void Update()
		{
		}
	}
}
