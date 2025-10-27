using System;
using System.Collections.Generic;
using System.Text;
using LspSocketLibrary;

namespace AsyncChatServer
{
    class Program
    {
        private static TcpServerSocket svr;
        static void Main(string[] args)
        {
            //로그인 DB 열기
            if (SQLDB_LogIn.GetInstance().OpenDB() == false)
                return;

            //서버 열나게 돌리기
            svr = new TcpServerSocket(41642, true);
            svr.Bind();
            svr.Listen();

            //2011/02/01 이승표
            //1차 리팩토링
            //패킷 핸들러를 델리게이트로 지정한다.
            svr.SetClientPacketHandleEvent((PacketHandlerEvent)PacketHandler.Handle_Packet);
           
            svr.AcceptStart();
            while (true)
            {
                svr.Update();
            }

        }
    }
}
