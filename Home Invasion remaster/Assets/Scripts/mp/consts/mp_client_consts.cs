using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class mp_client_consts : MonoBehaviour
{
    public enum packet_types
    {
        SEND,
        REPLY
    };

    public enum special_packet_data
    {
        None = -999
    };
}
