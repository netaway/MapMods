using System.Collections.Generic;

namespace MapMods;

/// <summary>
/// Classificações padrão baseadas nos RawName reais do ExileCore.
/// IDs confirmados via janela de gerenciamento do plugin.
/// </summary>
public static class DefaultModRatings
{
    public static readonly Dictionary<string, ModRating> Defaults = new()
    {
        // ========================
        // RUINS
        // ========================

        // No regen (visto na screenshot como "Players cannot Regenerate Life...")
        { "MapPlayerNoLifeRegenerationMapWorlds",              ModRating.Bad },
        { "MapPlayerNoManaRegenerationMapWorlds",              ModRating.Bad },
        { "MapPlayerNoFlaskChargesMapWorlds",                  ModRating.Bad },
        { "MapPlayerNoLeechMapWorlds",                         ModRating.Bad },

        // Reflect
        { "MapPlayerPhysicalDamageReflectedAsPhysicalMapWorlds",   ModRating.Bad },
        { "MapMonsterElementalReflection3MapWorlds",               ModRating.Bad },
        { "MapMonsterElementalReflection2MapWorlds",               ModRating.Bad },
        { "MapMonsterElementalReflection1MapWorlds",               ModRating.Bad },

        // Curses no player
        { "MapPlayerCurse1MapWorlds",   ModRating.Bad },
        { "MapPlayerCurse2MapWorlds",   ModRating.Bad },
        { "MapPlayerCursed1MapWorlds",  ModRating.Bad },
        { "MapPlayerCursed2MapWorlds",  ModRating.Bad },

        // Resistências máximas reduzidas
        { "MapPlayerMaxResistancesMapWorlds",       ModRating.Bad },
        { "MapPlayerReducedMaxFireResMapWorlds",    ModRating.Bad },
        { "MapPlayerReducedMaxColdResMapWorlds",    ModRating.Bad },
        { "MapPlayerReducedMaxLightResMapWorlds",   ModRating.Bad },

        // Armadura / Evasão / Block reduzidos
        { "MapMonsterPhysicalResistance3MapWorlds", ModRating.Neutral },
        { "MapPlayerReducedArmourMapWorlds",        ModRating.Bad },
        { "MapPlayerReducedEvasionMapWorlds",       ModRating.Bad },
        { "MapPlayerReducedBlockMapWorlds",         ModRating.Bad },

        // Cooldown reduzido (visto na screenshot)
        { "MapPlayerReducedCooldownRecoveryMapWorlds", ModRating.Bad },

        // Dano elemental extra em monstros (vistos na screenshot)
        { "MapMonsterFireDamage3MapWorlds",      ModRating.Bad },
        { "MapMonsterFireDamage2MapWorlds",      ModRating.Bad },
        { "MapMonsterFireDamage1MapWorlds",      ModRating.Bad },
        { "MapMonsterColdDamage3MapWorlds",      ModRating.Bad },
        { "MapMonsterColdDamage2MapWorlds",      ModRating.Bad },
        { "MapMonsterColdDamage1MapWorlds",      ModRating.Bad },
        { "MapMonsterAllDamageAlwaysIgnitesMapWorlds", ModRating.Bad },

        // Monstros rápidos (visto na screenshot)
        { "MapMonsterFast3MapWorlds",   ModRating.Bad },
        { "MapMonsterFast2MapWorlds",   ModRating.Bad },
        { "MapMonsterFast1MapWorlds",   ModRating.Bad },

        // Monstros com vida extra
        { "MapMonsterLife3MapWorlds",   ModRating.Neutral },
        { "MapMonsterLife2MapWorlds",   ModRating.Neutral },
        { "MapMonsterLife1MapWorlds",   ModRating.Neutral },

        // Monstros com auras extras
        { "MapMonsterExtraAurasMapWorlds",      ModRating.Bad },
        { "MapBossExtraAurasMapWorlds",         ModRating.Bad },

        // Hinder on hit (visto na screenshot)
        { "MapMonstersImpaleOnHit3MapWorlds",   ModRating.Bad },
        { "MapMonstersImpaleOnHit2MapWorlds",   ModRating.Bad },
        { "MapMonstersImpaleOnHit1MapWorlds",   ModRating.Bad },

        // Hexproof (visto na screenshot)
        { "MapHexproofMapWorlds",               ModRating.Bad },

        // Bloodlines (visto na screenshot)
        { "MapBloodlinesModOnMagicsMapWorlds",  ModRating.Neutral },

        // Nemesis (visto na screenshot)
        { "MapNemesisModOnRaresMapWorlds",      ModRating.Neutral },

        // Avoid poison/bleed (visto na screenshot)
        { "MapMonstersAvoidPoisonBleedBlind3MapWorlds", ModRating.Neutral },
        { "MapMonstersAvoidPoisonBleedBlind2MapWorlds", ModRating.Neutral },
        { "MapMonstersAvoidPoisonBleedBlind1MapWorlds", ModRating.Neutral },

        // Bosses com mais vida/aoe (visto na screenshot)
        { "MapBossPossessedMapWorlds",          ModRating.Bad },

        // ========================
        // BONS
        // ========================

        // IIQ / IIR
        { "MapItemQuantityMapWorlds",            ModRating.Good },
        { "MapItemQuantity2MapWorlds",           ModRating.Good },
        { "MapItemQuantity3MapWorlds",           ModRating.Good },
        { "MapItemRarityMapWorlds",              ModRating.Good },
        { "MapItemRarity2MapWorlds",             ModRating.Good },
        { "MapItemRarity3MapWorlds",             ModRating.Good },

        // Pack size (visto na screenshot)
        { "MapMorePackVarietyMapWorlds",         ModRating.Good },
        { "MapMonsterPacksRangedMapWorlds",      ModRating.Good },
        { "MapMonsterPacksKitavaMapWorlds",      ModRating.Good },

        // Monsters com mods de chain etc (neutro/bom dependendo da build)
        { "MapMonsterChainMapWorlds",            ModRating.Neutral },

        // Totems (pode ser bom ou ruim dependendo da build)
        { "MapTotemsMapWorlds",                  ModRating.Neutral },

        // Curse effect nos monstros (bom para builds que cursam)
        { "MapMonstersCurseEffectOnSelfFinal3MapWorlds", ModRating.Good },
        { "MapMonstersCurseEffectOnSelfFinal2MapWorlds", ModRating.Good },
        { "MapMonstersCurseEffectOnSelfFinal1MapWorlds", ModRating.Good },

        // Monsters max life + ES (visto na screenshot)
        { "MapMonstersMaximumLifeAddedEnergyShieldMapWorlds", ModRating.Neutral },

        // Monsters chance to inflict ailment (visto na screenshot)
        { "MapMonstersChanceToInflictStatusAilmentMapWorlds", ModRating.Bad },

        // Blind on hit (visto na screenshot)
        { "MapMonstersBlindOnHitMapWorlds",      ModRating.Neutral },
    };
}
