using UnityEngine;
using Unity.Netcode;
using System.Collections;
public class PlayerUIManager : MonoBehaviour
{
    public static PlayerUIManager instance;
    

    [Header("NETWORK JOIN")]
    [SerializeField] bool startGameAsClient;

    [HideInInspector] public PlayerUIHudManager playerUIHudManger;
    [HideInInspector] public PlayerUIPopupManager playerUIPopupManager;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        playerUIHudManger = GetComponentInChildren<PlayerUIHudManager>();
        playerUIPopupManager = GetComponentInChildren<PlayerUIPopupManager>();
    }
    private void Start()
    {
        DontDestroyOnLoad(gameObject);
    }
    private void Update()
    {
        if (startGameAsClient)
        {
            startGameAsClient = false;
            NetworkManager.Singleton.Shutdown();

             NetworkManager.Singleton.StartClient();
        }
    }
}
