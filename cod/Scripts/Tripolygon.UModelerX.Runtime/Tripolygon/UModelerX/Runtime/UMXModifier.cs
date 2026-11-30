using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Tripolygon.UModeler.Models;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public abstract class UMXModifier : ScriptableObject, ISerializationCallbackReceiver, IToolSetOwner, IUMXBuildObject, INotifyPropertyChanged, IObjectMode, IDisposable
	{
		private readonly PropertiesObject obj;

		[SerializeField]
		private bool isEnabled;

		[SerializeField]
		private bool isObjectMode;

		[SerializeField]
		private string modifierID;

		private bool isDisposed;

		private bool isSelected;

		private UModelerXEditableMesh modelerMesh;

		protected EdBuildHint buildHint;

		public EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		public int Index
		{
			get
			{
				return 0;
			}
		}

		public Guid ID
		{
			get
			{
				return default(Guid);
			}
			private set
			{
			}
		}

		public string Name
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
			set
			{
			}
		}

		public bool IsObjectMode
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool IsSelected
		{
			get
			{
				return false;
			}
			private set
			{
			}
		}

		internal bool IsDisposed
		{
			get
			{
				return false;
			}
		}

		public bool IsSuspended { get; set; }

		public abstract EdBuildVersion ModifierBuildVersion { get; }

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

		public void SetDirty(UMXCommandModificationType inModificationType, EdBuildHint inHint)
		{
		}

		public virtual void OnDuplicate(UModelerXEditableMesh modelerMesh, string sourceName)
		{
		}

		public UModelerXEditableMesh GetModeler()
		{
			return null;
		}

		internal void SetSelected()
		{
		}

		internal void SetDeselected()
		{
		}

		internal void Initialize(UModelerXEditableMesh modelerMesh)
		{
		}

		internal void Release()
		{
		}

		internal void Enter()
		{
		}

		internal void Exit()
		{
		}

		internal void SetDirty(bool inTopologyChaged, EdBuildHint inModifierHint)
		{
		}

		protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
		{
		}

		protected void SetStringField(ref string field, string value, string propertyName)
		{
		}

		protected void SetField<T>(ref T field, T value, string propertyName)
		{
		}

		protected void SetField<T>(ref T field, T value, string propertyName, bool force)
		{
		}

		protected void InvokePropertyChangedEvent(string propertyName)
		{
		}

		protected virtual void OnInitialize()
		{
		}

		protected virtual void OnRelease()
		{
		}

		protected virtual void OnEnter()
		{
		}

		protected virtual void OnExit()
		{
		}

		protected virtual void OnEntered(EventArgs e)
		{
		}

		protected virtual void OnExited(EventArgs e)
		{
		}

		protected virtual void OnEnabled(EventArgs e)
		{
		}

		protected virtual void OnDisabled(EventArgs e)
		{
		}

		protected virtual void OnDisposed(EventArgs e)
		{
		}

		protected virtual void OnAfterDeserialize()
		{
		}

		protected virtual void OnBeforeSerialize()
		{
		}

		public void TransformAllElement(Matrix4x4 applyMatrix4x4)
		{
		}

		protected virtual void OnTransformAllElement(Matrix4x4 applyMatrix4x4)
		{
		}

		[OnPropertyChanged("IsEnabled")]
		private void InvokeBuild()
		{
		}

		[OnPropertyChanged("IsEnabled")]
		private void OnIsEnabledPropertyChanged()
		{
		}

		public IEditorObject GetEditorObject()
		{
			return null;
		}

		public IEditorObject[] GetEditorObjects()
		{
			return null;
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		public void Dispose()
		{
		}

		public virtual EditorMeshes GetEditorMeshes()
		{
			return null;
		}

		public virtual EdElemSelection GetSelection()
		{
			return null;
		}
	}
}
