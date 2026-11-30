using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Tripolygon.UModeler.Models;
using Tripolygon.UModeler.UI.Data;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class TexturePaintData : ScriptableObject, ISerializationCallbackReceiver, INotifyPropertyChanged, IServiceProvider, IEditorObject
	{
		public class BrushSettings
		{
			public class Builder
			{
				private readonly BrushSettings _settings;

				public Builder SetBrushShape(BrushShape shape)
				{
					return null;
				}

				public Builder SetHardness(float hardness)
				{
					return null;
				}

				public Builder SetCameraPosition(Vector3 position)
				{
					return null;
				}

				public Builder SetCameraDirection(Vector3 direction)
				{
					return null;
				}

				public Builder SetCameraUp(Vector3 up)
				{
					return null;
				}

				public Builder SetTextureSpace(bool textureSpace)
				{
					return null;
				}

				public Builder SetIso(bool iso)
				{
					return null;
				}

				public Builder SetFrontOnly(bool frontOnly)
				{
					return null;
				}

				public BrushSettings Build()
				{
					return null;
				}
			}

			public BrushShape BrushShape { get; private set; }

			public float Hardness { get; private set; }

			public Vector3 CameraPosition { get; private set; }

			public Vector3 CameraDirection { get; private set; }

			public Vector3 CameraUp { get; private set; }

			public bool TextureSpace { get; private set; }

			public bool Iso { get; private set; }

			public bool FrontOnly { get; private set; }
		}

		private enum Command
		{
			AddLayer = 0,
			RemoveLayer = 1,
			CreateMask = 2,
			RemoveMask = 3,
			AddChannel = 4,
			RemoveChannel = 5,
			Snapshot = 6,
			ClearColor = 7,
			DrawBrush = 8,
			EraseBrush = 9,
			DrawBrush2D = 10,
			EraseBrush2D = 11,
			DrawDecal = 12,
			DrawDecal2D = 13,
			FillPolygon = 14,
			Nop = 15,
			ChageLayerGroupAndOrder = 16,
			DuplicateLayer = 17,
			MergeGroup = 18,
			SetResolution = 19,
			ChangeResolution = 20,
			TextureDilation = 21,
			Draw2Texture = 22,
			ClearLayer = 23
		}

		[Serializable]
		private class History
		{
			public Command command;

			public Color color;

			public int layerid;

			public string layername;

			public string channel;

			public TexturePaintLayer.Type layertype;

			public Vector3 cameraposition;

			public Vector3 cameradirection;

			public bool iso;

			public Vector3 cameraup;

			public BrushShape brushshape;

			public Vector3[] position;

			public Vector2[] points;

			public float[] brushsize;

			public Color[] colors;

			public float rotation;

			public Vector3 normal;

			public Vector3 decalsize;

			public Texture texture;

			public Rect rect;

			public float size;

			public float hardness;

			public bool frontonly;

			public bool erasemode;

			public bool meshmode;

			public byte[] bitmap_image;

			public int current_order;

			public int group;

			public int nextitem;

			public int oldgroup;

			public int index;

			public Matrix4x4 tm;

			public byte[] polygonlist;
		}

		[CompilerGenerated]
		private sealed class _003CGetLayers_003Ed__338 : IEnumerable<TexturePaintLayer>, IEnumerable, IEnumerator<TexturePaintLayer>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private TexturePaintLayer _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			private TexturePaintLayer layer;

			public TexturePaintLayer _003C_003E3__layer;

			public TexturePaintData _003C_003E4__this;

			private IEnumerator<TexturePaintLayer> _003C_003E7__wrap1;

			private TexturePaintLayer _003Citem_003E5__3;

			private IEnumerator<TexturePaintLayer> _003C_003E7__wrap3;

			TexturePaintLayer IEnumerator<TexturePaintLayer>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CGetLayers_003Ed__338(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void _003C_003Em__Finally1()
			{
			}

			private void _003C_003Em__Finally2()
			{
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			[DebuggerHidden]
			IEnumerator<TexturePaintLayer> IEnumerable<TexturePaintLayer>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		public static RenderTexture test1;

		public static RenderTexture test2;

		public static RenderTexture test3;

		private Dictionary<RenderTexture, RenderTexture> thumbnailTextures;

		private Dictionary<RenderTexture, RenderTexture> previewTextures;

		private Dictionary<string, RenderTexture> previewCacheTextures;

		private Dictionary<string, int> lastBakedPreviewHistoryIndex;

		private Dictionary<string, bool> previewCacheIsFullState;

		private Dictionary<string, RenderTexture> renderTextures;

		private bool _parametricPreviewActive;

		private int _parametricPreviewLayerId;

		private string _parametricPreviewChannel;

		private RenderTexture _cachedBelowLayers;

		private RenderTexture _cachedAboveLayers;

		private RenderTexture _cachedParametricContent;

		private RenderTexture _parametricPreviewResult;

		private RenderTexture _parametricPreviewSingleLayer;

		private float _parametricPreviewOpacity;

		private BlendType _parametricPreviewBlendType;

		private bool _hasAboveLayers;

		private Color[] colorBuffer;

		private Vector3[] positionBuffer;

		private float[] sizeBuffer;

		private const int LayerThumbnailSize = 64;

		public int materialIndex;

		private Material cloneMaterial;

		private Material previewMaterial;

		private Material texturePreviewMaterial;

		public bool isShowingMaterial;

		private bool enablePainting;

		private bool activate;

		private static string[] previewTex;

		public Material m_Material;

		[SerializeReference]
		private List<HistoryCommand> historyData;

		[SerializeField]
		private int historyPosition;

		[SerializeField]
		private SelectionSnapshot currentSelection;

		[NonSerialized]
		private TexturePaintLayer currentLayerSubscribedForMaskChange;

		[NonSerialized]
		[TupleElementNames(new string[] { "layerId", "channel" })]
		private HashSet<ValueTuple<int, string>> bitmapLayerDirtyForSerializedPng;

		[NonSerialized]
		private bool painting3DSoloLayerComposite;

		private readonly PropertiesObject obj;

		[SerializeField]
		private int resolution;

		[SerializeField]
		private int _textureWidth;

		[SerializeField]
		private int _textureHeight;

		[SerializeField]
		private bool heightAsNormal;

		[SerializeField]
		private float heightAsNormalStrength;

		[SerializeField]
		private ColorSpace colorSpace;

		private static RenderTextureFormat[] R8RenderFormats;

		private static RenderTextureFormat r8RenderFormat;

		private int previewResolution;

		[SerializeField]
		private int selectedChannel;

		public List<TexturePaintChannel> m_Channel;

		private static int _maxstack;

		private static int _minstack;

		public List<TextureBakeData> m_BakeTexture;

		private UModelerXEditableMesh modeler;

		public List<TexturePaintOutput> m_Output;

		private static Texture _whitetexture;

		private bool historyNeedsExecuteAll;

		private List<HistoryCommand> historyBak;

		private int historyPosBak;

		[NonSerialized]
		private bool pendingSelectionRestoreAfterDeserialize;

		private List<HistoryCommand> historyForPreview;

		private CommandMoveSelection moveSelectionPreviewCommand;

		private CommandFreeTransform freeTransformPreviewCommand;

		[SerializeField]
		private List<History> history;

		[SerializeField]
		private int historyPos;

		private Dictionary<Command, Type> convertOldCommandType;

		private int selectedLayer;

		public int[] selectedLayers;

		public List<TexturePaintLayer> m_Layer;

		[CompilerGenerated]
		private readonly TexturePaintLayer _003CRootLayer_003Ek__BackingField;

		public int[] m_LayerOrder;

		private int _suppressLayerPropertyChangedCount;

		private readonly HashSet<string> pendingUpdatedChannels;

		private readonly HashSet<int> pendingThumbnailLayerIds;

		private bool requiresFullLayerRefresh;

		internal bool CurrentPreviewStrokeIsEraser { get; set; }

		public bool IsParametricTransformPreviewActive
		{
			get
			{
				return false;
			}
		}

		public Material Material
		{
			get
			{
				return null;
			}
		}

		public bool IsTransparentMaterial
		{
			get
			{
				return false;
			}
		}

		public bool ShowMaterial
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool EnablePainting
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool VersionCollided
		{
			get
			{
				return false;
			}
		}

		public int HistoryPos
		{
			get
			{
				return 0;
			}
			private set
			{
			}
		}

		public SelectionSnapshot SelectionCache
		{
			get
			{
				return null;
			}
		}

		public string CurrentEditor { get; set; }

		public bool Painting3DSoloLayerComposite
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool IsEnabled
		{
			get
			{
				return false;
			}
		}

		public string GUID
		{
			get
			{
				return null;
			}
		}

		public static RenderTextureFormat R8RenderFormat
		{
			get
			{
				return (RenderTextureFormat)0;
			}
		}

		public int Resolution
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int TextureWidth
		{
			get
			{
				return 0;
			}
			private set
			{
			}
		}

		public int TextureHeight
		{
			get
			{
				return 0;
			}
			private set
			{
			}
		}

		public bool HeightAsNormal
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public float HeightAsNormalStrength
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public ColorSpace ColorSpace
		{
			get
			{
				return (ColorSpace)0;
			}
			set
			{
			}
		}

		public int PreviewResolution
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		private Mesh m_Mesh
		{
			get
			{
				return null;
			}
		}

		public IList<TexturePaintChannel> Channels
		{
			get
			{
				return null;
			}
		}

		public TexturePaintChannel SelectedChannel
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public int SelectedChannelIndex
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public UModelerXEditableMesh Modeler
		{
			get
			{
				return null;
			}
			internal set
			{
			}
		}

		public string[] ShaderVariables
		{
			get
			{
				return null;
			}
		}

		private static Texture WhiteTexture
		{
			get
			{
				return null;
			}
		}

		public bool IsActivate
		{
			get
			{
				return false;
			}
		}

		internal bool HasPendingHistoryReplay
		{
			get
			{
				return false;
			}
		}

		public int SelectedLayer
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int[] SelectedLayers
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public IList<TexturePaintLayer> Layers
		{
			get
			{
				return null;
			}
		}

		public TexturePaintLayer RootLayer
		{
			[CompilerGenerated]
			get
			{
				return _003CRootLayer_003Ek__BackingField;
			}
		}

		public int SelectedLayerIndex
		{
			get
			{
				return 0;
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

		public event EventHandler Updated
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

		private static void DestroyAndClearTextures<T>(Dictionary<T, RenderTexture> textures)
		{
		}

		public void ReleaseTexture()
		{
		}

		internal static RenderTexture GetTemporaryRenderTexture(int width, int height, RenderTextureFormat textureFormat, bool linear = false)
		{
			return null;
		}

		internal static RenderTexture GetTemporaryRenderTexture(int width, int height, int depth, RenderTextureFormat textureFormat, bool linear = false)
		{
			return null;
		}

		internal static void ReleaseTemporaryRenderTexture(RenderTexture renderTextureContainer)
		{
		}

		internal void UpdateThumbnail(RenderTexture tex, bool singleChannel)
		{
		}

		public RenderTexture UpdateTextureForPreviewResolution(RenderTexture tex, bool singleChannel, bool create = false)
		{
			return null;
		}

		public RenderTexture GetResolveTexture(string shaderval, bool previewUpdate)
		{
			return null;
		}

		public RenderTexture GetChannelTexture(string channel, bool preview = false)
		{
			return null;
		}

		public RenderTexture GetChannelTextureWithoutBackground(string channel)
		{
			return null;
		}

		internal bool HasRenderTexture(int layerid, string channel)
		{
			return false;
		}

		public RenderTexture GetRenderTexture(int layerid, string channel)
		{
			return null;
		}

		public RenderTexture GetRenderTexture(string id, RenderTextureFormat texFormat, int size, bool linear = false)
		{
			return null;
		}

		public RenderTexture GetRenderTexture(string id, RenderTextureFormat texFormat, int width, int height, bool linear = false)
		{
			return null;
		}

		public RenderTexture GetPreviewCacheTexture(string channel, RenderTextureFormat texFormat, int size, bool linear = false)
		{
			return null;
		}

		public RenderTexture GetPreviewCacheTexture(string channel, RenderTextureFormat texFormat, int width, int height, bool linear = false)
		{
			return null;
		}

		public void ClearPreviewCache(string channel)
		{
		}

		public void ClearAllPreviewCache()
		{
		}

		public void BakeHistoryToPreviewCache(string channel, int layerId)
		{
		}

		public void BakeHistoryToPreviewCacheForErase(string channel, int layerId)
		{
		}

		public void BakeAllHistoryToPreviewCache()
		{
		}

		public void BakeAllHistoryToPreviewCacheForErase()
		{
		}

		private void SetRenderTexture(int layerid, string channel, RenderTexture tex)
		{
		}

		private void SetRenderTexture(string id, RenderTexture tex)
		{
		}

		public void UpdateAllTexture()
		{
		}

		private void UpdateAllShaderVariables()
		{
		}

		public void UpdateAllTextureWithPreviewBrush()
		{
		}

		public void UpdateAllThumbnail()
		{
		}

		public void UpdateThumbnail(int layerid, string channel)
		{
		}

		internal void UpdateCurrentTexture()
		{
		}

		internal void UpdateTexture(string channel)
		{
		}

		internal void RefreshChannelTexture(string channel)
		{
		}

		private void UpdateTexture(RenderTexture rt, string channel, bool previewbrush = false)
		{
		}

		private void RenderLayer(RenderTexture rt, string channel, bool previewbrush)
		{
		}

		private List<int> GetOrderedLayerIds(int groupId)
		{
			return null;
		}

		private void RenderLayersInOrder(RenderTexture rt, string channel, bool previewbrush, List<int> order)
		{
		}

		public void BeginParametricTransformPreview(int layerId, string channel)
		{
		}

		public void UpdateParametricTransformPreview(Matrix4x4 contentToWorld)
		{
		}

		public void EndParametricTransformPreview()
		{
		}

		public RenderTexture GetParametricPreviewResult()
		{
			return null;
		}

		public RenderTexture GetParametricPreviewSingleLayer()
		{
			return null;
		}

		public void RenderLayerMask(TexturePaintLayer layer, RenderTexture dest)
		{
		}

		private RenderTexture RenderLayer(TexturePaintLayer layer, string channel, bool thumnnail, RenderTexture src, float alpha, RenderTexture dest)
		{
			return null;
		}

		public RenderTexture RenderLayer(int layerId, string channel)
		{
			return null;
		}

		private bool ProcessPreviewBrush(string channel, RenderTexture mainTex, int layerid)
		{
			return false;
		}

		private Material CloneMaterialFromModel()
		{
			return null;
		}

		internal void ResetMaterial()
		{
		}

		internal void CheckMaterial()
		{
		}

		private bool CompareMaterials(Material a, Material b)
		{
			return false;
		}

		private static Material CreateCloneMaterial(Material originalMaterial)
		{
			return null;
		}

		public void ApplyMaterial()
		{
		}

		private void ApplyMaterial(Material material, bool shouldApplyRenderTarget)
		{
		}

		private void ApplyShaderKeywords(Material material, string shaderVariable)
		{
		}

		public void UpdateMaterial(Material[] materials, MaterialType materialType)
		{
		}

		private Material GetMaterialForType(MaterialType materialType)
		{
			return null;
		}

		private void UpdateMaterialProperties(MaterialType materialType)
		{
		}

		private void UpdatePreviewMaterialTextures()
		{
		}

		public void SetPreviewTexture(Texture textureToPreview)
		{
		}

		private void ResetPreviewMaterial(Material preview, Material preview2)
		{
		}

		private void CreatePreviewMaterials(Material preview, Material preview2)
		{
		}

		private Material CreateMaterialWithHideFlags(Material sourceMaterial)
		{
			return null;
		}

		private Material CreateMaterialWithHideFlags(Shader shader)
		{
			return null;
		}

		internal IReadOnlyList<HistoryCommand> GetHistoryData()
		{
			return null;
		}

		public HistoryCommand GetLastHistoryCommand()
		{
			return null;
		}

		private void AddHistoryItem(HistoryCommand historyItem)
		{
		}

		private void AddCommand(HistoryCommand command, bool executeCommand = true)
		{
		}

		private void ExecuteAction(HistoryCommand action)
		{
		}

		public void MoveSelection2D(int layerId, string channel, SelectionSnapshot beforeState, Vector2 offsetUV)
		{
		}

		public void MoveSelection2D(int layerId, string channel, SelectionSnapshot beforeState, Vector2 offsetUV, Vector2[] newQuadCorners)
		{
		}

		public void ApplyFreeTransformSelection2D(int layerId, string channel, Vector2 scale, Vector2 anchorUV, float rotation, Vector2 centerUV, SelectionSnapshot beforeState)
		{
		}

		public void ApplyFreeTransformSelection2D(int layerId, string channel, Vector2 scale, Vector2 anchorUV, float rotation, Vector2 centerUV, Vector2 shear, Vector2[] cornerOffsetsUV, Rect obbBoundsForDistort, SelectionSnapshot beforeState)
		{
		}

		public void ApplyFreeTransformSelection2D(int layerId, string channel, Vector2 scale, Vector2 anchorUV, float rotation, Vector2 centerUV, Vector2 shear, Vector2[] cornerOffsetsUV, Rect obbBoundsForDistort, Vector2[] srcQuadCornersUV, Vector2[] newQuadCorners, SelectionSnapshot beforeState)
		{
		}

		public void PasteSelectionContent(int layerId, string channel, Vector2 offsetUV, byte[] baseTextureBytes, byte[] selectionContentBytes, int textureResolution, int selectionMaskResolution, byte[] selectionMaskPixels)
		{
		}

		public void UpdateHistory(int position, bool forceExecute = false)
		{
		}

		private void RestoreHistory(int from, int to)
		{
		}

		private void RestoreHistoryAll(int end)
		{
		}

		private void ExecHistory(int layerId, int end, int current, bool forceExecute)
		{
		}

		private void ExecHistory(int layerId, string channel, int begin, int end)
		{
		}

		private void RefreshLayerAndChannelAfterRestore(int layerId, string channel)
		{
		}

		private HistoryCommand FindCommand(Type commandType, bool isPreviewBrush, int layerId, string channel, float hardness, Vector3 cameraPosition, Vector3 cameraDirection, bool isIsometric, bool isFrontOnly)
		{
			return null;
		}

		private HistoryCommand FindSameGradientCommand(int layerId, string channel, Gradient gradient)
		{
			return null;
		}

		public static byte[] EncodeRaw(RenderTexture texture, bool alphaChannel = false, bool isLinear = false)
		{
			return null;
		}

		public static byte[] EncodePng(RenderTexture texture, bool alphaChannel = false, bool isLinear = false)
		{
			return null;
		}

		public static byte[] EncodePngExport(RenderTexture texture, bool convertLinearToSrgbForPng = true)
		{
			return null;
		}

		private static void NormalizeSelectionTransform(SelectionSnapshot snapshot)
		{
		}

		public bool UpdateSelectionContentFromLayer(int layerId, string channel, SelectionSnapshot selection)
		{
			return false;
		}

		public SelectionSnapshot ProcessInvertSelection()
		{
			return null;
		}

		public bool ProcessAddOrSubtractSelection(SelectionSnapshot newDrawnSelection, bool add, out SelectionSnapshot result, out bool selectionHadOffset)
		{
			result = null;
			selectionHadOffset = default(bool);
			return false;
		}

		public void StoreSelectionContentManual(int layerId, string channel, int resolution, byte[] baseBytes, byte[] selectionContentBytes, SelectionSnapshot selection)
		{
		}

		public bool TryGetCachedCaptureRT(int layerId, string channel, out int textureResolution, out RenderTexture baseRT, out RenderTexture contentRT, out RenderTexture maskRT)
		{
			textureResolution = default(int);
			baseRT = null;
			contentRT = null;
			maskRT = null;
			return false;
		}

		public bool TryGetCachedCaptureBytes(int layerId, string channel, out byte[] baseBytes, out byte[] selectionContentBytes, out int textureResolution, out Vector2 selectionOriginTexturePos, out bool isRawFormat)
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			baseBytes = null;
			selectionContentBytes = null;
			textureResolution = default(int);
			selectionOriginTexturePos = default(Vector2);
			isRawFormat = default(bool);
			return false;
		}

		public void SetCurrentSelectionState(SelectionSnapshot state)
		{
		}

		public bool EnsureSelectionSnapshotRTsFromBytes(SelectionSnapshot snapshot, RenderTexture formatReference = null)
		{
			return false;
		}

		public void UpdateSelectionCacheResolution(int oldResolution, int newResolution)
		{
		}

		public void ClearSelectionTextureCache()
		{
		}

		public void ProcessSelection2D(SelectionCommand command)
		{
		}

		public void Selection(SelectionSnapshot afterState)
		{
		}

		public void ClearSelection(int layerId, string channel)
		{
		}

		public void SelectAll(int layerId, string channel)
		{
		}

		public void InvertSelection(int layerId, string channel, SelectionSnapshot invertedState)
		{
		}

		public void ApplyCurrentSelectionCache(int layerId, string channel)
		{
		}

		private RenderTexture CreateSelectionMaskByMovingOffset(RenderTexture sourceMask, int width, int height, Vector2 offsetUV)
		{
			return null;
		}

		private RenderTexture CreateSelectionMaskFromPolygon(int width, int height, List<Vector2> polygonPoints, Vector2 offsetUV)
		{
			return null;
		}

		public RenderTexture CreateSelectionMaskTexture(SelectionSnapshot selection)
		{
			return null;
		}

		public bool CaptureBaseAndSelectionContent(int layerId, string channel, SelectionSnapshot selection)
		{
			return false;
		}

		internal void SubscribeToCurrentLayerForMaskChange()
		{
		}

		private void OnCurrentLayerPropertyChanged(object sender, PropertyChangedEventArgs e)
		{
		}

		public bool FillSnapshotWithBaseAndContent(SelectionSnapshot snapshot)
		{
			return false;
		}

		public bool RecaptureContentRTOnly(int layerId, string channel)
		{
			return false;
		}

		public bool RenderSelectionSnapshotToTarget(RenderTexture target, SelectionSnapshot snapshot)
		{
			return false;
		}

		private void ApplyDeltaMatrixToPolygon(SelectionSnapshot selection, Matrix4x4 deltaUV)
		{
		}

		private void RefreshSelectionMask(SelectionSnapshot selection)
		{
		}

		public void ApplyMoveSelection(Vector2 offsetUV)
		{
		}

		public void ApplyFreeTransformToSnapshot(SelectionSnapshot snapshot, Vector2 scale, float rotation, Vector2 anchorUV, Vector2 centerUV)
		{
		}

		public void ApplyFreeTransformToSnapshot(SelectionSnapshot snapshot, Vector2 scale, float rotation, Vector2 anchorUV, Vector2 centerUV, Vector2 shear, Vector2[] cornerOffsetsUV, Rect obbBoundsForDistort, Vector2[] srcQuadCornersUV = null)
		{
		}

		private static Vector2 RotatePoint(Vector2 p, Vector2 center, float rad)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public void ApplyFreeTransformSelection(Vector2 scale, float rotation, Vector2 anchorUV, Vector2 centerUV)
		{
		}

		public void ApplyFreeTransformSelection(Vector2 scale, float rotation, Vector2 anchorUV, Vector2 centerUV, Vector2 shear, Vector2[] cornerOffsetsUV, Rect obbBoundsForDistort, Vector2[] srcQuadCornersUV = null)
		{
		}

		public RenderTexture CreateSelectionMaskTexture(Vector2 offsetUV)
		{
			return null;
		}

		public void CreatePolygonMask()
		{
		}

		public bool IsCheckActivate()
		{
			return false;
		}

		public Transform GetTransform()
		{
			return null;
		}

		public GameObject GetGameObject()
		{
			return null;
		}

		public void OnInitialize()
		{
		}

		public void OnEnterEditor()
		{
		}

		public void OnExitEditor()
		{
		}

		internal void InitData(int resolution, int selectedChannel)
		{
		}

		public EdMesh GetEdMesh()
		{
			return null;
		}

		public void SetResolution(int inResolution)
		{
		}

		public void SelectChannel(int index)
		{
		}

		public void CheckSnapshot(int layerid)
		{
		}

		internal void AddSnapshot(int layerid, string channel)
		{
		}

		private TexturePaintData()
		{
		}

		internal void TriggerPendingHistoryReplay()
		{
		}

		public void InitializeWithoutModeler()
		{
		}

		public void SyncCommandsAfterHistoryReplay()
		{
		}

		public void SetOutputTexture(string shaderval, Texture texture)
		{
		}

		public Texture GetOutputTexture(string shaderval)
		{
			return null;
		}

		public void UpdateLinkSync(UModelerXEditableMesh modeler)
		{
		}

		public static string DefaultShaderValue(string channel)
		{
			return null;
		}

		public static string ResolveShaderValue(string channel, Material material)
		{
			return null;
		}

		private static string[] GetShaderValueCandidates(string channel)
		{
			return null;
		}

		public byte[] GetBitmapFromBaseMaterial(string shaderval)
		{
			return null;
		}

		public byte[] GetBitmapFromBaseMaterial(string shaderval, ChannelMask mask)
		{
			return null;
		}

		private byte[] ExtractChannelAsBitmap(RenderTexture source, ChannelMask mask, bool isLinear)
		{
			return null;
		}

		public RenderTexture GetLayerThumbnail(int layerid, string channel, int size)
		{
			return null;
		}

		private void RenderLayerThumbnailPreview(TexturePaintLayer layer, string channel, RenderTexture target, bool isLinear, bool useCheckboardBackground, bool drawWhiteBorder)
		{
		}

		private void RenderLayerThumbnailIcon(TexturePaintLayer layer, RenderTexture target, bool drawWhiteBorder)
		{
		}

		private static void DrawThumbnailBorder(RenderTexture target)
		{
		}

		private static float GetThumbnailBorderThickness(RenderTexture target)
		{
			return 0f;
		}

		private static Texture LoadThumbnailIconTexture(TexturePaintLayer layer)
		{
			return null;
		}

		private static string GetThumbnailIconName(TexturePaintLayer layer)
		{
			return null;
		}

		public RenderTexture GetLayerMaskThumbnail(int layerid, int size)
		{
			return null;
		}

		internal Mesh GetMesh()
		{
			return null;
		}

		internal static bool IsMaterialInitialized()
		{
			return false;
		}

		public void DrawPolygon(byte[] polygonlist, bool erasemode, bool meshmode, Vector2 selectionMaskOffset, RenderTexture selectionMask = null)
		{
		}

		public void DrawFloodFill(byte[] floodMask, int resolution, bool erasemode, Vector2 selectionMaskOffset, RenderTexture selectionMask = null)
		{
		}

		public void DrawPolygon(byte[] polygonlist, bool erasemode, bool meshmode, Vector2 selectionMaskOffset, RenderTexture selectionMask, Color brushColor)
		{
		}

		public void DrawFloodFill(byte[] floodMask, int resolution, bool erasemode, Vector2 selectionMaskOffset, RenderTexture selectionMask, Color brushColor)
		{
		}

		public void DrawTextureInternal(int layerid, string channel, Texture texture)
		{
		}

		internal void ChangeResolutionInternal(int resolution, int layerid, string channel)
		{
		}

		internal void ChangeResolutionInternal(int width, int height, int layerid, string channel)
		{
		}

		internal void ChangeResolutionInternal(int resolution)
		{
		}

		internal void ChangeResolutionInternal(int width, int height)
		{
		}

		private RenderTexture ChangeTextureSize(RenderTexture src, int size, bool linear = false)
		{
			return null;
		}

		private RenderTexture ChangeTextureSize(RenderTexture src, int width, int height, bool linear = false)
		{
			return null;
		}

		internal void RestoreSnapshot(int layerid, string channel, byte[] bitmap_image)
		{
		}

		internal void RestoreSnapshot(int layerid, string channel, byte[] bitmap_image, bool isRawFormat, int resolution)
		{
		}

		internal void RestoreSnapshot(int layerid, string channel, byte[] bitmap_image, bool isRawFormat, int width, int height)
		{
		}

		public static TexturePaintBitmap GetBitmap(TexturePaintLayer layer, string channel)
		{
			return null;
		}

		public TexturePaintChannel.PixelFormat GetTextureFormat(string channel)
		{
			return TexturePaintChannel.PixelFormat.RGB24;
		}

		internal TexturePaintBitmap CreateBitmap(string channel)
		{
			return null;
		}

		internal void ClearLayerInternal(int layerid, string channel, Color color)
		{
		}

		internal void MarkBitmapLayerDirty(int layerId, string channel)
		{
		}

		internal void MarkAllBitmapLayersDirty()
		{
		}

		internal bool HasAnyBitmapLayerDirty()
		{
			return false;
		}

		internal void ClearBitmapLayerDirtySet()
		{
		}

		internal void NotifyBitmapSerializedDataDirtyAfterHistoryCommand(HistoryCommand action)
		{
		}

		public void UpdateBitmapLayer(bool flushAllLayers = false)
		{
		}

		public int CountChannel(string channel)
		{
			return 0;
		}

		private void LoadBitmap()
		{
		}

		private void Clear(int layer, string channel, Color c)
		{
		}

		public bool Init(SourceMesh sourceMesh, Material preview, Material preview2, ColorSpace colorSpace)
		{
			return false;
		}

		private void SetupPainting()
		{
		}

		public void TestBrush()
		{
		}

		public void TestBrush(int layer, bool mask)
		{
		}

		private bool ShouldEncodePngWithSrgbGamma(string channelName)
		{
			return false;
		}

		public byte[] EncodeBitmapForExport(string shaderval)
		{
			return null;
		}

		private byte[] GeneratChannelImageWithoutBackgroundColor(string channel)
		{
			return null;
		}

		public void OnPreSave()
		{
		}

		public void OnPostSave()
		{
		}

		protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
		{
		}

		protected virtual void OnUpdated(EventArgs e)
		{
		}

		protected void InvokePropertyChangedEvent(string propertyName)
		{
		}

		[IteratorStateMachine(typeof(_003CGetLayers_003Ed__338))]
		private IEnumerable<TexturePaintLayer> GetLayers(TexturePaintLayer layer)
		{
			return null;
		}

		private void SortLayersByHierarchyOrder(IList<TexturePaintLayer> hierarchyOrder)
		{
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		object IServiceProvider.GetService(Type serviceType)
		{
			return null;
		}

		public static void DrawBrushToTexture(RenderTexture targetTexture, RenderTexture sourceTexture, BrushSettings brushSettings, Vector3 brushPosition, float brushSize, Color brushColor, Mesh meshToUse, int materialIndexToUse, float textureWidth = 1f, float textureHeight = 1f)
		{
		}

		public static void DrawBrushArrayToTexture(RenderTexture targetTexture, RenderTexture sourceTexture, BrushSettings brushSettings, IList<Vector3> brushPositions, IList<float> brushSizes, IList<Color> brushColors, Mesh meshToUse, int materialIndexToUse, float textureWidth = 1f, float textureHeight = 1f, bool lineMode = false)
		{
		}

		internal static void EraseBrushToTexture(RenderTexture targetTexture, RenderTexture sourceTexture, BrushSettings brushSettings, Vector3[] brushPosition, float[] brushSize, Color[] eraseColor, Mesh meshToUse, int materialIndexToUse, float textureSpaceX = 1f, float textureSpaceY = 1f)
		{
		}

		public static void OldDrawBrushArrayToTexture(RenderTexture targetTexture, BrushSettings brushSettings, IList<Vector3> brushPositions, IList<float> brushSizes, IList<Color> brushColors, Mesh meshToUse, int materialIndexToUse, float textureWidth = 1f, float textureHeight = 1f, bool lineMode = false)
		{
		}

		internal static void OldEraseBrushToTexture(RenderTexture targetTexture, BrushSettings brushSettings, Vector3[] brushPositions, float[] brushSizes, Color[] eraseColors, Mesh meshToUse, int materialIndexToUse)
		{
		}

		public static void DrawStickerToTexture(RenderTexture targetTexture, BrushSettings brushSettings, Vector3 decalPosition, Vector3 decalNormal, float decalRotation, Vector3 decalSize, Color decalColor, Texture sourceTexture, Texture maskTexture, Mesh meshToUse, int materialIndexToUse)
		{
		}

		public static void DrawStickerArrayToTexture(RenderTexture targetTexture, BrushSettings brushSettings, IList<Vector3> decalPosition, IList<Vector3> decalNormal, IList<float> decalRotation, IList<Vector3> decalSize, IList<Color> decalColor, Texture sourceTexture, Texture maskTexture, Mesh meshToUse, int materialIndexToUse)
		{
		}

		private static float GetBrushGrayscaleValue()
		{
			return 0f;
		}

		public void DrawBrushToSelectedLayerTexture(Vector3 brushPosition, Vector3 normal, float rotation, Vector3 size, float brushSize, BrushShape brushShape, float hardness, Vector3 cameraPosition, Vector3 cameraDirection, bool isIso, Vector3 cameraUp, bool isEraseBrush, bool isTextureSpace, bool isPreviewBrush, bool isCombinableOperation, Vector2 selectionMaskOffset, RenderTexture selectionMask = null)
		{
		}

		public void DrawBrushArray2DToSelectedLayerTexture(Vector3[] brushPositions, float brushSize, BrushShape brushShape, float hardness, bool isEraseBrush, bool isPreviewBrush, bool isCombinableOperation, Vector2 selectionMaskOffset)
		{
		}

		public void DrawBrushArray2DToSelectedLayerTexture(Vector3[] brushPositions, float[] brushSizes, float[] opacities, BrushShape brushShape, float hardness, bool isEraseBrush, bool isPreviewBrush, bool isCombinableOperation, Vector2 selectionMaskOffset, RenderTexture selectionMask = null)
		{
		}

		public void DrawBrushArray2DToSelectedLayerTexture(Vector3[] brushPositions, float[] brushSizes, float[] opacities, int count, BrushShape brushShape, float hardness, bool isEraseBrush, bool isPreviewBrush, bool isCombinableOperation, Vector2 selectionMaskOffset, RenderTexture selectionMask = null)
		{
		}

		public void DrawBrushArray2DToSelectedLayerTexture(Vector3[] brushPositions, float brushSize, BrushShape brushShape, float hardness, bool isEraseBrush, bool isPreviewBrush, bool isCombinableOperation, Vector2 selectionMaskOffset, Color brushColor)
		{
		}

		public void DrawBrushArray2DToSelectedLayerTexture(Vector3[] brushPositions, float[] brushSizes, float[] opacities, int count, BrushShape brushShape, float hardness, bool isEraseBrush, bool isPreviewBrush, bool isCombinableOperation, Vector2 selectionMaskOffset, RenderTexture selectionMask, Color brushColor)
		{
		}

		public void DrawBrushArray3DToSelectedLayerTexture(Vector3[] brushPositions, Vector3[] normals, float rotation, Vector3[] sizes, float[] brushSizes, float[] opacities, BrushShape brushShape, float hardness, Vector3 cameraPosition, Vector3 cameraDirection, bool isIso, Vector3 cameraUp, bool isEraseBrush, bool isPreviewBrush, bool isCombinableOperation, bool lineMode)
		{
		}

		private RenderTexture FillToTexture(TexturePaintProperty property, string channel, TexturePaintLayer layer, bool isThumbnail, RenderTexture sourceTexture, float alpha, RenderTexture targetTexture)
		{
			return null;
		}

		private RenderTexture DrawLayerStickerToTexture(bool isThumbnail, TexturePaintLayer layer, TexturePaintProperty property, string channel, float alpha, RenderTexture sourceTexture, RenderTexture targetTexture)
		{
			return null;
		}

		public void DrawGradientToTexture(Vector2 startUV, Vector2 endUV, Gradient gradient, bool isPreview, Vector2 selectionMaskOffset, RenderTexture selectionMask = null)
		{
		}

		public void DrawRectangleToTexture(int layerId, string channel, Vector4 shapeRect, float cornerRadius, float strokeWidth, Color strokeColor, Color fillColor, int strokeStyle, float dashLen, float gapLen, bool isPreview, SelectionSnapshot selectionBefore = null)
		{
		}

		public void DrawEllipseToTexture(int layerId, string channel, Vector4 shapeRect, float strokeWidth, Color strokeColor, Color fillColor, int strokeStyle, float dashLen, float gapLen, bool isPreview, SelectionSnapshot selectionBefore = null)
		{
		}

		public void DrawLineToTexture(int layerId, string channel, Vector2 lineStart, Vector2 lineEnd, float strokeWidth, Color strokeColor, int strokeStyle, float dashLen, float gapLen, int lineCap, bool isPreview, SelectionSnapshot selectionBefore = null)
		{
		}

		public void DrawTextToTexture(int layerId, string channel, string text, Vector4 boxRect, string fontName, int fontSize, int fontStyle, int alignment, Color textColor, bool isPreview)
		{
		}

		private RenderTexture RenderGroupLayer(TexturePaintLayer layer, RenderTexture sourceTexture, string channel, RenderTexture destinationTexture, bool isPreviewBrush, bool isThumbnail, float alpha)
		{
			return null;
		}

		private RenderTexture RenderLayerTexture(TexturePaintLayer layer, string channel, RenderTexture sourceTexture, RenderTexture destinationTexture, bool isThumbnail, bool isPreviewBrush = false)
		{
			return null;
		}

		private RenderTexture RenderParametricLayer(TexturePaintLayer layer, string channel, RenderTexture sourceTexture, RenderTexture destinationTexture, bool isThumbnail, float layerOpacity)
		{
			return null;
		}

		public void AddSnapshot(int layerId, string channel, byte[] bitmapImage)
		{
		}

		public void AddSnapshot(int layerId, string channel, byte[] bitmapImage, bool isRawFormat)
		{
		}

		public void AddEraseSelectionContent(int layerId, string channel, int resolution, byte[] beforeTextureBytes, byte[] afterTextureBytes)
		{
		}

		public void ChangeResolution(int newResolution)
		{
		}

		public void ChangeResolution(int width, int height)
		{
		}

		private int CountDrawCommand(int layerId, string channel)
		{
			return 0;
		}

		public bool RemoveChannel(string channel, bool stackHistory)
		{
			return false;
		}

		private void DrawPolygon(int layerId, string channel, byte[] polygonList, Color color, bool eraseMode, bool meshMode, Vector2 selectionMaskOffset, RenderTexture selectionMask = null)
		{
		}

		private void DrawFloodFill(int layerId, string channel, byte[] floodMask, int resolution, Color color, bool eraseMode, Vector2 selectionMaskOffset, RenderTexture selectionMask = null)
		{
		}

		public void DrawTexture(int layerId, string channel, byte[] bitmapImage)
		{
		}

		internal TexturePaintBitmap GetBitmap(int layerId, string channel, bool create, bool stackHistory = true)
		{
			return null;
		}

		public void TextureDilation(int layerId, int dilationPixel)
		{
		}

		public void ClearLayer(int layerId, string channel, Color color)
		{
		}

		public void AddLayer(TexturePaintLayer.Type layerType, int layerId, string name, Color color, int group, int index)
		{
		}

		public void ChangeLayerGroupAndOrder(int layerId, int group, int nextItem)
		{
		}

		public void RemoveLayer(int layerId, int currentGroup, int currentOrder)
		{
		}

		public void RemoveLayer(int layerId, bool stackHistory)
		{
		}

		public void DuplicateLayer(int layerId, int newLayerId, int groupId)
		{
		}

		public void RasterizeLayerToLayer(int targetLayerId, int sourceLayerId)
		{
		}

		public void MergeGroupToLayer(int targetLayerId, int sourceLayerId)
		{
		}

		public void CreateMask(int layerId, Color color, byte[] images, bool stackHistory)
		{
		}

		public void RemoveMask(int layerId, bool stackHistory)
		{
		}

		public void AddMoveSelectionPreview(int layerId, string channel, SelectionSnapshot beforeState)
		{
		}

		public void UpdateMoveSelectionPreview(Vector2 offsetUV)
		{
		}

		public void ClearMoveSelectionPreview()
		{
		}

		public void SetFreeTransformSelectionPreview(int layerId, string channel, RenderTexture baseRT, RenderTexture selectionContentRT, Vector2 scale, Vector2 anchorUV, float rotation, Vector2 centerUV, int textureResolution)
		{
		}

		public void SetFreeTransformSelectionPreview(int layerId, string channel, RenderTexture baseRT, RenderTexture selectionContentRT, Vector2 scale, Vector2 anchorUV, float rotation, Vector2 centerUV, int textureResolution, Vector2 shear, Vector2[] cornerOffsetsUV, Rect obbBoundsForDistort, Vector2[] srcQuadCornersUV = null)
		{
		}

		public void ClearFreeTransformPreview()
		{
		}

		public void ClearPreviewBrush()
		{
		}

		public void TransferPreviewBrushToHistory()
		{
		}

		private void CommitPreviewToSnapshot()
		{
		}

		private void CommitEraserPreviewForChannel(int layerId, string channel, RenderTexture rt, int lastIndex)
		{
		}

		private void CommitDrawBrushPreviewForChannel(int layerId, string channel, RenderTexture rt, int lastIndex, bool isLinear)
		{
		}

		private void AddSnapshotFromRenderTexture(int layerId, string channel, RenderTexture rt, bool isLinear)
		{
		}

		private void DrawBrush(int layerId, string channel, Vector3 brushPosition, float brushSize, BrushShape brushShape, float hardness, Vector3 cameraPosition, Vector3 cameraDirection, bool isIso, Vector3 cameraUp, bool isEraseBrush, Color color, bool isPreviewBrush, bool isCombineable = false)
		{
		}

		private void DrawBrushArray(int layerId, string channel, Vector3[] brushPositions, float[] brushSizes, float[] opacities, BrushShape brushShape, float hardness, Vector3 cameraPosition, Vector3 cameraDirection, bool isIso, Vector3 cameraUp, bool isEraseBrush, Color color, bool isPreviewBrush, bool isCombineable = false, bool lineMode = false)
		{
		}

		private void DrawBrush2D(int layerId, string channel, Vector3[] brushPositions, float[] brushSizes, Color[] brushColors, int count, BrushShape brushShape, float hardness, bool isEraseBrush, bool isPreviewBrush, bool isCombineable, Vector2 selectionMaskOffset, RenderTexture selectionMask = null)
		{
		}

		private void DrawSticker(int layerId, string channel, Vector3 brushPosition, Vector3 normal, float rotation, Vector3 size, Vector3 cameraPosition, Vector3 cameraDirection, bool isIso, Texture texture, Color color, bool isPreviewBrush, bool isCombineable)
		{
		}

		private void DrawSticker2D(int layerId, string channel, Vector3 brushPosition, float rotation, float size, Texture texture, Color color, bool isPreviewBrush, bool isCombineable)
		{
		}

		private void DrawGradient2D(int layerId, string channel, Vector2 startUV, Vector2 endUV, Gradient gradient, bool isPreviewBrush, Vector2 selectionMaskOffset, RenderTexture selectionMask = null)
		{
		}

		internal void DrawRectangle2D(int layerId, string channel, Vector4 shapeRect, float cornerRadius, float strokeWidth, Color strokeColor, Color fillColor, int strokeStyle, float dashLen, float gapLen, bool isPreviewBrush, SelectionSnapshot selectionBefore = null)
		{
		}

		internal void DrawEllipse2D(int layerId, string channel, Vector4 shapeRect, float strokeWidth, Color strokeColor, Color fillColor, int strokeStyle, float dashLen, float gapLen, bool isPreviewBrush, SelectionSnapshot selectionBefore = null)
		{
		}

		internal void DrawLine2D(int layerId, string channel, Vector2 lineStart, Vector2 lineEnd, float strokeWidth, Color strokeColor, int strokeStyle, float dashLen, float gapLen, int lineCap, bool isPreviewBrush, SelectionSnapshot selectionBefore = null)
		{
		}

		internal void DrawText2D(int layerId, string channel, string text, Vector4 boxRect, string fontName, int fontSize, int fontStyle, int alignment, Color textColor, bool isPreviewBrush)
		{
		}

		private bool CombineBrushCommand(Type commandType, bool isPreviewBrush, int layerId, string channel, Vector3 brushPosition, float brushSize, Color brushColor, float hardness, Vector3 cameraPosition, Vector3 cameraDirection, bool isIso, bool isFrontOnly)
		{
			return false;
		}

		private bool CombineBrushArrayCommand(Type commandType, bool isPreviewBrush, int layerId, string channel, Vector3[] brushPositions, float[] brushSizes, Color[] brushColors, float hardness, Vector3 cameraPosition, Vector3 cameraDirection, bool isIso, bool isFrontOnly)
		{
			return false;
		}

		private bool CombineBrush2DCommand(Type commandType, bool isPreviewBrush, int layerId, string channel, Vector3[] brushPositions, float[] brushSizes, Color[] brushColors, float hardness, Vector3 cameraPosition, Vector3 cameraDirection, bool isIso, bool isFrontOnly)
		{
			return false;
		}

		private bool CombineGradientCommand(int layerId, string channel, Vector2 startUV, Vector2 endUV, Gradient gradient)
		{
			return false;
		}

		internal static T[] FillArray<T>(T value, int length)
		{
			return null;
		}

		private void TryRestoreCollidedVersion()
		{
		}

		private void ConvertOldCommands()
		{
		}

		private HistoryCommand ConvertOldCommand(History oldHistory)
		{
			return null;
		}

		public TexturePaintLayer GetLayer(int layerId)
		{
			return null;
		}

		public TexturePaintLayer GetSelectedLayer()
		{
			return null;
		}

		public void SelectLayer(TexturePaintLayer layer)
		{
		}

		public void SelectLayerByIndex(int index)
		{
		}

		public void ApplyLayerSelection(TexturePaintLayer layer, int[] layerIds)
		{
		}

		public void ClearLayerSelection()
		{
		}

		public int GenerateNewLayerID()
		{
			return 0;
		}

		private void CollectLayersByOrder(List<int> order, int group, bool recur)
		{
		}

		private void CollectLayersByOrder(List<TexturePaintLayer> order, int group, bool recur)
		{
		}

		internal TexturePaintLayer AddNewLayer(int layerId, TexturePaintLayer.Type layerType, string layerName, BlendType blendType, Color color, int group, int insertIndex)
		{
			return null;
		}

		public void BeginBatchLayerUpdate()
		{
		}

		public void EndBatchLayerUpdate()
		{
		}

		private void Layer_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
		}

		private void QueueLayerRefresh(TexturePaintLayer layer, string propertyName)
		{
		}

		private void FlushPendingLayerRefresh()
		{
		}

		private void RefreshChangedLayer(TexturePaintLayer layer, string propertyName)
		{
		}

		private static bool ShouldSkipLayerRefresh(string propertyName)
		{
			return false;
		}

		private static bool TryResolveSingleChannelRefresh(TexturePaintLayer layer, string propertyName, out string channel)
		{
			channel = null;
			return false;
		}

		public void AddLayer(TexturePaintLayer layer, TexturePaintProperty[] properties = null)
		{
		}

		public bool HasChannel(int layerid, string channel)
		{
			return false;
		}

		public TexturePaintChannel FindChannel(string channel)
		{
			return null;
		}

		public void InsertNewChannel(int index, TexturePaintChannel channel, TexturePaintProperty[] properties)
		{
		}

		public TexturePaintChannel AddNewChannel(string name, string shaderval)
		{
			return null;
		}

		public TexturePaintChannel InsertNewChannel(int index, string name, string shaderval)
		{
			return null;
		}

		public byte[] EncodeChannel(string channelName)
		{
			return null;
		}

		public TiffWriter EncodeTiffWithLayer(string channelName)
		{
			return null;
		}

		private void DrawLayerIntoTiff(TexturePaintLayer layer, string channelName, TiffWriter tiffWriter)
		{
		}

		int IEditorObject.GetInstanceID()
		{
			return 0;
		}
	}
}
