using Crystals.Core.Crystals;
using Godot;

namespace Crystals.UI;

[Tool]
public partial class CrystalIcon : Node
{
	private bool _isReady;

	[ExportGroup("References")]
	[Export]
	public TextureRect TextureRect
	{
		get => _textureRect;
		set
		{
			_textureRect = value;
			ApplyVisualState(logMissingReferences: false);
		}
	}

	[Export]
	public Label CountLabel
	{
		get => _countLabel;
		set
		{
			_countLabel = value;
			ApplyVisualState(logMissingReferences: false);
		}
	}

	[ExportGroup("Values")]
	[Export]
	public Texture2D IconTexture
	{
		get => _iconTexture;
		set
		{
			_iconTexture = value;
			ApplyVisualState(logMissingReferences: false);
		}
	}

	[Export]
	public CrystalType CrystalType
	{
		get => _crystalType;
		set => _crystalType = value;
	}

	[Export]
	public int CrystalCount
	{
		get => _crystalCount;
		set
		{
			_crystalCount = value;
			ApplyVisualState(logMissingReferences: false);
		}
	}
	
	private TextureRect _textureRect;
	private Label _countLabel;
	private Texture2D _iconTexture;
	private CrystalType _crystalType;
	private int _crystalCount;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_isReady = true;
		ApplyVisualState(logMissingReferences: true);
	}

	public void Update()
	{
		ApplyVisualState(logMissingReferences: _isReady);
	}

	private void ApplyVisualState(bool logMissingReferences)
	{
		if (_textureRect == null || _countLabel == null)
		{
			if (logMissingReferences && !Engine.IsEditorHint())
			{
				GD.PrintErr("CrystalIcon: TextureRect and CountLabel references must be set.");
			}

			return;
		}

		_textureRect.Texture = _iconTexture;
		_countLabel.Text = _crystalCount.ToString();
	}
}