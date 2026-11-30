package rob;

import java.awt.image.BufferedImage;
import java.awt.image.DataBufferInt;
import java.util.Arrays;

/** Orthographic model viewer. Vertex layout is position, normal, UV. */
final class ModelRenderer {
    private BufferedImage image;
    private float[] depths, projected = new float[0];
    private int[] pixels;
    private int width, height;

    BufferedImage render(Armory.Mesh mesh, Armory.Texture paint, Armory.Texture sight,
                         int w, int h, double angle, double pitch, double fill) {
        if (image == null || w != width || h != height) {
            width = w;
            height = h;
            image = new BufferedImage(w, h, BufferedImage.TYPE_INT_ARGB);
            pixels = ((DataBufferInt) image.getRaster().getDataBuffer()).getData();
            depths = new float[w * h];
        }
        Arrays.fill(pixels, 0);
        Arrays.fill(depths, Float.POSITIVE_INFINITY);
        float[] vertices = mesh.vertices();
        int count = vertices.length / 8;
        if (projected.length < count * 6) projected = new float[count * 6];
        double cy = Math.cos(angle), sy = Math.sin(angle), cp = Math.cos(pitch), sp = Math.sin(pitch);
        double zoom = Math.min(w * fill, h * 1.65);
        for (int i = 0; i < count; i++) {
            int v = 8 * i, p = 6 * i;
            double x = cy * vertices[v] + sy * vertices[v+2];
            double z = -sy * vertices[v] + cy * vertices[v+2];
            double nx = cy * vertices[v+3] + sy * vertices[v+5];
            double nz = -sy * vertices[v+3] + cy * vertices[v+5];
            double ny = cp * vertices[v+4] - sp * nz;
            nz = sp * vertices[v+4] + cp * nz;
            projected[p] = (float) (w * 0.5 + zoom * x);
            projected[p+1] = (float) (h * 0.5 - zoom * (cp * vertices[v+1] - sp * z));
            projected[p+2] = (float) (sp * vertices[v+1] + cp * z);
            projected[p+3] = (float) (.62 + .38 * Math.max(0, -.36 * nx + .56 * ny - .74 * nz));
            projected[p+4] = vertices[v+6];
            projected[p+5] = vertices[v+7];
        }
        int[] ix = mesh.indices();
        for (int i = 0; i < ix.length; i += 3)
            triangle(6 * ix[i], 6 * ix[i+1], 6 * ix[i+2], i < mesh.paintedIndices() ? paint : sight);
        return image;
    }

    private void triangle(int a, int b, int c, Armory.Texture texture) {
        float[] p = projected;
        float ax = p[a], ay = p[a+1], bx = p[b], by = p[b+1], cx = p[c], cy = p[c+1];
        float determinant = (by-cy)*(ax-cx) + (cx-bx)*(ay-cy);
        if (Math.abs(determinant) < .001f) return;
        int x0 = Math.max(0, (int) Math.floor(Math.min(ax, Math.min(bx, cx))));
        int x1 = Math.min(width-1, (int) Math.ceil(Math.max(ax, Math.max(bx, cx))));
        int y0 = Math.max(0, (int) Math.floor(Math.min(ay, Math.min(by, cy))));
        int y1 = Math.min(height-1, (int) Math.ceil(Math.max(ay, Math.max(by, cy))));
        float du = (by-cy) / determinant, dv = (cy-ay) / determinant;
        for (int y = y0; y <= y1; y++) {
            float u = ((by-cy)*(x0+.5f-cx) + (cx-bx)*(y+.5f-cy)) / determinant;
            float v = ((cy-ay)*(x0+.5f-cx) + (ax-cx)*(y+.5f-cy)) / determinant;
            int pixel = y * width + x0;
            for (int x = x0; x <= x1; x++, pixel++, u += du, v += dv) {
                float t = 1-u-v;
                if (u < 0 || v < 0 || t < 0) continue;
                float z = u*p[a+2] + v*p[b+2] + t*p[c+2];
                if (z >= depths[pixel]) continue;
                depths[pixel] = z;
                int rgb = texture.sample(u*p[a+4]+v*p[b+4]+t*p[c+4], u*p[a+5]+v*p[b+5]+t*p[c+5]);
                float light = Math.min(1, u*p[a+3]+v*p[b+3]+t*p[c+3]);
                int red = (int) (((rgb >> 16) & 255) * light);
                int green = (int) (((rgb >> 8) & 255) * light);
                int blue = (int) ((rgb & 255) * light);
                pixels[pixel] = 0xff000000 | red << 16 | green << 8 | blue;
            }
        }
    }
}
