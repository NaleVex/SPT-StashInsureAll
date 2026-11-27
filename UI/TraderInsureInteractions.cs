using System;
using System.Collections.Generic;
using System.Linq;
using Comfort.Common;
using EFT;
using EFT.Communications;
using EFT.Trading;
using EFT.UI;
using EFT.UI.Insurance;
using StashInsureAll.Services;

namespace StashInsureAll.UI
{
    public sealed class TraderInsureInteractions : ContextInteractions<TraderInsureInteractions.EDummy>
    {
        private readonly InsuranceCompany _insurance;
        private readonly List<InsuredItem> _items;
        private readonly Dictionary<string, int> _prices = new Dictionary<string, int>();
        private readonly int _playerRubles;

        public TraderInsureInteractions(
            ItemUiContext uiContext,
            InsuranceCompany insurance,
            List<InsuredItem> items,
            int playerRubles)
            : base(uiContext)
        {
            _insurance = insurance;
            _items = items;
            _playerRubles = playerRubles;
        }

        public void LoadAsync(Action onReady)
        {
            _dynamicInteractions.Clear();
            _prices.Clear();

            if (_items == null || _items.Count == 0)
            {
                method_2("stashinsureall:none", "<b><color=#C6C4B2>Nothing to insure</color></b>", () => { });
                onReady?.Invoke();
                return;
            }

            _insurance.GetInsurePriceAsync(_items, _ =>
            {
                foreach (Trader insurer in _insurance.Insurers)
                {
                    int price = InsuranceService.SumPrice(_insurance, insurer.Id, _items);
                    _prices[insurer.Id] = price;

                    string priceColor = price > _playerRubles ? "#FF0000" : "#ADB8BC";
                    string text = string.Format(
                        "<b><color=#C6C4B2>{0}</color> <color={1}>({2} ₽)</color></b>",
                        insurer.LocalizedName,
                        priceColor,
                        price.ToString("N0"));

                    string traderId = insurer.Id;
                    method_2("stashinsureall:" + traderId, text, () => OnTraderSelected(traderId));
                }

                if (!_insurance.Insurers.Any())
                {
                    method_2("stashinsureall:empty", "<b><color=#C6C4B2>No insurers available</color></b>", () => { });
                }

                onReady?.Invoke();
            });
        }

        private void OnTraderSelected(string traderId)
        {
            if (!_prices.TryGetValue(traderId, out int price) || price <= 0)
            {
                NotificationManager.DisplayWarningNotification("Nothing to insure".Localized());
                return;
            }

            if (price > _playerRubles)
            {
                NotificationManager.DisplayWarningNotification("ragfair/Not enough money".Localized());
                return;
            }

            Trader trader = _insurance.Insurers.FirstOrDefault(t => t.Id == traderId);
            string traderName = trader != null ? trader.LocalizedName : traderId;
            string message = string.Format(
                "Pay {0} ₽ to insure {1} items with {2}?",
                price.ToString("N0"),
                _items.Count,
                traderName);

            ItemUiContext.Instance.ShowMessageWindow(
                message,
                () => ConfirmInsure(traderId),
                () => { },
                "INSURE ALL");
        }

        private void ConfirmInsure(string traderId)
        {
            _insurance.SelectedInsurerId = traderId;
            _insurance.InsureItems(_items, result =>
            {
                if (result == null || !result.Succeed)
                {
                    Plugin.Log.LogWarning("Stash Insure All failed.");
                    return;
                }

                Plugin.Log.LogInfo($"Insured {_items.Count} items with {traderId}.");
            });
        }

        public override void ExecuteInteractionInternal(EDummy interaction)
        {
        }

        public override bool IsActive(EDummy button)
        {
            return false;
        }

        public override IResult IsInteractive(EDummy button)
        {
            return new FailedResult(string.Empty);
        }

        public override bool HasIcons => false;

        public enum EDummy
        {
            None
        }
    }
}
