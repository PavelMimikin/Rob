using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Game.Global;
using Game.Global.PlotAlarm.Model;
using Models.References.ClanBattle;
using Models.References.Realm;
using SharedType;
using UI;
using UnityEngine;

namespace Game.Shared.Models
{
	public class GlobalNotificationModel
	{
		public abstract class GlobalNotification : IEquatable<GlobalNotification>
		{
			public class Default : GlobalNotification, IEquatable<Default>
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

				public string Message { get; set; }

				public string Title { get; set; }

				public GlobalNotificationView.ColorType ColorType { get; set; }

				public bool NeedIcon { get; set; }

				public Default(string Message, string Title, GlobalNotificationView.ColorType ColorType, bool NeedIcon = true)
					: base(false)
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
				public static bool operator !=(Default left, Default right)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public static bool operator ==(Default left, Default right)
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
				public sealed override bool Equals(GlobalNotification other)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public virtual bool Equals(Default other)
				{
					return false;
				}

				[CompilerGenerated]
				protected Default([System.Runtime.CompilerServices.Nullable(1)] Default original)
					: base(false)
				{
				}

				[CompilerGenerated]
				public void Deconstruct(out string Message, out string Title, out GlobalNotificationView.ColorType ColorType, out bool NeedIcon)
				{
					Message = null;
					Title = null;
					ColorType = default(GlobalNotificationView.ColorType);
					NeedIcon = default(bool);
				}
			}

			public class Notification : GlobalNotification, IEquatable<Notification>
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

				public string Message { get; set; }

				public string Title { get; set; }

				public long Time { get; set; }

				public Sprite Sprite { get; set; }

				public GlobalNotificationView.ColorType ColorType { get; set; }

				public GlobalUISoundType? NotificationSound { get; set; }

				public Notification(string Message, string Title, long Time, Sprite Sprite, GlobalNotificationView.ColorType ColorType, GlobalUISoundType? NotificationSound)
					: base(false)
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
				public sealed override bool Equals(GlobalNotification other)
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
				protected Notification([System.Runtime.CompilerServices.Nullable(1)] Notification original)
					: base(false)
				{
				}

				[CompilerGenerated]
				public void Deconstruct(out string Message, out string Title, out long Time, out Sprite Sprite, out GlobalNotificationView.ColorType ColorType, out GlobalUISoundType? NotificationSound)
				{
					Message = null;
					Title = null;
					Time = default(long);
					Sprite = null;
					ColorType = default(GlobalNotificationView.ColorType);
					NotificationSound = null;
				}
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[System.Runtime.CompilerServices.Nullable(0)]
			public class Confiscation : GlobalNotification, IEquatable<Confiscation>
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

				public long Time { get; set; }

				public Confiscation(long Time)
					: base(false)
				{
				}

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

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public static bool operator !=(Confiscation left, Confiscation right)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public static bool operator ==(Confiscation left, Confiscation right)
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
				public sealed override bool Equals(GlobalNotification other)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public virtual bool Equals(Confiscation other)
				{
					return false;
				}

				[CompilerGenerated]
				protected Confiscation(Confiscation original)
					: base(false)
				{
				}

				[CompilerGenerated]
				public void Deconstruct(out long Time)
				{
					Time = default(long);
				}
			}

			public class TaxPoint : GlobalNotification, IEquatable<TaxPoint>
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

				public string Message { get; set; }

				public TaxPoint(string Message)
					: base(false)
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
				public static bool operator !=(TaxPoint left, TaxPoint right)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public static bool operator ==(TaxPoint left, TaxPoint right)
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
				public sealed override bool Equals(GlobalNotification other)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public virtual bool Equals(TaxPoint other)
				{
					return false;
				}

				[CompilerGenerated]
				protected TaxPoint([System.Runtime.CompilerServices.Nullable(1)] TaxPoint original)
					: base(false)
				{
				}

				[CompilerGenerated]
				public void Deconstruct(out string Message)
				{
					Message = null;
				}
			}

			public class ConquestTaxPoint : GlobalNotification, IEquatable<ConquestTaxPoint>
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

				public string Message { get; set; }

				public ConquestTaxPoint(string Message)
					: base(false)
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
				public static bool operator !=(ConquestTaxPoint left, ConquestTaxPoint right)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public static bool operator ==(ConquestTaxPoint left, ConquestTaxPoint right)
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
				public sealed override bool Equals(GlobalNotification other)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public virtual bool Equals(ConquestTaxPoint other)
				{
					return false;
				}

				[CompilerGenerated]
				protected ConquestTaxPoint([System.Runtime.CompilerServices.Nullable(1)] ConquestTaxPoint original)
					: base(false)
				{
				}

				[CompilerGenerated]
				public void Deconstruct(out string Message)
				{
					Message = null;
				}
			}

			public class SomeoneIsTakingTax : GlobalNotification, IEquatable<SomeoneIsTakingTax>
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

				public string Message { get; set; }

				public string Title { get; set; }

				public GlobalNotificationView.ColorType ColorType { get; set; }

				public SomeoneIsTakingTax(string Message, string Title, GlobalNotificationView.ColorType ColorType)
					: base(false)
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
				public static bool operator !=(SomeoneIsTakingTax left, SomeoneIsTakingTax right)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public static bool operator ==(SomeoneIsTakingTax left, SomeoneIsTakingTax right)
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
				public sealed override bool Equals(GlobalNotification other)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public virtual bool Equals(SomeoneIsTakingTax other)
				{
					return false;
				}

				[CompilerGenerated]
				protected SomeoneIsTakingTax([System.Runtime.CompilerServices.Nullable(1)] SomeoneIsTakingTax original)
					: base(false)
				{
				}

				[CompilerGenerated]
				public void Deconstruct(out string Message, out string Title, out GlobalNotificationView.ColorType ColorType)
				{
					Message = null;
					Title = null;
					ColorType = default(GlobalNotificationView.ColorType);
				}
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[System.Runtime.CompilerServices.Nullable(0)]
			public class ClanShowdown : GlobalNotification, IEquatable<ClanShowdown>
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

				public int AttackersCap { get; set; }

				public int DefendersCap { get; set; }

				public long EndTs { get; set; }

				public ClanShowdown(int AttackersCap, int DefendersCap, long EndTs)
					: base(false)
				{
				}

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

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public static bool operator !=(ClanShowdown left, ClanShowdown right)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public static bool operator ==(ClanShowdown left, ClanShowdown right)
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
				public sealed override bool Equals(GlobalNotification other)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public virtual bool Equals(ClanShowdown other)
				{
					return false;
				}

				[CompilerGenerated]
				protected ClanShowdown(ClanShowdown original)
					: base(false)
				{
				}

				[CompilerGenerated]
				public void Deconstruct(out int AttackersCap, out int DefendersCap, out long EndTs)
				{
					AttackersCap = default(int);
					DefendersCap = default(int);
					EndTs = default(long);
				}
			}

			public class ObjectClanAppointment : GlobalNotification, IEquatable<ObjectClanAppointment>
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

				public bool IsWin { get; set; }

				public ClanConquestObjectTypeDescription ConquestObject { get; set; }

				public ObjectClanAppointment(bool IsWin, ClanConquestObjectTypeDescription ConquestObject)
					: base(false)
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
				public static bool operator !=(ObjectClanAppointment left, ObjectClanAppointment right)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public static bool operator ==(ObjectClanAppointment left, ObjectClanAppointment right)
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
				public sealed override bool Equals(GlobalNotification other)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public virtual bool Equals(ObjectClanAppointment other)
				{
					return false;
				}

				[CompilerGenerated]
				protected ObjectClanAppointment([System.Runtime.CompilerServices.Nullable(1)] ObjectClanAppointment original)
					: base(false)
				{
				}

				[CompilerGenerated]
				public void Deconstruct(out bool IsWin, out ClanConquestObjectTypeDescription ConquestObject)
				{
					IsWin = default(bool);
					ConquestObject = null;
				}
			}

			public class AddObjectByAppointmentWin : GlobalNotification, IEquatable<AddObjectByAppointmentWin>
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

				public ClanConquestObjectTypeDescription ConquestObject { get; set; }

				public AddObjectByAppointmentWin(ClanConquestObjectTypeDescription ConquestObject)
					: base(false)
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
				public static bool operator !=(AddObjectByAppointmentWin left, AddObjectByAppointmentWin right)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public static bool operator ==(AddObjectByAppointmentWin left, AddObjectByAppointmentWin right)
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
				public sealed override bool Equals(GlobalNotification other)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public virtual bool Equals(AddObjectByAppointmentWin other)
				{
					return false;
				}

				[CompilerGenerated]
				protected AddObjectByAppointmentWin([System.Runtime.CompilerServices.Nullable(1)] AddObjectByAppointmentWin original)
					: base(false)
				{
				}

				[CompilerGenerated]
				public void Deconstruct(out ClanConquestObjectTypeDescription ConquestObject)
				{
					ConquestObject = null;
				}
			}

			public class RemoveObjectByAppointmentLose : GlobalNotification, IEquatable<RemoveObjectByAppointmentLose>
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

				public ClanConquestObjectTypeDescription ConquestObject { get; set; }

				public RemoveObjectByAppointmentLose(ClanConquestObjectTypeDescription ConquestObject)
					: base(false)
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
				public static bool operator !=(RemoveObjectByAppointmentLose left, RemoveObjectByAppointmentLose right)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public static bool operator ==(RemoveObjectByAppointmentLose left, RemoveObjectByAppointmentLose right)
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
				public sealed override bool Equals(GlobalNotification other)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public virtual bool Equals(RemoveObjectByAppointmentLose other)
				{
					return false;
				}

				[CompilerGenerated]
				protected RemoveObjectByAppointmentLose([System.Runtime.CompilerServices.Nullable(1)] RemoveObjectByAppointmentLose original)
					: base(false)
				{
				}

				[CompilerGenerated]
				public void Deconstruct(out ClanConquestObjectTypeDescription ConquestObject)
				{
					ConquestObject = null;
				}
			}

			public class AddObjectByBetWin : GlobalNotification, IEquatable<AddObjectByBetWin>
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

				public ClanConquestObjectTypeDescription ConquestObject { get; set; }

				public AddObjectByBetWin(ClanConquestObjectTypeDescription ConquestObject)
					: base(false)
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
				public static bool operator !=(AddObjectByBetWin left, AddObjectByBetWin right)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public static bool operator ==(AddObjectByBetWin left, AddObjectByBetWin right)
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
				public sealed override bool Equals(GlobalNotification other)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public virtual bool Equals(AddObjectByBetWin other)
				{
					return false;
				}

				[CompilerGenerated]
				protected AddObjectByBetWin([System.Runtime.CompilerServices.Nullable(1)] AddObjectByBetWin original)
					: base(false)
				{
				}

				[CompilerGenerated]
				public void Deconstruct(out ClanConquestObjectTypeDescription ConquestObject)
				{
					ConquestObject = null;
				}
			}

			public class SectorClanAppointment : GlobalNotification, IEquatable<SectorClanAppointment>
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

				public bool IsWin { get; set; }

				public SectorDescription ConquestSector { get; set; }

				public SectorClanAppointment(bool IsWin, SectorDescription ConquestSector)
					: base(false)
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
				public static bool operator !=(SectorClanAppointment left, SectorClanAppointment right)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public static bool operator ==(SectorClanAppointment left, SectorClanAppointment right)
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
				public sealed override bool Equals(GlobalNotification other)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public virtual bool Equals(SectorClanAppointment other)
				{
					return false;
				}

				[CompilerGenerated]
				protected SectorClanAppointment([System.Runtime.CompilerServices.Nullable(1)] SectorClanAppointment original)
					: base(false)
				{
				}

				[CompilerGenerated]
				public void Deconstruct(out bool IsWin, out SectorDescription ConquestSector)
				{
					IsWin = default(bool);
					ConquestSector = null;
				}
			}

			public class AddSectorByAppointmentWin : GlobalNotification, IEquatable<AddSectorByAppointmentWin>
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

				public SectorDescription ConquestSector { get; set; }

				public AddSectorByAppointmentWin(SectorDescription ConquestSector)
					: base(false)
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
				public static bool operator !=(AddSectorByAppointmentWin left, AddSectorByAppointmentWin right)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public static bool operator ==(AddSectorByAppointmentWin left, AddSectorByAppointmentWin right)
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
				public sealed override bool Equals(GlobalNotification other)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public virtual bool Equals(AddSectorByAppointmentWin other)
				{
					return false;
				}

				[CompilerGenerated]
				protected AddSectorByAppointmentWin([System.Runtime.CompilerServices.Nullable(1)] AddSectorByAppointmentWin original)
					: base(false)
				{
				}

				[CompilerGenerated]
				public void Deconstruct(out SectorDescription ConquestSector)
				{
					ConquestSector = null;
				}
			}

			public class RemoveSectorByAppointmentLose : GlobalNotification, IEquatable<RemoveSectorByAppointmentLose>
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

				public SectorDescription ConquestSector { get; set; }

				public RemoveSectorByAppointmentLose(SectorDescription ConquestSector)
					: base(false)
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
				public static bool operator !=(RemoveSectorByAppointmentLose left, RemoveSectorByAppointmentLose right)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public static bool operator ==(RemoveSectorByAppointmentLose left, RemoveSectorByAppointmentLose right)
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
				public sealed override bool Equals(GlobalNotification other)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public virtual bool Equals(RemoveSectorByAppointmentLose other)
				{
					return false;
				}

				[CompilerGenerated]
				protected RemoveSectorByAppointmentLose([System.Runtime.CompilerServices.Nullable(1)] RemoveSectorByAppointmentLose original)
					: base(false)
				{
				}

				[CompilerGenerated]
				public void Deconstruct(out SectorDescription ConquestSector)
				{
					ConquestSector = null;
				}
			}

			public class AddSectorByBetWin : GlobalNotification, IEquatable<AddSectorByBetWin>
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

				public SectorDescription ConquestSector { get; set; }

				public AddSectorByBetWin(SectorDescription ConquestSector)
					: base(false)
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
				public static bool operator !=(AddSectorByBetWin left, AddSectorByBetWin right)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public static bool operator ==(AddSectorByBetWin left, AddSectorByBetWin right)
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
				public sealed override bool Equals(GlobalNotification other)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public virtual bool Equals(AddSectorByBetWin other)
				{
					return false;
				}

				[CompilerGenerated]
				protected AddSectorByBetWin([System.Runtime.CompilerServices.Nullable(1)] AddSectorByBetWin original)
					: base(false)
				{
				}

				[CompilerGenerated]
				public void Deconstruct(out SectorDescription ConquestSector)
				{
					ConquestSector = null;
				}
			}

			public class ObjectClanBet : GlobalNotification, IEquatable<ObjectClanBet>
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

				public bool IsWin { get; set; }

				public ClanConquestObjectTypeDescription ConquestObject { get; set; }

				public long AppointmentStartTs { get; set; }

				public ObjectClanBet(bool IsWin, ClanConquestObjectTypeDescription ConquestObject, long AppointmentStartTs)
					: base(false)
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
				public static bool operator !=(ObjectClanBet left, ObjectClanBet right)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public static bool operator ==(ObjectClanBet left, ObjectClanBet right)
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
				public sealed override bool Equals(GlobalNotification other)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public virtual bool Equals(ObjectClanBet other)
				{
					return false;
				}

				[CompilerGenerated]
				protected ObjectClanBet([System.Runtime.CompilerServices.Nullable(1)] ObjectClanBet original)
					: base(false)
				{
				}

				[CompilerGenerated]
				public void Deconstruct(out bool IsWin, out ClanConquestObjectTypeDescription ConquestObject, out long AppointmentStartTs)
				{
					IsWin = default(bool);
					ConquestObject = null;
					AppointmentStartTs = default(long);
				}
			}

			public class SectorClanBet : GlobalNotification, IEquatable<SectorClanBet>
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

				public bool IsWin { get; set; }

				public SectorDescription ConquestSector { get; set; }

				public long AppointmentStartTs { get; set; }

				public SectorClanBet(bool IsWin, SectorDescription ConquestSector, long AppointmentStartTs)
					: base(false)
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
				public static bool operator !=(SectorClanBet left, SectorClanBet right)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public static bool operator ==(SectorClanBet left, SectorClanBet right)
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
				public sealed override bool Equals(GlobalNotification other)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public virtual bool Equals(SectorClanBet other)
				{
					return false;
				}

				[CompilerGenerated]
				protected SectorClanBet([System.Runtime.CompilerServices.Nullable(1)] SectorClanBet original)
					: base(false)
				{
				}

				[CompilerGenerated]
				public void Deconstruct(out bool IsWin, out SectorDescription ConquestSector, out long AppointmentStartTs)
				{
					IsWin = default(bool);
					ConquestSector = null;
					AppointmentStartTs = default(long);
				}
			}

			public class LocationEvent : GlobalNotification, IEquatable<LocationEvent>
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

				public bool IsStarted { get; set; }

				public string EventName { get; set; }

				public Sprite Icon { get; set; }

				public LocationEvent(bool IsStarted, string EventName, Sprite Icon)
					: base(false)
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
				public static bool operator !=(LocationEvent left, LocationEvent right)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public static bool operator ==(LocationEvent left, LocationEvent right)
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
				public sealed override bool Equals(GlobalNotification other)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public virtual bool Equals(LocationEvent other)
				{
					return false;
				}

				[CompilerGenerated]
				protected LocationEvent([System.Runtime.CompilerServices.Nullable(1)] LocationEvent original)
					: base(false)
				{
				}

				[CompilerGenerated]
				public void Deconstruct(out bool IsStarted, out string EventName, out Sprite Icon)
				{
					IsStarted = default(bool);
					EventName = null;
					Icon = null;
				}
			}

			public class SectorConquestNotification : GlobalNotification, IEquatable<SectorConquestNotification>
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

				public string ClanName { get; set; }

				public Sprite ClanEmblem { get; set; }

				public string SectorName { get; set; }

				public SectorConquestNotification(string ClanName, Sprite ClanEmblem, string SectorName)
					: base(false)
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
				public static bool operator !=(SectorConquestNotification left, SectorConquestNotification right)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public static bool operator ==(SectorConquestNotification left, SectorConquestNotification right)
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
				public sealed override bool Equals(GlobalNotification other)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public virtual bool Equals(SectorConquestNotification other)
				{
					return false;
				}

				[CompilerGenerated]
				protected SectorConquestNotification([System.Runtime.CompilerServices.Nullable(1)] SectorConquestNotification original)
					: base(false)
				{
				}

				[CompilerGenerated]
				public void Deconstruct(out string ClanName, out Sprite ClanEmblem, out string SectorName)
				{
					ClanName = null;
					ClanEmblem = null;
					SectorName = null;
				}
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[System.Runtime.CompilerServices.Nullable(0)]
			public class NewSettlementsUnlockedNotification : GlobalNotification, IEquatable<NewSettlementsUnlockedNotification>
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

				public NewSettlementsUnlockedNotification()
					: base(false)
				{
				}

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

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public static bool operator !=(NewSettlementsUnlockedNotification left, NewSettlementsUnlockedNotification right)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public static bool operator ==(NewSettlementsUnlockedNotification left, NewSettlementsUnlockedNotification right)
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
				public sealed override bool Equals(GlobalNotification other)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public virtual bool Equals(NewSettlementsUnlockedNotification other)
				{
					return false;
				}

				[CompilerGenerated]
				protected NewSettlementsUnlockedNotification(NewSettlementsUnlockedNotification original)
					: base(false)
				{
				}
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[System.Runtime.CompilerServices.Nullable(0)]
			public class EvictedNotification : GlobalNotification, IEquatable<EvictedNotification>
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

				public EvictedNotification()
					: base(false)
				{
				}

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

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public static bool operator !=(EvictedNotification left, EvictedNotification right)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public static bool operator ==(EvictedNotification left, EvictedNotification right)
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
				public sealed override bool Equals(GlobalNotification other)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public virtual bool Equals(EvictedNotification other)
				{
					return false;
				}

				[CompilerGenerated]
				protected EvictedNotification(EvictedNotification original)
					: base(false)
				{
				}
			}

			public class PlotAlarm : GlobalNotification, IEquatable<PlotAlarm>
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

				public PlotAlarmNotification AlarmNotification { get; set; }

				public PlotAlarm(PlotAlarmNotification AlarmNotification)
					: base(false)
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
				public static bool operator !=(PlotAlarm left, PlotAlarm right)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public static bool operator ==(PlotAlarm left, PlotAlarm right)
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
				public sealed override bool Equals(GlobalNotification other)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public virtual bool Equals(PlotAlarm other)
				{
					return false;
				}

				[CompilerGenerated]
				protected PlotAlarm([System.Runtime.CompilerServices.Nullable(1)] PlotAlarm original)
					: base(false)
				{
				}

				[CompilerGenerated]
				public void Deconstruct(out PlotAlarmNotification AlarmNotification)
				{
					AlarmNotification = null;
				}
			}

			public class ClanBattlePhase : GlobalNotification, IEquatable<ClanBattlePhase>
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

				public string ColorText { get; set; }

				public long ActualityEndTs { get; set; }

				public GlobalNotificationDescription.NotificationType notificationType { get; set; }

				public ClanBattlePhase(string Text, string ColorText, long ActualityEndTs, GlobalNotificationDescription.NotificationType notificationType)
					: base(false)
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
				public static bool operator !=(ClanBattlePhase left, ClanBattlePhase right)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public static bool operator ==(ClanBattlePhase left, ClanBattlePhase right)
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
				public sealed override bool Equals(GlobalNotification other)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public virtual bool Equals(ClanBattlePhase other)
				{
					return false;
				}

				[CompilerGenerated]
				protected ClanBattlePhase([System.Runtime.CompilerServices.Nullable(1)] ClanBattlePhase original)
					: base(false)
				{
				}

				[CompilerGenerated]
				public void Deconstruct(out string Text, out string ColorText, out long ActualityEndTs, out GlobalNotificationDescription.NotificationType notificationType)
				{
					Text = null;
					ColorText = null;
					ActualityEndTs = default(long);
					notificationType = default(GlobalNotificationDescription.NotificationType);
				}
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[System.Runtime.CompilerServices.Nullable(0)]
			public class RouletteWinnerNumber : GlobalNotification, IEquatable<RouletteWinnerNumber>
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

				public int WinnerNumber { get; set; }

				public RouletteWinnerNumber(int WinnerNumber)
					: base(false)
				{
				}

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

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public static bool operator !=(RouletteWinnerNumber left, RouletteWinnerNumber right)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public static bool operator ==(RouletteWinnerNumber left, RouletteWinnerNumber right)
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
				public sealed override bool Equals(GlobalNotification other)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public virtual bool Equals(RouletteWinnerNumber other)
				{
					return false;
				}

				[CompilerGenerated]
				protected RouletteWinnerNumber(RouletteWinnerNumber original)
					: base(false)
				{
				}

				[CompilerGenerated]
				public void Deconstruct(out int WinnerNumber)
				{
					WinnerNumber = default(int);
				}
			}

			public class RouletteWinners : GlobalNotification, IEquatable<RouletteWinners>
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

				public string WinnersList { get; set; }

				public RouletteWinners(string WinnersList)
					: base(false)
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
				public static bool operator !=(RouletteWinners left, RouletteWinners right)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public static bool operator ==(RouletteWinners left, RouletteWinners right)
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
				public sealed override bool Equals(GlobalNotification other)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public virtual bool Equals(RouletteWinners other)
				{
					return false;
				}

				[CompilerGenerated]
				protected RouletteWinners([System.Runtime.CompilerServices.Nullable(1)] RouletteWinners original)
					: base(false)
				{
				}

				[CompilerGenerated]
				public void Deconstruct(out string WinnersList)
				{
					WinnersList = null;
				}
			}

			public class AchievementUnlocked : GlobalNotification, IEquatable<AchievementUnlocked>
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

				public string ColorText { get; set; }

				public bool ShouldPlaySound { get; set; }

				public AchievementUnlocked(string Text, string ColorText, bool ShouldPlaySound)
					: base(false)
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
				public static bool operator !=(AchievementUnlocked left, AchievementUnlocked right)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public static bool operator ==(AchievementUnlocked left, AchievementUnlocked right)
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
				public sealed override bool Equals(GlobalNotification other)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public virtual bool Equals(AchievementUnlocked other)
				{
					return false;
				}

				[CompilerGenerated]
				protected AchievementUnlocked([System.Runtime.CompilerServices.Nullable(1)] AchievementUnlocked original)
					: base(false)
				{
				}

				[CompilerGenerated]
				public void Deconstruct(out string Text, out string ColorText, out bool ShouldPlaySound)
				{
					Text = null;
					ColorText = null;
					ShouldPlaySound = default(bool);
				}
			}

			public class DebtNotification : GlobalNotification, IEquatable<DebtNotification>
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

				public string ColorText { get; set; }

				public DebtNotification(string Text, string ColorText)
					: base(false)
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
				public static bool operator !=(DebtNotification left, DebtNotification right)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public static bool operator ==(DebtNotification left, DebtNotification right)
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
				public sealed override bool Equals(GlobalNotification other)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public virtual bool Equals(DebtNotification other)
				{
					return false;
				}

				[CompilerGenerated]
				protected DebtNotification([System.Runtime.CompilerServices.Nullable(1)] DebtNotification original)
					: base(false)
				{
				}

				[CompilerGenerated]
				public void Deconstruct(out string Text, out string ColorText)
				{
					Text = null;
					ColorText = null;
				}
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[System.Runtime.CompilerServices.Nullable(0)]
			public class NewRealmCreated : GlobalNotification, IEquatable<NewRealmCreated>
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

				public int FirstWordIndex { get; set; }

				public int SecondWordIndex { get; set; }

				public NewRealmCreated(int FirstWordIndex, int SecondWordIndex)
					: base(false)
				{
				}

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

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public static bool operator !=(NewRealmCreated left, NewRealmCreated right)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public static bool operator ==(NewRealmCreated left, NewRealmCreated right)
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
				public sealed override bool Equals(GlobalNotification other)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public virtual bool Equals(NewRealmCreated other)
				{
					return false;
				}

				[CompilerGenerated]
				protected NewRealmCreated(NewRealmCreated original)
					: base(false)
				{
				}

				[CompilerGenerated]
				public void Deconstruct(out int FirstWordIndex, out int SecondWordIndex)
				{
					FirstWordIndex = default(int);
					SecondWordIndex = default(int);
				}
			}

			public class VendorTreeNodeAvailable : GlobalNotification, IEquatable<VendorTreeNodeAvailable>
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

				public string Message { get; set; }

				public VendorTreeNodeAvailable(string Message)
					: base(false)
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
				public static bool operator !=(VendorTreeNodeAvailable left, VendorTreeNodeAvailable right)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public static bool operator ==(VendorTreeNodeAvailable left, VendorTreeNodeAvailable right)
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
				public sealed override bool Equals(GlobalNotification other)
				{
					return false;
				}

				[System.Runtime.CompilerServices.NullableContext(2)]
				[CompilerGenerated]
				public virtual bool Equals(VendorTreeNodeAvailable other)
				{
					return false;
				}

				[CompilerGenerated]
				protected VendorTreeNodeAvailable([System.Runtime.CompilerServices.Nullable(1)] VendorTreeNodeAvailable original)
					: base(false)
				{
				}

				[CompilerGenerated]
				public void Deconstruct(out string Message)
				{
					Message = null;
				}
			}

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

			public bool SkipSimilarByType { get; set; }

			protected GlobalNotification(bool SkipSimilarByType)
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
			public static bool operator !=(GlobalNotification left, GlobalNotification right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(GlobalNotification left, GlobalNotification right)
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
			public virtual bool Equals(GlobalNotification other)
			{
				return false;
			}

			[CompilerGenerated]
			protected GlobalNotification([System.Runtime.CompilerServices.Nullable(1)] GlobalNotification original)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out bool SkipSimilarByType)
			{
				SkipSimilarByType = default(bool);
			}
		}

		private readonly Queue<GlobalNotification> _messages;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public bool IsFinalCountdownActive { get; set; }

		public GlobalNotification Current { get; set; }

		[Obsolete("Only for testers and cheats")]
		public GlobalNotification LastNotification { get; private set; }

		public GlobalNotification Dequeue()
		{
			return null;
		}

		public bool ContainsInQueueOrCurrent(Type notificationType)
		{
			return false;
		}

		public void Enqueue(GlobalNotification notification)
		{
		}

		public void Clear()
		{
		}

		public void NotificationProcessed()
		{
		}
	}
}
