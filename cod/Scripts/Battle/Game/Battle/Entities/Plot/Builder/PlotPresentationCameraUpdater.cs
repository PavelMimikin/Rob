using System;
using Cinemachine;
using Core.Updater;
using Game.Battle.PopUpPresentationDialog;
using UnityEngine;

namespace Game.Battle.Entities.Plot.Builder
{
	public class PlotPresentationCameraUpdater : IUpdater
	{
		private readonly PopUpPresentationDialogModel _dialogModel;

		private readonly int _entityId;

		private readonly IDisposable _switchPresentedObjectLayer;

		private readonly GameObject _presentationCamera;

		private bool _isActive;

		public PlotPresentationCameraUpdater(PopUpPresentationDialogModel dialogModel, int entityId, CinemachineVirtualCamera presentationCamera, IDisposable switchPresentedObjectLayer = null)
		{
		}

		public void Update()
		{
		}
	}
}
