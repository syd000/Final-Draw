using Godot;

public partial class EndScreen : CanvasLayer
{
	[Export] public Label titleLabel;
	public override void _Ready()
	{
		GetNode<Button>("Back").GrabFocus();
	}

	public void ShowEndScreen(bool playerWon)
	{
		titleLabel.Text = playerWon ? "YOU WIN!" : "GAME OVER!";
		Visible = true;
	}
	private void OnBackPressed()
	{
		// after seeing msg
		GetTree().ChangeSceneToFile("res://scenes/title_screen.tscn");
	}
}
