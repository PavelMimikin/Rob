package rob;

import javax.imageio.ImageIO;
import java.awt.image.BufferedImage;
import java.io.*;
import java.util.*;

final class Armory {
    record Mesh(float[] vertices, int[] indices, int paintedIndices) {}
    record Texture(int width, int height, int[] rgb) {
        int sample(float u, float v) {
            double x = u - Math.floor(u), y = v - Math.floor(v);
            int col = Math.min(width - 1, (int) (x * width));
            int row = height - 1 - Math.min(height - 1, (int) (y * height));
            return rgb[row * width + col];
        }
    }

    final Map<String, List<String>> paints = new LinkedHashMap<>();
    private final Map<String, Mesh> meshes = new HashMap<>();
    private final Map<String, Texture> textures = new LinkedHashMap<>(8, .75f, true) {
        @Override protected boolean removeEldestEntry(Map.Entry<String, Texture> entry) {
            return size() > 5;
        }
    };

    Armory() throws IOException {
        ImageIO.setUseCache(false);
        Properties catalog = new Properties();
        try (InputStream in = open("catalog.properties")) { catalog.load(in); }
        for (String name : catalog.getProperty("models").split(",")) {
            paints.put(name, List.of(catalog.getProperty(name).split(",")));
        }
    }

    private static InputStream open(String name) throws IOException {
        InputStream in = Armory.class.getResourceAsStream("/art/" + name);
        if (in == null) throw new FileNotFoundException(name);
        return in;
    }

    Mesh mesh(String name) throws IOException {
        Mesh cached = meshes.get(name);
        if (cached != null) return cached;
        try (DataInputStream in = new DataInputStream(new BufferedInputStream(open(name + ".mesh")))) {
            if (in.readInt() != 0x524f4231) throw new IOException("Повреждена модель " + name);
            int count = in.readInt(), painted = in.readInt(), fixed = in.readInt();
            if (count < 1 || count > 65535 || painted < 3 || fixed < 0 ||
                painted > 1000000 || fixed > 1000000 || painted % 3 != 0 || fixed % 3 != 0)
                throw new IOException("Некорректная геометрия " + name);
            float[] vertices = new float[count * 8];
            for (int i = 0; i < vertices.length; i++) {
                vertices[i] = in.readFloat();
                if (!Float.isFinite(vertices[i])) throw new IOException("Некорректная вершина " + name);
            }
            int[] indices = new int[painted + fixed];
            for (int i = 0; i < indices.length; i++) {
                indices[i] = in.readUnsignedShort();
                if (indices[i] >= count) throw new IOException("Некорректный треугольник " + name);
            }
            if (in.read() != -1) throw new IOException("Лишние данные в " + name);
            Mesh mesh = new Mesh(vertices, indices, painted);
            meshes.put(name, mesh);
            return mesh;
        }
    }

    Texture texture(String file) throws IOException {
        Texture cached = textures.get(file);
        if (cached != null) return cached;
        try (InputStream in = open(file + ".jpg")) {
            BufferedImage image = ImageIO.read(in);
            if (image == null) throw new IOException("Повреждена раскраска " + file);
            int w = image.getWidth(), h = image.getHeight();
            Texture texture = new Texture(w, h, image.getRGB(0, 0, w, h, null, 0, w));
            textures.put(file, texture);
            return texture;
        }
    }
}
