using System;
using System.Collections;
using System.Text;
using SharpnessOfLight.Client.Config;
using UnityEngine;
using UnityEngine.Networking;

namespace SharpnessOfLight.Client.Api
{
    public class CombatApiClient : MonoBehaviour
    {
        [SerializeField] private VerticalSliceConfig config;

        public void Configure(VerticalSliceConfig newConfig)
        {
            config = newConfig;
        }

        public IEnumerator GetCombatState(Action<CombatStateDto> onSuccess, Action<string> onError)
        {
            yield return SendJsonRequest("/api/Combat/state", "GET", null, onSuccess, onError);
        }

        public IEnumerator ResetCombat(Action<CombatStateDto> onSuccess, Action<string> onError)
        {
            yield return SendJsonRequest("/api/Combat/reset", "POST", null, onSuccess, onError);
        }

        public IEnumerator NextTurn(Action<CombatStateDto> onSuccess, Action<string> onError)
        {
            yield return SendJsonRequest("/api/Combat/next-turn", "POST", null, onSuccess, onError);
        }

        public IEnumerator CastAbility(
            int casterId,
            int abilityId,
            int targetId,
            Action<AbilityCastResultDto> onSuccess,
            Action<string> onError)
        {
            yield return SendJsonRequest(
                $"/api/Combat/{casterId}/cast/{abilityId}/on/{targetId}",
                "POST",
                null,
                onSuccess,
                onError);
        }

        public IEnumerator BasicAttack(
            int attackerId,
            int targetId,
            Action<BasicAttackResultDto> onSuccess,
            Action<string> onError)
        {
            yield return SendJsonRequest(
                $"/api/Combat/{attackerId}/basic-attack/{targetId}",
                "POST",
                null,
                onSuccess,
                onError);
        }

        private IEnumerator SendJsonRequest<TResponse>(
            string path,
            string method,
            string body,
            Action<TResponse> onSuccess,
            Action<string> onError)
        {
            if (config == null)
            {
                onError?.Invoke("CombatApiClient has no VerticalSliceConfig assigned.");
                yield break;
            }

            using UnityWebRequest request = new(config.ApiBaseUrl + path, method);
            request.timeout = config.RequestTimeoutSeconds;

            if (!string.IsNullOrWhiteSpace(body))
            {
                request.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(body));
            }

            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

            string responseBody = request.downloadHandler.text;

            if (request.result != UnityWebRequest.Result.Success)
            {
                onError?.Invoke($"{request.responseCode}: {request.error} {responseBody}");
                yield break;
            }

            try
            {
                onSuccess?.Invoke(JsonUtility.FromJson<TResponse>(responseBody));
            }
            catch (Exception exception)
            {
                onError?.Invoke($"Could not parse response from {path}: {exception.Message}\n{responseBody}");
            }
        }
    }
}
