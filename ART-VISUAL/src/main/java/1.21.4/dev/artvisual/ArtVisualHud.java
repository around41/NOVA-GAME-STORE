package dev.artvisual;
import net.minecraft.client.MinecraftClient;import net.minecraft.client.gui.DrawContext;
public final class ArtVisualHud {
 private ArtVisualHud(){}
 public static void render(DrawContext c){MinecraftClient m=MinecraftClient.getInstance();if(m.player==null||m.options.hudHidden)return;
  int x=12,y=12,line=14,rows=(ArtVisualClient.showBrand?1:0)+(ArtVisualClient.showFps?1:0)+(ArtVisualClient.showCoordinates?1:0)+(ArtVisualClient.showDirection?1:0)+(ArtVisualClient.showClock?1:0)+(ArtVisualClient.showModuleList?1:0);
  c.fill(x-7,y-7,x+205,y+rows*line+7,0xB9081220);c.fill(x-7,y-7,x-4,y+rows*line+7,ArtVisualClient.accent);
  if(ArtVisualClient.showBrand){c.drawTextWithShadow(m.textRenderer,"ART VISUAL  /  LIVE",x,y,ArtVisualClient.accent);y+=line;}
  if(ArtVisualClient.showFps){c.drawTextWithShadow(m.textRenderer,"FPS     "+m.getCurrentFps(),x,y,0xFFF1F7FF);y+=line;}
  if(ArtVisualClient.showCoordinates){var p=m.player;c.drawTextWithShadow(m.textRenderer,String.format("XYZ     %.1f  %.1f  %.1f",p.getX(),p.getY(),p.getZ()),x,y,0xFFB8C7D9);y+=line;}
  if(ArtVisualClient.showDirection){c.drawTextWithShadow(m.textRenderer,"FACING  "+m.player.getHorizontalFacing().getName().toUpperCase(),x,y,0xFFB8C7D9);y+=line;}
  if(ArtVisualClient.showClock&&m.world!=null){long t=m.world.getTimeOfDay()%24000;int h=(int)((t/1000+6)%24),min=(int)(t%1000*60/1000);c.drawTextWithShadow(m.textRenderer,String.format("WORLD   %02d:%02d",h,min),x,y,0xFFB8C7D9);y+=line;}
  if(ArtVisualClient.showModuleList){c.drawTextWithShadow(m.textRenderer,"MODULES  •  HUD ACTIVE",x,y,0xFF9AAFC4);}
 }
}