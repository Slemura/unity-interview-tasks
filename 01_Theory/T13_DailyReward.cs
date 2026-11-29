using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace InterviewTasks.Theory.DailyReward
{
    public interface IWallet
    {
        void Add(int coins);
    }

    public interface IAnalytics
    {
        void Send(string eventName);
    }

    public static class Services
    {
        private static readonly Dictionary<Type, object> Instances = new Dictionary<Type, object>();

        public static void Register<T>(T instance)
        {
            Instances[typeof(T)] = instance;
        }

        public static T Get<T>()
        {
            return (T)Instances[typeof(T)];
        }
    }

    public sealed class DailyRewardPopup : MonoBehaviour
    {
        private const string LastClaimKey = "daily_reward_last_claim";
        private const int RewardCoins = 100;

        [SerializeField] private Button _claimButton;
        [SerializeField] private Text _statusText;

        private void Start()
        {
            bool canClaim = CanClaim();

            _claimButton.interactable = canClaim;
            _statusText.text = canClaim == true ? "Claim" : "Come back tomorrow";
            _claimButton.onClick.AddListener(Claim);
        }

        private bool CanClaim()
        {
            bool hasLastClaim = PlayerPrefs.HasKey(LastClaimKey);

            if (hasLastClaim == false)
            {
                return true;
            }

            string raw = PlayerPrefs.GetString(LastClaimKey);
            DateTime lastClaim = DateTime.Parse(raw);

            return DateTime.Now.Day != lastClaim.Day;
        }

        private void Claim()
        {
            Services.Get<IWallet>().Add(RewardCoins);
            Services.Get<IAnalytics>().Send("daily_reward_claimed");

            PlayerPrefs.SetString(LastClaimKey, DateTime.Now.ToString());

            _claimButton.interactable = false;
            _statusText.text = "Come back tomorrow";
        }
    }
}
