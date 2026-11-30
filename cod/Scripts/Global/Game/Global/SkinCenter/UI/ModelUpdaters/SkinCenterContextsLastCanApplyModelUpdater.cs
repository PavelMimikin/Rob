using Core.Updater;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.UI.SkinCenter;

namespace Game.Global.SkinCenter.UI.ModelUpdaters
{
	public class SkinCenterContextsLastCanApplyModelUpdater : IUpdater
	{
		private readonly SkinCenterDialogModel _dialogModel;

		private readonly SkinCenterSceneModel _skinCenterSceneModel;

		public SkinCenterContextsLastCanApplyModelUpdater(SkinCenterDialogModel dialogModel, SkinCenterSceneModel skinCenterSceneModel)
		{
		}

		public void Update()
		{
		}

		private void UpdateCanApply(ITemporaryIdentified temporaryEnumValue)
		{
		}
	}
}
