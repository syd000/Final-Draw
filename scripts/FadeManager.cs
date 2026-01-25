using Godot;
using System;
using Godot;
using System.Threading.Tasks;

public partial class FadeManager : CanvasLayer
{
	[Export] public ColorRect rect;

	public async Task FadeOut()
	{
		var tween = CreateTween();
		tween.TweenProperty(rect, "modulate:a", 1f, 0.4f);
		await ToSignal(tween, "finished");
	}

	public async Task FadeIn()
	{
		var tween = CreateTween();
		tween.TweenProperty(rect, "modulate:a", 0f, 0.4f);
		await ToSignal(tween, "finished");
	}
}
/*
*[Export] public EndScreen endScreen;
*if (enemyHealth.currentHealth <= 0)
*	endScreen.ShowEndScreen(true);
*
*if (playerHealth.currentHealth <= 0)
*	endScreen.ShowEndScreen(false);
*/
