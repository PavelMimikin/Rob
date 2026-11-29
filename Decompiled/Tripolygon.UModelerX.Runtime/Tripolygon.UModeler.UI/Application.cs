using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Tripolygon.UModeler.Models;
using UnityEngine;

namespace Tripolygon.UModeler.UI;

public abstract class Application : IServiceProvider, INotifyPropertyChanged
{
	private class ApplicationScope : IDisposable
	{
		private readonly Application application;

		public ApplicationScope(Application application)
		{
		}

		public void Dispose()
		{
		}
	}

	private static readonly List<Application> ApplicationList;

	private static Application current;

	private readonly ApplicationServiceCollection services;

	private readonly PropertiesObject obj;

	private bool isActive;

	private EventHandler<ApplicationInitializedEventArgs> eventInitialized;

	private EventHandler<ApplicationReleasedEventArgs> eventReleased;

	[CompilerGenerated]
	private EventHandler m_Activated;

	[CompilerGenerated]
	private EventHandler m_Deactivated;

	[CompilerGenerated]
	private EventHandler<ApplicationUpdateEventArgs> m_Update;

	[CompilerGenerated]
	private PropertyChangedEventHandler m_PropertyChanged;

	[CompilerGenerated]
	private static EventHandler m_CurrentChanged;

	public static Application Current
	{
		get
		{
			return null;
		}
		protected internal set
		{
		}
	}

	public abstract string DisplayName { get; }

	public abstract string Version { get; }

	public abstract bool IsEditor { get; }

	public abstract string AssetPath { get; }

	public abstract float PixelsPerPoint { get; }

	public string DisplayVersion => null;

	public bool IsActive
	{
		get
		{
			return false;
		}
		private set
		{
		}
	}

	public abstract OSPlatform Platform { get; }

	public virtual float Scale => 0f;

	internal abstract GameObject SelectionActiveGameObject { get; set; }

	internal abstract bool incrementalSnapActive { get; set; }

	internal abstract bool gridSnapActive { get; }

	internal abstract bool gridSnapEnabled { get; set; }

	internal abstract Vector3 gridSize { get; set; }

	internal abstract Vector3 move { get; set; }

	internal abstract float rotate { get; set; }

	internal abstract float scale { get; set; }

	internal abstract ColorSpace ColorSpace { get; set; }

	protected static Application DefaultCurrent { private get; set; }

	public event EventHandler<ApplicationInitializedEventArgs> Initialized
	{
		add
		{
		}
		remove
		{
		}
	}

	public event EventHandler Activated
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

	public event EventHandler Deactivated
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

	public event EventHandler<ApplicationUpdateEventArgs> Update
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

	public event EventHandler<ApplicationReleasedEventArgs> Released
	{
		add
		{
		}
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

	internal static event EventHandler CurrentChanged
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

	public virtual object GetService(Type serviceType)
	{
		return null;
	}

	public static void GetVersions(string packageVersion, out string major, out string minor, out string patch, out string branch, out string revision)
	{
		major = null;
		minor = null;
		patch = null;
		branch = null;
		revision = null;
	}

	public void GetVersions(out string major, out string minor, out string patch, out string branch, out string revision)
	{
		major = null;
		minor = null;
		patch = null;
		branch = null;
		revision = null;
	}

	public static string GetDisplayVersion(string packageVersion)
	{
		return null;
	}

	public abstract void SetDelayCall(Action delayAction);

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected void Initialize(bool isReloading, bool isPlaying)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected void Release(bool isReloading)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal void Activate()
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal void Deactivate()
	{
	}

	internal abstract void SetDirty(Object assetObject);

	internal abstract void ApplyTransformModifiedProperties(Transform transform, Vector3 localPostion, Quaternion localRotation, Vector3 localScale);

	internal abstract string GetAssetPath(Object assetObject);

	internal abstract void PlaceGameObjectInCurrentStage(GameObject gameObject);

	internal abstract Vector3 WorldGridPosition(Transform transform, Vector3 localPosition);

	internal abstract Vector3 Snap(Vector3 size);

	protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
	{
	}

	protected void InvokePropertyChangedEvent(string propertyName)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal void UpdateInternal(float deltaTime)
	{
	}

	private void Application_Update(object sender, ApplicationUpdateEventArgs e)
	{
	}
}
