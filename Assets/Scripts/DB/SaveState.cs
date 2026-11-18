using SQLite;


//Stores the players save and tracks their progress
[Table ("save_state")]
public class SaveState
{
    [PrimaryKey, AutoIncrement]
    public int save_id { get; set; }
    public int highest_level_completed { get; set; }
}

//Stores the echoes in the players collection, echo_id links to different echoes while echo_count is how many of said echo the player owns
//then fusion_lvl allows there to be the same echo, but at different levels so the player can own a 2x lvl 1 bloogs and also a lvl 2 bloog at the same time
[Table ("player_echoes")]
public class PlayerEchoes
{
    [PrimaryKey, AutoIncrement]
    public int id { get; set; }
    public int echo_id { get; set; }
    public int save_id { get; set; }
    public int fusion_lvl {get; set;} = 1;
    public int echo_count { get; set; }
}

//Stores which abilities the player has unlocked, but the abilities themselves live in the code
[Table ("unlocked_abilities")]
public class UnlockedAbilities
{
    public int save_id { get; set; }
    public int ability_id { get; set; }
}
