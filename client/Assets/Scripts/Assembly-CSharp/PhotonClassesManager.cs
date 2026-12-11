using System.Collections.Generic;
using ExitGames.Client.Photon;
using Photon;

public static class PhotonClassesManager
{
	private static List<PunBehaviour> behaviourList = new List<PunBehaviour>();

	private static int count = 0;

	public static void Add(PunBehaviour behaviour)
	{
		behaviourList.Add(behaviour);
		count = behaviourList.Count;
	}

	public static void SendMessage(PhotonNetworkingMessage method, params object[] parameters)
	{
		behaviourList.RemoveAll((PunBehaviour x) => x == null);
		count = behaviourList.Count;
		switch (method)
		{
		case PhotonNetworkingMessage.OnConnectedToPhoton:
		{
			for (int num24 = 0; num24 < count; num24++)
			{
				behaviourList[num24].OnConnectedToPhoton();
			}
			break;
		}
		case PhotonNetworkingMessage.OnLeftRoom:
		{
			for (int num8 = 0; num8 < count; num8++)
			{
				behaviourList[num8].OnLeftRoom();
			}
			break;
		}
		case PhotonNetworkingMessage.OnMasterClientSwitched:
		{
			for (int num16 = 0; num16 < count; num16++)
			{
				behaviourList[num16].OnMasterClientSwitched((PhotonPlayer)parameters[0]);
			}
			break;
		}
		case PhotonNetworkingMessage.OnPhotonCreateRoomFailed:
		{
			for (int num28 = 0; num28 < count; num28++)
			{
				behaviourList[num28].OnPhotonCreateRoomFailed(parameters);
			}
			break;
		}
		case PhotonNetworkingMessage.OnPhotonJoinRoomFailed:
		{
			for (int num20 = 0; num20 < count; num20++)
			{
				behaviourList[num20].OnPhotonJoinRoomFailed(parameters);
			}
			break;
		}
		case PhotonNetworkingMessage.OnCreatedRoom:
		{
			for (int num12 = 0; num12 < count; num12++)
			{
				behaviourList[num12].OnCreatedRoom();
			}
			break;
		}
		case PhotonNetworkingMessage.OnJoinedLobby:
		{
			for (int num4 = 0; num4 < count; num4++)
			{
				behaviourList[num4].OnJoinedLobby();
			}
			break;
		}
		case PhotonNetworkingMessage.OnLeftLobby:
		{
			for (int num26 = 0; num26 < count; num26++)
			{
				behaviourList[num26].OnLeftLobby();
			}
			break;
		}
		case PhotonNetworkingMessage.OnFailedToConnectToPhoton:
		{
			for (int num22 = 0; num22 < count; num22++)
			{
				behaviourList[num22].OnFailedToConnectToPhoton((DisconnectCause)(int)parameters[0]);
			}
			break;
		}
		case PhotonNetworkingMessage.OnDisconnectedFromPhoton:
		{
			for (int num18 = 0; num18 < count; num18++)
			{
				behaviourList[num18].OnDisconnectedFromPhoton();
			}
			break;
		}
		case PhotonNetworkingMessage.OnConnectionFail:
		{
			for (int num14 = 0; num14 < count; num14++)
			{
				behaviourList[num14].OnConnectionFail((DisconnectCause)(int)parameters[0]);
			}
			break;
		}
		case PhotonNetworkingMessage.OnPhotonInstantiate:
		{
			for (int num10 = 0; num10 < count; num10++)
			{
				behaviourList[num10].OnPhotonInstantiate((PhotonMessageInfo)parameters[0]);
			}
			break;
		}
		case PhotonNetworkingMessage.OnReceivedRoomListUpdate:
		{
			for (int num6 = 0; num6 < count; num6++)
			{
				behaviourList[num6].OnReceivedRoomListUpdate();
			}
			break;
		}
		case PhotonNetworkingMessage.OnJoinedRoom:
		{
			for (int num2 = 0; num2 < count; num2++)
			{
				behaviourList[num2].OnJoinedRoom();
			}
			break;
		}
		case PhotonNetworkingMessage.OnPhotonPlayerConnected:
		{
			for (int num27 = 0; num27 < count; num27++)
			{
				behaviourList[num27].OnPhotonPlayerConnected((PhotonPlayer)parameters[0]);
			}
			break;
		}
		case PhotonNetworkingMessage.OnPhotonPlayerDisconnected:
		{
			for (int num25 = 0; num25 < count; num25++)
			{
				behaviourList[num25].OnPhotonPlayerDisconnected((PhotonPlayer)parameters[0]);
			}
			break;
		}
		case PhotonNetworkingMessage.OnPhotonRandomJoinFailed:
		{
			for (int num23 = 0; num23 < count; num23++)
			{
				behaviourList[num23].OnPhotonRandomJoinFailed(parameters);
			}
			break;
		}
		case PhotonNetworkingMessage.OnConnectedToMaster:
		{
			for (int num21 = 0; num21 < count; num21++)
			{
				behaviourList[num21].OnConnectedToMaster();
			}
			break;
		}
		case PhotonNetworkingMessage.OnPhotonMaxCccuReached:
		{
			for (int num19 = 0; num19 < count; num19++)
			{
				behaviourList[num19].OnPhotonMaxCccuReached();
			}
			break;
		}
		case PhotonNetworkingMessage.OnPhotonCustomRoomPropertiesChanged:
		{
			for (int num17 = 0; num17 < count; num17++)
			{
				behaviourList[num17].OnPhotonCustomRoomPropertiesChanged((Hashtable)parameters[0]);
			}
			break;
		}
		case PhotonNetworkingMessage.OnPhotonPlayerPropertiesChanged:
		{
			for (int num15 = 0; num15 < count; num15++)
			{
				behaviourList[num15].OnPhotonPlayerPropertiesChanged(parameters);
			}
			break;
		}
		case PhotonNetworkingMessage.OnUpdatedFriendList:
		{
			for (int num13 = 0; num13 < count; num13++)
			{
				behaviourList[num13].OnUpdatedFriendList();
			}
			break;
		}
		case PhotonNetworkingMessage.OnCustomAuthenticationFailed:
		{
			for (int num11 = 0; num11 < count; num11++)
			{
				behaviourList[num11].OnCustomAuthenticationFailed((string)parameters[0]);
			}
			break;
		}
		case PhotonNetworkingMessage.OnCustomAuthenticationResponse:
		{
			for (int num9 = 0; num9 < count; num9++)
			{
				behaviourList[num9].OnCustomAuthenticationResponse((Dictionary<string, object>)parameters[0]);
			}
			break;
		}
		case PhotonNetworkingMessage.OnWebRpcResponse:
		{
			for (int num7 = 0; num7 < count; num7++)
			{
				behaviourList[num7].OnWebRpcResponse((OperationResponse)parameters[0]);
			}
			break;
		}
		case PhotonNetworkingMessage.OnOwnershipRequest:
		{
			for (int num5 = 0; num5 < count; num5++)
			{
				behaviourList[num5].OnOwnershipRequest(parameters);
			}
			break;
		}
		case PhotonNetworkingMessage.OnOwnershipTransfered:
		{
			for (int num3 = 0; num3 < count; num3++)
			{
				behaviourList[num3].OnOwnershipTransfered(parameters);
			}
			break;
		}
		case PhotonNetworkingMessage.OnLobbyStatisticsUpdate:
		{
			for (int num = 0; num < count; num++)
			{
				behaviourList[num].OnLobbyStatisticsUpdate();
			}
			break;
		}
		case PhotonNetworkingMessage.OnPhotonSerializeView:
		case PhotonNetworkingMessage.OnPhotonPlayerActivityChanged:
			break;
		}
	}
}
