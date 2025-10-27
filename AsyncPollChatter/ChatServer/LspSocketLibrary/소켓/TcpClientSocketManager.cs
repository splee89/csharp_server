using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Threading;


namespace LspSocketLibrary
{
    public class TcpClientSocketManager
    {
        private int mClientInitailNum = 1000;

        List<TcpClientSocket> mClientList;

        public TcpClientSocketManager()
        {
            mClientList = new List<TcpClientSocket>(mClientInitailNum);
        }

        public void Add(TcpClientSocket o)
        {
            lock (mClientList)
            {
                mClientList.Add(o);
            }
        }

        public void Remove(TcpClientSocket o)
        {
            lock (mClientList)
            {
                mClientList.Remove(o);
            }
        }

        public TcpClientSocket Get(int o)
        {
            lock (mClientList)
            {
                return (TcpClientSocket)mClientList[o];
            }
        }

        public int GetCount()
        {
            lock (mClientList)
            {
                return mClientList.Count;
            }
        }

    }
}
