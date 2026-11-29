using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Tripolygon.UModeler.Models;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

[DisallowMultipleComponent]
[ExecuteInEditMode]
public class UModelerXCurveMesh : MonoBehaviour, ISerializationCallbackReceiver, INotifyPropertyChanged, IEditorObject
{
	public delegate bool ActivateCurveMeshDelegate(UModelerXCurveMesh curveMesh);

	private readonly PropertiesObject obj;

	public const string DefaultName = "UModelerX CurveMesh";

	private bool isEnabled;

	internal bool isDisposedInternal;

	[SerializeField]
	private string guid;

	[SerializeField]
	private string currentEditor;

	[SerializeField]
	private UModelerXCurveMeshData curveMeshData;

	private UModelerXCurveSelectionData curveMeshSelectionData;

	[SerializeField]
	private Mesh mesh;

	[CompilerGenerated]
	private static EventHandler m_Awaked;

	[CompilerGenerated]
	private static EventHandler m_Destoyed;

	[CompilerGenerated]
	private EventHandler m_Enabled;

	[CompilerGenerated]
	private EventHandler m_Disabled;

	[CompilerGenerated]
	private EventHandler m_Entered;

	[CompilerGenerated]
	private EventHandler m_Exited;

	[CompilerGenerated]
	private EventHandler m_Disposed;

	[CompilerGenerated]
	private EventHandler m_Built;

	[CompilerGenerated]
	private PropertyChangedEventHandler m_PropertyChanged;

	public static ActivateCurveMeshDelegate CheckActivateDelegate;

	public string GUID => null;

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

	public Mesh Mesh
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public UModelerXCurveMeshData CurveMeshData => null;

	public UModelerXCurveSelectionData CurveMeshSelectionData => null;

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

	public Transform GetTransform()
	{
		return null;
	}

	public GameObject GetGameObject()
	{
		return null;
	}

	public Vector3 GetCenterPos()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public float GetBottomPoint()
	{
		return 0f;
	}

	public float GetTopPoint()
	{
		return 0f;
	}

	public AABB GetWorldAABB()
	{
		return default;
	}

	private void CurveMeshData_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal void InvokeExitEventHandler()
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal void InvokeEnteredEventHandler()
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal void InvokeRefresh()
	{
	}

	public void ElementSelectionChanged()
	{
	}

	public void OnClone(UModelerXCurveMesh sourceCurveMesh)
	{
	}

	public bool IsCheckActivate()
	{
		return false;
	}

	protected void OnAwaked(EventArgs e)
	{
	}

	private void Start()
	{
	}

	private void OnEnable()
	{
	}

	public void RunEnable()
	{
	}

	public void TurnOn()
	{
	}

	private void OnDisable()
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

	protected virtual void OnBuilt(EventArgs e)
	{
	}

	void ISerializationCallbackReceiver.OnAfterDeserialize()
	{
	}

	void ISerializationCallbackReceiver.OnBeforeSerialize()
	{
	}

	protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
	{
	}

	protected void InvokePropertyChangedEvent(string propertyName)
	{
	}

	public void UpdateLine()
	{
	}

	public void UpdateMesh(bool isDirty = true)
	{
	}

	public static UModelerXCurveMesh FindByInstanceID(int instanceID)
	{
		return null;
	}

	private bool IsInPrefabStage()
	{
		return false;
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

	int IEditorObject.GetInstanceID()
	{
		return 0;
	}
}
