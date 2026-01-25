using Godot;
using System;

public partial class Credits : Control
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GetNode<Button>("Back").GrabFocus();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	private void OnBackPressed()
	{
		GD.Print("Back pressed!");
		GetTree().ChangeSceneToFile("res://scenes/title_screen.tscn");
	}
}
