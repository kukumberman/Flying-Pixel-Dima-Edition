using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class HealthSystem : MonoBehaviour
{
    public class OnHealthChangedEventArgs
    {
        public HealthSystem Owner = null;
        public int CurrentAmount = 0;
        public int MaxAmount = 0;

        public OnHealthChangedEventArgs(HealthSystem owner, int currentAmount, int maxAmount)
        {
            Owner = owner;
            CurrentAmount = currentAmount;
            MaxAmount = maxAmount;
        }
    }

    public class OnDamageTakenEventArgs
    {
        public HealthSystem Owner = null;
        public int DamageAmount = 0;
        public bool IsCritical = false;

        public OnDamageTakenEventArgs(HealthSystem owner, int damageAmount, bool isCritical)
        {
            Owner = owner;
            DamageAmount = damageAmount;
            IsCritical = isCritical;
        }
    }

    public event Action<HealthSystem> OnRevive;
    public event Action<HealthSystem> OnDeath;
    public event Action<OnHealthChangedEventArgs> OnHealthChanged;
    public event Action<OnDamageTakenEventArgs> OnDamageTaken;

    public bool IsImmortal = false;

    [SerializeField] private int startHealth = 100;

    private int currentHealth = 0;
    private int maxHealth = 0;

    private void Awake()
    {
        currentHealth = maxHealth = startHealth;
    }

    private void Start()
    {
        OnHealthChanged?.Invoke(new OnHealthChangedEventArgs(this, currentHealth, maxHealth));
    }

    public bool IsAlive() => currentHealth > 0;

    public void TakeDamage(int amount)
    {
        if (amount < 0) return;

        if (IsImmortal) return;

        if (IsAlive())
        {
            currentHealth = Mathf.Max(0, currentHealth - amount);

            OnDamageTaken?.Invoke(new OnDamageTakenEventArgs(this, amount, !IsAlive()));
            OnHealthChanged?.Invoke(new OnHealthChangedEventArgs(this, currentHealth, maxHealth));

            if (currentHealth == 0)
            {
                OnDeath?.Invoke(this);
            }
        }
    }

    public void Heal(int amount)
    {
        if (amount < 0) return;

        if (!IsAlive())
        {
            OnRevive?.Invoke(this);
        }

        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);

        OnHealthChanged?.Invoke(new OnHealthChangedEventArgs(this, currentHealth, maxHealth));
    }

    public void ImmediateDeath()
    {
        IsImmortal = false;

        TakeDamage(currentHealth);
    }
}