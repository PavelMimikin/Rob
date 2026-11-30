using System;
using System.Runtime.CompilerServices;
using System.Text;
using Game.Global.Inventory;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Battle.Ui.ResourceNotification
{
	public class ResourceNotificationMessage : IEquatable<ResourceNotificationMessage>
	{
		[System.Runtime.CompilerServices.Nullable(1)]
		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[System.Runtime.CompilerServices.NullableContext(1)]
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

		public ResourceNotificationMessage(int Count, string Text, RarityItem Rarity, Sprite Icon, InventoryItemType Type, NotificationIconType Notify, bool HasSound = true)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(ResourceNotificationMessage left, ResourceNotificationMessage right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(ResourceNotificationMessage left, ResourceNotificationMessage right)
		{
			return false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return 0;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public virtual bool Equals(ResourceNotificationMessage other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ResourceNotificationMessage([System.Runtime.CompilerServices.Nullable(1)] ResourceNotificationMessage original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int Count, out string Text, out RarityItem Rarity, out Sprite Icon, out InventoryItemType Type, out NotificationIconType Notify, out bool HasSound)
		{
			Count = default(int);
			Text = null;
			Rarity = default(RarityItem);
			Icon = null;
			Type = default(InventoryItemType);
			Notify = default(NotificationIconType);
			HasSound = default(bool);
		}
	}
}
