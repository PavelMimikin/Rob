package rob;

final class Range {
    static final int CAPACITY = 12;
    static final double EYE = 1.65, HAZARD = -2.5, RADIUS = .66;
    static final double[][] TARGETS = {
        {-4, 1.35, 5}, {2.7, 2.15, 7}, {-.8, 2.7, 11}, {-5.8, 2.2, 14}, {5.8, 1.65, 16}
    };
    final double[] respawn = new double[TARGETS.length];
    boolean god, unlimited, moving = true;
    double x, z = -7.5, savedX, savedZ = -7.5, phase, dangerTime, cooldown;
    double speed = 1, tempo = 1, fov = 60;
    int health = 100, ammo = CAPACITY, shots, hits;
    String notice = "";
    long noticeUntil;

    void say(String message) {
        notice = message;
        noticeUntil = System.nanoTime() + 1_300_000_000L;
    }

    void tick(double elapsed, int sideways, int forward) {
        double dt = Math.max(0, Math.min(.1, elapsed)) * tempo;
        double distance = 4 * speed * dt / Math.max(1, Math.hypot(sideways, forward));
        x = Math.max(-6, Math.min(6, x + sideways * distance));
        z = Math.max(-10, Math.min(-.1, z + forward * distance));
        if (moving) phase += dt;
        cooldown = Math.max(0, cooldown - dt);
        for (int i = 0; i < respawn.length; i++) respawn[i] = Math.max(0, respawn[i] - dt);
        if (z < HAZARD || god) { dangerTime = 0; return; }
        dangerTime += dt;
        if (dangerTime >= 1) {
            dangerTime -= 1;
            health -= 20;
            if (health <= 0) { startPosition(); say("Возрождение на старте"); }
        }
    }

    double targetX(int i) { return TARGETS[i][0] + 1.1 * Math.sin(phase + 1.7 * i); }
    double lens(int h) { return h / (2 * Math.tan(Math.toRadians(fov) / 2)); }
    double screenX(double worldX, double worldZ, int w, int h) { return w*.5 + (worldX-x)*lens(h)/(worldZ-z); }
    double screenY(double worldY, double worldZ, int h) { return h*.5 - (worldY-EYE)*lens(h)/(worldZ-z); }
    double targetRadius(int i, int h) { return RADIUS * lens(h) / (TARGETS[i][2]-z); }

    boolean shoot(double px, double py, int w, int h) {
        if (cooldown > 0) return false;
        if (!unlimited && ammo == 0) { say("Магазин пуст · нажми R"); return false; }
        if (!unlimited) ammo--;
        shots++;
        cooldown = .13;
        // Targets are ordered from the nearest plane to the farthest.
        for (int i = 0; i < TARGETS.length; i++) {
            if (respawn[i] > 0) continue;
            double dx = px - screenX(targetX(i), TARGETS[i][2], w, h);
            double dy = py - screenY(TARGETS[i][1], TARGETS[i][2], h);
            if (Math.hypot(dx, dy) <= targetRadius(i, h)) {
                hits++;
                respawn[i] = .9;
                say("Попадание");
                return true;
            }
        }
        say("Промах");
        return false;
    }

    private void startPosition() {
        x = 0; z = -7.5; health = 100; ammo = CAPACITY;
        dangerTime = 0; cooldown = 0;
    }
    void heal() { health = 100; dangerTime = 0; say("Здоровье восстановлено"); }
    void reload() { ammo = CAPACITY; say("Магазин полон"); }
    void save() { savedX = x; savedZ = z; say("Позиция сохранена"); }
    void recall() { x = savedX; z = savedZ; dangerTime = 0; say("Возврат к отметке"); }
    void reset() {
        startPosition();
        savedX = x; savedZ = z; phase = 0; hits = shots = 0;
        java.util.Arrays.fill(respawn, 0);
        say("Новый раунд");
    }
}
