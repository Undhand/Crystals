using System;
using System.Collections.Generic;
using Godot;

namespace Crystals.Debugging;

/// <summary>
/// Centralized debug input router.
/// Register key callbacks here instead of handling debug keys in feature classes.
/// </summary>
public partial class Debug : Node
{
    public const string DefaultNodeName = "DebugInputController";

    private static Debug _instance;

    private readonly Dictionary<Key, List<DebugKeyAction>> _actionsByKey = new();

    [Export]
    public bool DebugModeEnabled { get; set; } = true;

    [Export]
    public bool DebugLogEnabled { get; set; }

    public static Debug Instance => _instance;

    public override void _EnterTree()
    {
        if (_instance != null && _instance != this)
        {
            QueueFree();
            return;
        }

        _instance = this;
        SetProcessUnhandledInput(true);
    }

    public override void _ExitTree()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (!DebugModeEnabled)
        {
            return;
        }

        if (@event is not InputEventKey keyEvent)
        {
            return;
        }

        if (!keyEvent.Pressed || keyEvent.Echo)
        {
            return;
        }

        Key key = keyEvent.Keycode;
        if (!_actionsByKey.TryGetValue(key, out List<DebugKeyAction> actions) || actions.Count == 0)
        {
            return;
        }

        List<DebugKeyAction> snapshot = new(actions);
        foreach (DebugKeyAction action in snapshot)
        {
            try
            {
                action.Callback.Invoke();

                if (DebugLogEnabled)
                {
                    GD.Print($"DebugInputController: key {key} triggered {action.ActionName}.");
                }
            }
            catch (Exception ex)
            {
                GD.PrintErr($"DebugInputController: action '{action.ActionName}' failed: {ex.Message}");
            }
        }
    }

    public void RegisterKeyAction(Key key, Action callback, string actionName)
    {
        ArgumentNullException.ThrowIfNull(callback);

        if (!_actionsByKey.TryGetValue(key, out List<DebugKeyAction> actions))
        {
            actions = new List<DebugKeyAction>();
            _actionsByKey[key] = actions;
        }

        actions.Add(new DebugKeyAction(callback, actionName));
    }

    public void UnregisterKeyAction(Key key, Action callback)
    {
        if (callback == null)
        {
            return;
        }

        if (!_actionsByKey.TryGetValue(key, out List<DebugKeyAction> actions))
        {
            return;
        }

        actions.RemoveAll(action => action.Callback == callback);
        if (actions.Count == 0)
        {
            _actionsByKey.Remove(key);
        }
    }

    public static Debug EnsureInScene(Node requester)
    {
        ArgumentNullException.ThrowIfNull(requester);

        if (_instance != null)
        {
            return _instance;
        }

        SceneTree tree = requester.GetTree();
        if (tree?.Root == null)
        {
            throw new InvalidOperationException("Cannot create DebugInputController without a scene tree root.");
        }

        Debug controller = new()
        {
            Name = DefaultNodeName
        };

        tree.Root.AddChild(controller);
        return controller;
    }

    private sealed record DebugKeyAction(Action Callback, string ActionName);
}
