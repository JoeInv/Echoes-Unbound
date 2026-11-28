using UnityEngine;
using SQLite;
using System.IO;
using System.Linq;
using System.Collections.Generic;


//The only file that touches the save file and every other script goes through this file rather than opening its own connection
public class SaveManager : MonoBehaviour
{
    private const int TotalLevels = 2;
    public const int MaxFusionLvl = 3;
    public const int MaxLoadoutSlots = 6;
    public const int BombAbilityId = 1;
    public const int FreezeAbilityId = 2;
    [SerializeField] private int starterEchoId = 1;
    private SQLiteConnection db;
    private string dbPath;
    private string backupPath;
    public static SaveManager Instance { get; private set; }
    public int CurrentSaveId { get; private set; }


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(this);

        #if UNITY_IOS && !UNITY_EDITOR
        SQLitePCL.raw.SetProvider(new SQLitePCL.SQLite3Provider_sqlite3());
        SQLitePCL.raw.FreezeProvider(true);
        #else
        SQLitePCL.Batteries_V2.Init();
        #endif
        dbPath = System.IO.Path.Combine(Application.persistentDataPath, "echoesunbound_data.db");
        backupPath = dbPath + ".bak";
        //Checks whether the file isn't corrupted or tampered with and then opens the connecion to it
        OpenValidatedDatabase();

        CurrentSaveId = LoadOrCreateSave();

        //Checks whether the values in the save makes sense
        if (!ValidateSaveData())
        {
            Debug.LogWarning("Save data is invalid. Creating a new save.");
            RecoverSaveData();
        }
    }

    private SQLiteConnection OpenConnection()
    {
        SQLiteConnection connection = new SQLiteConnection(dbPath);
        connection.Execute("PRAGMA foreign_keys = ON;");
        return connection;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
             db?.Close();
        }
    }

    //Creates the tables if they don't exist
    private void CreateTables()
    {
        db.CreateTable<SaveState>();

        //Had to do these 2 tables this way because CreateTable doesn't support making foreign keys
        db.Execute(@"CREATE TABLE IF NOT EXISTS player_echoes (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        echo_id INTEGER,
        save_id INTEGER,
        fusion_lvl INTEGER DEFAULT 1,
        echo_count INTEGER,
        FOREIGN KEY (save_id) REFERENCES save_state(save_id));");

        db.Execute(@"CREATE TABLE IF NOT EXISTS unlocked_abilities (
        save_id INTEGER,
        ability_id INTEGER,
        FOREIGN KEY (save_id) REFERENCES save_state(save_id));");
    }

    //Opens the database connection after confirming the files integrity first. Also repairs the save if needed.
    private void OpenValidatedDatabase()
    {
        if (File.Exists(dbPath) && !SaveIntegrity.IsValid(dbPath))
        {
            Debug.LogWarning("Database integrity check failed. Attempting to restore from backup.");
            if (SaveIntegrity.TryRestoreFromBackup(dbPath, backupPath))
            {
                Debug.Log("Database restored from backup.");
            }
            else
            {
                Debug.LogError("Failed to restore database from backup. Creating a new database.");
                File.Delete(dbPath);
            }
        }

        db = OpenConnection();
        CreateTables();
    }

    //Called when ValidateSaveData() finds an impossible value in the file and if so tries to restore with the backup.
    //If the backup fails then it wipes both and creates a new save
    private void RecoverSaveData()
    {
        db.Close();
        if (SaveIntegrity.TryRestoreFromBackup(dbPath, backupPath))
        {
            db = OpenConnection();
            Debug.Log("Database restored from backup.");
            if (ValidateSaveData())
            {
                Debug.Log("Save data is now valid after restoration.");
                return;
            }
            db.Close();
        }
        Debug.LogWarning("Failed to restore from backup or save data is still invalid. Creating a new save.");
        File.Delete(dbPath);
        db = OpenConnection();
        CreateTables();
        CurrentSaveId = CreateNewSave();
    }

    //Checks whether the values are plausible 
    private bool ValidateSaveData()
    {
        SaveState saveState = db.Table<SaveState>().FirstOrDefault(s => s.save_id == CurrentSaveId);
        if (saveState == null)
        {
            Debug.LogWarning("No save state found for the current save ID.");
            return false;
        }

        if (saveState.highest_level_completed < 0 || saveState.highest_level_completed > TotalLevels)
        {
            Debug.LogWarning($"Invalid highest level completed: {saveState.highest_level_completed}");
            return false;
        }

        foreach (PlayerEchoes echo in db.Table<PlayerEchoes>().Where(e => e.save_id == CurrentSaveId))
        {
            if (echo.echo_count < 0)
            {
                Debug.LogWarning($"Invalid echo count for echo ID {echo.echo_id}: {echo.echo_count}");
                return false;
            }
            if (echo.fusion_lvl < 1 || echo.fusion_lvl > MaxFusionLvl)
            {
                Debug.LogWarning($"Invalid echo count for echo ID {echo.echo_id}: {echo.fusion_lvl}");
                return false;
            }
        }

        return true;
    }

    //Refreshes the backup & checksum after a write
    private void SecureSaveData()
    {
        db.Close();
        SaveIntegrity.SecureSave(dbPath, backupPath);
        db = OpenConnection();
    }

    //Returns the first save found or creates a new one if it's a brand new save
    private int LoadOrCreateSave()
    {
        SaveState existingSave = db.Table<SaveState>().FirstOrDefault();
        if (existingSave != null)
        {
            return existingSave.save_id;
        }
        else
        {
            return CreateNewSave();
        }
    }

    public int CreateNewSave()
    {
        var newSave = new SaveState();
        db.Insert(newSave);
        UnlockAbility(newSave.save_id, BombAbilityId, false);
        RecordCatch(newSave.save_id, starterEchoId, false);
        RecordCatch(newSave.save_id, starterEchoId, false);
        SecureSaveData();
        return newSave.save_id;
    }

    public int GetHighestLevelCompleted()
    {
        SaveState saveState = db.Table<SaveState>().FirstOrDefault(s => s.save_id == CurrentSaveId);
        return saveState?.highest_level_completed ?? 0;
    }

    public void CompleteLevel(int levelNum)
    {
        SaveState saveState = db.Table<SaveState>().FirstOrDefault(s => s.save_id == CurrentSaveId);
        if (saveState != null)
        {
            if (levelNum > saveState.highest_level_completed)
            {
                saveState.highest_level_completed = levelNum;
                db.Update(saveState);
                SecureSaveData();
            }
        }
        else
        {
            Debug.LogError($"No save state found for save ID {CurrentSaveId}");
            return;
        }
    }

    //Records the caught echo to the database and always sets fusion_lvl to 1 since wild echoes won't be a higher fusion level than 1
    public void RecordCatch(int saveId, int echoId, bool secure = true)
    {
        var existingRecord = db.Table<PlayerEchoes>().FirstOrDefault(e => e.save_id == saveId && e.echo_id == echoId && e.fusion_lvl == 1);
        if (existingRecord == null)
        {
            db.Insert(new PlayerEchoes
            {
                save_id = saveId,
                echo_id = echoId,
                fusion_lvl = 1,
                echo_count = 1
            });
        }
        else
        {
           existingRecord.echo_count++;
            db.Update(existingRecord);
        }
        if (secure) SecureSaveData();
    }

    // Gets how many copies of a specific echo there is
    public int GetEchoCount(int saveId, int echoId, int fusionlvl = 1)
    {
       PlayerEchoes row = db.Table<PlayerEchoes>().FirstOrDefault(e => e.save_id == saveId && e.echo_id == echoId && e.fusion_lvl == fusionlvl);
        return row?.echo_count ?? 0;
    }

    public void UnlockAbility(int saveId, int abilityId, bool secure = true)
    {
        if (IsAbilityUnlocked(saveId, abilityId))
            return;
        db.Insert(new UnlockedAbilities
        {
            save_id = saveId,
            ability_id = abilityId
        });
        if (secure) SecureSaveData();
    }

    public bool IsAbilityUnlocked(int saveId, int abilityId)
    {
        return db.Table<UnlockedAbilities>().Any(a => a.save_id == saveId && a.ability_id == abilityId);
    }

    public List<PlayerEchoes> GetOwnedEchoes(int saveId)
    {
        return db.Table<PlayerEchoes>().Where(e => e.save_id == saveId && e.echo_count > 0).ToList();
    }

    //Takes 2 of the same echo and fuses them into 1 echon at the next fusion lvl
    // Bloog lvl 1 + Bloog lvl 1 = Bloog lvl 2 (Both lvl 1 Bloog's are consumed in the process)
    public bool TryFuse(int saveId, int echoId, int fusionLvl)
    {
        if (fusionLvl >= MaxFusionLvl) return false;

        PlayerEchoes source = db.Table<PlayerEchoes>().FirstOrDefault(e => e.save_id == saveId && e.echo_id == echoId && e.fusion_lvl == fusionLvl);
        if (source == null || source.echo_count < 2) return false;

        source.echo_count -= 2;
        db.Update(source);

        int nextLvl = fusionLvl + 1;
        PlayerEchoes target = db.Table<PlayerEchoes>().FirstOrDefault(e => e.save_id == saveId && e.echo_id == echoId && e.fusion_lvl == nextLvl);
        if (target == null)
        {
            db.Insert(new PlayerEchoes { save_id = saveId, echo_id = echoId, fusion_lvl = nextLvl, echo_count = 1 });
        }
        else
        {
            target.echo_count++;
            db.Update(target);
        }

        SecureSaveData();
        return true;
    }

}
