package dev.artvisual;
import net.minecraft.client.gui.screen.Screen;
import net.minecraft.client.gui.widget.ButtonWidget;
import net.minecraft.client.util.math.MatrixStack;
import net.minecraft.text.LiteralText;
import net.minecraft.text.Text;
public final class ArtVisualScreen extends Screen {
 private int page=0;
 public ArtVisualScreen(){super(new LiteralText("ART VISUAL"));}
 protected void init(){build();}
 private void build(){buttons.clear();int x=width/2-145,y=height/2-82;
  buttons.add(new ButtonWidget(x,y,90,20,new LiteralText("ОБЗОР"),b->{page=0;build();}));
  buttons.add(new ButtonWidget(x+95,y,90,20,new LiteralText("HUD"),b->{page=1;build();}));
  buttons.add(new ButtonWidget(x+190,y,100,20,new LiteralText("ИНТЕРФЕЙС"),b->{page=2;build();}));
  if(page==0){toggle("FPS",ArtVisualClient.showFps,()->ArtVisualClient.showFps=!ArtVisualClient.showFps,x,y+34);toggle("Координаты",ArtVisualClient.showCoordinates,()->ArtVisualClient.showCoordinates=!ArtVisualClient.showCoordinates,x,y+59);toggle("Список модулей",ArtVisualClient.showModuleList,()->ArtVisualClient.showModuleList=!ArtVisualClient.showModuleList,x,y+84);}
  else if(page==1){toggle("Счётчик FPS",ArtVisualClient.showFps,()->ArtVisualClient.showFps=!ArtVisualClient.showFps,x,y+34);toggle("Координаты XYZ",ArtVisualClient.showCoordinates,()->ArtVisualClient.showCoordinates=!ArtVisualClient.showCoordinates,x,y+59);toggle("Активные модули",ArtVisualClient.showModuleList,()->ArtVisualClient.showModuleList=!ArtVisualClient.showModuleList,x,y+84);}
  else{buttons.add(new ButtonWidget(x,y+38,290,20,new LiteralText("Цвет: CYAN / PINK / LIME"),b->{ArtVisualClient.accent=ArtVisualClient.accent==0xFF55D9FF?0xFFFF5CC8:ArtVisualClient.accent==0xFFFF5CC8?0xFF8CFF75:0xFF55D9FF;build();}));}
  buttons.add(new ButtonWidget(x,y+124,290,20,new LiteralText("ЗАКРЫТЬ"),b->client.openScreen(null)));
 }
 private void toggle(String n,boolean v,Runnable r,int x,int y){buttons.add(new ButtonWidget(x,y,290,20,new LiteralText(n+" • "+(v?"ВКЛ":"ВЫКЛ")),b->{r.run();build();}));}
 public void render(MatrixStack s,int mx,int my,float d){renderBackground(s);int x=width/2;fill(s,x-158,height/2-112,x+158,height/2+96,0xF0081322);fill(s,x-158,height/2-112,x+158,height/2-108,ArtVisualClient.accent);drawCenteredText(s,textRenderer,"ART VISUAL / CLIENT MENU",x,height/2-100,ArtVisualClient.accent);drawCenteredText(s,textRenderer,"RIGHT SHIFT • VERSION 2.0",x,height/2+78,0xFF7895AA);super.render(s,mx,my,d);}
 public boolean isPauseScreen(){return false;}
}