package dev.artvisual;
import net.minecraft.client.gui.DrawContext;
import net.minecraft.client.gui.screen.Screen;
import net.minecraft.client.gui.widget.ButtonWidget;
import net.minecraft.text.Text;
public final class ArtVisualScreen extends Screen {
 private int page=0;
 public ArtVisualScreen(){super(Text.literal("ART VISUAL"));}
 protected void init(){build();}
 private void build(){clearChildren();int x=width/2-160,y=height/2-105;
  addDrawableChild(ButtonWidget.builder(Text.literal("ОБЗОР"),b->{page=0;build();}).dimensions(x,y,76,22).build());
  addDrawableChild(ButtonWidget.builder(Text.literal("HUD"),b->{page=1;build();}).dimensions(x+80,y,76,22).build());
  addDrawableChild(ButtonWidget.builder(Text.literal("МОДУЛИ"),b->{page=2;build();}).dimensions(x+160,y,76,22).build());
  addDrawableChild(ButtonWidget.builder(Text.literal("ТЕМА"),b->{page=3;build();}).dimensions(x+240,y,80,22).build());
  if(page==0){addLine("ART VISUAL CLIENT", "Клиентский интерфейс • Fabric",x,y+39);addLine("RIGHT SHIFT","Открыть это меню в любой момент",x,y+70);addLine("НАСТРОЙКИ","Автоматически сохраняются в config",x,y+101);}
  if(page==1){toggle("FPS Counter",ArtVisualClient.showFps,()->ArtVisualClient.showFps=!ArtVisualClient.showFps,x,y+38);toggle("Координаты XYZ",ArtVisualClient.showCoordinates,()->ArtVisualClient.showCoordinates=!ArtVisualClient.showCoordinates,x,y+64);toggle("Часы мира",ArtVisualClient.showClock,()->ArtVisualClient.showClock=!ArtVisualClient.showClock,x,y+90);toggle("Направление",ArtVisualClient.showDirection,()->ArtVisualClient.showDirection=!ArtVisualClient.showDirection,x,y+116);}
  if(page==2){toggle("Список активных модулей",ArtVisualClient.showModuleList,()->ArtVisualClient.showModuleList=!ArtVisualClient.showModuleList,x,y+38);toggle("Логотип ART VISUAL",ArtVisualClient.showBrand,()->ArtVisualClient.showBrand=!ArtVisualClient.showBrand,x,y+64);addLine("Безопасные функции","HUD и визуальные настройки без игровых читов",x,y+104);}
  if(page==3){addDrawableChild(ButtonWidget.builder(Text.literal("CYAN  •  НЕОНОВЫЙ"),b->setAccent(0xFF55D9FF)).dimensions(x,y+42,320,22).build());addDrawableChild(ButtonWidget.builder(Text.literal("PINK  •  РОЗОВЫЙ"),b->setAccent(0xFFFF5CC8)).dimensions(x,y+70,320,22).build());addDrawableChild(ButtonWidget.builder(Text.literal("LIME  •  ЛАЙМ"),b->setAccent(0xFF8CFF75)).dimensions(x,y+98,320,22).build());}
  addDrawableChild(ButtonWidget.builder(Text.literal("ЗАКРЫТЬ"),b->close()).dimensions(x,y+151,320,22).build());
 }
 private void setAccent(int c){ArtVisualClient.accent=c;ArtVisualClient.save();build();}
 private void toggle(String n,boolean v,Runnable r,int x,int y){addDrawableChild(ButtonWidget.builder(Text.literal(n+"     "+(v?"● ВКЛ":"○ ВЫКЛ")),b->{r.run();ArtVisualClient.save();build();}).dimensions(x,y,320,22).build());}
 private void addLine(String a,String b,int x,int y){addDrawableChild(ButtonWidget.builder(Text.literal(a+"  —  "+b),v->{}).dimensions(x,y,320,22).build());}
 public void render(DrawContext c,int mx,int my,float d){renderBackground(c,mx,my,d);int x=width/2;c.fill(x-174,height/2-128,x+174,height/2+88,0xF0081322);c.fill(x-174,height/2-128,x+174,height/2-124,ArtVisualClient.accent);c.drawCenteredTextWithShadow(textRenderer,"ART VISUAL",x,height/2-115,ArtVisualClient.accent);c.drawCenteredTextWithShadow(textRenderer,"CLIENT CONTROL  /  CONFIG SAVED",x,height/2+72,0xFF7895AA);super.render(c,mx,my,d);}
 public boolean shouldPause(){return false;}
}