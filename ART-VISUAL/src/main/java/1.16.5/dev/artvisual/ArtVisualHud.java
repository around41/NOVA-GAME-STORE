package dev.artvisual;
import net.minecraft.client.MinecraftClient;
import net.minecraft.client.util.math.MatrixStack;
import net.minecraft.client.gui.DrawableHelper;
public final class ArtVisualHud {
 private ArtVisualHud(){}
 public static void render(MatrixStack s){MinecraftClient m=MinecraftClient.getInstance();if(m.player==null||m.options.hudHidden)return;
  int x=12,y=12,line=13,lines=1+(ArtVisualClient.showFps?1:0)+(ArtVisualClient.showCoordinates?1:0)+(ArtVisualClient.showModuleList?2:0);
  DrawableHelper.fill(s,x-6,y-6,x+190,y+lines*line+3,0xB807101D);DrawableHelper.fill(s,x-6,y-6,x-3,y+lines*line+3,ArtVisualClient.accent);
  m.textRenderer.drawWithShadow(s,"ART VISUAL • LIVE",x,y,ArtVisualClient.accent);y+=line;
  if(ArtVisualClient.showFps){m.textRenderer.drawWithShadow(s,"FPS  "+m.fpsDebugString.split(" ")[0],x,y,0xFFF1F7FF);y+=line;}
  if(ArtVisualClient.showCoordinates){var p=m.player;m.textRenderer.drawWithShadow(s,String.format("XYZ  %.1f / %.1f / %.1f",p.getX(),p.getY(),p.getZ()),x,y,0xFFB8C7D9);y+=line;}
  if(ArtVisualClient.showModuleList){m.textRenderer.drawWithShadow(s,"ACTIVE MODULES",x,y,0xFF9AAFC4);y+=line;m.textRenderer.drawWithShadow(s,"FPS • COORDINATES • HUD",x,y,0xFFFFFFFF);}
 }
}