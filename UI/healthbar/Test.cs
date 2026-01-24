// using Godot;
// using System;
// public partial class Test : Control
// {
// 	public TextureButton hurt, heal;
// 	[Export] public HealthUI health;
// 	private int changePoints = 1;
// 	public override void _Ready()
//     {
// 		hurt = GetNode<TextureButton>("TextureButton");
// 		heal = GetNode<TextureButton>("TextureButton2");
// 		health = GetNode<HealthUI>("../healthbar");
//     }
// 	private void hurtPressed()
// 	{
// 		health.Damage(changePoints);
// 	}
// 	private void healPressed()
//     {
// 		health.Heal(changePoints);
//     }
// }
