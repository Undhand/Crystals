using Godot;
using System;
using System.Collections.Generic;
using Crystals.Core.Crystals;
using Crystals.Debugging;

namespace Crystals.UI;

public partial class CrystalPanel : Node
{
	private readonly Dictionary<CrystalType, CrystalIcon> _iconByType = new();
	private readonly Dictionary<CrystalType, int> _crystalCounts = new();
	private readonly RandomNumberGenerator _randomNumberGenerator = new();

	private static readonly CrystalType[] DebugCrystalTypes = Enum.GetValues<CrystalType>();
	private const Key DebugAddRandomCrystalKey = Key.F10;

	private Debug _debugInputController;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_randomNumberGenerator.Randomize();

		InitializeCounts();
		MapIconsByCrystalType();
		RefreshAll();
		RegisterDebugBindings();
	}

	public override void _ExitTree()
	{
		if (_debugInputController != null)
		{
			_debugInputController.UnregisterKeyAction(DebugAddRandomCrystalKey, OnDebugAddRandomCrystalPressed);
		}

		base._ExitTree();
	}

	/// <summary>
	/// Sets an absolute crystal value and refreshes the matching icon.
	/// </summary>
	public void SetCrystalCount(CrystalType crystalType, int value)
	{
		if (value < 0)
		{
			throw new ArgumentOutOfRangeException(nameof(value), "Crystal count cannot be negative.");
		}

		_crystalCounts[crystalType] = value;
		RefreshCrystal(crystalType);
	}

	/// <summary>
	/// Adds or removes crystals and refreshes the matching icon.
	/// </summary>
	public void AddCrystal(CrystalType crystalType, int delta)
	{
		if (delta == 0)
		{
			return;
		}

		int currentValue = _crystalCounts[crystalType];
		int nextValue = currentValue + delta;

		if (nextValue < 0)
		{
			throw new InvalidOperationException($"Crystal count for {crystalType} cannot be negative.");
		}

		_crystalCounts[crystalType] = nextValue;
		RefreshCrystal(crystalType);
	}

	/// <summary>
	/// Returns the current crystal value for the requested type.
	/// </summary>
	public int GetCrystalCount(CrystalType crystalType)
	{
		return _crystalCounts[crystalType];
	}

	/// <summary>
	/// Applies the current crystal values to all mapped icons.
	/// </summary>
	public void RefreshAll()
	{
		foreach (CrystalType crystalType in Enum.GetValues<CrystalType>())
		{
			RefreshCrystal(crystalType);
		}
	}

	private void InitializeCounts()
	{
		_crystalCounts.Clear();
		foreach (CrystalType crystalType in Enum.GetValues<CrystalType>())
		{
			_crystalCounts[crystalType] = 0;
		}
	}

	private void MapIconsByCrystalType()
	{
		_iconByType.Clear();

		List<CrystalIcon> crystalIcons = Utils.NodeExtensions.FindDescendantsOfType<CrystalIcon>(this);
		foreach (CrystalIcon icon in crystalIcons)
		{
			if (_iconByType.TryGetValue(icon.CrystalType, out CrystalIcon existingIcon))
			{
				GD.PrintErr($"CrystalPanel: Duplicate CrystalIcon for {icon.CrystalType}. Existing: {existingIcon.Name}, ignored: {icon.Name}");
				continue;
			}

			_iconByType[icon.CrystalType] = icon;
			_crystalCounts[icon.CrystalType] = icon.CrystalCount;
		}
	}

	private void RefreshCrystal(CrystalType crystalType)
	{
		if (!_iconByType.TryGetValue(crystalType, out CrystalIcon icon))
		{
			return;
		}

		icon.CrystalCount = _crystalCounts[crystalType];
		icon.Update();
	}

	private CrystalType GetRandomDebugCrystalType()
	{
		int index = _randomNumberGenerator.RandiRange(0, DebugCrystalTypes.Length - 1);
		return DebugCrystalTypes[index];
	}

	private void RegisterDebugBindings()
	{
		_debugInputController = Debug.EnsureInScene(this);
		_debugInputController.RegisterKeyAction(
			DebugAddRandomCrystalKey,
			OnDebugAddRandomCrystalPressed,
			"CrystalPanel.AddRandomCrystal");
	}

	private void OnDebugAddRandomCrystalPressed()
	{
		CrystalType randomType = GetRandomDebugCrystalType();

		int delta = GD.RandRange(1, 5);

		AddCrystal(randomType, delta);

		if (_debugInputController != null && _debugInputController.DebugLogEnabled)
		{
			GD.Print($"CrystalPanel Debug: +{delta} {randomType}, total: {_crystalCounts[randomType]}");
		}
	}
}
