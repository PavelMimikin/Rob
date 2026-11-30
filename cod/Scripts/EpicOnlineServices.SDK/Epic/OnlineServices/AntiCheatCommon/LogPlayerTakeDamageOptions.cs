using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatCommon
{
	public struct LogPlayerTakeDamageOptions
	{
		public IntPtr VictimPlayerHandle
		{
			[IsReadOnly]
			get;
			set; }

		public Vec3f? VictimPlayerPosition
		{
			[IsReadOnly]
			get;
			set; }

		public Quat? VictimPlayerViewRotation
		{
			[IsReadOnly]
			get;
			set; }

		public IntPtr AttackerPlayerHandle
		{
			[IsReadOnly]
			get;
			set; }

		public Vec3f? AttackerPlayerPosition
		{
			[IsReadOnly]
			get;
			set; }

		public Quat? AttackerPlayerViewRotation
		{
			[IsReadOnly]
			get;
			set; }

		public bool IsHitscanAttack
		{
			[IsReadOnly]
			get;
			set; }

		public bool HasLineOfSight
		{
			[IsReadOnly]
			get;
			set; }

		public bool IsCriticalHit
		{
			[IsReadOnly]
			get;
			set; }

		public uint HitBoneId_DEPRECATED
		{
			[IsReadOnly]
			get;
			set; }

		public float DamageTaken
		{
			[IsReadOnly]
			get;
			set; }

		public float HealthRemaining
		{
			[IsReadOnly]
			get;
			set; }

		public AntiCheatCommonPlayerTakeDamageSource DamageSource
		{
			[IsReadOnly]
			get;
			set; }

		public AntiCheatCommonPlayerTakeDamageType DamageType
		{
			[IsReadOnly]
			get;
			set; }

		public AntiCheatCommonPlayerTakeDamageResult DamageResult
		{
			[IsReadOnly]
			get;
			set; }

		public LogPlayerUseWeaponData? PlayerUseWeaponData
		{
			[IsReadOnly]
			get;
			set; }

		public uint TimeSincePlayerUseWeaponMs
		{
			[IsReadOnly]
			get;
			set; }

		public Vec3f? DamagePosition
		{
			[IsReadOnly]
			get;
			set; }

		public Vec3f? AttackerPlayerViewPosition
		{
			[IsReadOnly]
			get;
			set; }
	}
}
