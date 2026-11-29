using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.Inventory;
using UI;
using UnityEngine;

namespace Game.Global.ModalDialog.LayoutItems;

public record ModalLayoutItemModel(Func<Sprite> GetIcon, RarityItem Rarity, ModalLayoutItemSize Size, Vector2 IconSizeDelta, Vector2 IconPivot, Vector2 IconAnchoredPosition, Money? Price = null)
{
	[CompilerGenerated]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return null;
		}
	}

	public Func<Sprite> GetIcon { get; set; }

	public RarityItem Rarity { get; set; }

	public ModalLayoutItemSize Size { get; set; }

	public Vector2 IconSizeDelta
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

	public Vector2 IconPivot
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

	public Vector2 IconAnchoredPosition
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

	public Money? Price { get; set; }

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
	public virtual bool Equals(ModalLayoutItemModel? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected ModalLayoutItemModel(ModalLayoutItemModel original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out Func<Sprite> GetIcon, out RarityItem Rarity, out ModalLayoutItemSize Size, out Vector2 IconSizeDelta, out Vector2 IconPivot, out Vector2 IconAnchoredPosition, out Money? Price)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		GetIcon = null;
		Rarity = default;
		Size = default;
		IconSizeDelta = default;
		IconPivot = default;
		IconAnchoredPosition = default;
		Price = null;
	}
}
