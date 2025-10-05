using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Diagnostics;
using UnityEngine.SceneManagement;
using System.Threading.Tasks;
using System.Net;
using System.Net.Sockets;
using Newtonsoft.Json;
using System.Text;

public class online_ffa_ui : MonoBehaviour
{
    public Button QuickJoin, Host, ShowTutorial;
    public Toggle Lan;

    public class jsonpacket
    {
        public string ip { get; set; }
        public int type { get; set; }
        public string username { get; set; }
        public double playerx { get; set; }
        public double playery { get; set; }
        public double playerz { get; set; }
        public double gunposx { get; set; }
        public double gunposy { get; set; }
        public double gunposz { get; set; }
        public double gunrotx { get; set; }
        public double gunroty { get; set; }
        public double gunrotz { get; set; }
        public bool isingame { get; set; }
        public bool areyoutheretest { get; set; }
    }

    static UdpClient udpServer = new UdpClient(5005);
    static IPEndPoint remoteEndPoint;
    private string username;

    private void Start()
    {
        UnityEngine.Debug.Log(1);
        if (PlayerPrefs.GetString("username", "null") == "null")
        {
            UnityEngine.Debug.Log(2);
            int.TryParse(Time.time.ToString(), out int s);
            PlayerPrefs.SetString("username", $"{System.Environment.UserName}_{s}");
            UnityEngine.Debug.Log(3);
        }
        username = PlayerPrefs.GetString("username");

        QuickJoin.onClick.AddListener(() => ButtonClicked(1));
        Host.onClick.AddListener(() => ButtonClicked(2));
        ShowTutorial.onClick.AddListener(() => ButtonClicked(3));
    }

    private void ButtonClicked(int type)
    {
        switch (type)
        {
            case 1:
                Task.Run(() => ListenForUdpPackets(username));
                SendBroadcastPackets(username);
                break;
            case 2:
                globalvars.mp_lan_ip = "host";
                SceneManager.LoadScene(6);
                break;
            case 3:
                Process.Start(globalvars.mp_tutorial_path);
                break;
            default:
                break;
        }
    }

    private static async Task ListenForUdpPackets(string username)
    {
        try
        {
            while (true)
            {
                UdpReceiveResult receivedResult = await udpServer.ReceiveAsync();
                byte[] receivedBytes = receivedResult.Buffer;
                string receivedData = Encoding.ASCII.GetString(receivedBytes);
                jsonpacket obj = JsonConvert.DeserializeObject<jsonpacket>(receivedData);

                if (obj.type == (int)mp_client_consts.packet_types.REPLY)
                {
                    globalvars.mp_lan_ip = receivedResult.RemoteEndPoint.Address.ToString();
                    SceneManager.LoadScene(6);
                }
                else
                {
                    jsonpacket replyPacket = new jsonpacket
                    {
                        ip = receivedResult.RemoteEndPoint.ToString(),
                        type = (int)mp_client_consts.packet_types.REPLY,
                        username = username,
                        playerx = (int)mp_client_consts.special_packet_data.None,
                        playery = (int)mp_client_consts.special_packet_data.None,
                        playerz = (int)mp_client_consts.special_packet_data.None,
                        gunposx = (int)mp_client_consts.special_packet_data.None,
                        gunposy = (int)mp_client_consts.special_packet_data.None,
                        gunposz = (int)mp_client_consts.special_packet_data.None,
                        gunrotx = (int)mp_client_consts.special_packet_data.None,
                        gunroty = (int)mp_client_consts.special_packet_data.None,
                        gunrotz = (int)mp_client_consts.special_packet_data.None,
                        isingame = false
                    };

                    string replyData = JsonConvert.SerializeObject(replyPacket);
                    byte[] sendBytes = Encoding.ASCII.GetBytes(replyData);
                    await udpServer.SendAsync(sendBytes, sendBytes.Length, receivedResult.RemoteEndPoint);
                }
            }
        }
        catch (System.Exception ex)
        {
            UnityEngine.Debug.LogError($"Error receiving UDP packet {ex.Message}");
        }
    }

    private async void SendBroadcastPackets(string username)
    {
        for (int a = 0; a < 256; a++)
        {
            for (int b = 0; b < 256; b++)
            {
                if (IPAddress.TryParse($"192.168.{a}.{b}", out IPAddress ip))
                {
                    remoteEndPoint = new IPEndPoint(ip, 5005);

                    jsonpacket sendPacket = new jsonpacket
                    {
                        ip = remoteEndPoint.ToString(),
                        type = (int)mp_client_consts.packet_types.SEND,
                        username = username,
                        playerx = (int)mp_client_consts.special_packet_data.None,
                        playery = (int)mp_client_consts.special_packet_data.None,
                        playerz = (int)mp_client_consts.special_packet_data.None,
                        gunposx = (int)mp_client_consts.special_packet_data.None,
                        gunposy = (int)mp_client_consts.special_packet_data.None,
                        gunposz = (int)mp_client_consts.special_packet_data.None,
                        gunrotx = (int)mp_client_consts.special_packet_data.None,
                        gunroty = (int)mp_client_consts.special_packet_data.None,
                        gunrotz = (int)mp_client_consts.special_packet_data.None,
                        isingame = false,
                        areyoutheretest = true
                    };

                    string sendData = JsonConvert.SerializeObject(sendPacket);
                    byte[] sendBytes = Encoding.ASCII.GetBytes(sendData);
                    try
                    {
                        await udpServer.SendAsync(sendBytes, sendBytes.Length, remoteEndPoint);
                    }
                    catch
                    {
                        UnityEngine.Debug.LogError($"Error sending UDP packet");
                    }
                }
            }
        }
    }

    private void OnDestroy()
    {
        udpServer.Close();
    }
}
