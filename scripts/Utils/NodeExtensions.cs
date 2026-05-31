using System;
using System.Collections.Generic;
using Godot;

namespace Crystals.Utils;

/// <summary>
/// Provides recursive helpers to find nodes of a specific type in a scene subtree.
/// </summary>
public static class NodeExtensions
{
	/// <summary>
	/// Finds the first descendant node assignable to the requested type.
	/// </summary>
	public static T FindFirstDescendantOfType<T>(Node root, bool includeRoot = false)
		where T : Node
	{
		ArgumentNullException.ThrowIfNull(root);

		if (includeRoot && root is T matchingRoot)
		{
			return matchingRoot;
		}

		foreach (Node child in root.GetChildren())
		{
			if (child is T matchingChild)
			{
				return matchingChild;
			}

			T nestedMatch = FindFirstDescendantOfType<T>(child);
			if (nestedMatch != null)
			{
				return nestedMatch;
			}
		}

		return null;
	}

	/// <summary>
	/// Finds all descendant nodes assignable to the requested type.
	/// </summary>
	public static List<T> FindDescendantsOfType<T>(Node root, bool includeRoot = false)
		where T : Node
	{
		ArgumentNullException.ThrowIfNull(root);

		List<T> matches = new();
		CollectDescendantsOfType(root, matches, includeRoot);
		return matches;
	}

	/// <summary>
	/// Finds all descendant nodes assignable to the requested runtime type.
	/// </summary>
	public static List<Node> FindDescendantsOfType(Node root, Type nodeType, bool includeRoot = false)
	{
		ArgumentNullException.ThrowIfNull(root);
		ArgumentNullException.ThrowIfNull(nodeType);

		if (!typeof(Node).IsAssignableFrom(nodeType))
		{
			throw new ArgumentException("Requested type must inherit from Node.", nameof(nodeType));
		}

		List<Node> matches = new();
		CollectDescendantsOfType(root, nodeType, matches, includeRoot);
		
		return matches;
	}

	private static void CollectDescendantsOfType<T>(Node current, ICollection<T> matches, bool includeCurrent)
		where T : Node
	{
		if (includeCurrent && current is T matchingNode)
		{
			matches.Add(matchingNode);
		}

		foreach (Node child in current.GetChildren())
		{
			if (child is T matchingChild)
			{
				matches.Add(matchingChild);
			}

			CollectDescendantsOfType(child, matches, includeCurrent: false);
		}
	}

	private static void CollectDescendantsOfType(Node current, Type nodeType, ICollection<Node> matches, bool includeCurrent)
	{
		if (includeCurrent && nodeType.IsAssignableFrom(current.GetType()))
		{
			matches.Add(current);
		}

		foreach (Node child in current.GetChildren())
		{
			if (nodeType.IsAssignableFrom(child.GetType()))
			{
				matches.Add(child);
			}

			CollectDescendantsOfType(child, nodeType, matches, includeCurrent: false);
		}
	}
}