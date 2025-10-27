using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Sockets;

namespace LspSocketLibrary
{
    public delegate void PacketHandlerEvent(ushort type, byte[] processBuffer, PacketSocket sock);

    public class PacketSocket : TcpClientSocket
    {
        protected int mStreamBufferProcessPoint = 0;
        //헤더(4) = 사이즈(2) + 타입(2)
        protected const int mHeaderSizeSize = 2;
        protected const int mHeaderTypeSize = 2;
        protected byte[] mProcessBuffer;
        protected PacketHandlerEvent mPacketHandler = null;

        public PacketSocket()
        {
            mProcessBuffer = new byte[mTempStreamBufferSize];
        }

        public PacketSocket(Socket o)
        {
            mFdes = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            mStreamBuffer = new byte[mStreamBufferSize];
            mProcessBuffer = new byte[mTempStreamBufferSize];
            mFdes = o;
        }

        //2011/02/01 이승표
        //1차 리팩토링
        public void SetPacketHandleEvent(PacketHandlerEvent o)
        {
            mPacketHandler = o;
        }

        //2011/02/01 이승표
        //1차 리팩토링
        public PacketHandlerEvent GetPacketHandleEvent()
        {
            return mPacketHandler;
        }

        public int IsAbleToProcess()
        {
            int size1, size2, size;

            //적어도 4바이트 이상은 받아야 한다.
            if ((mHeaderSizeSize + mHeaderTypeSize) <= mStreamBufferCurrentSize)
            {
                //처리 포인트가 스트림 버퍼 끝 까지 갔다면, 버퍼의 맨 처음부터 다시 시작한다.
                if (mStreamBufferSize <= mStreamBufferProcessPoint)
                {
                    size1 = mStreamBuffer[0];
                    size2 = mStreamBuffer[1];
                }
                else
                {
                    //그렇지 않다면 현재의 처리 포인트 부터 읽어 준다.
                    size1 = mStreamBuffer[mStreamBufferProcessPoint];

                    //그 다음 처리 포인트가 링 버퍼 특성상 바로 앞으로 와야 하는가?
                    if (mStreamBufferSize <= (mStreamBufferProcessPoint + 1))
                        size2 = mStreamBuffer[0];
                    else
                        size2 = mStreamBuffer[mStreamBufferProcessPoint + 1];
                }
                
                //패킷의 사이즈를 구해준다.
                size = (size2 * 256) + size1;

                //하나의 유효한 패킷이 들어 왔는가?
                if (size <= mStreamBufferCurrentSize)
                    return size;
                else
                    return -1;
            }

            return -1;
        }

        public void RunProcess()
        {
            int i, size, type1, type2, type;
            
            //하나의 패킷이 완료 되었는가?
            size = IsAbleToProcess();
            if (-1 == size)
                return;

            //프로세스 버퍼의 청소
            for (i = 0; i < mProcessBuffer.Length; i++)
            {
                mProcessBuffer[i] = 0;
            }

            //프로세스 버퍼로 하나의 패킷을 옮긴다.
            for(i = 0; i < size; i++)
            {
                if (mStreamBufferSize <= mStreamBufferProcessPoint)
                    mStreamBufferProcessPoint = 0;

                mProcessBuffer[i] = mStreamBuffer[mStreamBufferProcessPoint];
                mStreamBufferProcessPoint++;
            }

            //스트림버퍼에서 패킷 사이즈 만큼 현재 데이터 길이를 빼 준다.
            mStreamBufferCurrentSize -= size;

            //얻은 패킷에서, 패킷의 타입을 타입을 계산한다.
            type1 = mProcessBuffer[mHeaderSizeSize];
            type2 = mProcessBuffer[mHeaderSizeSize + 1];

            type = (type2 * 256) + type1;

            //2011/02/01 이승표
            //1차 리팩토링
            //타입에 따른 패킷 처리를 해 준다.
            mPacketHandler((ushort)type, mProcessBuffer, this);
        }

    }
}
