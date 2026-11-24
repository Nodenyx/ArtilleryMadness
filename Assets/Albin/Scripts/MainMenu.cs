using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

public class MainMenu : MonoBehaviour
{
    private string ip = "127.0.0.1";
    private string port = "7777";

    [SerializeField]
    private GameObject networkManager;

    [SerializeField]
    private GameObject UI;

    public void SetIp(string inIp)
    {
        if (!string.IsNullOrWhiteSpace(inIp))
            ip = inIp.Trim();
    }

    public void SetPort(string inPort)
    {
        if (!string.IsNullOrWhiteSpace(inPort))
            port = inPort.Trim();
    }

    private ushort GetPort()
    {
        return ushort.TryParse(port, out ushort result) ? result : (ushort)7777;
    }

    public void StartClient()
    {
        UnityTransport transport = networkManager.GetComponent<UnityTransport>();
        transport.SetConnectionData(ip, GetPort());

        networkManager.GetComponent<NetworkManager>().StartClient();
        UI.SetActive(false);
    }

    public void StartServer()
    {
        UnityTransport transport = networkManager.GetComponent<UnityTransport>();
        transport.SetConnectionData("127.0.0.1", GetPort(), "0.0.0.0");

        networkManager.GetComponent<NetworkManager>().StartServer();
        UI.SetActive(false);
    }

    public void StartHost()
    {
        UnityTransport transport = networkManager.GetComponent<UnityTransport>();
        transport.SetConnectionData("127.0.0.1", GetPort(), "0.0.0.0");

        networkManager.GetComponent<NetworkManager>().StartHost();
        UI.SetActive(false);
    }
}