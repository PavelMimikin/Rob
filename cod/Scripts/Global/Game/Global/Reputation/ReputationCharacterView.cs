using System.Collections.Generic;
using Game.Global.Dithering;
using Game.Global.SkinCenter.CharacterShadow;
using Game.Global.SkinCenter.Customization.Views;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Global.Reputation
{
	public class ReputationCharacterView : MonoBehaviour, IDitheringView, ICustomizationCharacterView
	{
		[SerializeField]
		private uint _defaultLayer;

		[SerializeField]
		private uint _lightLayer;

		private bool _ditheringEnabled;

		private float? _ditheringAlpha;

		private List<Renderer> _shadowCastRenderers;

		private List<Renderer> _notShadowCastRenderers;

		[field: SerializeField]
		public CharacterCustomizationView Character { get; private set; }

		[field: SerializeField]
		public ReputationRotationView RotateView { get; private set; }

		[field: SerializeField]
		public CustomizeCharacterAnimationView Animator { get; private set; }

		[field: SerializeField]
		public Transform WeaponParent { get; private set; }

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnCustomize()
		{
		}

		private void OnDecustomize()
		{
		}

		private void SetDithering()
		{
		}

		public void EnableDitheringWithAlpha(float alpha)
		{
		}

		public void DisableDithering()
		{
		}

		public void InvalidateAlpha()
		{
		}

		private void SetDitheringAlpha(Material material)
		{
		}

		private void EnableDitheringWithAlpha(Material material)
		{
		}

		private void DisableDithering(Material material)
		{
		}

		private void DisableLightProbesBufferUsed(Material material)
		{
		}

		public void UpdateShadows(ShadowCastingMode shadowCastingMode)
		{
		}

		public void SetRendererActiveStates(bool isActive, bool isLight)
		{
		}

		private void InitializeRenderers()
		{
		}
	}
}
