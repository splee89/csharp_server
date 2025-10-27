using System;
using System.Net;
using System.Net.Sockets;

namespace LspSocketLibrary
{
    public class TcpBaseSocket
    {
        //비동기 모드 : true / false
        protected  bool mAsyncMode = false;
        protected  Socket mFdes = null;

        //2011/01/24 이승표
        //비동기 용
        public void SetAsyncMode(bool o)
        {
            mAsyncMode = o;
        }

        //2011/01/24 이승표
        //비동기 용
        public bool GetAsyncMode()
        {
            return mAsyncMode;
        }
    }
}
