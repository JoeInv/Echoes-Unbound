using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

//This script manages the player abilities (bomb & freeze)
public class PlayerAbilityManager : MonoBehaviour
{
    // Shared singleton reference for other systems to access the active ability manager.
    public static PlayerAbilityManager Instance {get; private set;}

    // Tracks which ability is queued for the next tap input.
    private enum ActiveAbility {None, Bomb, Freeze}
    private ActiveAbility activeAbility = ActiveAbility.None;

    // Bomb ability data and visual state.
    [SerializeField] private GameObject bombPrefab;
    [SerializeField] private ButtonAvailbility bombVisual;
    [SerializeField] private TMP_Text bombCount;
    [SerializeField] private float bombCooldown = 10f;
    [SerializeField] private int bombPerLvl = 2;
    private float bombCooldownTimer;
    private int bombCharges;

    // Freeze ability data and visual state.
    [SerializeField] private GameObject freezePrefab;
    [SerializeField] private ButtonAvailbility freezeVisual;
    [SerializeField] private GameObject freezeButton;
    [SerializeField] private float freezeCooldown = 30f;
    [SerializeField] private float freezeRadius = 2f;
    [SerializeField] private float freezeDuration = 2f;
    [SerializeField] private AudioClip freezeClip;
    private float freezeTimer;

    // Read-only ability states used by UI and button availability checks.
    public bool BombReady => bombCooldownTimer <= 0f && bombCharges > 0;
    public bool FreezeReady => freezeTimer <= 0f;
    public float BombCooldownProgress => bombCharges <= 0 ? 0f : 1f - Mathf.Clamp01(bombCooldownTimer/ bombCooldown);
    public float FreezeCooldownProgress => 1f - Mathf.Clamp01(freezeTimer/freezeCooldown);
    public int BombsLeft => bombCharges;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;
        bombCharges = bombPerLvl;
        bombCooldownTimer = bombCooldown;
        freezeTimer = freezeCooldown;
        bombCount.text = bombCharges.ToString();

        bool freezeUnlocked = SaveManager.Instance.IsAbilityUnlocked(SaveManager.Instance.CurrentSaveId, SaveManager.FreezeAbilityId);
        if (freezeButton != null)
        {
            freezeButton.SetActive(freezeUnlocked);
        }
    }

    private void Update()
    {
        // Tick cooldown timers while they are active.
        if (bombCooldownTimer > 0f) 
        {
            bombCooldownTimer -= Time.deltaTime;
            
        }
        if (freezeTimer > 0f) 
        {
            freezeTimer -= Time.deltaTime;
        }

        // Resolve the queued ability when the player taps the screen.
        HandleTap();

        // Update any UI visuals that represent ability readiness.
        if (bombVisual != null) 
        {
            if (activeAbility == ActiveAbility.Bomb) bombVisual.SetSelected(true);
            else bombVisual.SetProgress(BombCooldownProgress);
        }
        if (freezeVisual != null) 
        {
            if (activeAbility == ActiveAbility.Freeze) freezeVisual.SetSelected(true);
            else freezeVisual.SetProgress(FreezeCooldownProgress);
        }
    }

    public void BombPressed()
    {
        AudioManager.Instance.ButtonSFX();
        if ( activeAbility == ActiveAbility.Bomb)
        {
            activeAbility = ActiveAbility.None;
            return;
        }
        // Queue a bomb only if it is available and not on cooldown.
        if (!BombReady) return;
        activeAbility = ActiveAbility.Bomb;
    }

    public void FreezePressed()
    {
        AudioManager.Instance.ButtonSFX();
        if ( activeAbility == ActiveAbility.Freeze)
        {
            activeAbility = ActiveAbility.None;
            return;
        }
        // Queue a freeze blast only when the freeze cooldown is ready.
        if (!FreezeReady) return;
        activeAbility = ActiveAbility.Freeze;
    }

    private void HandleTap()
    {
        // No queued ability means there is nothing to do for this frame.
        if (activeAbility == ActiveAbility.None) return;
        if (!TapInput.TryGetTap(out Vector2 screenPos, out int pointerId)) return;
        if (EventSystem.current.IsPointerOverGameObject(pointerId)) return;

        // Convert the tap position from screen space to world space so abilities target the correct location.
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(screenPos);
        worldPos.z = 0f;

        if (activeAbility == ActiveAbility.Bomb) UseBomb(worldPos);
        else if (activeAbility == ActiveAbility.Freeze) UseFreeze(worldPos);

        // Reset the queued action after a successful use.
        activeAbility = ActiveAbility.None;
    }

    private void UseBomb(Vector3 worldPos)
    {
        // Consume a charge, start cooldown, and place the bomb at the selected location.
        bombCharges--;
        bombCooldownTimer = bombCooldown;
        bombCount.text = bombCharges.ToString();
        Instantiate(bombPrefab, worldPos, Quaternion.identity);
    }

    private void UseFreeze(Vector3 worldPos)
    {
        // Start the freeze cooldown and apply the visual effect at the target position.
        freezeTimer = freezeCooldown;

        if (freezePrefab != null)
        {
            AudioManager.Instance.PlaySFX(freezeClip);
            Instantiate(freezePrefab, worldPos, Quaternion.identity);
        }

        // Any living enemy within range is slowed for the configured duration.
        foreach (RobotBase enemy in RobotBase.ActiveEnemies)
        {
            if (enemy == null || !enemy.isAlive) continue;
            float sqrDist = (enemy.transform.position - worldPos).sqrMagnitude;
            if (sqrDist <= freezeRadius * freezeRadius)
            {
                enemy.ApplySlow(0f, freezeDuration);
            }
        }
    }
}
