using System;
using System.Collections.Generic;
using System.Text;

namespace LspSocketLibrary
{
    public abstract class Pt_General
    {
        //헤더(4) = 사이즈(2) + 타입(2) + 바이트 배열(가변)
        protected ushort mSize = 0; //헤더
        protected ushort mKind = 0; //사이즈
        protected ushort mDefaultSize = 4;

        protected byte[] mDataByte = null; //바이트 배열
        public abstract void PutBytes(byte[] databyte);
        public abstract byte[] GetBytes();

        public ushort GetSize()
        {
            return mSize;
        }

        public ushort GetKind()
        {
            return mKind;
        }
    }
}
