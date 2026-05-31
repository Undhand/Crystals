using System;
using System.Collections.Generic;
using Crystals.Core.Crystals;

namespace Crystals.Core.Players;

/// <summary>
/// Represents a player entity and exposes crystal-related game actions.
/// </summary>
public sealed class Player
{
    public Player(string playerId)
    {
        if (string.IsNullOrWhiteSpace(playerId))
        {
            throw new ArgumentException("Player id cannot be null or empty.", nameof(playerId));
        }

        PlayerId = playerId;
        CrystalSystem = new CrystalSystem();
    }

    /// <summary>
    /// Unique identifier for the player.
    /// </summary>
    public string PlayerId { get; }

    /// <summary>
    /// Crystal subsystem owned by this player.
    /// </summary>
    public CrystalSystem CrystalSystem { get; }

    /// <summary>
    /// Shortcut to read permanent crystal amounts.
    /// </summary>
    public IReadOnlyDictionary<CrystalType, int> PermanentCrystals => CrystalSystem.PermanentCrystals;

    /// <summary>
    /// Shortcut to read temporary crystal amounts.
    /// </summary>
    public IReadOnlyDictionary<CrystalType, int> TemporaryCrystals => CrystalSystem.TemporaryCrystals;

    /// <summary>
    /// Applies start-of-turn crystal gain.
    /// </summary>
    public void StartTurn(CrystalType selectedBaseCrystal)
    {
        CrystalSystem.GrantBaseCrystalForTurn(selectedBaseCrystal);
    }

    /// <summary>
    /// Applies end-of-turn crystal rules.
    /// </summary>
    public void EndTurn()
    {
        CrystalSystem.EndTurn();
    }

    /// <summary>
    /// Adds permanent crystals to the player.
    /// </summary>
    public void AddCrystal(CrystalType crystalType, int amount)
    {
        CrystalSystem.AddCrystal(crystalType, amount);
    }

    /// <summary>
    /// Adds temporary crystals to the player.
    /// </summary>
    public void AddTemporaryCrystal(CrystalType crystalType, int amount)
    {
        CrystalSystem.AddTemporaryCrystal(crystalType, amount);
    }

    /// <summary>
    /// Returns total crystals (permanent + temporary) for the requested type.
    /// </summary>
    public int GetCrystalCount(CrystalType crystalType)
    {
        return CrystalSystem.GetCrystalCount(crystalType);
    }

    /// <summary>
    /// Validates whether a single crystal cost can be paid.
    /// </summary>
    public bool CanSpendCrystal(CrystalType crystalType, int amount)
    {
        return CrystalSystem.CanSpend(crystalType, amount);
    }

    /// <summary>
    /// Validates whether a composed crystal cost can be paid.
    /// </summary>
    public bool CanSpendCrystal(IReadOnlyDictionary<CrystalType, int> cost)
    {
        return CrystalSystem.CanSpend(cost);
    }

    /// <summary>
    /// Tries to spend a single crystal cost.
    /// </summary>
    public bool SpendCrystal(CrystalType crystalType, int amount)
    {
        return CrystalSystem.SpendCrystal(crystalType, amount);
    }

    /// <summary>
    /// Tries to spend a composed crystal cost.
    /// </summary>
    public bool SpendCrystal(IReadOnlyDictionary<CrystalType, int> cost)
    {
        return CrystalSystem.SpendCrystal(cost);
    }
}
