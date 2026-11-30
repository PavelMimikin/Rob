using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Epic.OnlineServices;

namespace Game.Global.VoiceChat
{
	public class VoiceChatParticipantsModel : IEnumerable<VoiceChatRoomParticipantModel>, IEnumerable
	{
		[CompilerGenerated]
		private sealed class _003CGetEnumerator_003Ed__9 : IEnumerator<VoiceChatRoomParticipantModel>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private VoiceChatRoomParticipantModel _003C_003E2__current;

			public VoiceChatParticipantsModel _003C_003E4__this;

			private IEnumerator<KeyValuePair<ProductUserId, VoiceChatRoomParticipantModel>> _003C_003E7__wrap1;

			VoiceChatRoomParticipantModel IEnumerator<VoiceChatRoomParticipantModel>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CGetEnumerator_003Ed__9(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void _003C_003Em__Finally1()
			{
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		private readonly ConcurrentDictionary<ProductUserId, VoiceChatRoomParticipantModel> _participantIdToModels;

		private readonly ConcurrentDictionary<string, VoiceChatRoomParticipantModel> _participantStringIdToModels;

		public void Add(VoiceChatRoomParticipantModel participantModel)
		{
		}

		public void Remove(VoiceChatRoomParticipantModel participantModel)
		{
		}

		public bool Contains(ProductUserId productUserId)
		{
			return false;
		}

		public bool Contains(string productUserIdString)
		{
			return false;
		}

		public bool TryGetParticipant(ProductUserId productUserId, out VoiceChatRoomParticipantModel participantModel)
		{
			participantModel = null;
			return false;
		}

		public bool TryGetParticipant(string productUserIdString, out VoiceChatRoomParticipantModel participantModel)
		{
			participantModel = null;
			return false;
		}

		public void Clear()
		{
		}

		[IteratorStateMachine(typeof(_003CGetEnumerator_003Ed__9))]
		public IEnumerator<VoiceChatRoomParticipantModel> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
