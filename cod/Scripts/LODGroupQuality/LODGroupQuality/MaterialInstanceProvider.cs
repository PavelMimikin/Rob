using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace LODGroupQuality
{
	[DefaultExecutionOrder(-10)]
	public class MaterialInstanceProvider : MonoBehaviour
	{
		[Serializable]
		public class RendererInstanceGroup
		{
			[field: SerializeField]
			public List<Renderer> Renderers { get; private set; }
		}

		public struct MaterialIndex : IEquatable<MaterialIndex>
		{
			public Renderer Renderer;

			public int InRendererIndex;

			public bool Equals(MaterialIndex other)
			{
				return false;
			}

			public override bool Equals(object obj)
			{
				return false;
			}

			public override int GetHashCode()
			{
				return 0;
			}
		}

		internal struct MaterialValue
		{
			public Material Original;

			public Material Instance;

			public static implicit operator ValueTuple<Material, Material>(MaterialValue mv)
			{
				return default(ValueTuple<Material, Material>);
			}

			public static implicit operator MaterialValue(ValueTuple<Material, Material> t)
			{
				return default(MaterialValue);
			}

			public void Deconstruct(out Material original, out Material instance)
			{
				original = null;
				instance = null;
			}
		}

		[IsReadOnly]
		private struct MaterialInstanceKey : IEquatable<MaterialInstanceKey>
		{
			private readonly Material _material;

			private readonly int _groupIndex;

			public MaterialInstanceKey(Material material, int groupIndex)
			{
				_material = null;
				_groupIndex = 0;
			}

			public bool Equals(MaterialInstanceKey other)
			{
				return false;
			}

			public override bool Equals(object obj)
			{
				return false;
			}

			public override int GetHashCode()
			{
				return 0;
			}
		}

		private Action _materialsUpdated;

		[SerializeField]
		private MaterialInstanceCategory _materialInstanceCategory;

		[SerializeField]
		private RendererSelectionMode _rendererSelectionMode;

		[SerializeField]
		private LODGroup _lodGroup;

		[SerializeField]
		private List<Renderer> _renderers;

		[Tooltip("Материалы шарятся только внутри одной группы рендереров")]
		[SerializeField]
		private List<RendererInstanceGroup> _rendererGroups;

		private bool _isInited;

		private bool _isOverrideSet;

		private MaterialsOverride _materialsOverride;

		private readonly Dictionary<Renderer, int> _rendererToGroupIndex;

		private readonly Dictionary<MaterialIndex, MaterialValue> _perRendererInstances;

		private readonly Dictionary<MaterialIndex, MaterialInstanceKey> _perRendererInstanceKeys;

		private readonly HashSet<Renderer> _renderersWithMaterialInstance;

		private Dictionary<MaterialInstanceKey, ValueTuple<Material, int>> _perMaterialInstances;

		private readonly Dictionary<MaterialInstanceKey, Material> _overrideMaterialInstancesByKey;

		private readonly Dictionary<MaterialIndex, Material> _overrideRendererInstances;

		private readonly HashSet<Material> _materialInstances;

		private static readonly List<Material> _instancedSharedMateriaslBuffer;

		private static readonly List<Material> _originalSharedMateriaslBuffer;

		private readonly Dictionary<Renderer, Action<Renderer>> _callbacks;

		public RendererSelectionMode RendererSelectionMode
		{
			get
			{
				return RendererSelectionMode.LodGroup;
			}
		}

		private MaterialStrategy MaterialStrategy
		{
			get
			{
				return null;
			}
		}

		public event Action MaterialsUpdated
		{
			add
			{
			}
			remove
			{
			}
		}

		private void OnEnable()
		{
		}

		private void InitOnce(bool shouldNotify = true)
		{
		}

		private void PrepareRendererGroups()
		{
		}

		private void PrepareMaterials(Dictionary<Renderer, int>.KeyCollection renderers, bool shouldNotify = true)
		{
		}

		private void Notify()
		{
		}

		private void PrepareMaterials(bool shouldNotify = true)
		{
		}

		public void Subscribe(Renderer renderer, Action<Renderer> onMaterialInstancesCreated)
		{
		}

		public void Unsubscribe(Renderer renderer, Action<Renderer> onMaterialInstancesCreated)
		{
		}

		public void GetMaterials(List<Material> materials)
		{
		}

		public bool IsManagedMaterialInstance(Material material)
		{
			return false;
		}

		public void SetOverride(MaterialsOverride materialsOverride)
		{
		}

		public void UnsetOverride(MaterialsOverride materialsOverride)
		{
		}

		private void OnDestroy()
		{
		}

		private void DestroyMaterialInstances()
		{
		}

		private void SetOverrideMaterials(MaterialsOverride materialsOverride)
		{
		}

		private void SetOriginalMaterialInstances()
		{
		}

		private Material GetOverrideMaterialInstance(Material material, Renderer renderer)
		{
			return null;
		}

		private void DestroyOverrideMaterialInstances()
		{
		}
	}
}
