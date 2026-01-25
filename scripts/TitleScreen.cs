using Godot;
using System;

public partial class TitleScreen : Control
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GetNode<Button>("VBoxContainer/Start").GrabFocus();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	private void OnStartPressed()
	{
		GD.Print("Start pressed!");
		GetTree().ChangeSceneToFile("res://scenes/game.tscn");
	}
	private void OnControlsPressed()
	{
		GD.Print("Controls pressed!");
		GetTree().ChangeSceneToFile("res://scenes/controls.tscn");
	}
	private void OnCreditsPressed()
	{
		GD.Print("Credits pressed!");
		GetTree().ChangeSceneToFile("res://scenes/credits.tscn");
	}
	private void OnQuitPressed()
	{
		GD.Print("Quit pressed!");
		GetTree().Quit();
	}
}
