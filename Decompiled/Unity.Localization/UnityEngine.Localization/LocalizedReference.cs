using System;
using System.Diagnostics;
using Unity.Properties;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using UnityEngine.UIElements;

namespace UnityEngine.Localization;

[Serializable]
[UxmlObject]
public abstract class LocalizedReference : CustomBinding, ISerializationCallbackReceiver
{
	[Serializable]
	public abstract class UxmlSerializedData : UxmlSerializedData
	{
		[UxmlAttribute("table")]
		[SerializeField]
		private TableReference TableReferenceUXML;

		[UxmlAttribute("entry")]
		[SerializeField]
		private TableEntryReference TableEntryReferenceUXML;

		[UxmlAttribute("fallback")]
		[SerializeField]
		private FallbackBehavior FallbackStateUXML;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags TableReferenceUXML_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags TableEntryReferenceUXML_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags FallbackStateUXML_UxmlAttributeFlags;

		[RegisterUxmlCache]
		[Conditional("UNITY_EDITOR")]
		public static void Register()
		{
		}

		public override void Deserialize(object obj)
		{
		}
	}

	[SerializeField]
	private TableReference m_TableReference;

	[SerializeField]
	private TableEntryReference m_TableEntryReference;

	[SerializeField]
	private FallbackBehavior m_FallbackState;

	[SerializeField]
	private bool m_WaitForCompletion;

	internal Locale m_LocaleOverride;

	private int m_ActivatedCount;

	public TableReference TableReference
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public TableEntryReference TableEntryReference
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public FallbackBehavior FallbackState
	{
		get
		{
			return FallbackBehavior.UseProjectSettings;
		}
		set
		{
		}
	}

	public Locale LocaleOverride
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public virtual bool WaitForCompletion
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	internal abstract bool ForceSynchronous { get; }

	public bool IsEmpty => false;

	[UxmlAttribute("table")]
	internal TableReference TableReferenceUXML
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	[UxmlAttribute("entry")]
	internal TableEntryReference TableEntryReferenceUXML
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	[UxmlAttribute("fallback")]
	internal FallbackBehavior FallbackStateUXML
	{
		get
		{
			return FallbackBehavior.UseProjectSettings;
		}
		set
		{
		}
	}

	public void SetReference(TableReference table, TableEntryReference entry)
	{
	}

	public override string ToString()
	{
		return null;
	}

	protected internal abstract void ForceUpdate();

	protected abstract void Reset();

	public virtual void OnBeforeSerialize()
	{
	}

	public virtual void OnAfterDeserialize()
	{
	}

	public LocalizedReference()
	{
	}

	protected override void OnActivated(in BindingActivationContext context)
	{
	}

	protected override void OnDeactivated(in BindingActivationContext context)
	{
	}

	protected abstract void Initialize();

	protected abstract void Cleanup();

	internal BindingResult CreateErrorResult(in BindingContext context, VisitReturnCode errorCode, Type sourceType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}
}
