using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using ExileCore;
using ExileCore.PoEMemory.Components;
using ExileCore.PoEMemory.Elements.InventoryElements;
using ExileCore.PoEMemory.MemoryObjects;
using ExileCore.PoEMemory.Models;
using ExileCore.Shared.Enums;
using ImGuiNET;
using Newtonsoft.Json;

using Vector4 = System.Numerics.Vector4;
using Vector2 = System.Numerics.Vector2;

namespace MapMods;

public class MapMods : BaseSettingsPlugin<MapModsSettings>
{
    private Dictionary<string, ModClassification> _modDatabase = new();
    private string _saveFilePath;

    private bool _showManageWindow = false;
    private string _filterText = "";
    private ModRating _filterRating = (ModRating)(-1);

    private NormalInventoryItem _hoveredItem = null;
    private List<(string ModId, string Text, ModRating Rating)> _hoveredMods = new();

    public override void OnLoad()
    {
        _saveFilePath = Path.Combine(DirectoryFullName, "map_mods.json");
        LoadDatabase();
        PrePopulateFromTranslationDatabase();
    }

    private void PrePopulateFromTranslationDatabase()
    {
        bool changed = false;
        foreach (var entry in TranslationDatabase.Entries)
        {
            // Usa o Display como chave provisória — será substituído pelo RawName real no hover
            var key = "pre_" + entry.Display
                .Replace(" ", "_")
                .Replace("%", "PCT")
                .Replace("#", "NUM")
                .Replace(",", "")
                .Replace("'", "")
                .Replace("(", "")
                .Replace(")", "")
                .Replace("+", "")
                .Replace("-", "");
            key = key.Length > 80 ? key[..80] : key;

            if (_modDatabase.ContainsKey(key)) continue;

            _modDatabase[key] = new ModClassification
            {
                ModId       = key,
                DisplayText = entry.Display,
                Rating      = entry.Rating,
            };
            changed = true;
        }

        if (changed) SaveDatabase();
    }

    public override void Render()
    {
        if (!Settings.Enable) return;

        UpdateHoveredItem();

        if (Settings.ShowTooltip && _hoveredItem != null && _hoveredMods.Count > 0)
            DrawTooltip();

        if (Settings.ShowStashWindow || Settings.ShowBorderInStash)
        {
            var stash = GameController.Game.IngameState.IngameUi.StashElement;
            if (stash != null && stash.IsVisible)
            {
                if (Settings.ShowStashWindow) DrawStashWindow();
                if (Settings.ShowBorders && Settings.ShowBorderInStash) DrawMapBordersInStash(stash);
            }
        }

        if (Settings.ShowBorders && Settings.ShowBorderInInventory)
        {
            var inventory = GameController.Game.IngameState.IngameUi.InventoryPanel;
            if (inventory != null && inventory.IsVisible)
                DrawMapBordersInInventory();
        }

        // Map Device
        if (Settings.ShowBorders)
            DrawMapBordersInMapDevice();

        if (_showManageWindow)
            DrawManageWindow();
    }

    // ─────────────────────────────────────────────
    // Bordas coloridas nos mapas
    // ─────────────────────────────────────────────
    private void DrawMapBordersInStash(ExileCore.PoEMemory.Elements.StashElement stash)
    {
        try
        {
            var visibleStash = stash.VisibleStash;
            if (visibleStash == null) return;

            // Tenta via VisibleInventoryItems (funciona para abas normais)
            var items = visibleStash.VisibleInventoryItems;
            if (items != null && items.Count > 0)
            {
                DrawBordersForItems(items);
                return;
            }

            // Fallback para Map Tab e abas especiais: itera pelos Children do elemento
            foreach (var child in visibleStash.Children)
            {
                if (child == null) continue;
                var invItem = child.AsObject<NormalInventoryItem>();
                if (invItem?.Item == null) continue;
                if (!invItem.Item.HasComponent<MapKey>()) continue;

                var mods  = ExtractMods(invItem.Item);
                var color = GetBorderColor(mods);
                Graphics.DrawFrame(invItem.GetClientRect(), color, Settings.BorderThickness.Value);
            }
        }
        catch { }
    }

    private void DrawMapBordersInInventory()
    {
        try
        {
            var inv = GameController.Game.IngameState.IngameUi
                .InventoryPanel[ExileCore.Shared.Enums.InventoryIndex.PlayerInventory];
            if (inv == null || !inv.IsVisible) return;
            DrawBordersForItems(inv.VisibleInventoryItems);
        }
        catch { }
    }

    private void DrawMapBordersInMapDevice()
    {
        try
        {
            var mapDevice = GameController.Game.IngameState.IngameUi.MapDeviceWindow;
            if (mapDevice == null || !mapDevice.IsVisible) return;

            // Slots de ativação: MapDeviceWindow.Items (4 NormalInventoryItem)
            var items = mapDevice.Items;
            if (items != null)
            {
                foreach (var invItem in items)
                {
                    if (invItem?.Item == null) continue;
                    if (!invItem.Item.HasComponent<MapKey>()) continue;

                    var mods  = ExtractMods(invItem.Item);
                    var color = GetBorderColor(mods);
                    Graphics.DrawFrame(invItem.GetClientRect(), color, Settings.BorderThickness.Value);
                }
            }

            // Storage: AtlasPanel->Children[3]->Children[0] tem VisibleInventoryItems
            // PathFromRoot confirmado: (Atlas/AtlasPanel)29->3->0->1 = o NormalInventoryItem
            try
            {
                var atlasPanel = GameController.Game.IngameState.IngameUi.AtlasPanel;
                var storageEl = atlasPanel?.Children?[3]?.Children?[0];
                if (storageEl != null && storageEl.IsVisible)
                {
                    // O item está em Children[1] (IndexInParent: 1)
                    var itemEl = storageEl.Children?.Count > 1 ? storageEl.Children[1] : null;
                    if (itemEl != null)
                    {
                        var ni = itemEl.AsObject<NormalInventoryItem>();
                        if (ni?.Item != null && ni.Item.HasComponent<MapKey>())
                        {
                            var mods  = ExtractMods(ni.Item);
                            var color = GetBorderColor(mods);
                            Graphics.DrawFrame(ni.GetClientRect(), color, Settings.BorderThickness.Value);
                        }
                    }
                }
            }
            catch { }
        }
        catch { }
    }

    private void DrawBordersForItems(System.Collections.Generic.IList<ExileCore.PoEMemory.Elements.InventoryElements.NormalInventoryItem> items)
    {
        foreach (var item in items)
        {
            if (item?.Item == null) continue;
            if (!item.Item.HasComponent<MapKey>()) continue;

            var mods = ExtractMods(item.Item);
            var color = GetBorderColor(mods);
            Graphics.DrawFrame(item.GetClientRect(), color, Settings.BorderThickness.Value);
        }
    }

    private SharpDX.Color GetBorderColor(System.Collections.Generic.List<(string ModId, string Text, ModRating Rating)> mods)
    {
        if (mods.Count == 0) return SharpDX.Color.Gray;
        var badCount = mods.Count(m => m.Rating == ModRating.Bad);
        if (badCount >= Settings.BadThresholdForRed.Value)
            return new SharpDX.Color(255, 60, 60);    // vermelho
        if (badCount >= Settings.BadThresholdForYellow.Value)
            return new SharpDX.Color(255, 200, 0);    // amarelo
        if (mods.Any(m => m.Rating == ModRating.Good))
            return new SharpDX.Color(60, 220, 80);    // verde
        return new SharpDX.Color(150, 150, 150);      // cinza
    }

    // ─────────────────────────────────────────────
    // Detecção do item sob o mouse
    // ─────────────────────────────────────────────
    private void UpdateHoveredItem()
    {
        _hoveredItem = null;
        _hoveredMods.Clear();

        var uiHover = GameController.Game.IngameState.UIHoverElement;
        if (uiHover == null) return;

        NormalInventoryItem invItem = null;
        try { invItem = uiHover.AsObject<NormalInventoryItem>(); } catch { return; }
        if (invItem?.Item == null) return;
        if (!invItem.Item.HasComponent<MapKey>()) return;

        _hoveredItem = invItem;
        _hoveredMods = ExtractMods(invItem.Item);
    }

    private List<(string ModId, string Text, ModRating Rating)> ExtractMods(Entity item)
    {
        var result = new List<(string, string, ModRating)>();
        var mods = item.GetComponent<Mods>();
        if (mods == null) return result;

        var allMods = mods.ImplicitMods.Concat(mods.ExplicitMods);

        foreach (var mod in allMods)
        {
            var modId = mod.RawName;
            if (string.IsNullOrEmpty(modId)) continue;

            var rawTranslation = mod.Translation ?? "";

            // Limpa números bugados do ExileCore antes de qualquer processamento
            var cleanedTranslation = CleanTranslation(rawTranslation);

            // Tenta casar com TranslationDatabase
            var matched = TranslationDatabase.TryMatch(cleanedTranslation);

            string text;
            ModRating suggestedRating;

            if (matched.HasValue)
            {
                text            = matched.Value.Display;
                suggestedRating = matched.Value.Rating;
            }
            else
            {
                text            = string.IsNullOrWhiteSpace(cleanedTranslation)
                    ? CleanRawName(modId)
                    : cleanedTranslation;
                suggestedRating = DefaultModRatings.Defaults.TryGetValue(modId, out var def)
                    ? def
                    : ModRating.Neutral;
            }

            if (!_modDatabase.ContainsKey(modId))
            {
                // Verifica se existe entrada pre_ com mesmo DisplayText para herdar o rating
                var preKey = _modDatabase.Keys.FirstOrDefault(k =>
                    k.StartsWith("pre_") && _modDatabase[k].DisplayText == text);

                var ratingToUse = preKey != null
                    ? _modDatabase[preKey].Rating  // herda rating que o player pode ter editado
                    : suggestedRating;

                _modDatabase[modId] = new ModClassification
                {
                    ModId       = modId,
                    DisplayText = text,
                    Rating      = ratingToUse,
                };

                // Remove a entrada pre_ duplicada
                if (preKey != null)
                    _modDatabase.Remove(preKey);

                SaveDatabase();
            }
            else if (_modDatabase[modId].DisplayText != text && !string.IsNullOrEmpty(text))
            {
                _modDatabase[modId].DisplayText = text;
                SaveDatabase();
            }

            result.Add((modId, text, _modDatabase[modId].Rating));
        }

        // Ordena: Ruim primeiro, depois Bom, depois Neutro
        result.Sort((a, b) =>
        {
            int Order(ModRating r) => r switch
            {
                ModRating.Bad     => 0,
                ModRating.Good    => 1,
                ModRating.Neutral => 2,
                _                 => 3,
            };
            return Order(a.Item3).CompareTo(Order(b.Item3));
        });

        return result;
    }

    // ─────────────────────────────────────────────
    // Tooltip flutuante
    // ─────────────────────────────────────────────
    private void DrawTooltip()
    {
        var mousePos = ExileCore.Input.MousePosition;
        var pos = new Vector2(
            mousePos.X + Settings.TooltipOffsetX.Value,
            mousePos.Y + Settings.TooltipOffsetY.Value);

        ImGui.SetNextWindowPos(pos, ImGuiCond.Always);
        ImGui.SetNextWindowBgAlpha(Settings.TooltipAlpha.Value / 100f);
        ImGui.Begin("##mapmods_tooltip",
            ImGuiWindowFlags.NoDecoration |
            ImGuiWindowFlags.NoInputs |
            ImGuiWindowFlags.NoNav |
            ImGuiWindowFlags.NoMove |
            ImGuiWindowFlags.AlwaysAutoResize |
            ImGuiWindowFlags.NoFocusOnAppearing);

        DrawModList(_hoveredMods);

        ImGui.End();
    }

    // ─────────────────────────────────────────────
    // Janela fixa ao abrir stash
    // ─────────────────────────────────────────────
    private void DrawStashWindow()
    {
        ImGui.SetNextWindowBgAlpha(Settings.WindowAlpha.Value / 100f);
        ImGui.Begin("Map Mods##mapmodswindow",
            ImGuiWindowFlags.NoFocusOnAppearing |
            ImGuiWindowFlags.NoNav |
            ImGuiWindowFlags.AlwaysAutoResize);

        if (ImGui.SmallButton("Gerenciar Mods"))
            _showManageWindow = !_showManageWindow;

        ImGui.Separator();

        if (_hoveredItem == null || _hoveredMods.Count == 0)
        {
            ImGui.TextColored(new Vector4(0.5f, 0.5f, 0.5f, 1f), "Passe o mouse em um mapa...");
        }
        else
        {
            var mapName = _hoveredItem.Item.GetComponent<Base>()?.Name ?? "Mapa";
            var tier    = _hoveredItem.Item.GetComponent<MapKey>()?.Tier ?? 0;
            ImGui.TextColored(new Vector4(1f, 0.85f, 0.3f, 1f), $"{mapName}  T{tier}");
            ImGui.Separator();
            DrawModList(_hoveredMods);
        }

        ImGui.End();
    }

    // ─────────────────────────────────────────────
    // Lista de mods com cores e resumo
    // ─────────────────────────────────────────────
    private void DrawModList(List<(string ModId, string Text, ModRating Rating)> mods)
    {
        var badCount  = mods.Count(m => m.Item3 == ModRating.Bad);
        var goodCount = mods.Count(m => m.Item3 == ModRating.Good);

        // Resumo rápido
        if (badCount > 0)
            ImGui.TextColored(new Vector4(1f, 0.3f, 0.3f, 1f), $"⚠ {badCount} mod(s) RUIM(S)");
        else
            ImGui.TextColored(new Vector4(0.3f, 1f, 0.4f, 1f), "✓ Sem mods ruins");

        if (Settings.ShowGood && goodCount > 0)
            ImGui.TextColored(new Vector4(0.3f, 1f, 0.4f, 1f), $"★ {goodCount} mod(s) bom(ns)");

        ImGui.Separator();

        foreach (var (modId, text, rating) in mods)
        {
            if (rating == ModRating.Neutral && !Settings.ShowNeutral) continue;
            if (rating == ModRating.Good    && !Settings.ShowGood)    continue;

            var color = rating switch
            {
                ModRating.Bad     => new Vector4(1f,   0.3f, 0.3f, 1f),
                ModRating.Good    => new Vector4(0.3f, 1f,   0.4f, 1f),
                ModRating.Neutral => new Vector4(0.6f, 0.6f, 0.6f, 1f),
                _                 => new Vector4(1f,   1f,   1f,   1f),
            };
            var prefix = rating switch
            {
                ModRating.Bad     => "✗",
                ModRating.Good    => "✓",
                ModRating.Neutral => "·",
                _                 => " ",
            };

            ImGui.TextColored(color, $"{prefix} {text}");
        }
    }

    // ─────────────────────────────────────────────
    // Janela de gerenciamento
    // ─────────────────────────────────────────────
    private void DrawManageWindow()
    {
        ImGui.SetNextWindowBgAlpha(0.95f);
        ImGui.SetNextWindowSizeConstraints(new Vector2(500, 300), new Vector2(900, 800));
        ImGui.Begin("Gerenciar Mods de Mapa##mapmodsmanage", ref _showManageWindow);

        ImGui.Text("Filtrar nome:"); ImGui.SameLine();
        ImGui.SetNextItemWidth(200);
        ImGui.InputText("##filtername", ref _filterText, 128);

        ImGui.SameLine();
        ImGui.Text("Rating:");
        ImGui.SameLine();
        if (ImGui.RadioButton("Todos",  (int)_filterRating == -1)) _filterRating = (ModRating)(-1);
        ImGui.SameLine();
        if (ImGui.RadioButton("Bom",    _filterRating == ModRating.Good))    _filterRating = ModRating.Good;
        ImGui.SameLine();
        if (ImGui.RadioButton("Neutro", _filterRating == ModRating.Neutral)) _filterRating = ModRating.Neutral;
        ImGui.SameLine();
        if (ImGui.RadioButton("Ruim",   _filterRating == ModRating.Bad))     _filterRating = ModRating.Bad;

        ImGui.Separator();
        ImGui.TextColored(new Vector4(0.5f, 0.5f, 0.5f, 1f),
            $"{_modDatabase.Count} mods conhecidos  |  Passe o mouse em mapas para descobrir mais");
        ImGui.Separator();

        if (ImGui.BeginTable("##modtable", 3,
                ImGuiTableFlags.RowBg | ImGuiTableFlags.BordersOuter | ImGuiTableFlags.BordersV |
                ImGuiTableFlags.ScrollY | ImGuiTableFlags.Resizable,
                new Vector2(0, 500)))
        {
            ImGui.TableSetupColumn("Mod",        ImGuiTableColumnFlags.WidthStretch);
            ImGui.TableSetupColumn("ID Interno", ImGuiTableColumnFlags.WidthFixed, 200);
            ImGui.TableSetupColumn("Rating",     ImGuiTableColumnFlags.WidthFixed, 180);
            ImGui.TableHeadersRow();

            var filtered = _modDatabase.Values
                .Where(m =>
                    (string.IsNullOrEmpty(_filterText) ||
                     m.DisplayText.Contains(_filterText, StringComparison.OrdinalIgnoreCase) ||
                     m.ModId.Contains(_filterText, StringComparison.OrdinalIgnoreCase)) &&
                    ((int)_filterRating == -1 || m.Rating == _filterRating))
                .OrderBy(m => m.Rating)
                .ThenBy(m => m.DisplayText)
                .ToList();

            foreach (var mod in filtered)
            {
                ImGui.TableNextRow();

                ImGui.TableNextColumn();
                var rowColor = mod.Rating switch
                {
                    ModRating.Bad     => new Vector4(1f,   0.4f, 0.4f, 1f),
                    ModRating.Good    => new Vector4(0.4f, 1f,   0.5f, 1f),
                    ModRating.Neutral => new Vector4(0.7f, 0.7f, 0.7f, 1f),
                    _                 => new Vector4(1f,   1f,   1f,   1f),
                };
                ImGui.TextColored(rowColor, mod.DisplayText);

                ImGui.TableNextColumn();
                ImGui.TextColored(new Vector4(0.5f, 0.5f, 0.5f, 1f), mod.ModId);

                ImGui.TableNextColumn();
                DrawRatingButtons(mod);
            }

            ImGui.EndTable();
        }

        ImGui.Separator();
        if (ImGui.Button("Marcar todos como Neutro"))
        {
            foreach (var m in _modDatabase.Values) m.Rating = ModRating.Neutral;
            SaveDatabase();
        }
        ImGui.SameLine();
        if (ImGui.Button("Restaurar padrões"))
        {
            foreach (var m in _modDatabase.Values)
                m.Rating = DefaultModRatings.Defaults.TryGetValue(m.ModId, out var def)
                    ? def
                    : ModRating.Neutral;
            SaveDatabase();
        }

        ImGui.End();
    }

    private void DrawRatingButtons(ModClassification mod)
    {
        var goodColor    = mod.Rating == ModRating.Good    ? new Vector4(0.2f, 0.8f, 0.3f, 1f) : new Vector4(0.3f, 0.3f, 0.3f, 1f);
        var neutralColor = mod.Rating == ModRating.Neutral ? new Vector4(0.7f, 0.7f, 0.2f, 1f) : new Vector4(0.3f, 0.3f, 0.3f, 1f);
        var badColor     = mod.Rating == ModRating.Bad     ? new Vector4(0.9f, 0.2f, 0.2f, 1f) : new Vector4(0.3f, 0.3f, 0.3f, 1f);

        ImGui.PushStyleColor(ImGuiCol.Button, goodColor);
        if (ImGui.SmallButton($"Bom##g_{mod.ModId}"))  { mod.Rating = ModRating.Good;    SaveDatabase(); }
        ImGui.PopStyleColor();

        ImGui.SameLine();
        ImGui.PushStyleColor(ImGuiCol.Button, neutralColor);
        if (ImGui.SmallButton($"Neu##n_{mod.ModId}"))  { mod.Rating = ModRating.Neutral; SaveDatabase(); }
        ImGui.PopStyleColor();

        ImGui.SameLine();
        ImGui.PushStyleColor(ImGuiCol.Button, badColor);
        if (ImGui.SmallButton($"Ruim##b_{mod.ModId}")) { mod.Rating = ModRating.Bad;     SaveDatabase(); }
        ImGui.PopStyleColor();
    }

    // ─────────────────────────────────────────────
    // Persistência
    // ─────────────────────────────────────────────
    private void LoadDatabase()
    {
        try
        {
            if (File.Exists(_saveFilePath))
            {
                var json = File.ReadAllText(_saveFilePath);
                _modDatabase = JsonConvert.DeserializeObject<Dictionary<string, ModClassification>>(json)
                               ?? new Dictionary<string, ModClassification>();
            }
        }
        catch (Exception ex)
        {
            LogError($"MapMods: erro ao carregar database: {ex.Message}");
            _modDatabase = new();
        }
    }

    // Remove números bugados do ExileCore (floats de precisão dupla corrompidos)
    // Ex: "27 583001688ncreased Monster Movement Speed" -> "27% increased Monster Movement Speed"
    // Ex: "4.484995e-313xtra Physical Damage" -> limpa o número
    private static string CleanTranslation(string text)
    {
        if (string.IsNullOrEmpty(text)) return text;

        // Remove números científicos corrompidos (ex: 4.484995e-313, 4.484995E-313)
        text = System.Text.RegularExpressions.Regex.Replace(
            text, @"\d+\.?\d*[eE][+\-]\d+", "#");

        // Remove inteiros enormes que são valores de stat corrompidos (6+ dígitos seguidos de letra)
        // Ex: 583001688ncreased -> ncreased, 434257763137f -> f
        text = System.Text.RegularExpressions.Regex.Replace(
            text, @"\d{6,}(?=[a-zA-Z])", "");

        // Remove floats com f no final (ex: 3542577763137f)
        text = System.Text.RegularExpressions.Regex.Replace(
            text, @"\d+\.?\d*f\b", "#");

        // Limpa espaços duplos
        text = System.Text.RegularExpressions.Regex.Replace(text, @"\s{2,}", " ").Trim();

        return text;
    }

    // Converte RawName em texto legível quando Translation está bugada
    private static string CleanRawName(string rawName)
    {
        // Remove sufixo MapWorlds e variantes
        var clean = rawName
            .Replace("MapWorlds", "")
            .Replace("3MapWorld", "")
            .Replace("2MapWorld", "")
            .Replace("1MapWorld", "")
            .Replace("MapWorld",  "");

        // Insere espaço antes de maiúsculas (CamelCase -> palavras)
        var result = System.Text.RegularExpressions.Regex.Replace(clean, "(?<=[a-z])(?=[A-Z])", " ");

        // Remove prefixo "Map" do início
        if (result.StartsWith("Map "))
            result = result[4..];

        return result.Trim();
    }

    private void SaveDatabase()
    {
        try
        {
            var json = JsonConvert.SerializeObject(_modDatabase, Formatting.Indented);
            File.WriteAllText(_saveFilePath, json);
        }
        catch (Exception ex)
        {
            LogError($"MapMods: erro ao salvar database: {ex.Message}");
        }
    }
}
