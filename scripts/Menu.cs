using Godot;
using System;

public partial class Menu : CanvasLayer
{
	private Control _overlay;
	private Control _pauseMenu;
	private Control _credits;
	private Control _controls;

	public override void _Ready()
	{
		_overlay = GetNode<Control>("pause_menu");
		_pauseMenu = GetNode<Control>("pause_menu/menu_panel");
		_credits = GetNode<Control>("pause_menu/CreditsBox");
		_controls = GetNode<Control>("pause_menu/ControlsBox");
		HideAll();
	}

	private void HideAll()
	{
		_overlay.Visible = false;
		_pauseMenu.Visible = false;
		_credits.Visible = false;
		_controls.Visible = false;
	}

	private void OnPausePressed()
	{
		GD.Print("HIIII pressed");
		_overlay.Visible = true;
		_pauseMenu.Visible = true;
	}

	private void OnResumePressed()
	{
		HideAll();
	}

	private void OnCreditsPressed()
	{
		_pauseMenu.Visible = false;
		_credits.Visible = true;
	}

	private void OnControlsPressed()
	{
		_pauseMenu.Visible = false;
		_controls.Visible = true;
	}
	
	private void OnQuitPressed()
	{
		GD.Print("Quit pressed!");
		GetTree().ChangeSceneToFile("res://scenes/title_screen.tscn");
		//GetTree().Quit();
	}

	private void OnBackPressed()
	{
		_credits.Visible = false;
		_controls.Visible = false;
		_pauseMenu.Visible = true;
	}
}
