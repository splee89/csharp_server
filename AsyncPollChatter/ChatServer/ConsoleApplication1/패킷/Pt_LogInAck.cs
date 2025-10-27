using System;
using System.Collections.Generic;
using System.Text;
using LspSocketLibrary;

namespace AsyncChatServer
{
    enum eLogInState
    {
        SUCESS = 0,
        FAIL,
        END_STATE
    }

    class Pt_LogInAck : Pt_General
    {
        ushort  mLogInState;

        public Pt_LogInAck(byte[] databyte)
        {
            PutBytes(databyte);
        }

        public Pt_LogInAck(eLogInState eLogInState_)
        {
            mSize = (ushort)(mDefaultSize + 2); //mDefaultSize + mLogInState
            mKind = (ushort)ePt_Type.PT_LOGIN_ACK;

            mLogInState = (ushort)eLogInState_;
        }

        public void SetLogInState(eLogInState o)
        {
            mLogInState = (ushort)o;
        }

        public eLogInState GetLogInState()
        {
            return (eLogInState)mLogInState;
        }

        public override void PutBytes(byte[] databyte)
        {

            mLogInState = (ushort)((databyte[5] * 256) + databyte[4]);
        }

        public override byte[] GetBytes()
        {
            mDataByte = new byte[mSize];

            int iLogInState1, iLogInState2;

            iLogInState1 = mLogInState % 256;
            iLogInState2 = mLogInState / 256;

            mDataByte[0] = (byte)mSize;
            mDataByte[1] = 0;
            mDataByte[2] = (byte)mKind;
            mDataByte[3] = 0;
            mDataByte[4] = (byte)iLogInState1;
            mDataByte[5] = (byte)iLogInState2;

            return mDataByte;
        }
    }
}
