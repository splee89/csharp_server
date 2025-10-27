using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace LspSocketLibrary
{
    public class TcpServerSocket : TcpBaseSocket
    {
        protected int mServerPort = 41642;
        protected int mOnceListen = 10;
        protected int mThreadJoinTime = 1000;
        protected int mPollSeconds = 1;

        protected int mStreamBufferCurrentPoint = 0;
        protected int mStreamBufferCurrentSize = 0;

        protected TcpClientSocketManager mTcpClientList;

        protected Thread mAccpetThread = null;
        protected bool mIsAcceptStop = false;

        //2011/02/01 이승표
        //1차 리팩토링
        protected PacketHandlerEvent mPacketHandler = null;

        //2011/01/24 이승표
        //비동기 용
        protected AsyncCallback mAcceptAsyncCallback = null;
        protected AsyncCallback mReceiveAsyncCallback = null;


        public TcpServerSocket(int port, bool async)
        {
            mAsyncMode = async;
            mServerPort = port;

            mFdes = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            mTcpClientList = (TcpClientSocketManager)new TcpClientSocketManager();

            //2011/01/24 이승표
            //비동기 용
            mAcceptAsyncCallback = new AsyncCallback(EndAcceptClient);
            mReceiveAsyncCallback = new AsyncCallback(EndRecvClient);
        }

        ~TcpServerSocket()
        {
        }

        //2011/02/01 이승표
        //1차 리팩토링
        public void SetClientPacketHandleEvent(PacketHandlerEvent o)
        {
            mPacketHandler = o;
        }

        //2011/02/01 이승표
        //1차 리팩토링
        public PacketHandlerEvent GetClientPacketHandleEvent()
        {
            return mPacketHandler;
        }


        //2011/01/24 이승표
        //비동기 용
        public void AcceptStart()
        {
            if (mAsyncMode == true)
            {
                BeginAcceptClientManager();
            }
            else
            {
                AcceptThreadStart();
            }
        }

        public void AcceptThreadStart()
        {
            if (null == mAccpetThread)
            {
                mAccpetThread = new Thread(new ThreadStart(AcceptThread));
                mAccpetThread.IsBackground = true;
                mAccpetThread.Start();
            }
        }

        //2011/01/24 이승표
        //비동기 용
        public void BeginAcceptClientManager()
        {
            mFdes.BeginAccept(mAcceptAsyncCallback, mFdes);
        }

        //2011/01/24 이승표
        //비동기 용
        public void EndAcceptClient(IAsyncResult ar)
        {
            Socket listenSocket = (Socket)ar.AsyncState;
            Socket cltSocket = listenSocket.EndAccept(ar);
            PacketSocket tcpPacketSocket = new PacketSocket(cltSocket);
            //2011/02/01 이승표
            //1차 리팩토링
            //패킷 핸들러 델리게이트 추가
            tcpPacketSocket.SetPacketHandleEvent(mPacketHandler);
            tcpPacketSocket.SetClientManager(mTcpClientList);
            tcpPacketSocket.SetServerSocket(this);
            tcpPacketSocket.GetSocket().BeginReceive(tcpPacketSocket.GetTempStreamBuffer(), 0, PacketSocket.mTempStreamBufferSize, SocketFlags.None, mReceiveAsyncCallback, tcpPacketSocket);

            mTcpClientList.Add((TcpClientSocket)tcpPacketSocket);

            mFdes.BeginAccept(mAcceptAsyncCallback, mFdes);
        }

        public void AcceptThreadEnd()
        {
            if (null != mAccpetThread)
            {
                mAccpetThread.Join(mThreadJoinTime);
                if (mAccpetThread.IsAlive)
                    mAccpetThread.Abort();

                mAccpetThread = null;
            }
        }

        public void AcceptThread()
        {
            while (true != mIsAcceptStop)
            {
                Socket Sock = mFdes.Accept();

                PacketSocket Client = new PacketSocket(Sock);
                //2011/02/01 이승표
                //1차 리팩토링
                //패킷 핸들러 델리게이트 추가
                Client.SetPacketHandleEvent(mPacketHandler);
                Client.SetClientManager(mTcpClientList);
                Client.SetServerSocket(this);

                mTcpClientList.Add((TcpClientSocket)Client);
            }
        }

        public void Poll()
        {
            lock (mTcpClientList)
            {
                PacketSocket Client = null;
                for (int i = 0; i < mTcpClientList.GetCount(); i++)
                {

                    Client = (PacketSocket)mTcpClientList.Get(i);
                    if (Client.GetSocket() != null)
                    {
                        if (true == Client.GetSocket().Poll(mPollSeconds, SelectMode.SelectRead))
                        {
                            try
                            {
                                Client.RecvToStreamBuffer();
                            }
                            catch (Exception e)
                            {
                                //연결이 끊겼다. 여기서 연결 끊김 처리를 해 주면 된다.
                                mTcpClientList.Remove(Client);

                                Console.WriteLine("From {0} {1}", Client.GetSocket().Handle, e.Message);

                                Client.CloseSocket();
                                Client = null;

                                return;
                            }
                        }
                    }
                }
            }
        }

        //2011/01/24 이승표
        //비동기 용
        public void BeginRecvClientManager()
        {
            lock (mTcpClientList)
            {
                PacketSocket Client = null;
                for (int i = 0; i < mTcpClientList.GetCount(); i++)
                {
                    Client = (PacketSocket)mTcpClientList.Get(i);
                    if (Client.GetSocket() != null)
                    {
                        if (Client.IsAbleToRecv() == true)
                        {
                            Client.GetSocket().BeginReceive(Client.GetTempStreamBuffer(), 0, TcpClientSocket.mTempStreamBufferSize, SocketFlags.None, mReceiveAsyncCallback, Client);
                        }
                    }
                }
            }
        }

        //2011/01/24 이승표
        //비동기 용
        public void EndRecvClient(IAsyncResult ar)
        {
            PacketSocket Client = (PacketSocket)ar.AsyncState;
            SocketError errorCode = SocketError.Success;
            try
            {
                int size = Client.GetSocket().EndReceive(ar);

                //원격에서 연결을 종료했다.
                if (size <= 0)
                {
                    Console.WriteLine("From {0} : 호스트 연결이 끊겼습니다.", Client.GetSocket().Handle);
                    Client.GetSocket().Shutdown(SocketShutdown.Both);
                    Client.GetSocket().Close();
                    mFdes.BeginAccept(mAcceptAsyncCallback, mFdes);
                }
                else
                {
                    //2011/02/01 이승표
                    //1차 리팩토링
                    //SocketError를 out을 통해 반환한다.
                    Client.RecvToStreamBufferForAsync(size);
                    Client.GetSocket().BeginReceive(Client.GetTempStreamBuffer(), 0, TcpClientSocket.mTempStreamBufferSize, SocketFlags.None, out errorCode, mReceiveAsyncCallback, Client);
                    Client.RunProcess();
                }
            }
            catch (Exception e)
            {
                lock (mTcpClientList)
                {
                    if (Client != null)
                    {
                        mTcpClientList.Remove(Client);

                        if (Client.GetSocket() != null)
                        {
                            Console.WriteLine("From {0} : {1}", Client.GetSocket().Handle, e.Message.ToString());
                            Console.WriteLine("From {0} : {1}", Client.GetSocket().Handle, errorCode.GetType().ToString());
                            Console.WriteLine("From {0} : 호스트 연결이 끊겼습니다.", Client.GetSocket().Handle);

                            Client.GetSocket().Shutdown(SocketShutdown.Both);
                            Client.GetSocket().Close();
                            Client.SetSocket(null);
                        }
                    }
                }
            }
        }

        public void ProcessPacket()
        {
            lock (mTcpClientList)
            {
                for (int i = 0; i < mTcpClientList.GetCount(); i++)
                {
                    PacketSocket Client = (PacketSocket)mTcpClientList.Get(i);
                    if (Client != null)
                        Client.RunProcess();
                }
            }
        }

        //2011/01/24 이승표
        //비동기 용
        public void Update()
        {
            if (mAsyncMode == true)
            {
            }
            else
            {
                Poll();
                ProcessPacket();
            }
        }

        public bool Connect(string host, int port)
        {
            mFdes.Connect(host, port);

            if (mFdes.Connected)
                return true;

            return false;
        }

        public void Bind()
        {
            IPEndPoint serverEndPoint = new IPEndPoint(IPAddress.Any, mServerPort);
            mFdes.Bind(serverEndPoint);
        }

        public void Listen()
        {
            mFdes.Listen(mOnceListen);
        }

        public int Send(byte[] o, int size)
        {
            return mFdes.Send(o, size, SocketFlags.None);
        }

        public int Recv(byte[] o, int size)
        {
            return mFdes.Receive(o, size, SocketFlags.None);
        }

        public void BroadCast(byte[] o, int size)
        {
            lock (mTcpClientList)
            {
                if (size > 0)
                {
                    for (int i = 0; i < mTcpClientList.GetCount(); i++)
                    {
                        TcpClientSocket Client = mTcpClientList.Get(i);
                        Client.Send(o, size);
                    }
                }
            }
        }
    }
}
