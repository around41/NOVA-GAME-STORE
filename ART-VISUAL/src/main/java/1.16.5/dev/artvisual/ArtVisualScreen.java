package dev.artvisual;
import net.minecraft.client.gui.screen.Screen;import net.minecraft.client.gui.widget.ButtonWidget;import net.minecraft.client.util.math.MatrixStack;import net.minecraft.text.LiteralText;
public final class ArtVisualScreen extends Screen {
 private int page=0;public ArtVisualScreen(){super(new LiteralText("ART VISUAL"));}protected void init(){build();}
 private void build(){buttons.clear();int x=width/2-160,y=height/2-105;
  buttons.add(new ButtonWidget(x,y,76,22,new LiteralText("ОБЗОР"),b->{page=0;build();}));buttons.add(new ButtonWidget(x+80,y,76,22,new LiteralText("HUD"),b->{page=1;build();}));buttons.add(new ButtonWidget(x+160,y,76,22,new LiteralText("МОДУЛИ"),b->{page=2;build();}));buttons.add(new ButtonWidget(x+240,y,80,22,new LiteralText("ТЕМА"),b->{page=3;build();}));
  if(page==0){line("ART VISUAL CLIENT",x,y+39);line("RIGHT SHIFT — ОТКРЫТЬ МЕНЮ",x,y+70);line("НАСТРОЙКИ СОХРАНЯЮТСЯ",x,y+101);}
  if(page==1){toggle("FPS Counter",ArtVisualClient.showFps,()->ArtVisualClient.showFps=!ArtVisualClient.showFps,x,y+38);toggle("Координаты XYZ",ArtVisualClient.showCoordinates,()->ArtVisualClient.showCoordinates=!ArtVisualClient.showCoordinates,x,y+64);toggle("Часы мира",ArtVisualClient.showClock,()->ArtVisualClient.showClock=!ArtVisualClient.showClock,x,y+90);toggle("Направление",ArtVisualClient.showDirection,()->ArtVisualClient.showDirection=!ArtVisualClient.showDirection,x,y+116);}
  if(page==2){toggle("Список активных модулей",ArtVisualClient.showModuleList,()->ArtVisualClient.showModuleList=!ArtVisualClient.showModuleList,x,y+38);toggle("Логотип ART VISUAL",ArtVisualClient.showBrand,()->ArtVisualClient.showBrand=!ArtVisualClient.showBrand,x,y+64);line("HUD И ВИЗУАЛЬНЫЕ ФУНКЦИИ",x,y+104);}
  if(page==3){buttons.add(new ButtonWidget(x,y+42,320,22,new LiteralText("CYAN — НЕОНОВЫЙ"),b->color(0xFF55D9FF)));buttons.add(new ButtonWidget(x,y+70,320,22,new LiteralText("PINK — РОЗОВЫЙ"),b->color(0xFFFF5CC8)));buttons.add(new ButtonWidget(x,y+98,320,22,new LiteralText("LIME — ЛАЙМ"),b->color(0xFF8CFF75)));}
  buttons.add(new ButtonWidget(x,y+151,320,22,new LiteralText("ЗАКРЫТЬ"),b->client.openScreen(null)));
 }
 private void color(int c){ArtVisualClient.accent=c;ArtVisualClient.save();build();}
 private void toggle(String n,boolean v,Runnable r,int x,int y){buttons.add(new ButtonWidget(x,y,320,22,new LiteralText(n+"   "+(v?"● ВКЛ":"○ ВЫКЛ")),b->{r.run();ArtVisualClient.save();build();}));}
 private void line(String n,int x,int y){buttons.add(new ButtonWidget(x,y,320,22,new LiteralText(n),b->{}));}
 public void render(MatrixStack s,int mx,int my,float d){renderBackground(s);int x=width/2;fill(s,x-174,height/2-128,x+174,height/2+88,0xF0081322);fill(s,x-174,height/2-128,x+174,height/2-124,ArtVisualClient.accent);drawCenteredText(s,textRenderer,"ART VISUAL",x,height/2-115,ArtVisualClient.accent);drawCenteredText(s,textRenderer,"CLIENT CONTROL / CONFIG SAVED",x,height/2+72,0xFF7895AA);super.render(s,mx,my,d);}
 public boolean isPauseScreen(){return false;}
}