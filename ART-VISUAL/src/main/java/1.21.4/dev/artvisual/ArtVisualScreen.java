package dev.artvisual;
import net.minecraft.client.gui.DrawContext;
import net.minecraft.client.gui.screen.Screen;
import net.minecraft.client.gui.widget.ButtonWidget;
import net.minecraft.text.Text;

public final class ArtVisualScreen extends Screen {
 private int page=0;
 public ArtVisualScreen(){super(Text.literal("ART VISUAL"));}
 protected void init(){build();}
 private void build(){clearChildren();int left=width/2-145,top=height/2-82;
  addDrawableChild(ButtonWidget.builder(Text.literal("ОБЗОР"),b->{page=0;build();}).dimensions(left,top,90,20).build());
  addDrawableChild(ButtonWidget.builder(Text.literal("HUD"),b->{page=1;build();}).dimensions(left+95,top,90,20).build());
  addDrawableChild(ButtonWidget.builder(Text.literal("ИНТЕРФЕЙС"),b->{page=2;build();}).dimensions(left+190,top,100,20).build());
  if(page==0){
   addToggle("FPS",ArtVisualClient.showFps,()->ArtVisualClient.showFps=!ArtVisualClient.showFps,left,top+34);
   addToggle("Координаты",ArtVisualClient.showCoordinates,()->ArtVisualClient.showCoordinates=!ArtVisualClient.showCoordinates,left,top+59);
   addToggle("Список модулей",ArtVisualClient.showModuleList,()->ArtVisualClient.showModuleList=!ArtVisualClient.showModuleList,left,top+84);
  }else if(page==1){
   addToggle("Счётчик FPS",ArtVisualClient.showFps,()->ArtVisualClient.showFps=!ArtVisualClient.showFps,left,top+34);
   addToggle("Координаты XYZ",ArtVisualClient.showCoordinates,()->ArtVisualClient.showCoordinates=!ArtVisualClient.showCoordinates,left,top+59);
   addToggle("Панель активных модулей",ArtVisualClient.showModuleList,()->ArtVisualClient.showModuleList=!ArtVisualClient.showModuleList,left,top+84);
  }else{
   addDrawableChild(ButtonWidget.builder(Text.literal("Цвет: CYAN / PINK / LIME"),b->{ArtVisualClient.accent=ArtVisualClient.accent==0xFF55D9FF?0xFFFF5CC8:ArtVisualClient.accent==0xFFFF5CC8?0xFF8CFF75:0xFF55D9FF;build();}).dimensions(left,top+38,290,20).build());
   addDrawableChild(ButtonWidget.builder(Text.literal("Сбросить цвет"),b->{ArtVisualClient.accent=0xFF55D9FF;build();}).dimensions(left,top+63,290,20).build());
  }
  addDrawableChild(ButtonWidget.builder(Text.literal("ЗАКРЫТЬ"),b->close()).dimensions(left,top+124,290,20).build());
 }
 private void addToggle(String name,boolean value,Runnable action,int x,int y){addDrawableChild(ButtonWidget.builder(Text.literal(name+"  •  "+(value?"ВКЛ":"ВЫКЛ")),b->{action.run();build();}).dimensions(x,y,290,20).build());}
 public void render(DrawContext c,int mx,int my,float d){renderBackground(c,mx,my,d);int x=width/2;c.fill(x-158,height/2-112,x+158,height/2+96,0xF0081322);c.fill(x-158,height/2-112,x+158,height/2-108,ArtVisualClient.accent);c.drawCenteredTextWithShadow(textRenderer,"ART VISUAL  /  CLIENT MENU",x,height/2-100,ArtVisualClient.accent);c.drawCenteredTextWithShadow(textRenderer,"RIGHT SHIFT  •  VERSION 2.0",x,height/2+78,0xFF7895AA);super.render(c,mx,my,d);}
 public boolean shouldPause(){return false;}
}