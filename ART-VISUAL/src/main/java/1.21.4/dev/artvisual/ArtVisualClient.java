package dev.artvisual;
import net.fabricmc.api.ClientModInitializer;
import net.fabricmc.fabric.api.client.event.lifecycle.v1.ClientTickEvents;
import net.fabricmc.fabric.api.client.keybinding.v1.KeyBindingHelper;
import net.fabricmc.fabric.api.client.rendering.v1.HudRenderCallback;
import net.minecraft.client.option.KeyBinding;
import net.minecraft.client.util.InputUtil;
import org.lwjgl.glfw.GLFW;
import java.io.*;
import java.nio.file.*;
import java.util.Properties;
public final class ArtVisualClient implements ClientModInitializer {
 public static boolean showFps=true,showCoordinates=true,showModuleList=true,showClock=true,showDirection=true,showBrand=true;
 public static int accent=0xFF55D9FF; private KeyBinding openMenu;
 private static Path configPath(){return net.fabricmc.loader.api.FabricLoader.getInstance().getConfigDir().resolve("art-visual.properties");}
 public static void save(){try{Properties p=new Properties();p.setProperty("fps",Boolean.toString(showFps));p.setProperty("coordinates",Boolean.toString(showCoordinates));p.setProperty("modules",Boolean.toString(showModuleList));p.setProperty("clock",Boolean.toString(showClock));p.setProperty("direction",Boolean.toString(showDirection));p.setProperty("brand",Boolean.toString(showBrand));p.setProperty("accent",Integer.toHexString(accent));try(OutputStream o=Files.newOutputStream(configPath())){p.store(o,"ART VISUAL settings");}}catch(Exception e){System.err.println("[ART VISUAL] Cannot save config: "+e.getMessage());}}
 private static void load(){try{Path f=configPath();if(!Files.exists(f))return;Properties p=new Properties();try(InputStream i=Files.newInputStream(f)){p.load(i);}showFps=Boolean.parseBoolean(p.getProperty("fps","true"));showCoordinates=Boolean.parseBoolean(p.getProperty("coordinates","true"));showModuleList=Boolean.parseBoolean(p.getProperty("modules","true"));showClock=Boolean.parseBoolean(p.getProperty("clock","true"));showDirection=Boolean.parseBoolean(p.getProperty("direction","true"));showBrand=Boolean.parseBoolean(p.getProperty("brand","true"));accent=(int)Long.parseLong(p.getProperty("accent","ff55d9ff"),16);}catch(Exception e){System.err.println("[ART VISUAL] Cannot load config: "+e.getMessage());}}
 public void onInitializeClient(){load();openMenu=KeyBindingHelper.registerKeyBinding(new KeyBinding("key.artvisual.open",InputUtil.Type.KEYSYM,GLFW.GLFW_KEY_RIGHT_SHIFT,"category.artvisual"));ClientTickEvents.END_CLIENT_TICK.register(c->{while(openMenu.wasPressed())c.setScreen(new ArtVisualScreen());});HudRenderCallback.EVENT.register((ctx,tick)->ArtVisualHud.render(ctx));}
}