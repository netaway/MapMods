using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace MapMods;

/// <summary>
/// Mapeamento de textos de Translation -> Rating, baseado no POE1_standard_color_mods.json
/// Quando o Translation do mod bater com um padrão, usa o texto limpo e o rating sugerido.
/// </summary>
public static class TranslationDatabase
{
    public record TranslationEntry(Regex Pattern, string Display, ModRating Rating);

    public static readonly List<TranslationEntry> Entries = new()
    {
        new(new Regex(@"[\d\.\-\+eE]+%\ chance\ to\ drop\ an\ additional\ Awakened\ Sextant", RegexOptions.IgnoreCase | RegexOptions.Singleline), "#% chance to drop an additional Awakened Sextant", ModRating.Good),
        new(new Regex(@"[\d\.\-\+eE]+%\ chance\ to\ drop\ an\ additional\ Chaos\ Orb", RegexOptions.IgnoreCase | RegexOptions.Singleline), "#% chance to drop an additional Chaos Orb", ModRating.Good),
        new(new Regex(@"[\d\.\-\+eE]+%\ chance\ to\ drop\ an\ additional\ Divine\ Orb", RegexOptions.IgnoreCase | RegexOptions.Singleline), "#% chance to drop an additional Divine Orb", ModRating.Good),
        new(new Regex(@"[\d\.\-\+eE]+%\ chance\ to\ drop\ an\ additional\ Exalted\ Orb", RegexOptions.IgnoreCase | RegexOptions.Singleline), "#% chance to drop an additional Exalted Orb", ModRating.Good),
        new(new Regex(@"[\d\.\-\+eE]+%\ chance\ to\ drop\ an\ additional\ Grand\ Eldritch\ Ember", RegexOptions.IgnoreCase | RegexOptions.Singleline), "#% chance to drop an additional Grand Eldritch Ember", ModRating.Bad),
        new(new Regex(@"[\d\.\-\+eE]+%\ chance\ to\ drop\ an\ additional\ Grand\ Eldritch\ Ichor", RegexOptions.IgnoreCase | RegexOptions.Singleline), "#% chance to drop an additional Grand Eldritch Ichor", ModRating.Bad),
        new(new Regex(@"[\d\.\-\+eE]+%\ chance\ to\ drop\ an\ additional\ Orb\ of\ Annulment", RegexOptions.IgnoreCase | RegexOptions.Singleline), "#% chance to drop an additional Orb of Annulment", ModRating.Good),
        new(new Regex(@"[\d\.\-\+eE]+%\ chance\ to\ drop\ an\ additional\ Polished\ Divination\ Scarab", RegexOptions.IgnoreCase | RegexOptions.Singleline), "#% chance to drop an additional Polished Divination Scarab", ModRating.Good),
        new(new Regex(@"Take\ [\d\.\-\+eE]+\ Chaos\ Damage\ per\ second\ during\ any\ Flask\ Effect", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Take # Chaos Damage per second during any Flask Effect", ModRating.Bad),
        new(new Regex(@"[\d\.\-\+eE]+%\ chance\ to\ be\ targeted\ by\ a\ Meteor\ when\ you\ use\ a\ Flask", RegexOptions.IgnoreCase | RegexOptions.Singleline), "#% chance to be targeted by a Meteor when you use a Flask", ModRating.Bad),
        new(new Regex(@"[\d\.\-\+eE]+%\ reduced\ Defences\ per\ Frenzy\ Charge", RegexOptions.IgnoreCase | RegexOptions.Singleline), "#% reduced Defences per Frenzy Charge", ModRating.Bad),
        new(new Regex(@"[\d\.\-\+eE]+%\ reduced\ Recovery\ rate\ of\ Life\ and\ Energy\ Shield", RegexOptions.IgnoreCase | RegexOptions.Singleline), "#% reduced Recovery rate of Life and Energy Shield", ModRating.Bad),
        new(new Regex(@"[\d\.\-\+eE]+%\ reduced\ Recovery\ rate\ of\ Life\ and\ Energy\ Shield\ per\ Power\ Charge", RegexOptions.IgnoreCase | RegexOptions.Singleline), "#% reduced Recovery rate of Life and Energy Shield per Power Charge", ModRating.Bad),
        new(new Regex(@"[\d\.\-\+eE]+%\ reduced\ Recovery\ Rate\ of\ Life,\ Mana\ and\ Energy\ Shield\ per\ Endurance\ Charge", RegexOptions.IgnoreCase | RegexOptions.Singleline), "#% reduced Recovery Rate of Life, Mana and Energy Shield per Endurance Charge", ModRating.Bad),
        new(new Regex(@"Players\ have\ [\d\.\-\+eE]+%\ to\ all\ maximum\ Resistances", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Players have #% to all maximum Resistances", ModRating.Bad),
        new(new Regex(@"Area\ contains\ Runes\ of\ the\ Searing\ Exarch", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Area contains Runes of the Searing Exarch", ModRating.Bad),
        new(new Regex(@"[\d\.\-\+eE]+%\ increased\ quantity\ of\ Artifacts\ dropped\ by\ Monsters", RegexOptions.IgnoreCase | RegexOptions.Singleline), "#% increased quantity of Artifacts dropped by Monsters", ModRating.Good),
        new(new Regex(@"[\d\.\-\+eE]+%\ increased\ Quantity\ of\ Artifacts\ dropped\ by\ Monsters", RegexOptions.IgnoreCase | RegexOptions.Singleline), "#% increased Quantity of Artifacts dropped by Monsters", ModRating.Good),
        new(new Regex(@"Excavated\ Chests\ have\ a\ [\d\.\-\+eE]+%\ chance\ to\ contain\ twice\ as\ many\ Items", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Excavated Chests have a #% chance to contain twice as many Items", ModRating.Good),
        new(new Regex(@"Area\ contains\ [\d\.\-\+eE]+\ additional\ Chest\ Markers", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Area contains # additional Chest Markers", ModRating.Good),
        new(new Regex(@"Area\ contains\ [\d\.\-\+eE]+%\ increased\ number\ of\ Runic\ Monster\ Markers", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Area contains #% increased number of Runic Monster Markers", ModRating.Good),
        new(new Regex(@"[\d\.\-\+eE]+%\ increased\ Explosive\ Radius", RegexOptions.IgnoreCase | RegexOptions.Singleline), "#% increased Explosive Radius", ModRating.Good),
        new(new Regex(@"[\d\.\-\+eE]+%\ increased\ Explosive\ Radius\ in\ your\ Maps", RegexOptions.IgnoreCase | RegexOptions.Singleline), "#% increased Explosive Radius in your Maps", ModRating.Good),
        new(new Regex(@"Area\ contains\ [\d\.\-\+eE]+%\ increased\ number\ of\ Remnants", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Area contains #% increased number of Remnants", ModRating.Good),
        new(new Regex(@"Area\ contains\ [\d\.\-\+eE]+\ additional\ Underground\ Areas", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Area contains # additional Underground Areas", ModRating.Good),
        new(new Regex(@"Area\ contains\ Medved,\ Feller\ of\ Heroes", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Area contains Medved, Feller of Heroes", ModRating.Bad),
        new(new Regex(@"Area\ contains\ Vorana,\ Last\ to\ Fall", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Area contains Vorana, Last to Fall", ModRating.Bad),
        new(new Regex(@"Area\ contains\ Uhtred,\ Covetous\ Traitor", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Area contains Uhtred, Covetous Traitor", ModRating.Bad),
        new(new Regex(@"Area\ contains\ Olroth,\ Origin\ of\ the\ Fall", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Area contains Olroth, Origin of the Fall", ModRating.Bad),
        new(new Regex(@"[\d\.\-\+eE]+%\ increased\ Quantity\ of\ Vendor\ Refresh\ Currencies\ dropped\ by\ Monsters\ in\ Area", RegexOptions.IgnoreCase | RegexOptions.Singleline), "#% increased Quantity of Vendor Refresh Currencies dropped by Monsters in Area", ModRating.Good),
        new(new Regex(@"Area\ has\ patches\ of\ Awakeners'\ Desolation", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Area has patches of Awakeners' Desolation", ModRating.Bad),
        new(new Regex(@"Monsters'\ Hits\ can't\ be\ Evaded", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Monsters' Hits can't be Evaded", ModRating.Bad),
        new(new Regex(@"Monsters\ are\ Hexproof", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Monsters are Hexproof", ModRating.Bad),
        new(new Regex(@"Monsters\ have\ [\d\.\-\+eE]+%\ chance\ to\ Avoid\ Elemental\ Ailments", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Monsters have #% chance to Avoid Elemental Ailments", ModRating.Bad),
        new(new Regex(@"Monsters\ cannot\ be\ Leeched\ from", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Monsters cannot be Leeched from", ModRating.Bad),
        new(new Regex(@"Monsters\ cannot\ be\ Stunned", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Monsters cannot be Stunned", ModRating.Bad),
        new(new Regex(@"Monsters'\ Action\ Speed\ cannot\ be\ modified\ to\ below\ Base\ Value\\nMonsters'\ Movement\ Speed\ cannot\ be\ modified\ to\ below\ Base\ Value", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Monsters' Action Speed cannot be modified to below Base Value | Monsters' Movement Speed cannot be modified to below Base Value", ModRating.Bad),
        new(new Regex(@"Monsters\ reflect\ [\d\.\-\+eE]+%\ of\ Elemental\ Damage", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Monsters reflect #% of Elemental Damage", ModRating.Bad),
        new(new Regex(@"Monsters\ reflect\ [\d\.\-\+eE]+%\ of\ Physical\ Damage", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Monsters reflect #% of Physical Damage", ModRating.Bad),
        new(new Regex(@"Players\ have\ [\d\.\-\+eE]+%\ less\ Armour", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Players have #% less Armour", ModRating.Bad),
        new(new Regex(@"Players\ have\ [\d\.\-\+eE]+%\ reduced\ Chance\ to\ Block", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Players have #% reduced Chance to Block", ModRating.Bad),
        new(new Regex(@"Players\ cannot\ inflict\ Exposure", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Players cannot inflict Exposure", ModRating.Bad),
        new(new Regex(@"Players\ have\ [\d\.\-\+eE]+%\ less\ Cooldown\ Recovery\ Rate", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Players have #% less Cooldown Recovery Rate", ModRating.Bad),
        new(new Regex(@"Players\ are\ targeted\ by\ a\ Meteor\ when\ they\ use\ a\ Flask", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Players are targeted by a Meteor when they use a Flask", ModRating.Bad),
        new(new Regex(@"Players\ have\ [\d\.\-\+eE]+%\ less\ Recovery\ Rate\ of\ Life\ and\ Energy\ Shield", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Players have #% less Recovery Rate of Life and Energy Shield", ModRating.Bad),
        new(new Regex(@"Players\ have\ no\ Life\ or\ Mana\ Regeneration", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Players have no Life or Mana Regeneration", ModRating.Bad),
        new(new Regex(@"Players\ have\ [\d\.\-\+eE]+%\ reduced\ effect\ of\ Non\-Curse\ Auras\ from\ Skills", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Players have #% reduced effect of Non-Curse Auras from Skills", ModRating.Bad),
        new(new Regex(@"Players\ have\ [\d\.\-\+eE]+%\ less\ Recovery\ Rate\ of\ Life,\ Mana\ and\ Energy\ Shield", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Players have #% less Recovery Rate of Life, Mana and Energy Shield", ModRating.Bad),
        new(new Regex(@"Players\ cannot\ Regenerate\ Life,\ Mana\ or\ Energy\ Shield", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Players cannot Regenerate Life, Mana or Energy Shield", ModRating.Bad),
        new(new Regex(@"The\ First\ 3\ Possessed\ Monsters\ drop\ an\ additional\ Winged\ Scarab", RegexOptions.IgnoreCase | RegexOptions.Singleline), "The First 3 Possessed Monsters drop an additional Winged Scarab", ModRating.Good),
        new(new Regex(@"Rare\ Monsters\ have\ Volatile\ Cores", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Rare Monsters have Volatile Cores", ModRating.Bad),
        new(new Regex(@"Area\ contains\ Drowning\ Orbs", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Area contains Drowning Orbs", ModRating.Bad),
        new(new Regex(@"Players\ are\ assaulted\ by\ Bloodstained\ Sawblades", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Players are assaulted by Bloodstained Sawblades", ModRating.Bad),
        new(new Regex(@"[\d\.\-\+eE]+%\ reduced\ Effect\ of\ Non\-Curse\ Auras\ from\ your\ Skills\ on\ Enemies", RegexOptions.IgnoreCase | RegexOptions.Singleline), "#% reduced Effect of Non-Curse Auras from your Skills on Enemies", ModRating.Bad),
        new(new Regex(@"Projectiles\ are\ fired\ in\ random\ directions", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Projectiles are fired in random directions", ModRating.Bad),
        new(new Regex(@"[\d\.\-\+eE]+%\ increased\ Quantity\ of\ Items\ Found\ in\ Excavated\ Chests", RegexOptions.IgnoreCase | RegexOptions.Singleline), "#% increased Quantity of Items Found in Excavated Chests", ModRating.Good),
        new(new Regex(@"Excavated\ Chests\ contain\ an\ additional\ Fractured\ Item", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Excavated Chests contain an additional Fractured Item", ModRating.Good),
        new(new Regex(@"Excavated\ Chests\ contain\ an\ additional\ Influenced\ Item", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Excavated Chests contain an additional Influenced Item", ModRating.Good),
        new(new Regex(@"Excavated\ Chests\ contain\ an\ additional\ Stacked\ Deck", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Excavated Chests contain an additional Stacked Deck", ModRating.Good),
        new(new Regex(@"Excavated\ Chests\ contain\ additional\ Black\ Scythe\ Artifacts", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Excavated Chests contain additional Black Scythe Artifacts", ModRating.Good),
        new(new Regex(@"[\d\.\-\+eE]+%\ increased\ Quantity\ of\ Artifacts\ found\ in\ Excavated\ Chests", RegexOptions.IgnoreCase | RegexOptions.Singleline), "#% increased Quantity of Artifacts found in Excavated Chests", ModRating.Good),
        new(new Regex(@"[\d\.\-\+eE]+%\ increased\ Quantity\ of\ Expedition\ Logbooks\ found\ in\ Excavated\ Chests", RegexOptions.IgnoreCase | RegexOptions.Singleline), "#% increased Quantity of Expedition Logbooks found in Excavated Chests", ModRating.Good),
        new(new Regex(@"Runic\ Monsters\ drop\ an\ additional\ Influenced\ Item", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Runic Monsters drop an additional Influenced Item", ModRating.Good),
        new(new Regex(@"Runic\ Monsters\ drop\ an\ additional\ Stacked\ Deck", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Runic Monsters drop an additional Stacked Deck", ModRating.Good),
        new(new Regex(@"Runic\ Monsters\ drop\ additional\ Sun\ Artifacts", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Runic Monsters drop additional Sun Artifacts", ModRating.Good),
        new(new Regex(@"[\d\.\-\+eE]+%\ increased\ Quantity\ of\ Expedition\ Logbooks\ dropped\ by\ Runic\ Monsters", RegexOptions.IgnoreCase | RegexOptions.Singleline), "#% increased Quantity of Expedition Logbooks dropped by Runic Monsters", ModRating.Good),
        new(new Regex(@"[\d\.\-\+eE]+%\ increased\ Quantity\ of\ Expedition\ Logbooks\ dropped\ by\ Runic\ Monsters\ in\ your\ Maps", RegexOptions.IgnoreCase | RegexOptions.Singleline), "#% increased Quantity of Expedition Logbooks dropped by Runic Monsters in your Maps", ModRating.Good),
        new(new Regex(@"Runic\ Monsters\ are\ Duplicated", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Runic Monsters are Duplicated", ModRating.Bad),
        new(new Regex(@"[\d\.\-\+eE]+%\ increased\ Quantity\ of\ Items\ Dropped\ by\ Monsters", RegexOptions.IgnoreCase | RegexOptions.Singleline), "#% increased Quantity of Items Dropped by Monsters", ModRating.Good),
        new(new Regex(@"[\d\.\-\+eE]+%\ increased\ Quantity\ of\ Items\ Dropped\ by\ Monsters\ Influenced\ by\ The\ Eater\ of\ Worlds", RegexOptions.IgnoreCase | RegexOptions.Singleline), "#% increased Quantity of Items Dropped by Monsters Influenced by The Eater of Worlds", ModRating.Good),
        new(new Regex(@"[\d\.\-\+eE]+%\ increased\ Quantity\ of\ Items\ Dropped\ by\ Monsters\ Influenced\ by\ The\ Searing\ Exarch", RegexOptions.IgnoreCase | RegexOptions.Singleline), "#% increased Quantity of Items Dropped by Monsters Influenced by The Searing Exarch", ModRating.Good),
        new(new Regex(@"Monsters\ are\ Immune\ to\ Curses", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Monsters are Immune to Curses", ModRating.Bad),
        new(new Regex(@"Monsters\ Kill\ things\ with\ 20%\ or\ lower\ Life\ on\ Hit", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Monsters Kill things with 20% or lower Life on Hit", ModRating.Bad),
        new(new Regex(@"[\d\.\-\+eE]+%\ increased\ number\ of\ Rare\ Monsters", RegexOptions.IgnoreCase | RegexOptions.Singleline), "#% increased number of Rare Monsters", ModRating.Good),
        new(new Regex(@"[\d\.\-\+eE]+%\ increased\ number\ of\ Rare\ Monsters\ in\ your\ Maps", RegexOptions.IgnoreCase | RegexOptions.Singleline), "#% increased number of Rare Monsters in your Maps", ModRating.Good),
        new(new Regex(@"[\d\.\-\+eE]+%\ increased\ number\ of\ Rare\ Monsters\ in\ your\ Maps\ per\ Explicit\ Modifier", RegexOptions.IgnoreCase | RegexOptions.Singleline), "#% increased number of Rare Monsters in your Maps per Explicit Modifier", ModRating.Good),
        new(new Regex(@"Abyssal\ Depths\ in\ your\ Maps\ have\ [\d\.\-\+eE]+%\ increased\ number\ of\ Rare\ Monsters", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Abyssal Depths in your Maps have #% increased number of Rare Monsters", ModRating.Good),
        new(new Regex(@"Ultimatum\ Encounters\ in\ your\ Maps\ spawn\ [\d\.\-\+eE]+%\ increased\ number\ of\ Rare\ monsters", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Ultimatum Encounters in your Maps spawn #% increased number of Rare monsters", ModRating.Good),
        new(new Regex(@"Items\ dropped\ by\ Rare\ Monsters\ are\ Corrupted", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Items dropped by Rare Monsters are Corrupted", ModRating.Bad),
        new(new Regex(@"Hits\ against\ Monsters\ cannot\ be\ Critical\ Strikes", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Hits against Monsters cannot be Critical Strikes", ModRating.Bad),
        new(new Regex(@"Monsters\ have\ [\d\.\-\+eE]+%\ chance\ to\ Avoid\ being\ Chilled", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Monsters have #% chance to Avoid being Chilled", ModRating.Bad),
        new(new Regex(@"Monsters\ have\ [\d\.\-\+eE]+%\ chance\ to\ Avoid\ being\ Frozen", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Monsters have #% chance to Avoid being Frozen", ModRating.Bad),
        new(new Regex(@"Monsters\ have\ [\d\.\-\+eE]+%\ chance\ to\ Avoid\ being\ Ignited", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Monsters have #% chance to Avoid being Ignited", ModRating.Bad),
        new(new Regex(@"Monsters\ have\ [\d\.\-\+eE]+%\ chance\ to\ Avoid\ being\ Shocked", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Monsters have #% chance to Avoid being Shocked", ModRating.Bad),
        new(new Regex(@"Monsters\ have\ \{0:\+d\}%\ Chance\ to\ Block\ Spell\ Damage", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Monsters have #% Chance to Block Spell Damage", ModRating.Bad),
        new(new Regex(@"Damage\ cannot\ Leech\ Life\ from\ Monsters", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Damage cannot Leech Life from Monsters", ModRating.Bad),
        new(new Regex(@"Damage\ cannot\ Leech\ Mana\ from\ Monsters", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Damage cannot Leech Mana from Monsters", ModRating.Bad),
        new(new Regex(@"Monster\ Hits\ ignore\ Physical\ Damage\ Reduction", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Monster Hits ignore Physical Damage Reduction", ModRating.Bad),
        new(new Regex(@"Monsters\ do\ not\ grant\ Flask\ Charges\ when\ Slain", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Monsters do not grant Flask Charges when Slain", ModRating.Bad),
        new(new Regex(@"Final\ Boss\ drops\ [\d\.\-\+eE]+\ additional\ Divine\ Orbs", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Final Boss drops # additional Divine Orbs", ModRating.Good),
        new(new Regex(@"Final\ Boss\ drops\ [\d\.\-\+eE]+\ additional\ Divine\ Orb", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Final Boss drops # additional Divine Orb", ModRating.Good),
        new(new Regex(@"Final\ Boss\ drops\ [\d\.\-\+eE]+\ additional\ Exalted\ Orb", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Final Boss drops # additional Exalted Orb", ModRating.Good),
        new(new Regex(@"Final\ Boss\ drops\ [\d\.\-\+eE]+\ additional\ Exalted\ Orbs", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Final Boss drops # additional Exalted Orbs", ModRating.Good),
        new(new Regex(@"Final\ Boss\ drops\ [\d\.\-\+eE]+\ additional\ Eldritch\ Exalted\ Orb", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Final Boss drops # additional Eldritch Exalted Orb", ModRating.Good),
        new(new Regex(@"Final\ Boss\ drops\ [\d\.\-\+eE]+\ additional\ Eldritch\ Exalted\ Orbs", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Final Boss drops # additional Eldritch Exalted Orbs", ModRating.Good),
        new(new Regex(@"Final\ Boss\ drops\ [\d\.\-\+eE]+\ additional\ Eldritch\ Orb\ of\ Annulment", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Final Boss drops # additional Eldritch Orb of Annulment", ModRating.Bad),
        new(new Regex(@"Final\ Boss\ drops\ [\d\.\-\+eE]+\ additional\ Eldritch\ Orbs\ of\ Annulment", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Final Boss drops # additional Eldritch Orbs of Annulment", ModRating.Bad),
        new(new Regex(@"Final\ Boss\ drops\ [\d\.\-\+eE]+\ additional\ Eldritch\ Chaos\ Orb", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Final Boss drops # additional Eldritch Chaos Orb", ModRating.Good),
        new(new Regex(@"Final\ Boss\ drops\ [\d\.\-\+eE]+\ additional\ Eldritch\ Chaos\ Orbs", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Final Boss drops # additional Eldritch Chaos Orbs", ModRating.Good),
        new(new Regex(@"Final\ Boss\ drops\ [\d\.\-\+eE]+\ additional\ Grand\ Eldritch\ Ember", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Final Boss drops # additional Grand Eldritch Ember", ModRating.Bad),
        new(new Regex(@"Final\ Boss\ drops\ [\d\.\-\+eE]+\ additional\ Grand\ Eldritch\ Embers", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Final Boss drops # additional Grand Eldritch Embers", ModRating.Bad),
        new(new Regex(@"Final\ Boss\ drops\ [\d\.\-\+eE]+\ additional\ Grand\ Eldritch\ Ichor", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Final Boss drops # additional Grand Eldritch Ichor", ModRating.Bad),
        new(new Regex(@"Final\ Boss\ drops\ [\d\.\-\+eE]+\ additional\ Grand\ Eldritch\ Ichors", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Final Boss drops # additional Grand Eldritch Ichors", ModRating.Bad),
        new(new Regex(@"Final\ Boss\ drops\ [\d\.\-\+eE]+\ additional\ Greater\ Eldritch\ Ember", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Final Boss drops # additional Greater Eldritch Ember", ModRating.Good),
        new(new Regex(@"Final\ Boss\ drops\ [\d\.\-\+eE]+\ additional\ Greater\ Eldritch\ Embers", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Final Boss drops # additional Greater Eldritch Embers", ModRating.Good),
        new(new Regex(@"Final\ Boss\ drops\ [\d\.\-\+eE]+\ additional\ Greater\ Eldritch\ Ichor", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Final Boss drops # additional Greater Eldritch Ichor", ModRating.Good),
        new(new Regex(@"Final\ Boss\ drops\ [\d\.\-\+eE]+\ additional\ Greater\ Eldritch\ Ichors", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Final Boss drops # additional Greater Eldritch Ichors", ModRating.Bad),
        new(new Regex(@"Final\ Boss\ drops\ [\d\.\-\+eE]+\ additional\ Eldritch\ Ember\ Currency\ Items", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Final Boss drops # additional Eldritch Ember Currency Items", ModRating.Good),
        new(new Regex(@"[\d\.\-\+eE]+%\ chance\ to\ drop\ an\ additional\ Eldritch\ Ember\ Currency\ Item", RegexOptions.IgnoreCase | RegexOptions.Singleline), "#% chance to drop an additional Eldritch Ember Currency Item", ModRating.Good),
        new(new Regex(@"Scarabs\ dropped\ by\ slain\ Enemies\ have\ [\d\.\-\+eE]+%\ chance\ to\ be\ Duplicated", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Scarabs dropped by slain Enemies have #% chance to be Duplicated", ModRating.Good),
        new(new Regex(@"Guarded\ by\ a\ stream\ of\ Monsters", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Guarded by a stream of Monsters", ModRating.Good),
        new(new Regex(@"Contains\ [\d\.\-\+eE]+\ additional\ Items", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Contains # additional Items", ModRating.Good),
        new(new Regex(@"Guarded\ by\ [\d\.\-\+eE]+\ packs\ of\ Rare\ Monsters", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Guarded by # packs of Rare Monsters", ModRating.Good),
        new(new Regex(@"Freezes\ you\ when\ activated", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Freezes you when activated", ModRating.Bad),
        new(new Regex(@"Detonates\ nearby\ corpses", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Detonates nearby corpses", ModRating.Bad),
        new(new Regex(@"Explodes", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Explodes", ModRating.Bad),
        new(new Regex(@"Casts\ Ice\ Nova", RegexOptions.IgnoreCase | RegexOptions.Singleline), "Casts Ice Nova", ModRating.Bad),
    };

    /// <summary>
    /// Tenta casar o texto de Translation com um padrão conhecido.
    /// Retorna (texto limpo, rating sugerido) se encontrar, ou null.
    /// </summary>
    public static (string Display, ModRating Rating)? TryMatch(string translation)
    {
        if (string.IsNullOrEmpty(translation)) return null;
        foreach (var entry in Entries)
        {
            if (entry.Pattern.IsMatch(translation))
                return (entry.Display, entry.Rating);
        }
        return null;
    }
}