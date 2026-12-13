using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
using System.Text;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.ManagedFontAtlas;
using Dalamud.Interface.Utility;

namespace Remember.UI;

/// <summary>Draws the thought balloon above the local player.</summary>
internal sealed unsafe class Bubble : IDisposable
{
    // Measured on the balloon art (1708x921), as fractions of its size.
    private static readonly Vector2 Tail = new(193f / 1708f, 878f / 921f);
    private static readonly Vector2 TextMin = new(530f / 1708f, 190f / 921f);
    private static readonly Vector2 TextMax = new(1500f / 1708f, 640f / 921f);
    private const float BaseWidth = 380f;

    private readonly string image;
    private readonly IFontHandle font;

    public Bubble()
    {
        image = Path.Combine(Service.PluginInterface.AssemblyLocation.Directory!.FullName, "Data", "balloon.png");
        font = Service.PluginInterface.UiBuilder.FontAtlas.NewDelegateFontHandle(
            e => e.OnPreBuild(tk => tk.AddDalamudDefaultFont(32f)));
    }

    public void Draw(string text, Configuration config, float alpha)
    {
        var player = Service.Objects.LocalPlayer;
        var texture = Service.Textures.GetFromFile(image).GetWrapOrDefault();
        if (player == null || texture == null) return;

        var obj = (FFXIVClientStructs.FFXIV.Client.Game.Object.GameObject*)player.Address;
        FFXIVClientStructs.FFXIV.Common.Math.Vector3 head;
        obj->GetNamePlateWorldPosition(&head);
        if (!Service.GameGui.WorldToScreen(head, out var screen)) return;

        var scale = config.BubbleScale * ImGuiHelpers.GlobalScale;
        var size = new Vector2(BaseWidth, BaseWidth * 921f / 1708f) * scale;
        var min = screen + new Vector2(config.OffsetX, config.OffsetY) * ImGuiHelpers.GlobalScale - size * Tail;

        var viewport = ImGui.GetMainViewport();
        min = Vector2.Clamp(min, viewport.Pos, Vector2.Max(viewport.Pos, viewport.Pos + viewport.Size - size));

        var draw = ImGui.GetBackgroundDrawList(viewport);
        draw.AddImage(texture.Handle, min, min + size, Vector2.Zero, Vector2.One,
            ImGui.GetColorU32(new Vector4(1, 1, 1, alpha)));

        using var pushed = font.Push();
        var area = size * (TextMax - TextMin);
        var baseSize = ImGui.GetFontSize();
        var fontSize = 22f * scale;
        List<string> lines;
        while (true)
        {
            lines = Wrap(text, area.X, fontSize / baseSize);
            if (lines.Count * fontSize <= area.Y || fontSize <= 10f) break;
            fontSize -= 1f;
        }

        var y = min.Y + size.Y * TextMin.Y + (area.Y - lines.Count * fontSize) / 2f;
        var color = ImGui.GetColorU32(new Vector4(0.04f, 0.22f, 0.26f, alpha));
        foreach (var line in lines)
        {
            var width = ImGui.CalcTextSize(line).X * fontSize / baseSize;
            var x = min.X + size.X * TextMin.X + (area.X - width) / 2f;
            draw.AddText(ImGui.GetFont(), fontSize, new Vector2(x, y), color, line);
            y += fontSize;
        }
    }

    // Breaks at spaces; text without spaces (Japanese) breaks between characters.
    private static List<string> Wrap(string text, float maxWidth, float ratio)
    {
        var lines = new List<string>();
        var line = new StringBuilder();
        foreach (var c in text)
        {
            line.Append(c);
            if (line.Length <= 1 || ImGui.CalcTextSize(line.ToString()).X * ratio <= maxWidth) continue;

            var current = line.ToString();
            var cut = current.LastIndexOf(' ');
            if (cut <= 0) cut = current.Length - 1;
            lines.Add(current[..cut].TrimEnd());
            line.Clear().Append(current[cut..].TrimStart());
        }

        if (line.Length > 0) lines.Add(line.ToString());
        return lines;
    }

    public void Dispose() => font.Dispose();
}
