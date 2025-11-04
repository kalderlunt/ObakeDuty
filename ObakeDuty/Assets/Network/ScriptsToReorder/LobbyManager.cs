using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using Unity.Networking.Transport;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ObakeDuty.Network
{
    public class LobbyManager : NetworkBehaviour
    {
        public static LobbyManager instance { get; private set; }
        
        [Header("Organisation scène")]
        [SerializeField] private GameObject matchStatePrefab;
        private MatchState matchState;
        
        [SerializeField] private NetworkObject playersContainer;
        [SerializeField] private Transform[] spawnPoints;

        [Header("Transition")]
        [SerializeField] private Animator sceneTransitionAnimator;
        [SerializeField] private string triggerName = "FadeOut";
        [SerializeField] private float transitionDuration = 1.0f;

        [Header("Nom de la scène de jeu")]
        [SerializeField] private string gameSceneName = "GameScene";

        private void Awake()
        {
            if (instance && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        
        private void OnEnable()
        {
            if (!NetworkManager.Singleton)
                return;
            
            NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
            NetworkManager.Singleton.OnClientDisconnectCallback += OnClientDisconnected;
            NetworkManager.Singleton.OnServerStarted += OnServerStarted;
        }

        private void OnDisable()
        {
            if (!NetworkManager.Singleton)
                return;
            
            NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
            NetworkManager.Singleton.OnClientDisconnectCallback -= OnClientDisconnected;
            NetworkManager.Singleton.OnServerStarted -= OnServerStarted;
        }

        private void Start()
        {
            
            // NE FONCTIONNE PAS 
            
            PlayerReady.PlayersContainer = playersContainer;
            PlayerReady.SpawnPoints = spawnPoints;
            
            
            OnEnable();
        }
        
        private void OnServerStarted()
        {
            if (!IsServer || matchState != null)
                return;
            
            //Debug.Log("[BOOSTRAP] Started in server mode.");
            GameObject ms = Instantiate(matchStatePrefab);
            matchState = ms.GetComponent<MatchState>();
            matchState.NetworkObject.Spawn();
        }
        

        private void OnClientConnected(ulong id)
        {
            if (!IsServer) 
                return;
            
            CheckAllReadyServer();
        }

        private void OnClientDisconnected(ulong id)
        {
            if (!IsServer)
                return;
            
            CheckAllReadyServer();
        }

        /// <summary>
        /// Call by PlayerReady when IsReady change
        /// </summary>
        public void CheckAllReadyServer()
        {
            NetworkManager nm = NetworkManager.Singleton;
            
            if (!nm || !nm.IsServer)
                return;

            // If the game has started - Ignored
            if (MatchState.instance && MatchState.instance.gameInProgress.Value) 
                return;
            
            List<PlayerReady> allPlayers = nm.ConnectedClientsList
                .Select(c => c.PlayerObject?.GetComponent<PlayerReady>())
                .Where(p => p != null)
                .ToList();

            if (allPlayers.Count == 0) 
                return;

            bool allReady = allPlayers.All(p => p.isReady.Value);
            
            if (allReady)
            {
                //ForceStartServerRpc();
                ServerStartGameWithTransition();
            }
        }

        private void ServerStartGameWithTransition()
        {
            if (!IsOwner) 
                return;
            
            if (MatchState.instance)
                MatchState.instance.gameInProgress.Value = true;
            
            StartCoroutine(TransitionThenSwitch());
        }

        private IEnumerator TransitionThenSwitch()
        {
            // 1) Start anim
            if (sceneTransitionAnimator && !string.IsNullOrEmpty(triggerName))
                sceneTransitionAnimator.SetTrigger(triggerName);

            // 2) Wait the end anim (or use an AnimationEvent to call SwitchSceneNow())
            if (transitionDuration > 0f)
                yield return new WaitForSeconds(transitionDuration);

            // 3) Switch de network scene (everybody load)
            NetworkManager.SceneManager.LoadScene(gameSceneName, LoadSceneMode.Single);

            // NOTE : si tu préfères l’API alternative :
            // NetworkSceneManager.SwitchScene(gameSceneName);
        }
    }
}