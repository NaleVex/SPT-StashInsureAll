using System.Collections.Generic;
using System.Linq;
using EFT.InventoryLogic;
using EFT.UI.Insurance;

namespace StashInsureAll.Services
{
    public static class InsuranceService
    {
        public static IEnumerable<Item> GetEquippedItemsForInsureAll(InventoryController controller)
        {
            Item dogtag = controller.Inventory.Equipment.GetSlot(EquipmentSlot.Dogtag).ContainedItem;

            return controller.Inventory.GetPlayerItems(EPlayerItems.Equipment)
                .Where(item => IsEligibleEquipmentItem(item, dogtag));
        }

        public static List<InsuredItem> BuildInsurableList(
            InventoryController controller,
            InsuranceCompany insurance)
        {
            return GetEquippedItemsForInsureAll(controller)
                .Select(InsuredItem.FindOrCreate)
                .SelectMany(root => FlattenWithChildren(root, insurance))
                .Where(insured => insurance.ItemTypeAvailableForInsurance(insured) && !insurance.InsuredItems.Contains(insured))
                .Where(insured => !InsureExclusion.ShouldExcludeFromInsureAll(insured.Item))
                .GroupBy(insured => insured.Id)
                .Select(group => group.First())
                .ToList();
        }

        public static int GetPlayerRubles(InventoryController controller)
        {
            Stash stash = controller?.Inventory?.Stash;
            if (stash?.Grid == null)
            {
                return 0;
            }

            return InventoryExtension.GetMoneySums(stash.Grid.ContainedItems.Keys)[ECurrencyType.RUB];
        }

        public static int SumPrice(InsuranceCompany insurance, string traderId, IEnumerable<InsuredItem> items)
        {
            if (!insurance.InsureSummary.TryGetValue(traderId, out InsurePrices prices))
            {
                return 0;
            }

            int total = 0;
            foreach (InsuredItem item in items)
            {
                if (prices.TryGetValue(item, out InsurePrice price) && price.Loaded && price.Amount > 0)
                {
                    total += price.Amount;
                }
            }

            return total;
        }

        private static bool IsEligibleEquipmentItem(Item item, Item dogtag)
        {
            if (item is InventoryEquipment || item is Pockets)
            {
                return false;
            }

            if (dogtag != null && ReferenceEquals(dogtag, item))
            {
                return false;
            }

            if (InsureExclusion.ShouldExcludeFromInsureAll(item))
            {
                return false;
            }

            return true;
        }

        private static IEnumerable<InsuredItem> FlattenWithChildren(InsuredItem root, InsuranceCompany insurance)
        {
            yield return root;
            foreach (InsuredItem child in insurance.GetItemChildren(root).SelectMany(c => FlattenWithChildren(c, insurance)))
            {
                yield return child;
            }
        }
    }
}
