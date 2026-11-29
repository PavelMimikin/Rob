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

namespace Game.Shared.Models;

public class GlobalNotificationModel
{
	public abstract record GlobalNotification(bool SkipSimilarByType)
	{
		public record Default(string Message, string Title, GlobalNotificationView.ColorType ColorType, bool NeedIcon = true) : GlobalNotification(SkipSimilarByType: false)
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

			public string Message { get; set; }

			public string Title { get; set; }

			public GlobalNotificationView.ColorType ColorType { get; set; }

			public bool NeedIcon { get; set; }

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
			public virtual bool Equals(Default? other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Default(Default original)
				: base(SkipSimilarByType: false)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out string Message, out string Title, out GlobalNotificationView.ColorType ColorType, out bool NeedIcon)
			{
				Message = null;
				Title = null;
				ColorType = default;
				NeedIcon = default;
			}
		}

		public record Notification(string Message, string Title, long Time, Sprite Sprite, GlobalNotificationView.ColorType ColorType, GlobalUISoundType? NotificationSound) : GlobalNotification(SkipSimilarByType: false)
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

			public string Message { get; set; }

			public string Title { get; set; }

			public long Time { get; set; }

			public Sprite Sprite { get; set; }

			public GlobalNotificationView.ColorType ColorType { get; set; }

			public GlobalUISoundType? NotificationSound { get; set; }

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
			public virtual bool Equals(Notification? other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Notification(Notification original)
				: base(SkipSimilarByType: false)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out string Message, out string Title, out long Time, out Sprite Sprite, out GlobalNotificationView.ColorType ColorType, out GlobalUISoundType? NotificationSound)
			{
				Message = null;
				Title = null;
				Time = default;
				Sprite = null;
				ColorType = default;
				NotificationSound = null;
			}
		}

		public record Confiscation(long Time) : GlobalNotification(SkipSimilarByType: false)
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
			public virtual bool Equals(Confiscation? other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Confiscation(Confiscation original)
				: base(SkipSimilarByType: false)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long Time)
			{
				Time = default;
			}
		}

		public record TaxPoint(string Message) : GlobalNotification(SkipSimilarByType: false)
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

			public string Message { get; set; }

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
			public virtual bool Equals(TaxPoint? other)
			{
				return false;
			}

			[CompilerGenerated]
			protected TaxPoint(TaxPoint original)
				: base(SkipSimilarByType: false)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out string Message)
			{
				Message = null;
			}
		}

		public record ConquestTaxPoint(string Message) : GlobalNotification(SkipSimilarByType: false)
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

			public string Message { get; set; }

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
			public virtual bool Equals(ConquestTaxPoint? other)
			{
				return false;
			}

			[CompilerGenerated]
			protected ConquestTaxPoint(ConquestTaxPoint original)
				: base(SkipSimilarByType: false)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out string Message)
			{
				Message = null;
			}
		}

		public record SomeoneIsTakingTax(string Message, string Title, GlobalNotificationView.ColorType ColorType) : GlobalNotification(SkipSimilarByType: false)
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

			public string Message { get; set; }

			public string Title { get; set; }

			public GlobalNotificationView.ColorType ColorType { get; set; }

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
			public virtual bool Equals(SomeoneIsTakingTax? other)
			{
				return false;
			}

			[CompilerGenerated]
			protected SomeoneIsTakingTax(SomeoneIsTakingTax original)
				: base(SkipSimilarByType: false)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out string Message, out string Title, out GlobalNotificationView.ColorType ColorType)
			{
				Message = null;
				Title = null;
				ColorType = default;
			}
		}

		public record ClanShowdown(int AttackersCap, int DefendersCap, long EndTs) : GlobalNotification(SkipSimilarByType: false)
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
			public virtual bool Equals(ClanShowdown? other)
			{
				return false;
			}

			[CompilerGenerated]
			protected ClanShowdown(ClanShowdown original)
				: base(SkipSimilarByType: false)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out int AttackersCap, out int DefendersCap, out long EndTs)
			{
				AttackersCap = default;
				DefendersCap = default;
				EndTs = default;
			}
		}

		public record ObjectClanAppointment(bool IsWin, ClanConquestObjectTypeDescription ConquestObject) : GlobalNotification(SkipSimilarByType: false)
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

			public bool IsWin { get; set; }

			public ClanConquestObjectTypeDescription ConquestObject { get; set; }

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
			public virtual bool Equals(ObjectClanAppointment? other)
			{
				return false;
			}

			[CompilerGenerated]
			protected ObjectClanAppointment(ObjectClanAppointment original)
				: base(SkipSimilarByType: false)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out bool IsWin, out ClanConquestObjectTypeDescription ConquestObject)
			{
				IsWin = default;
				ConquestObject = null;
			}
		}

		public record AddObjectByAppointmentWin(ClanConquestObjectTypeDescription ConquestObject) : GlobalNotification(SkipSimilarByType: false)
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

			public ClanConquestObjectTypeDescription ConquestObject { get; set; }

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
			public virtual bool Equals(AddObjectByAppointmentWin? other)
			{
				return false;
			}

			[CompilerGenerated]
			protected AddObjectByAppointmentWin(AddObjectByAppointmentWin original)
				: base(SkipSimilarByType: false)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out ClanConquestObjectTypeDescription ConquestObject)
			{
				ConquestObject = null;
			}
		}

		public record RemoveObjectByAppointmentLose(ClanConquestObjectTypeDescription ConquestObject) : GlobalNotification(SkipSimilarByType: false)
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

			public ClanConquestObjectTypeDescription ConquestObject { get; set; }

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
			public virtual bool Equals(RemoveObjectByAppointmentLose? other)
			{
				return false;
			}

			[CompilerGenerated]
			protected RemoveObjectByAppointmentLose(RemoveObjectByAppointmentLose original)
				: base(SkipSimilarByType: false)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out ClanConquestObjectTypeDescription ConquestObject)
			{
				ConquestObject = null;
			}
		}

		public record AddObjectByBetWin(ClanConquestObjectTypeDescription ConquestObject) : GlobalNotification(SkipSimilarByType: false)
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

			public ClanConquestObjectTypeDescription ConquestObject { get; set; }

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
			public virtual bool Equals(AddObjectByBetWin? other)
			{
				return false;
			}

			[CompilerGenerated]
			protected AddObjectByBetWin(AddObjectByBetWin original)
				: base(SkipSimilarByType: false)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out ClanConquestObjectTypeDescription ConquestObject)
			{
				ConquestObject = null;
			}
		}

		public record SectorClanAppointment(bool IsWin, SectorDescription ConquestSector) : GlobalNotification(SkipSimilarByType: false)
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

			public bool IsWin { get; set; }

			public SectorDescription ConquestSector { get; set; }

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
			public virtual bool Equals(SectorClanAppointment? other)
			{
				return false;
			}

			[CompilerGenerated]
			protected SectorClanAppointment(SectorClanAppointment original)
				: base(SkipSimilarByType: false)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out bool IsWin, out SectorDescription ConquestSector)
			{
				IsWin = default;
				ConquestSector = null;
			}
		}

		public record AddSectorByAppointmentWin(SectorDescription ConquestSector) : GlobalNotification(SkipSimilarByType: false)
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

			public SectorDescription ConquestSector { get; set; }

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
			public virtual bool Equals(AddSectorByAppointmentWin? other)
			{
				return false;
			}

			[CompilerGenerated]
			protected AddSectorByAppointmentWin(AddSectorByAppointmentWin original)
				: base(SkipSimilarByType: false)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out SectorDescription ConquestSector)
			{
				ConquestSector = null;
			}
		}

		public record RemoveSectorByAppointmentLose(SectorDescription ConquestSector) : GlobalNotification(SkipSimilarByType: false)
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

			public SectorDescription ConquestSector { get; set; }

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
			public virtual bool Equals(RemoveSectorByAppointmentLose? other)
			{
				return false;
			}

			[CompilerGenerated]
			protected RemoveSectorByAppointmentLose(RemoveSectorByAppointmentLose original)
				: base(SkipSimilarByType: false)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out SectorDescription ConquestSector)
			{
				ConquestSector = null;
			}
		}

		public record AddSectorByBetWin(SectorDescription ConquestSector) : GlobalNotification(SkipSimilarByType: false)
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

			public SectorDescription ConquestSector { get; set; }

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
			public virtual bool Equals(AddSectorByBetWin? other)
			{
				return false;
			}

			[CompilerGenerated]
			protected AddSectorByBetWin(AddSectorByBetWin original)
				: base(SkipSimilarByType: false)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out SectorDescription ConquestSector)
			{
				ConquestSector = null;
			}
		}

		public record ObjectClanBet(bool IsWin, ClanConquestObjectTypeDescription ConquestObject, long AppointmentStartTs) : GlobalNotification(SkipSimilarByType: false)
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

			public bool IsWin { get; set; }

			public ClanConquestObjectTypeDescription ConquestObject { get; set; }

			public long AppointmentStartTs { get; set; }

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
			public virtual bool Equals(ObjectClanBet? other)
			{
				return false;
			}

			[CompilerGenerated]
			protected ObjectClanBet(ObjectClanBet original)
				: base(SkipSimilarByType: false)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out bool IsWin, out ClanConquestObjectTypeDescription ConquestObject, out long AppointmentStartTs)
			{
				IsWin = default;
				ConquestObject = null;
				AppointmentStartTs = default;
			}
		}

		public record SectorClanBet(bool IsWin, SectorDescription ConquestSector, long AppointmentStartTs) : GlobalNotification(SkipSimilarByType: false)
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

			public bool IsWin { get; set; }

			public SectorDescription ConquestSector { get; set; }

			public long AppointmentStartTs { get; set; }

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
			public virtual bool Equals(SectorClanBet? other)
			{
				return false;
			}

			[CompilerGenerated]
			protected SectorClanBet(SectorClanBet original)
				: base(SkipSimilarByType: false)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out bool IsWin, out SectorDescription ConquestSector, out long AppointmentStartTs)
			{
				IsWin = default;
				ConquestSector = null;
				AppointmentStartTs = default;
			}
		}

		public record LocationEvent(bool IsStarted, string EventName, Sprite Icon) : GlobalNotification(SkipSimilarByType: false)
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

			public bool IsStarted { get; set; }

			public string EventName { get; set; }

			public Sprite Icon { get; set; }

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
			public virtual bool Equals(LocationEvent? other)
			{
				return false;
			}

			[CompilerGenerated]
			protected LocationEvent(LocationEvent original)
				: base(SkipSimilarByType: false)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out bool IsStarted, out string EventName, out Sprite Icon)
			{
				IsStarted = default;
				EventName = null;
				Icon = null;
			}
		}

		public record SectorConquestNotification(string ClanName, Sprite ClanEmblem, string SectorName) : GlobalNotification(SkipSimilarByType: false)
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

			public string ClanName { get; set; }

			public Sprite ClanEmblem { get; set; }

			public string SectorName { get; set; }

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
			public virtual bool Equals(SectorConquestNotification? other)
			{
				return false;
			}

			[CompilerGenerated]
			protected SectorConquestNotification(SectorConquestNotification original)
				: base(SkipSimilarByType: false)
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

		public record NewSettlementsUnlockedNotification() : GlobalNotification(SkipSimilarByType: false)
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
			public virtual bool Equals(NewSettlementsUnlockedNotification? other)
			{
				return false;
			}

			[CompilerGenerated]
			protected NewSettlementsUnlockedNotification(NewSettlementsUnlockedNotification original)
				: base(SkipSimilarByType: false)
			{
			}
		}

		public record EvictedNotification() : GlobalNotification(SkipSimilarByType: false)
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
			public virtual bool Equals(EvictedNotification? other)
			{
				return false;
			}

			[CompilerGenerated]
			protected EvictedNotification(EvictedNotification original)
				: base(SkipSimilarByType: false)
			{
			}
		}

		public record PlotAlarm(PlotAlarmNotification AlarmNotification) : GlobalNotification(SkipSimilarByType: false)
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

			public PlotAlarmNotification AlarmNotification { get; set; }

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
			public virtual bool Equals(PlotAlarm? other)
			{
				return false;
			}

			[CompilerGenerated]
			protected PlotAlarm(PlotAlarm original)
				: base(SkipSimilarByType: false)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out PlotAlarmNotification AlarmNotification)
			{
				AlarmNotification = null;
			}
		}

		public record ClanBattlePhase(string Text, string ColorText, long ActualityEndTs, GlobalNotificationDescription.NotificationType notificationType) : GlobalNotification(SkipSimilarByType: false)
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

			public string ColorText { get; set; }

			public long ActualityEndTs { get; set; }

			public GlobalNotificationDescription.NotificationType notificationType { get; set; }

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
			public virtual bool Equals(ClanBattlePhase? other)
			{
				return false;
			}

			[CompilerGenerated]
			protected ClanBattlePhase(ClanBattlePhase original)
				: base(SkipSimilarByType: false)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out string Text, out string ColorText, out long ActualityEndTs, out GlobalNotificationDescription.NotificationType notificationType)
			{
				Text = null;
				ColorText = null;
				ActualityEndTs = default;
				notificationType = default;
			}
		}

		public record RouletteWinnerNumber(int WinnerNumber) : GlobalNotification(SkipSimilarByType: false)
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
			public virtual bool Equals(RouletteWinnerNumber? other)
			{
				return false;
			}

			[CompilerGenerated]
			protected RouletteWinnerNumber(RouletteWinnerNumber original)
				: base(SkipSimilarByType: false)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out int WinnerNumber)
			{
				WinnerNumber = default;
			}
		}

		public record RouletteWinners(string WinnersList) : GlobalNotification(SkipSimilarByType: false)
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

			public string WinnersList { get; set; }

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
			public virtual bool Equals(RouletteWinners? other)
			{
				return false;
			}

			[CompilerGenerated]
			protected RouletteWinners(RouletteWinners original)
				: base(SkipSimilarByType: false)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out string WinnersList)
			{
				WinnersList = null;
			}
		}

		public record AchievementUnlocked(string Text, string ColorText, bool ShouldPlaySound) : GlobalNotification(SkipSimilarByType: false)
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

			public string ColorText { get; set; }

			public bool ShouldPlaySound { get; set; }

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
			public virtual bool Equals(AchievementUnlocked? other)
			{
				return false;
			}

			[CompilerGenerated]
			protected AchievementUnlocked(AchievementUnlocked original)
				: base(SkipSimilarByType: false)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out string Text, out string ColorText, out bool ShouldPlaySound)
			{
				Text = null;
				ColorText = null;
				ShouldPlaySound = default;
			}
		}

		public record DebtNotification(string Text, string ColorText) : GlobalNotification(SkipSimilarByType: false)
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

			public string ColorText { get; set; }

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
			public virtual bool Equals(DebtNotification? other)
			{
				return false;
			}

			[CompilerGenerated]
			protected DebtNotification(DebtNotification original)
				: base(SkipSimilarByType: false)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out string Text, out string ColorText)
			{
				Text = null;
				ColorText = null;
			}
		}

		public record NewRealmCreated(int FirstWordIndex, int SecondWordIndex) : GlobalNotification(SkipSimilarByType: false)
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
			public virtual bool Equals(NewRealmCreated? other)
			{
				return false;
			}

			[CompilerGenerated]
			protected NewRealmCreated(NewRealmCreated original)
				: base(SkipSimilarByType: false)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out int FirstWordIndex, out int SecondWordIndex)
			{
				FirstWordIndex = default;
				SecondWordIndex = default;
			}
		}

		public record VendorTreeNodeAvailable(string Message) : GlobalNotification(SkipSimilarByType: false)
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

			public string Message { get; set; }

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
			public virtual bool Equals(VendorTreeNodeAvailable? other)
			{
				return false;
			}

			[CompilerGenerated]
			protected VendorTreeNodeAvailable(VendorTreeNodeAvailable original)
				: base(SkipSimilarByType: false)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out string Message)
			{
				Message = null;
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

		public bool SkipSimilarByType { get; set; }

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
		public virtual bool Equals(GlobalNotification? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected GlobalNotification(GlobalNotification original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out bool SkipSimilarByType)
		{
			SkipSimilarByType = default;
		}
	}

	private readonly Queue<GlobalNotification> _messages;

	public int Count => 0;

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
