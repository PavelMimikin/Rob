using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.Inventory;
using UI;
using UnityEngine;

namespace Game.Global.ModalDialog.LayoutItems
{
	public class ModalLayoutItemModel : IEquatable<ModalLayoutItemModel>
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

		public Func<Sprite> GetIcon { get; set; }

		public RarityItem Rarity { get; set; }

		public ModalLayoutItemSize Size { get; set; }

		public Vector2 IconSizeDelta { get; set; }

		public Vector2 IconPivot { get; set; }

		public Vector2 IconAnchoredPosition { get; set; }

		public Money? Price { get; set; }

		public ModalLayoutItemModel(Func<Sprite> GetIcon, RarityItem Rarity, ModalLayoutItemSize Size, Vector2 IconSizeDelta, Vector2 IconPivot, Vector2 IconAnchoredPosition, Money? Price = null)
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
		public static bool operator !=(ModalLayoutItemModel left, ModalLayoutItemModel right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(ModalLayoutItemModel left, ModalLayoutItemModel right)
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
		public virtual bool Equals(ModalLayoutItemModel other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ModalLayoutItemModel([System.Runtime.CompilerServices.Nullable(1)] ModalLayoutItemModel original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out Func<Sprite> GetIcon, out RarityItem Rarity, out ModalLayoutItemSize Size, out Vector2 IconSizeDelta, out Vector2 IconPivot, out Vector2 IconAnchoredPosition, out Money? Price)
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			GetIcon = null;
			Rarity = default(RarityItem);
			Size = default(ModalLayoutItemSize);
			IconSizeDelta = default(Vector2);
			IconPivot = default(Vector2);
			IconAnchoredPosition = default(Vector2);
			Price = null;
		}
	}
}
