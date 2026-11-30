using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Common;
using Game.Global.UI.SkinCenter;
using UnityEngine;

namespace Game.Global.SkinCenter.Scene
{
	public class SkinCenterSceneUpdater : IUpdater
	{
		private readonly List<IUpdater> _modelUpdaters;

		private readonly List<IUpdater> _updaters;

		public SkinCenterSceneUpdater(SkinCenterDialogModel dialogModel, SkinCenterSceneView skinCenterView, GameObject soundEmitter, GlobalScreenContent globalScreenContent, IRegisterDisposable registerDisposable, GlobalModel globalModel)
		{
		}

		public void Update()
		{
		}
	}
}
