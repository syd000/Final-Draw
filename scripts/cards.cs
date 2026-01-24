using System; 

// Cards Class
public abstract class Card{
    public string name;
    public Card_Type type;

    public float attack, defense; 
    public float time_to_heal, defense_time = 2.0;

    public Card(string card_name, Card_Type card_type)
    {
        name = card_name;
        type = card_type; 
    }
}

public class Attack_Card : Card
{
    public Attack_Card()
    {
        attack = 2.0; 
        defense = 0.0;
        time_to_heal = 3.0; 
    }
}

public class Defense_Card : Card
{
    public Defense_Card()
    {
        attack = 2.0;
        defense = 0.0;
        time_to_heal = 4.0;
    }
}

public class Health_Card : Card
{
    public Health_Card()
    {
        attack = 0.5; 
        defense = 0.5; 
        time_to_heal = 2.0;
    }
}


// ENUM for Cards (use this to assign a card type = card_id)
enum Card_Type
{
    ATK = 0, 
    DEF = 1, 
    HEAL = 2, 
    NORM = 3
};


