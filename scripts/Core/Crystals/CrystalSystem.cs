using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Crystals.Core.Crystals;

/// <summary>
/// Manages player crystals, including permanent and temporary pools.
/// </summary>
public sealed class CrystalSystem
{
    public const int BaseCrystalGainPerTurn = 1;

    private readonly Dictionary<CrystalType, int> _permanentCrystals;
    private readonly Dictionary<CrystalType, int> _temporaryCrystals;

    private readonly IReadOnlyDictionary<CrystalType, int> _readOnlyPermanentCrystals;
    private readonly IReadOnlyDictionary<CrystalType, int> _readOnlyTemporaryCrystals;

    public CrystalSystem()
    {
        _permanentCrystals = CreateEmptyCrystalMap();
        _temporaryCrystals = CreateEmptyCrystalMap();

        _readOnlyPermanentCrystals = new ReadOnlyDictionary<CrystalType, int>(_permanentCrystals);
        _readOnlyTemporaryCrystals = new ReadOnlyDictionary<CrystalType, int>(_temporaryCrystals);
    }

    /// <summary>
    /// Gets a read-only view of the permanent crystal pool.
    /// </summary>
    public IReadOnlyDictionary<CrystalType, int> PermanentCrystals => _readOnlyPermanentCrystals;

    /// <summary>
    /// Gets a read-only view of the temporary crystal pool.
    /// </summary>
    public IReadOnlyDictionary<CrystalType, int> TemporaryCrystals => _readOnlyTemporaryCrystals;

    /// <summary>
    /// Adds permanent crystals for a specific crystal type.
    /// </summary>
    public void AddCrystal(CrystalType crystalType, int amount)
    {
        AddCrystalToPool(_permanentCrystals, crystalType, amount);
    }

    /// <summary>
    /// Adds temporary crystals for a specific crystal type.
    /// </summary>
    public void AddTemporaryCrystal(CrystalType crystalType, int amount)
    {
        AddCrystalToPool(_temporaryCrystals, crystalType, amount);
    }

    /// <summary>
    /// Returns the total amount for a crystal type.
    /// </summary>
    public int GetCrystalCount(CrystalType crystalType)
    {
        return _permanentCrystals[crystalType] + _temporaryCrystals[crystalType];
    }

    /// <summary>
    /// Grants the default crystal gain for the turn and converts it into the selected base crystal type.
    /// Neutral cannot be selected through the base turn gain.
    /// </summary>
    public void GrantBaseCrystalForTurn(CrystalType selectedType)
    {
        if (!IsConvertibleBaseCrystal(selectedType))
        {
            throw new ArgumentException("Base turn gain cannot be converted to Neutral.", nameof(selectedType));
        }

        AddCrystal(selectedType, BaseCrystalGainPerTurn);
    }

    /// <summary>
    /// Checks whether the current pools can pay a given crystal cost.
    /// Neutral crystals can replace any non-neutral cost.
    /// </summary>
    public bool CanSpend(IReadOnlyDictionary<CrystalType, int> cost)
    {
        return TryBuildConsumption(cost, out _);
    }

    /// <summary>
    /// Checks whether the current pools can pay a cost for one crystal type.
    /// Neutral crystals can replace any non-neutral cost.
    /// </summary>
    public bool CanSpend(CrystalType crystalType, int amount)
    {
        return CanSpend(CreateSingleCrystalCost(crystalType, amount));
    }

    /// <summary>
    /// Tries to spend crystals from temporary first, then permanent.
    /// Returns true if payment succeeds.
    /// </summary>
    public bool SpendCrystal(IReadOnlyDictionary<CrystalType, int> cost)
    {
        if (!TryBuildConsumption(cost, out Dictionary<CrystalType, int> consumption))
        {
            return false;
        }

        foreach (KeyValuePair<CrystalType, int> entry in consumption)
        {
            DeductFromPools(entry.Key, entry.Value);
        }

        return true;
    }

    /// <summary>
    /// Tries to spend crystals for one crystal type.
    /// Neutral crystals can replace any non-neutral cost.
    /// </summary>
    public bool SpendCrystal(CrystalType crystalType, int amount)
    {
        return SpendCrystal(CreateSingleCrystalCost(crystalType, amount));
    }

    /// <summary>
    /// Applies end-of-turn crystal rules.
    /// Temporary crystals are always cleared.
    /// </summary>
    public void EndTurn()
    {
        ResetTemporaryCrystals();
    }

    /// <summary>
    /// Clears temporary crystals, typically at end of turn.
    /// </summary>
    public void ResetTemporaryCrystals()
    {
        foreach (CrystalType crystalType in Enum.GetValues<CrystalType>())
        {
            _temporaryCrystals[crystalType] = 0;
        }
    }

    /// <summary>
    /// Clears both permanent and temporary pools.
    /// </summary>
    public void ResetAllCrystals()
    {
        foreach (CrystalType crystalType in Enum.GetValues<CrystalType>())
        {
            _permanentCrystals[crystalType] = 0;
            _temporaryCrystals[crystalType] = 0;
        }
    }

    private bool TryBuildConsumption(IReadOnlyDictionary<CrystalType, int> cost, out Dictionary<CrystalType, int> consumption)
    {
        ArgumentNullException.ThrowIfNull(cost);

        foreach (KeyValuePair<CrystalType, int> entry in cost)
        {
            if (entry.Value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(cost), "Cost cannot contain negative values.");
            }
        }

        Dictionary<CrystalType, int> available = CreateEmptyCrystalMap();
        foreach (CrystalType crystalType in Enum.GetValues<CrystalType>())
        {
            available[crystalType] = _permanentCrystals[crystalType] + _temporaryCrystals[crystalType];
        }

        consumption = CreateEmptyCrystalMap();

        foreach (KeyValuePair<CrystalType, int> entry in cost)
        {
            CrystalType crystalType = entry.Key;
            int required = entry.Value;

            if (required == 0 || crystalType == CrystalType.Neutral)
            {
                continue;
            }

            int directUse = Math.Min(required, available[crystalType]);
            if (directUse > 0)
            {
                available[crystalType] -= directUse;
                consumption[crystalType] += directUse;
                required -= directUse;
            }

            if (required > 0)
            {
                int neutralUse = Math.Min(required, available[CrystalType.Neutral]);
                if (neutralUse > 0)
                {
                    available[CrystalType.Neutral] -= neutralUse;
                    consumption[CrystalType.Neutral] += neutralUse;
                    required -= neutralUse;
                }
            }

            if (required > 0)
            {
                return false;
            }
        }

        if (cost.TryGetValue(CrystalType.Neutral, out int neutralRequired) && neutralRequired > 0)
        {
            int neutralUse = Math.Min(neutralRequired, available[CrystalType.Neutral]);
            available[CrystalType.Neutral] -= neutralUse;
            consumption[CrystalType.Neutral] += neutralUse;
            neutralRequired -= neutralUse;

            if (neutralRequired > 0)
            {
                return false;
            }
        }

        return true;
    }

    private void DeductFromPools(CrystalType crystalType, int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        int temporaryUse = Math.Min(amount, _temporaryCrystals[crystalType]);
        _temporaryCrystals[crystalType] -= temporaryUse;
        amount -= temporaryUse;

        int permanentUse = Math.Min(amount, _permanentCrystals[crystalType]);
        _permanentCrystals[crystalType] -= permanentUse;
        amount -= permanentUse;

        if (amount > 0)
        {
            throw new InvalidOperationException("Tried to deduct more crystals than available.");
        }
    }

    private static Dictionary<CrystalType, int> CreateEmptyCrystalMap()
    {
        Dictionary<CrystalType, int> map = new();
        foreach (CrystalType crystalType in Enum.GetValues<CrystalType>())
        {
            map[crystalType] = 0;
        }

        return map;
    }

    private static void AddCrystalToPool(Dictionary<CrystalType, int> pool, CrystalType crystalType, int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Crystal amount cannot be negative.");
        }

        if (amount == 0)
        {
            return;
        }

        pool[crystalType] += amount;
    }

    private static bool IsConvertibleBaseCrystal(CrystalType crystalType)
    {
        return crystalType != CrystalType.Neutral;
    }

    private static IReadOnlyDictionary<CrystalType, int> CreateSingleCrystalCost(CrystalType crystalType, int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Crystal amount cannot be negative.");
        }

        Dictionary<CrystalType, int> cost = CreateEmptyCrystalMap();
        cost[crystalType] = amount;
        return cost;
    }
}
