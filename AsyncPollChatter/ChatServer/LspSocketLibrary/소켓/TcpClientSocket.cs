using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace LspSocketLibrary
{
    public class TcpClientSocket : TcpBaseSocket
    {
        public static int mStreamBufferSize = 1024 * 10;
        public static int mTempStreamBufferSize = 1024;

        protected byte[] mStreamBuffer = null;
        protected byte[] mTempStreamBuffer = null;

        protected int mStreamBufferCurrentPoint = 0;
        protected int mStreamBufferCurrentSize = 0;

        protected TcpServerSocket mServer = null;
        protected TcpClientSocketManager mClientMgr = null;

        //2011/01/24 이승표
        //비동기 용
        protected AsyncCallback mSendAsyncCallback = null;

        public TcpClientSocket()
        {
            mFdes = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            mStreamBuffer = new byte[mStreamBufferSize];
            mTempStreamBuffer = new byte[mTempStreamBufferSize];

            //2011/01/24 이승표
            //비동기 용
            mSendAsyncCallback = new AsyncCallback(EndSendClient);
        }

        public TcpClientSocket(Socket o)
        {
            mFdes = o;
            mStreamBuffer = new byte[mStreamBufferSize];
            mTempStreamBuffer = new byte[mTempStreamBufferSize];

            //2011/01/24 이승표
            //비동기 용
            mSendAsyncCallback = new AsyncCallback(EndSendClient);
        }

        ~TcpClientSocket()
        {
        }

        public void SetTempStreamBuffer(byte[] o)
        {
            mTempStreamBuffer = o;
        }

        public byte[] GetTempStreamBuffer()
        {
            return mTempStreamBuffer;
        }

        public void SetSocket(Socket o)
        {
            mFdes = o;
        }

        public Socket GetSocket()
        {
            return mFdes;
        }

        public void SetClientManager(TcpClientSocketManager o)
        {
            mClientMgr = o;
        }

        public TcpClientSocketManager GetClientManager()
        {
            return mClientMgr;
        }

        public TcpServerSocket GetServerSocket()
        {
            return mServer;
        }

        public void SetServerSocket(TcpServerSocket o)
        {
            mServer = o;
        }

        public bool Connect(string host, int port)
        {
            mFdes.Connect(host, port);

            if (mFdes.Connected)
                return true;

            return false;
        }

        public void CloseSocket()
        {
            try
            {
                mFdes.Shutdown(SocketShutdown.Both);
                mFdes.Close();
                mFdes = null;
            }
            catch (Exception e)
            {
                if(mFdes != null)
                    Console.WriteLine("From {0} : {1}", mFdes.Handle, e.Message.ToString());
                else
                    Console.WriteLine("From Null : {0}", mFdes.Handle, e.Message.ToString());
            }
        }

        public int Send(byte[] o, int size)
        {
            try
            {
                return mFdes.Send(o, size, SocketFlags.None);
            }
            catch (Exception e)
            {
                if (mFdes != null)
                    Console.WriteLine("From {0} : {1}", mFdes.Handle, e.Message.ToString());
                else
                    Console.WriteLine("From Null : {0}", mFdes.Handle, e.Message.ToString());

                return -1;
            }
        }

        //2011/01/24 이승표
        //비동기 용
        public IAsyncResult BeginSendClient(byte[] o, int size)
        {
            try
            {
                return mFdes.BeginSend(o, 0, size, SocketFlags.None, mSendAsyncCallback, this);
            }
            catch (Exception e)
            {
                if (mFdes != null)
                    Console.WriteLine("From {0} : {1}", mFdes.Handle, e.Message.ToString());
                else
                    Console.WriteLine("From Null : {0}", mFdes.Handle, e.Message.ToString());

                return null;
            }
        }

        //2011/01/24 이승표
        //비동기 용
        public void EndSendClient(IAsyncResult ar)
        {
        }

        public int Recv(byte[] o, int size)
        {
            return mFdes.Receive(o, size, SocketFlags.None);
        }

        public void BroadCast(byte[] o, int size)
        {
            mServer.BroadCast(o, size);
        }

        public bool IsAbleToRecv()
        {
            if (mTempStreamBufferSize <= (mStreamBufferSize - mStreamBufferCurrentSize))
                return true;
          
            return false;
        }

        public int RecvToStreamBuffer()
        {
            if (mFdes.Connected)
            {
                // mTempStreamBufferSize만큼의 여유 공간이 있을때만 Receive해 준다.
                if (IsAbleToRecv() == true)
                {
                    //Receive후 링 버퍼에 받은 것을 쌓아준다. 
                    int nSize = mFdes.Receive(mTempStreamBuffer, 0, mTempStreamBufferSize, SocketFlags.None);
                    for (int i = 0; i < nSize; i++)
                    {
                        mStreamBuffer[mStreamBufferCurrentPoint] = mTempStreamBuffer[i];
                        mStreamBufferCurrentPoint++;

                        if (mStreamBufferSize <= mStreamBufferCurrentPoint)
                            mStreamBufferCurrentPoint = 0;
                    }

                    //받은 크기만큼 현재 링 버퍼 데이터 크기를 더 해준다.
                    mStreamBufferCurrentSize += nSize;
                    return nSize;
                }
            }

            return -1;
        }

        //2011/01/24 이승표
        //비동기 용
        public int RecvToStreamBufferForAsync(int size)
        {
            if (mFdes.Connected)
            {
                //Receive후 링 버퍼에 받은 것을 쌓아준다. 
                for (int i = 0; i < size; i++)
                {
                    mStreamBuffer[mStreamBufferCurrentPoint] = mTempStreamBuffer[i];
                    mStreamBufferCurrentPoint++;

                    if (mStreamBufferSize <= mStreamBufferCurrentPoint)
                        mStreamBufferCurrentPoint = 0;
                }

                //받은 크기만큼 현재 링 버퍼 데이터 크기를 더 해준다.
                mStreamBufferCurrentSize += size;
                return size;
            }

            return -1;
        }
    }
}
    
