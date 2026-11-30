using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatCommon
{
	public struct LogPlayerUseWeaponData
	{
		public IntPtr PlayerHandle
		{
			[IsReadOnly]
			get;
			set; }

		public Vec3f? PlayerPosition
		{
			[IsReadOnly]
			get;
			set; }

		public Quat? PlayerViewRotation
		{
			[IsReadOnly]
			get;
			set; }

		public bool IsPlayerViewZoomed
		{
			[IsReadOnly]
			get;
			set; }

		public bool IsMeleeAttack
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String WeaponName
		{
			[IsReadOnly]
			get;
			set; }
	}
}
