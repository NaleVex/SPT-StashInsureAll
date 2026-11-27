using System;
using EFT.InventoryLogic;

namespace StashInsureAll.Services
{
    public static class InsureExclusion
    {
        private const int MaxParentWalk = 64;

        public static bool ShouldExcludeFromInsureAll(Item item)
        {
            if (item == null)
            {
                return true;
            }

            bool excludeSecure = Plugin.Settings == null || Plugin.Settings.ExcludeSecureContainer.Value;
            bool excludeSpecial = Plugin.Settings == null || Plugin.Settings.ExcludeSpecialSlots.Value;

            if (excludeSecure && IsSecureContainerOrInside(item))
            {
                return true;
            }

            if (excludeSpecial && IsInSpecialSlot(item))
            {
                return true;
            }

            return false;
        }

        public static bool IsSecureContainerOrInside(Item item)
        {
            if (item == null)
            {
                return false;
            }

            try
            {
                if (item is MobContainer mob && mob.isSecured)
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                Plugin.Log?.LogWarning($"InsureExclusion: secured container self-check failed: {ex.Message}");
            }

            return IsInsideSecureContainer(item);
        }

        public static bool IsInsideSecureContainer(Item item)
        {
            return WalkParents(item, parentItem =>
            {
                if (parentItem is MobContainer mob)
                {
                    try
                    {
                        return mob.isSecured;
                    }
                    catch (Exception ex)
                    {
                        Plugin.Log?.LogWarning($"InsureExclusion: isSecured check failed for {parentItem.Id}: {ex.Message}");
                    }
                }

                return false;
            });
        }

        public static bool IsInSpecialSlot(Item item)
        {
            if (item == null)
            {
                return false;
            }

            try
            {
                // Direct special-slot address on the item itself.
                if (item.Parent is SlotItemAddress direct && direct.Slot != null && direct.Slot.IsSpecial)
                {
                    return true;
                }

                if (item.Parent != null && item.Parent.IsSpecialSlotAddress())
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                Plugin.Log?.LogWarning($"InsureExclusion: special-slot self-check failed: {ex.Message}");
            }

            // Nested inside a container that lives in a special slot.
            return WalkParents(item, parentItem =>
            {
                try
                {
                    if (parentItem.Parent is SlotItemAddress slotAddress &&
                        slotAddress.Slot != null &&
                        slotAddress.Slot.IsSpecial)
                    {
                        return true;
                    }

                    return parentItem.Parent != null && parentItem.Parent.IsSpecialSlotAddress();
                }
                catch (Exception ex)
                {
                    Plugin.Log?.LogWarning($"InsureExclusion: special-slot parent check failed: {ex.Message}");
                    return false;
                }
            });
        }

        private static bool WalkParents(Item item, Func<Item, bool> predicate)
        {
            try
            {
                Item current = item;
                for (int depth = 0; current != null && depth < MaxParentWalk; depth++)
                {
                    ItemAddress address = current.Parent;
                    Item parentItem = address?.Container?.ParentItem;
                    if (parentItem == null)
                    {
                        break;
                    }

                    if (predicate(parentItem))
                    {
                        return true;
                    }

                    if (ReferenceEquals(parentItem, current))
                    {
                        break;
                    }

                    current = parentItem;
                }
            }
            catch (Exception ex)
            {
                Plugin.Log?.LogWarning($"InsureExclusion: parent walk failed: {ex.Message}");
            }

            return false;
        }
    }
}
