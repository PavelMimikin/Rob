using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Global.SkinCenter.Customization.Models;
using LODGroupQuality;
using UnityEngine;
using UnityEngine.Rendering;
using Utils.LightProbesManager;

namespace Game.Global.SkinCenter.Customization.Views
{
	public class CharacterCustomizationView : MonoBehaviour, ISharedRendererProvider
	{
		[Serializable]
		private class KeychainCharacterView
		{
			[field: SerializeField]
			public LODGroup LODGroup { get; private set; }

			[field: SerializeField]
			public MeshRenderer[] Keychains { get; private set; }

			[field: SerializeField]
			public MeshRenderer[] KeychainRingRenderer { get; private set; }

			[field: SerializeField]
			public MeshRenderer[] KeychainChainRenderer { get; private set; }

			[field: SerializeField]
			public MeshFilter[] KeychainFilters { get; private set; }

			[field: SerializeField]
			public MeshFilter[] KeychainRings { get; private set; }

			[field: SerializeField]
			public MeshFilter[] KeychainChains { get; private set; }
		}

		[Serializable]
		private class LodCharacterView
		{
			[SerializeField]
			private MeshRenderer _beard;

			[SerializeField]
			private MeshFilter _beardFilter;

			[SerializeField]
			private SkinnedMeshRenderer _beardSkinned;

			[SerializeField]
			private SkinnedMeshRenderer _brows;

			[SerializeField]
			private SkinnedMeshRenderer _eyelashes;

			[field: SerializeField]
			public SkinnedMeshRenderer Body { get; private set; }

			[field: SerializeField]
			public MeshRenderer Hair { get; private set; }

			[field: SerializeField]
			public MeshFilter HairFilter { get; private set; }

			[field: SerializeField]
			public SkinnedMeshRenderer Bald { get; private set; }

			[field: SerializeField]
			public MeshRenderer BaldRenderer { get; private set; }

			[field: SerializeField]
			public MeshFilter BaldFilter { get; private set; }

			[field: SerializeField]
			public SkinnedMeshRenderer Bristle { get; private set; }

			[field: SerializeField]
			public MeshRenderer BristleRenderer { get; private set; }

			[field: SerializeField]
			public MeshFilter BristleFilter { get; private set; }

			[field: SerializeField]
			public SkinnedMeshRenderer Head { get; private set; }

			[field: SerializeField]
			public SkinnedMeshRenderer BagStrap { get; private set; }

			[field: SerializeField]
			public MeshRenderer Bag { get; private set; }

			[field: SerializeField]
			public MeshFilter BagFilter { get; private set; }

			[field: SerializeField]
			public MeshRenderer Mask { get; private set; }

			[field: SerializeField]
			public MeshFilter MaskFilter { get; private set; }

			[field: SerializeField]
			public MeshRenderer[] BagCharmRings { get; private set; }

			[field: SerializeField]
			public MeshRenderer[] BagCharmChainFirstBones { get; private set; }

			[field: SerializeField]
			public MeshRenderer[] BagCharmSecondBones { get; private set; }

			public bool TryGetBeard(out MeshRenderer beard, out MeshFilter beardFilter)
			{
				beard = null;
				beardFilter = null;
				return false;
			}

			public bool TryGetBeardSkinned(out SkinnedMeshRenderer beardSkinned)
			{
				beardSkinned = null;
				return false;
			}

			public bool TryGetBrows(out SkinnedMeshRenderer brows)
			{
				brows = null;
				return false;
			}

			public bool TryGetEyelashes(out SkinnedMeshRenderer eyelashes)
			{
				eyelashes = null;
				return false;
			}

			public void GetShadowCastRenderers(List<Renderer> renderers)
			{
			}

			public void GetNotShadowCastRenderers(List<Renderer> renderers)
			{
			}
		}

		public enum MaskTransparentMaterialMode
		{
			Ordinal = 0,
			RenderQueue2998 = 1
		}

		[SerializeField]
		private LodCharacterView[] _lods;

		[SerializeField]
		private KeychainCharacterView _keychain;

		[SerializeField]
		private FaceRigControlView _faceRigControlView;

		[SerializeField]
		private BagStrapRigControlView _bagStrapRigControlView;

		[SerializeField]
		private Transform _bagPlaceholder;

		[SerializeField]
		private Transform _keychainPlaceholder;

		[SerializeField]
		private Transform _maskPlaceholder;

		[SerializeField]
		private bool _debugIsMan;

		[Header("Material special rules")]
		[SerializeField]
		private MaskTransparentMaterialMode _maskTransparentMaterialMode;

		[Header("Optional")]
		[SerializeField]
		private LODGroup _lodGroup;

		private static List<Renderer> _renderers;

		private static List<Material> _emptyMaterials;

		private Material _bagMaterialInstance;

		private Material _strapMaterialInstance;

		private Material _browsMaterialInstance;

		private Material[] _beardMaterialInstances;

		private Material[] _bodyMaterialInstances;

		private Material[] _hairMaterialInstances;

		private Material _baldMaterialInstance;

		private Material _bristleMaterialInstance;

		private Material _headMaterialInstance;

		private Material[] _keychainMaterialInstances;

		private Material[] _maskMaterialInstances;

		private Material _keychainRingMaterialInstances;

		private Material _keychainChainMaterialInstances;

		private CustomizationColorModel _customizationColorModel;

		private CharacterCustomizationViewModel _model;

		private float _bodyWaterSoakingLevel;

		private float _headWaterSoakingLevel;

		private float _bodyDirtyingLevel;

		private float _constrictionProgress;

		private Vector3 _constrictionPosition;

		private Vector3 _constrictionNormal;

		private bool _boundsCombined;

		private int[] _fallbackIndices;

		private Material _lastBaldMaterial;

		private Material _lastBristleMaterial;

		private Material[] _lastBeardMaterials;

		private Material[] _lastBodyMaterials;

		private Material[] _lastHairMaterials;

		private Material _lastHeadMaterial;

		private Material _lastBrowsMaterial;

		private Material _lastBagMaterial;

		private Material _lastStrapMaterial;

		private Material[] _lastMaskMaterials;

		private Material[] _lastKeychainMaterials;

		private Material _lastKeychainChainMaterial;

		private Material _lastKeychainRingMaterial;

		private MaterialSettings.CharacterMaterialTuner _characterMaterialTuner;

		public bool IsCustomized { get; private set; }

		private MaterialSettings.CharacterMaterialTuner Tuner
		{
			get
			{
				return null;
			}
		}

		public event Action OnCustomize
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action OnDecustomize
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public void Customize(CharacterCustomizationViewModel characterCustomizationViewModel, CustomizationColorModel customizationColorModel)
		{
		}

		public void Decustomize()
		{
		}

		private void DestroyInstanceAndNullifyReference(MaterialStrategy materialStrategy, ref Material instance, ref Material reference)
		{
		}

		private void DestroyInstanceAndNullifyReference(MaterialStrategy materialStrategy, ref Material[] instances, ref Material[] references)
		{
		}

		public void GetRenderers(List<Renderer> renderers)
		{
		}

		public List<Renderer> GetRenderers()
		{
			return null;
		}

		public void GetShadowCastRenderers(List<Renderer> renderers)
		{
		}

		public void GetNotShadowCastRenderers(List<Renderer> renderers)
		{
		}

		public void ChangeLightProbesMode(LightProbeUsage lightProbeUsage)
		{
		}

		public void GetMaterials(List<Material> materials)
		{
		}

		public void SetToMaterials(Action<Material> action)
		{
		}

		public void UpdateConstrict(Vector3 constrictionPosition, Vector3 constrictionNormal, float constrictionProgress, bool force)
		{
		}

		private void SetConstrictionFloat(int propertyId, float value)
		{
		}

		private void SetConstrictionVector(int propertyId, Vector3 value)
		{
		}

		private void UpdateBeard(ReadOnlySpan<int> lodIndices)
		{
		}

		private void UpdateBody(ReadOnlySpan<int> lodIndices)
		{
		}

		private void UpdateHair(ReadOnlySpan<int> lodIndices)
		{
		}

		private void UpdateHead(ReadOnlySpan<int> lodIndices)
		{
		}

		private void UpdateBag(ReadOnlySpan<int> lodIndices)
		{
		}

		private void UpdateMask(ReadOnlySpan<int> lodIndices)
		{
		}

		private void UpdateSkinMaterial(MaterialStrategy strategy, ref Material material, ref Material lastOriginalMaterial, Material originalMaterial, Texture2D tattooTexture, int tattooGrade)
		{
		}

		private static void UpdateMaterial(MaterialStrategy strategy, ref Material material, ref Material lastOriginalMaterial, Material originalMaterial)
		{
		}

		private void UpdateHairMaterial(ref Material material, ref Material lastOriginalMaterial, Material originalMaterial)
		{
		}

		private void UpdateBeardMaterial(ref Material material, ref Material lastOriginalMaterial, Material originalMaterial)
		{
		}

		private void UpdateHeadMaterial(Material material, Texture makeupTexture, Texture markTexture, Texture markNormalMap, Texture marksMaskMap)
		{
		}

		private void UpdateBrowsMaterial(ref Material material, ref Material lastOriginalMaterial, Material originalMaterial)
		{
		}

		private void UpdateKeychain()
		{
		}

		private void UpdateMesh(MeshFilter[] mesh, Mesh[] originalMesh)
		{
		}

		public void SetSoakingLevel(float bodyWaterSoakingLevel, float headWaterSoakingLevel)
		{
		}

		public void SetDirtyingLevel(float dirtyingLevel)
		{
		}

		private void UpdateSkinnedMeshBounds()
		{
		}

		private void EncapsulateBounds(ref Bounds combinedBoundsWorld, SkinnedMeshRenderer skinnedMeshRenderer)
		{
		}

		private void SetLocalBounds(Bounds combinedBoundsWorld, SkinnedMeshRenderer skinnedMeshRenderer)
		{
		}

		private void OnDestroy()
		{
		}

		private ReadOnlySpan<int> MapIndices()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnlySpan<int>);
		}
	}
}
