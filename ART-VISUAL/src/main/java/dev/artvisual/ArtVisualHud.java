package dev.artvisual;

import net.minecraft.client.MinecraftClient;
import net.minecraft.client.gui.DrawContext;
import net.minecraft.client.network.ClientPlayerEntity;

public final class ArtVisualHud {
    private ArtVisualHud() {}

    public static void render(DrawContext context) {
        MinecraftClient client = MinecraftClient.getInstance();
        if (client.player == null || client.options.hudHidden) return;

        int x = 10;
        int y = 10;
        int line = 12;
        int width = 142;
        int height = 8;

        if (ArtVisualClient.showFps) height += line;
        if (ArtVisualClient.showCoordinates) height += line;
        if (ArtVisualClient.showModuleList) height += line * 2;

        context.fill(x - 5, y - 5, x + width, y + height, 0x99070D18);
        context.fill(x - 5, y - 5, x - 2, y + height, ArtVisualClient.accent);
        context.drawTextWithShadow(client.textRenderer, "ART VISUAL", x, y, ArtVisualClient.accent);
        y += line;

        if (ArtVisualClient.showFps) {
            context.drawTextWithShadow(client.textRenderer, "FPS: " + client.getCurrentFps(), x, y, 0xFFFFFFFF);
            y += line;
        }

        if (ArtVisualClient.showCoordinates && client.player != null) {
            ClientPlayerEntity player = client.player;
            String coords = String.format("XYZ: %.1f / %.1f / %.1f",
                    player.getX(), player.getY(), player.getZ());
            context.drawTextWithShadow(client.textRenderer, coords, x, y, 0xFFB8C7D9);
            y += line;
        }

        if (ArtVisualClient.showModuleList) {
            context.drawTextWithShadow(client.textRenderer, "VISUAL MODULES", x, y, 0xFF9AAFC4);
            y += line;
            context.drawTextWithShadow(client.textRenderer, "HUD  •  FPS  •  XYZ", x, y, 0xFFFFFFFF);
        }
    }
}
