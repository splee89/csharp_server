using System;
using System.Collections.Generic;
using System.Text;
using LspSocketLibrary;


namespace AsyncChatServer
{
    class Pt_LogIn : Pt_General
    {
        public static int iMaxLen_ID = 10;
        public static int iMaxLen_PW = 10;

        byte[] mID = new byte[iMaxLen_ID];
        byte[] mPW = new byte[iMaxLen_PW];

        public Pt_LogIn(byte[] mDataByte)
        {
            PutBytes(mDataByte);
        }

        public Pt_LogIn(byte[] id, byte[] pw)
        {
            mID = id;
            mPW = pw;

            mSize = (ushort)(mDefaultSize + 10 + 10); //mDefaultmSize + mID + mPW
            mKind = (ushort)ePt_Type.PT_LOGIN;
        }

        public void SetID(byte[] o)
        {
            mID = o;
        }

        public void SetPW(byte[] o)
        {
            mPW = o;
        }

        public byte[] GetID()
        {
            return mID;
        }

        public byte[] GetPW()
        {
            return mPW;
        }

        public override void PutBytes(byte[] mDataByte)
        {
            for (int i = 0; i < iMaxLen_ID; i++)
                mID[i] = mDataByte[4 + i];

            for (int i = 0; i < iMaxLen_PW; i++)
                mPW[i] = mDataByte[4 + iMaxLen_ID + i];
        }

        public override byte[] GetBytes()
        {
            byte[] mDataByte = new byte[mSize];
            for (int i = 0; i < mDataByte.Length; i++)
                mDataByte[i] = 0;

            mDataByte[0] = (byte)mSize;
            mDataByte[1] = 0;
            mDataByte[2] = (byte)mKind;
            mDataByte[3] = 0;

            for (int i = 0; i < mID.Length; i++)
                mDataByte[3 + 1 + i] = mID[i];

            for (int i = 0; i < mPW.Length; i++)
                mDataByte[iMaxLen_ID + 3 + 1 + i] = mPW[i];

            return mDataByte;
        }
    }
}
