using System;
using System.Collections.Generic;
using System.Text;
using LspSocketLibrary;

namespace AsyncChatServer
{
    enum eChatState
    {
        ROOM = 0,
        SERVER,
        ALL_SERVER,
        END_STATE
    }

    class Pt_ChatMsg : Pt_General
    {
        public static int iMaxMsgLen = 256;

        ushort mChatState;
        byte[] mChatMsg = new byte[iMaxMsgLen];

        public Pt_ChatMsg(byte[] mDataByte)
        {
            mSize = (ushort)(mDefaultSize + 2 + 256); //default_mSize + mChatState + mChatMsg
            mKind = (ushort)ePt_Type.PT_CHAT_MSG;

            PutBytes(mDataByte);
        }

        public void SetChatState(eChatState o)
        {
            mChatState = (ushort)o;
        }

        public void SetChatMsg(byte[] msg)
        {
            if (msg.Length <= iMaxMsgLen)
                mChatMsg = msg;
        }

        public eChatState GetChatState()
        {
            return (eChatState)mChatState;
        }

        public byte[] GetChatMsg()
        {
            return mChatMsg;
        }

        public Pt_ChatMsg(byte[] _Msg, eChatState _MsgState)
        {
            if (_Msg.Length <= iMaxMsgLen)
            {
                mSize = (ushort)(mDefaultSize + 2 + 256); //default_mSize + mChatState + mChatMsg
                mKind = 2;
                mChatMsg = _Msg;
                mChatState = (ushort)_MsgState;
            }
        }

        public override void PutBytes(byte[] mDataByte)
        {
            mChatState = (ushort)((mDataByte[5] * 256) + mDataByte[4]);
            for (int i = 0; i < iMaxMsgLen; i++)
            {
                mChatMsg[i] = mDataByte[5 + 1 + i];
            }
        }

        public override byte[] GetBytes()
        {
            mDataByte = new byte[mSize];
            for (int i = 0; i < mSize; i++)
                mDataByte[i] = 0;

            int ChatState1, ChatState2;
            int mSize1, mSize2;

            mSize1 = mSize % 256;
            mSize2 = mSize / 256;

            ChatState1 = mChatState % 256;
            ChatState2 = mChatState / 256;

            mDataByte[0] = (byte)mSize1;
            mDataByte[1] = (byte)mSize2;
            mDataByte[2] = (byte)mKind;
            mDataByte[3] = 0;
            mDataByte[4] = (byte)ChatState1;
            mDataByte[5] = (byte)ChatState2;

            for (int i = 0; i < mChatMsg.Length; i++)
            {
                mDataByte[5 + 1 + i] = mChatMsg[i];
            }

            return mDataByte;
        }
    }
}
