using System;
using System.Runtime.CompilerServices;
using System.Text;
using Game.Global.Inventory;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Battle.Ui.ResourceNotification;

public record ResourceNotificationMessage(int Count, string Text, RarityItem Rarity, Sprite Icon, InventoryItemType Type, NotificationIconType Notify, bool HasSound = true)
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

	public int Count { get; set; }

	public string Text { get; set; }

	public RarityItem Rarity { get; set; }

	public Sprite Icon { get; set; }

	public InventoryItemType Type { get; set; }

	public NotificationIconType Notify { get; set; }

	public bool HasSound { get; set; }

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
	public virtual bool Equals(ResourceNotificationMessage? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected ResourceNotificationMessage(ResourceNotificationMessage original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out int Count, out string Text, out RarityItem Rarity, out Sprite Icon, out InventoryItemType Type, out NotificationIconType Notify, out bool HasSound)
	{
		Count = default;
		Text = null;
		Rarity = default;
		Icon = null;
		Type = default;
		Notify = default;
		HasSound = default;
	}
}
