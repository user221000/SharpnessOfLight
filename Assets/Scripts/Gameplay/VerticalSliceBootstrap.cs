using System.Collections;
using SharpnessOfLight.Client.Api;
using SharpnessOfLight.Client.Camera;
using SharpnessOfLight.Client.Config;
using SharpnessOfLight.Client.Input;
using SharpnessOfLight.Client.UI;
using UnityEngine;

namespace SharpnessOfLight.Client.Gameplay
{
    public class VerticalSliceBootstrap : MonoBehaviour
    {
        [SerializeField] private VerticalSliceConfig config;
        [SerializeField] private CombatApiClient apiClient;
        [SerializeField] private ClientInputRouter inputRouter;
        [SerializeField] private IsometricCameraController cameraController;
        [SerializeField] private ClickToMoveController moveController;
        [SerializeField] private Transform playerChampion;
        [SerializeField] private Transform targetChampion;
        [SerializeField] private ChampionHealthBar playerHealthBar;
        [SerializeField] private ChampionHealthBar targetHealthBar;
        [SerializeField] private AbilityCooldownHud primaryAbilityHud;
        [SerializeField] private UnityEngine.Camera sceneCamera;
        [SerializeField] private LayerMask groundMask;

        private bool _requestInFlight;

        private void Awake()
        {
            apiClient?.Configure(config);
            cameraController?.Configure(config, inputRouter, playerChampion);
            moveController?.Configure(config, inputRouter, sceneCamera, groundMask);
            playerHealthBar?.Configure(playerChampion, sceneCamera);
            targetHealthBar?.Configure(targetChampion, sceneCamera);
        }

        private void Start()
        {
            if (config == null || apiClient == null || !config.UseBackendCombat)
            {
                return;
            }

            if (config.ResetOnPlay)
            {
                StartCoroutine(RunRequest(apiClient.ResetCombat(ApplyState, LogError)));
                return;
            }

            if (config.PollStateOnStart)
            {
                StartCoroutine(RunRequest(apiClient.GetCombatState(ApplyState, LogError)));
            }
        }

        private void Update()
        {
            if (config == null || apiClient == null || inputRouter == null || !config.UseBackendCombat || _requestInFlight)
            {
                return;
            }

            if (inputRouter.WasResetPressed)
            {
                StartCoroutine(RunRequest(apiClient.ResetCombat(ApplyState, LogError)));
            }
            else if (inputRouter.WasPrimaryAbilityPressed)
            {
                StartCoroutine(RunRequest(apiClient.CastAbility(
                    config.PlayerChampionId,
                    config.PrimaryAbilityId,
                    config.TargetChampionId,
                    _ => StartCoroutine(apiClient.GetCombatState(ApplyState, LogError)),
                    LogError)));
            }
            else if (inputRouter.WasBasicAttackPressed)
            {
                StartCoroutine(RunRequest(apiClient.BasicAttack(
                    config.PlayerChampionId,
                    config.TargetChampionId,
                    _ => StartCoroutine(apiClient.GetCombatState(ApplyState, LogError)),
                    LogError)));
            }
            else if (inputRouter.WasNextTurnPressed)
            {
                StartCoroutine(RunRequest(apiClient.NextTurn(ApplyState, LogError)));
            }
        }

        private IEnumerator RunRequest(IEnumerator request)
        {
            _requestInFlight = true;
            yield return request;
            _requestInFlight = false;
        }

        private void ApplyState(CombatStateDto state)
        {
            foreach (ChampionDto champion in state.Champions)
            {
                if (champion.Id == config.PlayerChampionId)
                {
                    playerHealthBar?.SetDisplayName(champion.Name);
                    playerHealthBar?.SetHealth(champion.CurrentHealth, champion.MaxHealth);

                    if (champion.Abilities.Length > 0)
                    {
                        AbilityDto ability = champion.Abilities[0];
                        primaryAbilityHud?.SetCooldown(ability.CurrentCooldown, ability.CooldownTurns);
                    }
                }

                if (champion.Id == config.TargetChampionId)
                {
                    targetHealthBar?.SetDisplayName(champion.Name);
                    targetHealthBar?.SetHealth(champion.CurrentHealth, champion.MaxHealth);
                }
            }
        }

        private static void LogError(string error)
        {
            Debug.LogWarning(error);
        }
    }
}
