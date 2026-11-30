using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Tripolygon.UModeler.Models;
using UnityEngine;
using UnityEngine.Serialization;

namespace Tripolygon.UModelerX.Runtime
{
	[DisallowMultipleComponent]
	[ExecuteInEditMode]
	[AddComponentMenu(null)]
	public class UModelerXEditableMesh : MonoBehaviour, ISerializationCallbackReceiver, INotifyPropertyChanged, IEditorObject
	{
		public delegate void EdMeshModifiedDelegate(EdMesh edMesh, UMXCommandModificationType modificationType);

		public delegate bool ActivateModelerDelegate(UModelerXEditableMesh modeler);

		private bool IsDelayCall;

		private readonly PropertiesObject obj;

		private MaterialCollection materialCollection;

		public static EdMeshModifiedDelegate OnEdMeshModifiedDelegate;

		[SerializeField]
		[FormerlySerializedAs("modifierStack")]
		private UMXModifierCollection modifierStack;

		public Action OnTransform;

		[SerializeField]
		[FormerlySerializedAs("texturepaintdata")]
		public List<TexturePaintData> texturePaintData;

		private bool isPaintDataInitialized;

		private readonly UMXBuilder builder;

		private bool isEnabled;

		internal bool isPrefabInternal;

		internal bool isDisposedInternal;

		internal bool isDetectRiggingChanged;

		[SerializeField]
		private bool isRiggingEnabled;

		[SerializeField]
		private bool isPaintingEnabled;

		[SerializeField]
		private string currentEditor;

		[SerializeField]
		private List<Material> materials;

		[SerializeField]
		public List<string> materialsPath;

		[SerializeField]
		private int currentMaterialIndex;

		[SerializeField]
		private RenderableMesh renderableMesh;

		[SerializeReference]
		private SourceMesh sourceMesh;

		[SerializeField]
		private string sourceMeshRendererGUID;

		[SerializeField]
		private string guid;

		[SerializeField]
		public UModelerXEditableMeshOptions localOptions;

		[SerializeField]
		internal UModelerXHotspot hotspotObject;

		[SerializeReference]
		private UMXObjectData saveData;

		[SerializeField]
		public bool IsSaveDataLoaded;

		public static ActivateModelerDelegate CheckActivateDelegate;

		private bool isStackSaving;

		private SourceMesh sourceMeshPush;

		private bool IsSaveDataLoadedPush;

		private bool IsDirtySaveDataPush;

		private UMXModifierCollection modifierStackPush;

		public MaterialCollection Materials
		{
			get
			{
				return null;
			}
		}

		public UMXModifierCollection Modifiers
		{
			get
			{
				return null;
			}
		}

		public bool IsEnabled
		{
			get
			{
				return false;
			}
			private set
			{
			}
		}

		public bool IsRiggingEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool IsPaintingEnabled
		{
			get
			{
				return false;
			}
			private set
			{
			}
		}

		public string CurrentEditor
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public TexturePaintData CurrentPaintData
		{
			get
			{
				return null;
			}
		}

		public int PaintDataCount
		{
			get
			{
				return 0;
			}
		}

		public TexturePaintData[] TexturePaintDataArray
		{
			get
			{
				return null;
			}
		}

		public Material[] RenderMaterials
		{
			get
			{
				return null;
			}
		}

		public List<Material> MaterialsList
		{
			get
			{
				return null;
			}
		}

		public string GUID
		{
			get
			{
				return null;
			}
		}

		public UModelerXHotspot HotspotObject
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public UMXObjectData SaveData
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[field: SerializeField]
		public bool IsDirtySaveData { get; set; }

		public Guid ID
		{
			get
			{
				return default(Guid);
			}
		}

		public SourceMesh SourceMesh
		{
			get
			{
				return null;
			}
		}

		public static event EventHandler Awaked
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

		public static event EventHandler Destoyed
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

		public event EventHandler Enabled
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

		public event EventHandler Disabled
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

		public event EventHandler Entered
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

		public event EventHandler Exited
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

		public event EventHandler Disposed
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

		public event EventHandler Built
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

		public static event Action<UModelerXEditableMesh> PreBuild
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

		public event PropertyChangedEventHandler PropertyChanged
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

		public void OnInitialize()
		{
		}

		public void ResetSourceMesh()
		{
		}

		public void CheckInitialize()
		{
		}

		public void InitRenderableMesh()
		{
		}

		public void ResetRendererGUID()
		{
		}

		public string GetRendererGUID()
		{
			return null;
		}

		public void SetRendererGUID(string inSourceMeshRendererGUID)
		{
		}

		public void LoadUModelerXEditableMesh()
		{
		}

		private void Current_DelayCall()
		{
		}

		private void MaterialCollection_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		internal void InvokeEnteredEventHandler()
		{
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		internal void InvokeExitEventHandler()
		{
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		internal void InvokeRefresh()
		{
		}

		protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
		{
		}

		protected void InvokePropertyChangedEvent(string propertyName)
		{
		}

		public void ElementSelectionChanged()
		{
		}

		public void PrepareSave()
		{
		}

		public void PostSave()
		{
		}

		public void LoadUMXObjectData()
		{
		}

		public void OldLoadUMXObjectData(bool forceLoad = false)
		{
		}

		public TexturePaintData GetPaintData(int index)
		{
			return null;
		}

		public void SetPaintData(int index, TexturePaintData value)
		{
		}

		internal void InitializePaintData()
		{
		}

		internal void ReleasePaintData()
		{
		}

		private void PaintData_Materials_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
		}

		private void PaintData_Materials_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
		}

		public void OnTexturePaintDataPush()
		{
		}

		public void UpdatePaintTextureData()
		{
		}

		public void OnTexturePaintDataPop()
		{
		}

		public void OnTexturePaintPostSave()
		{
		}

		public void OnUVChanged()
		{
		}

		public void OnUndoUVChange()
		{
		}

		public static UModelerXEditableMesh FindByInstanceID(int instanceID)
		{
			return null;
		}

		public void OnClone(UModelerXEditableMesh sourceModelerMesh)
		{
		}

		public EdMesh GetEdMesh()
		{
			return null;
		}

		public EdElemSelection GetSelection()
		{
			return null;
		}

		public Transform GetTransform()
		{
			return null;
		}

		public GameObject GetGameObject()
		{
			return null;
		}

		public RenderableMesh GetRawRenderableMesh()
		{
			return null;
		}

		public RenderableMesh GetRenderableMesh()
		{
			return null;
		}

		public UMXBuilder GetBuilder()
		{
			return null;
		}

		public void RefreshMaterials()
		{
		}

		public void EnableRigging(bool enable)
		{
		}

		public void EnablePainting(bool enable)
		{
		}

		public void SetDirty(UMXCommandModificationType modificationType, EdBuildHint buildHint, EdMesh edMesh)
		{
		}

		protected virtual void OnAfterDeserialize()
		{
		}

		protected virtual void OnBeforeSerialize()
		{
		}

		public bool IsCheckActivate()
		{
			return false;
		}

		public int GetCurrentMaterialIndex()
		{
			return 0;
		}

		private void Awake()
		{
		}

		public void OnEnterEditor()
		{
		}

		public void OnExitEditor()
		{
		}

		public void DuplicateRenderableMesh(UModelerXEditableMesh sourceModelerMesh)
		{
		}

		private void Update()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnDestroy()
		{
		}

		public MeshCollider CreateMeshCollider()
		{
			return null;
		}

		public void DestroyMeshCollider()
		{
		}

		public void UpdateMeshCollider()
		{
		}

		protected void OnAwaked(EventArgs e)
		{
		}

		protected void OnDestroyed(EventArgs e)
		{
		}

		protected virtual void OnEnabled(EventArgs e)
		{
		}

		protected virtual void OnDisabled(EventArgs e)
		{
		}

		protected virtual void OnEntered(EventArgs e)
		{
		}

		protected virtual void OnExited(EventArgs e)
		{
		}

		protected virtual void OnBuilt(EventArgs e)
		{
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		private bool CheckRenderableBuild(out EdBuildHint hint)
		{
			hint = default(EdBuildHint);
			return false;
		}

		public EdMesh GetCollapseMesh(int modifierIndex)
		{
			return null;
		}

		private void CompileModifiers()
		{
		}

		public void Build(bool bTopologyChanged = false)
		{
		}

		int IEditorObject.GetInstanceID()
		{
			return 0;
		}
	}
}
