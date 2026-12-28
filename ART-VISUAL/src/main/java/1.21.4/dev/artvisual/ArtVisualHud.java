package dev.artvisual;
import net.minecraft.client.MinecraftClient;
import net.minecraft.client.gui.DrawContext;
public final class ArtVisualHud {
 private ArtVisualHud(){}
 public static void render(DrawContext c){MinecraftClient m=MinecraftClient.getInstance();if(m.player==null||m.options.hudHidden)return;
  int x=12,y=12,line=13,lines=1+(ArtVisualClient.showFps?1:0)+(ArtVisualClient.showCoordinates?1:0)+(ArtVisualClient.showModuleList?2:0);
  c.fill(x-6,y-6,x+190,y+lines*line+3,0xB807101D);c.fill(x-6,y-6,x-3,y+lines*line+3,ArtVisualClient.accent);
  c.drawTextWithShadow(m.textRenderer,"ART VISUAL  •  LIVE",x,y,ArtVisualClient.accent);y+=line;
  if(ArtVisualClient.showFps){c.drawTextWithShadow(m.textRenderer,"FPS  "+m.getCurrentFps(),x,y,0xFFF1F7FF);y+=line;}
  if(ArtVisualClient.showCoordinates){var p=m.player;c.drawTextWithShadow(m.textRenderer,String.format("XYZ  %.1f  /  %.1f  /  %.1f",p.getX(),p.getY(),p.getZ()),x,y,0xFFB8C7D9);y+=line;}
  if(ArtVisualClient.showModuleList){c.drawTextWithShadow(m.textRenderer,"ACTIVE MODULES",x,y,0xFF9AAFC4);y+=line;c.drawTextWithShadow(m.textRenderer,"FPS  •  COORDINATES  •  HUD",x,y,0xFFFFFFFF);}
 }
}