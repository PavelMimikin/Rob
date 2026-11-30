using Core.Updater;
using Game.Global.SkinCenter.Customization.Models;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.SkinCenter.ViewDescriptions.Character;
using Game.Global.UI.SkinCenter;
using Models.References.Character.Customizer;
using UnityEngine;

namespace Game.Global.SkinCenter.Scene
{
	public class SkinCenterHeadOffsetUpdater : IUpdater
	{
		private readonly SkinCenterDialogModel _dialogModel;

		private readonly SkinCenterSceneModel _skinCenterSceneModel;

		private readonly CharacterTemporaryModel _customizationModel;

		private readonly ISkinLoadingModel _loadingModel;

		private readonly SkinCenterHeadRotationView _headRotationView;

		private readonly CharacterSexDescription _targetSex;

		private readonly CharacterHeadsViewDescription _maleHeadsViewDescription;

		private readonly CharacterFHeadsViewDescription _femaleHeadsViewDescription;

		private bool _shouldAnimate;

		private bool _isAnimating;

		private float _animationTime;

		private string _targetHeadId;

		private Quaternion _startNeckRotationOffset;

		private Quaternion _startHeadRotationOffset;

		private Vector3 _startEyesLookAtOffset;

		private Vector3 _startEyelidsLookAtOffset;

		private Quaternion _targetNeckRotationOffset;

		private Quaternion _targetHeadRotationOffset;

		private Vector3 _targetEyesLookAtOffset;

		private Vector3 _targetEyelidsLookAtOffset;

		public SkinCenterHeadOffsetUpdater(SkinCenterDialogModel dialogModel, SkinCenterCharacterView characterView, CharacterSexDescription targetSex, CustomizerViewDescription customizerViewDescription)
		{
		}

		public void Update()
		{
		}

		private bool IsInCharacterTab()
		{
			return false;
		}

		private bool IsInCharacterTab(SkinCenterTab tab)
		{
			return false;
		}

		private bool TryUpdateTargetHeadId()
		{
			return false;
		}

		private void ResetStartValues()
		{
		}

		private void ResetTargetValues()
		{
		}

		private void UpdateTargetValuesFromTargetHead()
		{
		}
	}
}
