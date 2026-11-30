using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[DisallowMultipleComponent]
	[ExecuteInEditMode]
	[CreateAssetMenu(fileName = "UModelerXHotspot", menuName = "UModeler X/Hotspot Layout", order = 500)]
	public class UModelerXHotspot : ScriptableObject, IEditorObject
	{
		public enum EHostspotElementType
		{
			None = 0,
			UV = 1,
			Hotspot = 2
		}

		[HideInInspector]
		[SerializeField]
		public int HotspotIndexing;

		[HideInInspector]
		[SerializeField]
		public string HotspotLabel;

		[HideInInspector]
		[SerializeField]
		public int SelectedHotspotLayout;

		[HideInInspector]
		[SerializeField]
		public float DefaultMagnification;

		[HideInInspector]
		[SerializeField]
		public List<HotspotLayout> hotspotLayouts;

		[HideInInspector]
		[SerializeField]
		public Texture2D previewTexture;

		private bool updateChecker;

		private string guid;

		private string _currentEditor;

		string IEditorObject.CurrentEditor
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		bool IEditorObject.IsEnabled
		{
			get
			{
				return false;
			}
		}

		string IEditorObject.GUID
		{
			get
			{
				return null;
			}
		}

		public event EventHandler ModifiedHotspotLayout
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

		public void SetSelectedHotspotLayout(int newIndex)
		{
		}

		bool IEditorObject.IsCheckActivate()
		{
			return false;
		}

		int IEditorObject.GetInstanceID()
		{
			return 0;
		}

		Transform IEditorObject.GetTransform()
		{
			return null;
		}

		GameObject IEditorObject.GetGameObject()
		{
			return null;
		}

		public void UpdateHotspotLayout()
		{
		}

		public HotspotLayout FindHotspotByIndex(int hotspotIndex)
		{
			return null;
		}

		public HotspotLayout FindHotspotByName(string layoutName)
		{
			return null;
		}

		public string[] GetNamedHotspotsString()
		{
			return null;
		}

		public HotspotLayout[] GetNamedHotspots()
		{
			return null;
		}

		public HotspotLayout GetSelectedHotspotLayout()
		{
			return null;
		}

		internal void SetHotspotData(HotspotLayout backupData)
		{
		}

		internal void RemoveHotspotData(HotspotLayout backupData)
		{
		}

		internal void RemoveHotspotData(int hotspotIndex)
		{
		}

		public void OnEnterEditor()
		{
		}

		public void OnExitEditor()
		{
		}

		public void OnInitialize()
		{
		}

		public HotspotLayout GetOptimalHotspotData(EdMesh edMesh, int faceID, out IHotspotFilterRule.Rotation allowRotation)
		{
			allowRotation = default(IHotspotFilterRule.Rotation);
			return null;
		}

		public HotspotLayout GetOptimalHotspotData(AABB uvAABB, List<Vector2> planeUV, List<Vector3> planePos, Dictionary<int, int> outlineIndices, PlaneEx planeNormal, out IHotspotFilterRule.Rotation allowRotation)
		{
			allowRotation = default(IHotspotFilterRule.Rotation);
			return null;
		}

		public HotspotLayout GetOptimalHotspotData(EdMesh edMesh, IEnumerable<int> faceIDs, out IHotspotFilterRule.Rotation allowRotation)
		{
			allowRotation = default(IHotspotFilterRule.Rotation);
			return null;
		}
	}
}
