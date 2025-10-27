using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using LspSocketLibrary;

namespace ChatClient
{
    public partial class ChatForm : Form
    {
        public static bool m_bIsConnect;
        public static bool m_bIsLogin;

        static public PacketSocket client;
        public ChatForm()
        {
            InitializeComponent();

            m_bIsConnect = false;
            m_bIsLogin = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //패킷 핸들러에서 폼을 업데이트 할 일이 있을 때 사용한다.
            PacketHandler.mForm = this;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (client.GetSocket().Poll(30, System.Net.Sockets.SelectMode.SelectRead))
                client.RecvToStreamBuffer();

            client.RunProcess();
        }

        private void btn_LogIn_Click(object sender, EventArgs e)
        {
            if (m_bIsLogin == false)
            {
                if (tb_ID.Text.Length > 0 && tb_PW.Text.Length > 0)
                {

                    client = new PacketSocket();
                    if (client.Connect("127.0.0.1", 41642) == true)
                    {
                        //접속 되었다.
                        m_bIsConnect = true;
                        client.SetPacketHandleEvent((PacketHandlerEvent)PacketHandler.Handle_Packet);

                        Thread.Sleep(100);

                        //ID와 PW를 전송한다.
                        byte[] id = Encoding.Default.GetBytes(tb_ID.Text);
                        byte[] pw = Encoding.Default.GetBytes(tb_PW.Text);

                        Pt_LogIn ptLogIn = new Pt_LogIn(id, pw);
                        client.Send(ptLogIn.GetBytes(), ptLogIn.GetSize());

                        //Packet 핸들러 시작
                        timer1.Start();
                    }
                    else
                    {
                        client.CloseSocket();
                        MessageBox.Show("로그인 실패, IP와 Port를 확인해 주세요.");
                    }
                }
                else
                {
                    MessageBox.Show("ID와 PW를 입력해 주세요.");
                }
            }
            else
            {
                MessageBox.Show("이미 로그인 하셨습니다.");
            }
        }

        private void tb_Chat_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (m_bIsLogin == true)
            {
                char ch = e.KeyChar;
                if (ch == '\r' || ch == '\n')
                {
                    byte[] msg = Encoding.Default.GetBytes(tb_Chat.Text);
                    if (msg.Length <= Pt_ChatMsg.iMaxMsgLen)
                    {
                        Pt_ChatMsg ptMsg = new Pt_ChatMsg(msg, eChatState.ROOM);
                        client.Send(ptMsg.GetBytes(), ptMsg.GetSize());

                        tb_Chat.Text = "";
                        tb_Chat.Invalidate();
                    }
                    else
                    {
                        MessageBox.Show("영문 기준 256자 이상의 문자열은 전송할 수 없습니다.");
                    }
                }
            }
            else
            {
                //로그인 되어 있지 않다면 아무것도 처리하지 못 하게 한다.
                e.Handled = true;
            }
        }

        public void lb_ChatList_AddString(string strOne)
        {
            lb_ChatList.Items.Insert(lb_ChatList.Items.Count, strOne);
            lb_ChatList.SetSelected(lb_ChatList.Items.Count - 1, true);

            lb_ChatList.Refresh();
        }

        public void MessageBox_Show(object o)
        {
            MessageBox.Show((string)o);
        }
    }
}