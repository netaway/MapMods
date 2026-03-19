using ExileCore.Shared.Attributes;
using ExileCore.Shared.Interfaces;
using ExileCore.Shared.Nodes;

namespace MapMods;

public class MapModsSettings : ISettings
{
    public ToggleNode Enable { get; set; } = new ToggleNode(true);

    [Menu("Mostrar tooltip ao passar o mouse")]
    public ToggleNode ShowTooltip { get; set; } = new ToggleNode(true);

    [Menu("Mostrar janela fixa ao abrir stash")]
    public ToggleNode ShowStashWindow { get; set; } = new ToggleNode(true);

    [Menu("Mostrar mods Neutros")]
    public ToggleNode ShowNeutral { get; set; } = new ToggleNode(false);

    [Menu("Mostrar mods Bons")]
    public ToggleNode ShowGood { get; set; } = new ToggleNode(true);

    [Menu("Transparência tooltip (0=invisível, 100=sólido)")]
    public RangeNode<int> TooltipAlpha { get; set; } = new RangeNode<int>(90, 0, 100);

    [Menu("Transparência janela fixa (0=invisível, 100=sólido)")]
    public RangeNode<int> WindowAlpha { get; set; } = new RangeNode<int>(85, 0, 100);

    [Menu("Offset X do tooltip em relação ao mouse")]
    public RangeNode<int> TooltipOffsetX { get; set; } = new RangeNode<int>(20, -500, 500);

    [Menu("Offset Y do tooltip em relação ao mouse")]
    public RangeNode<int> TooltipOffsetY { get; set; } = new RangeNode<int>(20, -500, 500);

    // ── Bordas ──────────────────────────────────────────
    [Menu("Mostrar borda colorida nos mapas")]
    public ToggleNode ShowBorders { get; set; } = new ToggleNode(true);

    [Menu("Borda no inventário")]
    public ToggleNode ShowBorderInInventory { get; set; } = new ToggleNode(true);

    [Menu("Borda no stash")]
    public ToggleNode ShowBorderInStash { get; set; } = new ToggleNode(true);

    [Menu("Espessura da borda (px)")]
    public RangeNode<int> BorderThickness { get; set; } = new RangeNode<int>(2, 1, 6);

    [Menu("Qtd mods Bad para borda amarela")]
    public RangeNode<int> BadThresholdForYellow { get; set; } = new RangeNode<int>(1, 1, 8);

    [Menu("Qtd mods Bad para borda vermelha")]
    public RangeNode<int> BadThresholdForRed { get; set; } = new RangeNode<int>(3, 1, 8);
}
