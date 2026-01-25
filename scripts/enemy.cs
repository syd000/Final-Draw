using Godot;
using System;

public partial class Enemy : Node2D
{
	// [Export] public Card current_card;
	// [Export] public Card player_card;
	public Health health;
    [Export] public float minWait = 1f;
    [Export] public float maxWait = 3f;

    [Signal] public delegate void AttackEventHandler();
    [Signal] public delegate void DefendEventHandler();
    [Signal] public delegate void HealEventHandler();


    public EnemyState currentState = EnemyState.Idle;
    private Timer stateTimer;
    private Random rnd = new Random();
    public float debuff;
	public override void _Ready()
	{
        debuff = 1;
        stateTimer = new Timer();
        AddChild(stateTimer);
        stateTimer.WaitTime = randomizeWait();
        stateTimer.OneShot = true;
        stateTimer.Timeout += OnStateTimeout;
		health = GetNode<Health>("Health");
	}

    private void OnStateTimeout()
    {
        nextState();
        execCurrentState();
        stateTimer.WaitTime = randomizeWait();
        stateTimer.Start();
    }
    private void nextState()
    {
        //random for now
        int p = rnd.Next(0,100);
        if (p < 60)
        {
            currentState = EnemyState.Attack;
        }else if (p < 90)
        {
            currentState = EnemyState.Defend;
        }
        else
        {
            currentState = EnemyState.Heal;
        }
    }
    private void execCurrentState()
    {
        switch (currentState)
        {
            case EnemyState.Attack:
            {
                //signal to game to attack
                EmitSignal(SignalName.Attack);
                break;
            }
            case EnemyState.Defend:
            {
                //signal to game to defend/ debuff player
                EmitSignal(SignalName.Defend);
                break;    
            }
            case EnemyState.Heal:
            {
                //signal to heal
                EmitSignal(SignalName.Heal);
                break;
            }
            case EnemyState.Idle:
            default:
            {
                break;
            }

        }
    }
    //will remove / refactor to not have repeats
	public void attack(Health target, float points)
	{
		target.Damage(points*debuff); //placeholder, replace with card types and values
	}
	public void heal(Health target, float points)
	{
		target.Heal(points);
	}
    private float randomizeWait()
    {
        return (float)(rnd.NextDouble()*(maxWait - minWait)+minWait);
    }

}

public enum EnemyState
{
    Idle,
    Attack,
    Defend,
    Heal
}