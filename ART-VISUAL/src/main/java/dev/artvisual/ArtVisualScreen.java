package dev.artvisual;

import net.minecraft.client.gui.DrawContext;
import net.minecraft.client.gui.screen.Screen;
import net.minecraft.client.gui.widget.ButtonWidget;
import net.minecraft.text.Text;

public final class ArtVisualScreen extends Screen {
    public ArtVisualScreen() {
        super(Text.literal("ART VISUAL"));
    }

    @Override
    protected void init() {
        int center = this.width / 2;
        int top = this.height / 2 - 72;
        int w = 210;
        int h = 20;
        int gap = 25;

        addDrawableChild(ButtonWidget.builder(toggleText("FPS", ArtVisualClient.showFps), b -> {
            ArtVisualClient.showFps = !ArtVisualClient.showFps;
            b.setMessage(toggleText("FPS", ArtVisualClient.showFps));
        }).dimensions(center - w / 2, top, w, h).build());

        addDrawableChild(ButtonWidget.builder(toggleText("Координаты", ArtVisualClient.showCoordinates), b -> {
            ArtVisualClient.showCoordinates = !ArtVisualClient.showCoordinates;
            b.setMessage(toggleText("Координаты", ArtVisualClient.showCoordinates));
        }).dimensions(center - w / 2, top + gap, w, h).build());

        addDrawableChild(ButtonWidget.builder(toggleText("Список модулей", ArtVisualClient.showModuleList), b -> {
            ArtVisualClient.showModuleList = !ArtVisualClient.showModuleList;
            b.setMessage(toggleText("Список модулей", ArtVisualClient.showModuleList));
        }).dimensions(center - w / 2, top + gap * 2, w, h).build());

        addDrawableChild(ButtonWidget.builder(Text.literal("Цвет интерфейса: сменить"), b -> {
            ArtVisualClient.accent = ArtVisualClient.accent == 0xFF55D9FF ? 0xFFFF5CC8
                    : ArtVisualClient.accent == 0xFFFF5CC8 ? 0xFF8CFF75 : 0xFF55D9FF;
        }).dimensions(center - w / 2, top + gap * 3, w, h).build());

        addDrawableChild(ButtonWidget.builder(Text.literal("Закрыть"), b -> close())
                .dimensions(center - w / 2, top + gap * 4, w, h).build());
    }

    private static Text toggleText(String name, boolean enabled) {
        return Text.literal(name + ": " + (enabled ? "ВКЛ" : "ВЫКЛ"));
    }

    @Override
    public void render(DrawContext context, int mouseX, int mouseY, float delta) {
        this.renderBackground(context, mouseX, mouseY, delta);
        int center = this.width / 2;
        context.fill(center - 128, this.height / 2 - 104, center + 128, this.height / 2 + 83, 0xEE081321);
        context.fill(center - 128, this.height / 2 - 104, center + 128, this.height / 2 - 101, ArtVisualClient.accent);
        context.drawCenteredTextWithShadow(this.textRenderer, "ART VISUAL", center, this.height / 2 - 94, ArtVisualClient.accent);
        context.drawCenteredTextWithShadow(this.textRenderer, "RIGHT SHIFT  •  VISUAL SETTINGS", center, this.height / 2 - 81, 0xFFB8C7D9);
        super.render(context, mouseX, mouseY, delta);
    }

    @Override
    public boolean shouldPause() {
        return false;
    }
}
