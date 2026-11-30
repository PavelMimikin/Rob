using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.Entities.Player.Models
{
	public struct PopupData
	{
		public bool IsRight
		{
			[IsReadOnly]
			get;
			set; }

		public bool IsBadPrediction
		{
			[IsReadOnly]
			get;
			private set; }

		public bool IsHead
		{
			[IsReadOnly]
			get;
			private set; }

		public bool IsArmor
		{
			[IsReadOnly]
			get;
			private set; }

		public bool IsImmune
		{
			[IsReadOnly]
			get;
			private set; }

		public float AnimRndX
		{
			[IsReadOnly]
			get;
			set; }

		public float AnimRndY
		{
			[IsReadOnly]
			get;
			set; }

		public Vector3 Position
		{
			[IsReadOnly]
			get;
			private set; }

		public long RemoveTime
		{
			[IsReadOnly]
			get;
			set; }

		public int Damage
		{
			[IsReadOnly]
			get;
			private set; }

		public void SetDamageData(bool isRight, bool isBadPrediction, bool isHead, bool isArmor, bool isImmune, Vector3 position, int damage)
		{
		}
	}
}
