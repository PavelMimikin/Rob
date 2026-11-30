using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Game.Global.Notification;
using UnityEngine;

namespace Game.Shared.Models
{
	public class PersonalNotificationModel
	{
		[System.Runtime.CompilerServices.NullableContext(1)]
		[System.Runtime.CompilerServices.Nullable(0)]
		internal class Notification : IEquatable<Notification>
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
			protected virtual bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(Notification left, Notification right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Notification left, Notification right)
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
			public virtual bool Equals(Notification other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Notification(Notification original)
			{
			}

			public Notification()
			{
			}
		}

		internal class Message : Notification, IEquatable<Message>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public string Text { get; set; }

			public PersonalNotificationLayer Layer { get; set; }

			public PersonalNotificationType Type { get; set; }

			public Message(string Text, PersonalNotificationLayer Layer, PersonalNotificationType Type)
				: base(null)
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(Message left, Message right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Message left, Message right)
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
			public sealed override bool Equals(Notification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Message other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Message([System.Runtime.CompilerServices.Nullable(1)] Message original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out string Text, out PersonalNotificationLayer Layer, out PersonalNotificationType Type)
			{
				Text = null;
				Layer = default(PersonalNotificationLayer);
				Type = default(PersonalNotificationType);
			}
		}

		internal class Buff : Notification, IEquatable<Buff>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public string Text { get; set; }

			public Sprite Sprite { get; set; }

			public float Bonus { get; set; }

			public Buff(string Text, Sprite Sprite, float Bonus)
				: base(null)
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(Buff left, Buff right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Buff left, Buff right)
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
			public sealed override bool Equals(Notification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Buff other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Buff([System.Runtime.CompilerServices.Nullable(1)] Buff original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out string Text, out Sprite Sprite, out float Bonus)
			{
				Text = null;
				Sprite = null;
				Bonus = default(float);
			}
		}

		[TupleElementNames(new string[] { "Id", "Notify" })]
		private readonly Queue<ValueTuple<PersonalNotificationActionIds, Notification>> _messages;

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

		internal ValueTuple<PersonalNotificationActionIds, Notification> Peek()
		{
			return default(ValueTuple<PersonalNotificationActionIds, Notification>);
		}

		internal ValueTuple<PersonalNotificationActionIds, Notification> Dequeue()
		{
			return default(ValueTuple<PersonalNotificationActionIds, Notification>);
		}
	}
}
