using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Sockets;
using LspSocketLibrary;

namespace AsyncChatServer
{
    class PacketHandler
    {
        //패킷 핸들링
        static public void Handle_Packet(ushort type, byte[] processBuffer, PacketSocket sock)
        {
            switch ((ePt_Type)type)
            {
                case ePt_Type.PT_CHAT_MSG:
                    PacketHandler.Handle_ChatMsg(processBuffer, sock);
                    break;
                case ePt_Type.PT_LOGIN:
                    PacketHandler.Handle_LogIn(processBuffer, sock);
                    break;
                default:
                    break;
            }
        }
        //채팅 메세지
        static public void Handle_ChatMsg(byte[] databyte, PacketSocket client)
        {
            try
            {
                lock (client)
                {
                    Pt_ChatMsg ptChatMsg = new Pt_ChatMsg(databyte);
                    string strMsg = Encoding.Default.GetString(ptChatMsg.GetChatMsg());

                    client.BroadCast(databyte, ptChatMsg.GetSize());
                    Console.WriteLine("From {0} CHAT_MSG: {1}", client.GetSocket().Handle, strMsg);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message.ToString());
            }
        }

        //로그인
        static public void Handle_LogIn(byte[] databyte, PacketSocket client)
        {
            try
            {
                lock (client)
                {
                    Pt_LogIn ptLogIn = new Pt_LogIn(databyte);
                    string strID = Encoding.Default.GetString(ptLogIn.GetID());
                    string strPW = Encoding.Default.GetString(ptLogIn.GetPW());

                    int index = 0;
                    while (strID[index++] != '\0') ;
                    strID = strID.Substring(0, index - 1);

                    index = 0;
                    while (strPW[index++] != '\0') ;
                    strPW = strPW.Substring(0, index - 1);


                    if (SQLDB_LogIn.GetInstance().IsLogInOK(strID, strPW) == true)
                    {
                        Pt_LogInAck ptLogInAck = new Pt_LogInAck(eLogInState.SUCESS);
                        client.Send(ptLogInAck.GetBytes(), ptLogInAck.GetSize());
                    }
                    else
                    {
                        Pt_LogInAck ptLogInAck = new Pt_LogInAck(eLogInState.FAIL);
                        client.Send(ptLogInAck.GetBytes(), ptLogInAck.GetSize());
                        client.CloseSocket();
                    }

                    Console.WriteLine("From {0} LOGIN ID {1} PW {2}", client.GetSocket().Handle, strID, strPW);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message.ToString());
            }
        }
    }
}
