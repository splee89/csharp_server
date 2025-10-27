using System;
using System.Collections.Generic;
using System.Text;
using LspSocketLibrary;

namespace ChatClient
{
    public class PacketHandler
    {
        //폼을 업데이트 할 일이 있을 때 사용한다.
        public static ChatForm mForm = null;

        //패킷 핸들링
        static public void Handle_Packet(ushort type, byte[] processBuffer, PacketSocket sock)
        {
            //타입에 따른 패킷 처리를 해 준다.
            switch ((ePt_Type)type)
            {
                case ePt_Type.PT_CHAT_MSG:
                    PacketHandler.Handle_ChatMsg(processBuffer, sock);
                    break;
                case ePt_Type.PT_LOGIN_ACK:
                    PacketHandler.Handle_LogInAck(processBuffer, sock);
                    break;
                default:
                    break;
            }
        }

        static public void Handle_LogInAck(byte[] databyte, PacketSocket client)
        {
            Pt_LogInAck ptLogInAck = new Pt_LogInAck(databyte);
            if (ptLogInAck.GetLogInState() == eLogInState.SUCESS)
            {
                ChatForm.m_bIsLogin = true;
                mForm.MessageBox_Show("로그인 성공");
            }
            else
            {
                ChatForm.m_bIsLogin = false;
                mForm.MessageBox_Show("ID와 PW를 확인해 주세요.");
            }
        }

        static public void Handle_ChatMsg(byte[] databyte, PacketSocket client)
        {
            Pt_ChatMsg ptChatMsg = new Pt_ChatMsg(databyte);
            string strMsg = Encoding.Default.GetString(ptChatMsg.GetChatMsg());

            mForm.lb_ChatList_AddString(strMsg);
        }

    }
}
