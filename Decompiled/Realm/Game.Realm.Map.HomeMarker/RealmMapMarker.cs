using System;
using System.Runtime.CompilerServices;
using System.Text;
using Content.Disposable;
using UnityEngine;

namespace Game.Realm.Map.HomeMarker;

public abstract record RealmMapMarker(IDisposableContent<RealmMarkerView> Content, Vector3 TargetWorldPosition, bool IsLocked)
{
	public record Location(IDisposableContent<RealmLocationMarkerView> LocationContent, Vector3 TargetWorldPosition) : RealmMapMarker(null, default, IsLocked: false)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public IDisposableContent<RealmLocationMarkerView> LocationContent { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(Location? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Location(Location original)
			: base(null, default, IsLocked: false)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		}

		[CompilerGenerated]
		public void Deconstruct(out IDisposableContent<RealmLocationMarkerView> LocationContent, out Vector3 TargetWorldPosition)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			LocationContent = null;
			TargetWorldPosition = default;
		}
	}

	public record Home(IDisposableContent<RealmHomeMarkerView> HomeContent, Vector3 TargetWorldPosition) : RealmMapMarker(null, default, IsLocked: false)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public IDisposableContent<RealmHomeMarkerView> HomeContent { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(Home? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Home(Home original)
			: base(null, default, IsLocked: false)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		}

		[CompilerGenerated]
		public void Deconstruct(out IDisposableContent<RealmHomeMarkerView> HomeContent, out Vector3 TargetWorldPosition)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			HomeContent = null;
			TargetWorldPosition = default;
		}
	}

	[CompilerGenerated]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return null;
		}
	}

	public IDisposableContent<RealmMarkerView> Content { get; set; }

	public bool IsLocked { get; set; }

	public Vector3 TargetWorldPosition
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		return null;
	}

	[CompilerGenerated]
	protected virtual bool PrintMembers(StringBuilder builder)
	{
		return false;
	}

	[CompilerGenerated]
	public virtual bool Equals(RealmMapMarker? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected RealmMapMarker(RealmMapMarker original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out IDisposableContent<RealmMarkerView> Content, out Vector3 TargetWorldPosition, out bool IsLocked)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		Content = null;
		TargetWorldPosition = default;
		IsLocked = default;
	}
}
