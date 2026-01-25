using Godot;
using System;

public partial class Menu : CanvasLayer
{
	private Control _overlay;
	private Control _pauseMenu;
	private Control _credits;
	private Control _controls;
	public CanvasLayer menu;

	public override void _Ready()
	{
		_overlay = GetNode<Control>("pause_menu");
		_pauseMenu = GetNode<Control>("pause_menu/menu_panel");
		_credits = GetNode<Control>("pause_menu/CreditsBox");
		_controls = GetNode<Control>("pause_menu/ControlsBox");
		HideAll();
	}
	
	public override void _UnhandledInput(InputEvent e)
	{
		if (Input.IsActionJustPressed("ui_cancel"))
		{
			if (!_overlay.Visible)
			{
				OpenMenu();
			}
			else
			{
				CloseMenu();
			}
		}
	}
	private void OpenMenu()
	{
		GD.Print("menu open!");
		_overlay.Visible = true;
		_pauseMenu.Visible = true;

		GetNode<Button>("pause_menu/menu_panel/Resume").GrabFocus();

		GetTree().Paused = true;
	}

	private void CloseMenu()
	{
		HideAll();
		GetTree().Paused = false;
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
		_overlay.Visible = true;
		_pauseMenu.Visible = true;
	}

	private void OnResumePressed()
	{
		CloseMenu();
	}

	private void OnCreditsPressed()
	{
		_pauseMenu.Visible = false;
		_credits.Visible = true;
		_credits.GetNode<Button>("Back").GrabFocus();
	}

	private void OnControlsPressed()
	{
		GD.Print("Controls pressed!");
		_pauseMenu.Visible = false;
		_controls.Visible = true;

		_controls.GetNode<Button>("Back").GrabFocus();
	}

	
	private void OnQuitPressed()
	{
		GD.Print("Quit pressed!");
		GetTree().Paused = false;
		GetTree().ChangeSceneToFile("res://scenes/title_screen.tscn");
		//GetTree().Quit();
	}

	private void OnCreditsBackPressed()
	{
		_credits.Visible = false;
		_controls.Visible = false;
		_pauseMenu.Visible = true;

		GetNode<Button>("pause_menu/menu_panel/Credits").GrabFocus();
	}
	private void OnControlsBackPressed()
	{
		_credits.Visible = false;
		_controls.Visible = false;
		_pauseMenu.Visible = true;

		GetNode<Button>("pause_menu/menu_panel/Controls").GrabFocus();
	}
}
