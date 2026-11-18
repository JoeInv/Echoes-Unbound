using System.Collections.Generic;

//This script is used to bring the users loadout selections from before the lvl into the lvl itself
public static class LoadoutSelection
{
    public static List<SelectedEcho> selected = new List<SelectedEcho>();
}

public class SelectedEcho
{
    public int echoId;
    public int fusionLvl;
    public int count;
}

//Used for the level completion screens so that if the user chooses to retry or go to next level they return to the loadout screen first
public static class PendingLoadout
{
    public static string SceneName;
}

