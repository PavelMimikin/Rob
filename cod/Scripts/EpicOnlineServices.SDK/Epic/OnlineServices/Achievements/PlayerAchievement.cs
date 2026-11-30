using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements
{
	public struct PlayerAchievement
	{
		public Utf8String AchievementId
		{
			[IsReadOnly]
			get;
			set; }

		public double Progress
		{
			[IsReadOnly]
			get;
			set; }

		public DateTimeOffset? UnlockTime
		{
			[IsReadOnly]
			get;
			set; }

		public PlayerStatInfo[] StatInfo
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String DisplayName
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String Description
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String IconURL
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String FlavorText
		{
			[IsReadOnly]
			get;
			set; }
	}
}
