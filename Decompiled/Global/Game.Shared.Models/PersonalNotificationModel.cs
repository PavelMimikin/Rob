using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Game.Global.Notification;
using UnityEngine;

namespace Game.Shared.Models;

public class PersonalNotificationModel
{
	internal record Notification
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

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		public virtual bool Equals(Notification? other)
		{
			return false;
		}
	}

	internal record Message(string Text, PersonalNotificationLayer Layer, PersonalNotificationType Type) : Notification(null)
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

		public string Text { get; set; }

		public PersonalNotificationLayer Layer { get; set; }

		public PersonalNotificationType Type { get; set; }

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
		public virtual bool Equals(Message? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Message(Message original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out string Text, out PersonalNotificationLayer Layer, out PersonalNotificationType Type)
		{
			Text = null;
			Layer = default;
			Type = default;
		}
	}

	internal record Buff(string Text, Sprite Sprite, float Bonus) : Notification(null)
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

		public string Text { get; set; }

		public Sprite Sprite { get; set; }

		public float Bonus { get; set; }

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
		public virtual bool Equals(Buff? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Buff(Buff original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out string Text, out Sprite Sprite, out float Bonus)
		{
			Text = null;
			Sprite = null;
			Bonus = default;
		}
	}

	private readonly Queue<(PersonalNotificationActionIds Id, Notification Notify)> _messages;

	private PersonalNotificationActionIds _lastId;

	public void Enqueue(string text, PersonalNotificationLayer layer, PersonalNotificationType type = PersonalNotificationType.Default, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
	{
	}

	public void Enqueue(string text, Sprite sprite, float bonus, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
	{
	}

	public void Clear()
	{
	}

	internal bool IsEmpty()
	{
		return false;
	}

	private void TryEnqueue(PersonalNotificationActionIds id, Notification notification)
	{
	}

	internal (PersonalNotificationActionIds, Notification) Peek()
	{
		return default;
	}

	internal (PersonalNotificationActionIds, Notification) Dequeue()
	{
		return default;
	}
}
