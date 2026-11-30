using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Global.BattlePass;
using Game.Global.SkinCenter.ViewDescriptions;
using Game.Global.UI.SkinCenter;
using UnityEngine;

namespace Game.Global.SkinCenter.Scene
{
	public class SkinCenterPackPreviewGradientViewUpdater : IUpdater
	{
		private static readonly int _leftColorProperty;

		private static readonly int _leftAreaProperty;

		private static readonly int _leftPositionProperty;

		private static readonly int _rightColorProperty;

		private static readonly int _rightAreaProperty;

		private static readonly int _rightPositionProperty;

		private static readonly int _surface;

		private static readonly int _blend;

		private static readonly int _castShadows;

		private static readonly int _cull;

		private static readonly int _dstBlend;

		private static readonly int _dstBlendAlpha;

		private static readonly int _srcBlend;

		private static readonly int _srcBlendAlpha;

		private static readonly int _zTest;

		private static readonly int _zWrite;

		private static readonly int _zWriteControl;

		private readonly SkinCenterDialogModel _dialogModel;

		private readonly SkinCenterShopPacksViewDescriptions _viewDescriptions;

		private readonly BattlePassViewDescriptions _battlePassViewDescriptions;

		private readonly MeshRenderer[] _geoRenderers;

		private readonly Material _gradientMaterial;

		private readonly List<Material> _materialsBuffer;

		private SkinCenterShopPacksViewDescription.GradientData _currentGradient;

		private bool _isGradientApplied;

		public SkinCenterPackPreviewGradientViewUpdater(SkinCenterDialogModel dialogModel, SkinCenterSceneView skinCenterView, SkinCenterShopPacksViewDescriptions viewDescriptions, BattlePassViewDescriptions battlePassViewDescriptions, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private SkinCenterShopPacksViewDescription.GradientData GetGradient()
		{
			return null;
		}

		private void SetGradient(SkinCenterShopPacksViewDescription.GradientData gradient)
		{
		}

		private void AddGradientMaterial()
		{
		}

		private void RemoveGradientMaterial()
		{
		}
	}
}
