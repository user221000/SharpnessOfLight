using System;

namespace SharpnessOfLight.Client.Api
{
    [Serializable]
    public class CombatStateDto
    {
        public int TurnNumber;
        public float Distance;
        public ChampionDto[] Champions = Array.Empty<ChampionDto>();
        public string[] CombatLog = Array.Empty<string>();
    }

    [Serializable]
    public class ChampionDto
    {
        public int Id;
        public string Name = "";
        public float MaxHealth;
        public float CurrentHealth;
        public bool IsAlive;
        public float AttackDamage;
        public float AbilityPower;
        public float Armor;
        public float MagicResist;
        public float MoveSpeed;
        public float AttackRange;
        public int AttackCooldownTurns;
        public int CurrentAttackCooldown;
        public bool IsAttackOnCooldown;
        public AbilityDto[] Abilities = Array.Empty<AbilityDto>();
    }

    [Serializable]
    public class AbilityDto
    {
        public int Id;
        public string Name = "";
        public int Level;
        public float AbilityPowerScaling;
        public float AttackDamageScaling;
        public string DamageType = "";
        public float Range;
        public int CooldownTurns;
        public int CurrentCooldown;
        public bool IsOnCooldown;
    }

    [Serializable]
    public class AbilityCastResultDto
    {
        public bool Success;
        public string Message = "";
        public int CooldownApplied;
        public string CasterName = "";
        public string TargetName = "";
        public string AbilityName = "";
        public float DamageDealt;
        public float TargetRemainingHealth;
        public bool TargetDied;
    }

    [Serializable]
    public class BasicAttackResultDto
    {
        public bool Success;
        public string Message = "";
        public int CooldownApplied;
        public string AttackerName = "";
        public string TargetName = "";
        public float DamageDealt;
        public float TargetRemainingHealth;
        public bool TargetDied;
    }
}
