package rob;

import javax.swing.*;
import java.awt.*;
import java.awt.event.*;
import java.awt.geom.Ellipse2D;
import java.awt.image.BufferedImage;
import java.io.IOException;
import java.util.HashSet;
import java.util.Set;

final class Viewport extends JPanel {
    private static final Color BG = new Color(27,37,42), WALL = new Color(47,64,69),
        FLOOR = new Color(51,60,62), LINE = new Color(94,112,111), HAZARD = new Color(151,81,48),
        ORANGE = new Color(244,111,59), IVORY = new Color(244,234,203);
    final Range range = new Range();
    final Set<Integer> keys = new HashSet<>();
    boolean inspect, autoRotate = true;
    double yaw = 70;
    String modelName = "", paintName = "";
    private final Armory armory;
    private final ModelRenderer renderer = new ModelRenderer();
    private Armory.Mesh mesh;
    private Armory.Texture paint, sight;
    private BufferedImage lastImage;
    private double lastAngle = Double.NaN;
    private boolean lastInspect;
    private int dragX;
    private final Timer timer;
    private long previousTick;

    Viewport(Armory armory) {
        this.armory = armory;
        setBackground(BG);
        setFocusable(true);
        setPreferredSize(new Dimension(790, 560));
        MouseAdapter mouse = new MouseAdapter() {
            @Override public void mousePressed(MouseEvent e) {
                if (!SwingUtilities.isLeftMouseButton(e)) return;
                requestFocusInWindow();
                dragX = e.getX();
                if (!inspect) range.shoot(e.getX(), e.getY(), getWidth(), getHeight());
                repaint();
            }
            @Override public void mouseDragged(MouseEvent e) {
                if (inspect && SwingUtilities.isLeftMouseButton(e)) {
                    yaw = (yaw + (e.getX()-dragX)*.7) % 360;
                    dragX = e.getX();
                    repaint();
                }
            }
        };
        addMouseListener(mouse);
        addMouseMotionListener(mouse);
        addKeyListener(new KeyAdapter() {
            @Override public void keyPressed(KeyEvent e) {
                if (keys.add(e.getKeyCode()) && e.getKeyCode() == KeyEvent.VK_R && !inspect) range.reload();
            }
            @Override public void keyReleased(KeyEvent e) { keys.remove(e.getKeyCode()); }
        });
        addFocusListener(new FocusAdapter() {
            @Override public void focusLost(FocusEvent e) { keys.clear(); }
        });
        timer = new Timer(33, e -> advance());
        timer.setCoalesce(true);
    }

    void equip(String name, String id) throws IOException {
        Armory.Mesh newMesh = armory.mesh(name);
        Armory.Texture newPaint = armory.texture(name + "-" + id);
        Armory.Texture newSight = newMesh.paintedIndices() < newMesh.indices().length ? armory.texture("Sight") : null;
        mesh = newMesh; paint = newPaint; sight = newSight;
        modelName = name; paintName = id; lastImage = null;
        repaint();
    }
    void mode(boolean showroom) {
        inspect = showroom;
        keys.clear();
        setCursor(Cursor.getPredefinedCursor(showroom ? Cursor.HAND_CURSOR : Cursor.CROSSHAIR_CURSOR));
        repaint();
    }
    @Override public void addNotify() { super.addNotify(); previousTick = System.nanoTime(); timer.start(); }
    @Override public void removeNotify() { timer.stop(); keys.clear(); super.removeNotify(); }
    private int key(int a, int b) { return keys.contains(a) || keys.contains(b) ? 1 : 0; }
    private void advance() {
        long now = System.nanoTime();
        double dt = Math.min(.1, (now-previousTick) * 1e-9);
        previousTick = now;
        Window owner = SwingUtilities.getWindowAncestor(this);
        if (owner == null || !owner.isActive()) { keys.clear(); return; }
        if (inspect) {
            if (autoRotate) yaw = (yaw + dt*24) % 360;
        } else {
            int sideways = key(KeyEvent.VK_D, KeyEvent.VK_RIGHT) - key(KeyEvent.VK_A, KeyEvent.VK_LEFT);
            int forward = key(KeyEvent.VK_W, KeyEvent.VK_UP) - key(KeyEvent.VK_S, KeyEvent.VK_DOWN);
            range.tick(dt, sideways, forward);
        }
        repaint();
    }

    @Override protected void paintComponent(Graphics graphics) {
        super.paintComponent(graphics);
        int w = getWidth(), h = getHeight();
        if (w < 2 || h < 2) return;
        Graphics2D g = (Graphics2D) graphics.create();
        g.setRenderingHint(RenderingHints.KEY_ANTIALIASING, RenderingHints.VALUE_ANTIALIAS_ON);
        if (inspect) {
            g.setPaint(new GradientPaint(0, 0, WALL, w, h, BG));
            g.fillRect(0, 0, w, h);
        } else drawRange(g, w, h);
        drawWeapon(g, w, h);
        g.setFont(getFont().deriveFont(Font.BOLD, 16f));
        g.setColor(Color.WHITE);
        String header = inspect ? modelName + "   /   Раскраска " + paintName
            : "HP  " + range.health + "      Патроны  " + (range.unlimited ? "∞" : range.ammo+"/12")
                + "      Попадания  " + range.hits + "/" + range.shots;
        g.drawString(header, 20, 32);
        String tip = inspect ? "Потяни мышью, чтобы повернуть модель" :
            range.z >= Range.HAZARD ? "Оранжевая зона · −20 HP/с" : "WASD — движение    •    ЛКМ — выстрел    •    R — перезарядка";
        if (!inspect && System.nanoTime() < range.noticeUntil) tip = range.notice;
        g.setColor(new Color(16, 23, 26, 220));
        g.fillRect(0, h-36, w, 36);
        g.setColor(IVORY);
        g.setFont(getFont().deriveFont(13f));
        g.drawString(tip, 18, h-13);
        g.dispose();
    }

    private void drawWeapon(Graphics2D g, int w, int h) {
        if (mesh == null) return;
        int dw = inspect ? Math.max(1,w-24) : Math.max(1,(int)(w*.47));
        int dh = inspect ? Math.max(1,h-110) : Math.max(1,(int)(h*.36));
        double factor = Math.min(1, Math.min(890.0/dw, 580.0/dh));
        int rw = Math.max(1,(int)(dw*factor)), rh = Math.max(1,(int)(dh*factor));
        double angle = inspect ? Math.round(yaw) : -43;
        if (lastImage == null || lastImage.getWidth()!=rw || lastImage.getHeight()!=rh ||
            lastAngle!=angle || lastInspect!=inspect) {
            lastImage = renderer.render(mesh, paint, sight, rw, rh, Math.toRadians(angle), -.13, .90);
            lastAngle = angle; lastInspect = inspect;
        }
        int x = inspect ? (w-dw)/2 : w-dw-8;
        int y = inspect ? (h-dh)/2 : h-dh-30;
        g.setRenderingHint(RenderingHints.KEY_INTERPOLATION, RenderingHints.VALUE_INTERPOLATION_BILINEAR);
        g.drawImage(lastImage, x, y, dw, dh, null);
    }

    private void drawRange(Graphics2D g, int w, int h) {
        int horizon = h/2, wallBottom = (int) range.screenY(0, 20, h);
        g.setPaint(new GradientPaint(0,0,BG,0,wallBottom,WALL));
        g.fillRect(0,0,w,wallBottom);
        g.setPaint(new GradientPaint(0,wallBottom,FLOOR,0,h,new Color(30,40,44)));
        g.fillRect(0,wallBottom,w,h);
        g.setColor(LINE);
        for (int x=-12;x<=12;x+=2) {
            int sx=(int)range.screenX(x,20,w,h);
            g.drawLine(sx, Math.max(42,horizon-h/4), sx, wallBottom);
        }
        for (int z=-8;z<=20;z+=2) {
            if (z < range.z+.18) continue;
            int y=(int) range.screenY(0,z,h);
            g.drawLine(0,y,w,y);
        }
        int far=(int)range.screenY(0,0,h);
        int near=range.z < Range.HAZARD ? (int)range.screenY(0,Range.HAZARD,h) : h;
        g.setColor(HAZARD);
        g.fillRect(0,Math.min(h,far),w,Math.max(0,Math.min(h,near)-far));
        for (int i=Range.TARGETS.length-1;i>=0;i--) {
            if (range.respawn[i]>0) continue;
            double z=Range.TARGETS[i][2];
            double sx=range.screenX(range.targetX(i),z,w,h), sy=range.screenY(Range.TARGETS[i][1],z,h);
            double radius=range.targetRadius(i,h);
            g.setColor(LINE);
            g.drawLine((int)sx,(int)sy,(int)sx,(int)range.screenY(0,z,h));
            for (int ring=5;ring>=1;ring--) {
                double r=radius*ring/5;
                g.setColor(ring%2==1?ORANGE:IVORY);
                g.fill(new Ellipse2D.Double(sx-r,sy-r,r*2,r*2));
            }
        }
    }
}
