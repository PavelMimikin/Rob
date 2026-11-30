package rob;

import java.awt.image.BufferedImage;
import java.awt.image.DataBufferInt;
import java.util.*;

final class SelfTest {
    private static void require(boolean value, String test) {
        if (!value) throw new IllegalStateException(test);
    }

    static void run() throws Exception {
        Armory armory = new Armory();
        ModelRenderer renderer = new ModelRenderer();
        Set<Integer> images = new HashSet<>();
        int triangles = 0;
        for (var entry : armory.paints.entrySet()) {
            Armory.Mesh mesh = armory.mesh(entry.getKey());
            triangles += mesh.indices().length/3;
            for (String id : entry.getValue()) {
                Armory.Texture paint = armory.texture(entry.getKey()+"-"+id);
                Armory.Texture sight = mesh.paintedIndices() < mesh.indices().length ? armory.texture("Sight") : null;
                BufferedImage image = renderer.render(mesh,paint,sight,360,190,1.22,-.13,.91);
                int[] rgb = ((DataBufferInt)image.getRaster().getDataBuffer()).getData();
                require(Arrays.stream(rgb).filter(v -> v != 0).count() > 900, "Model visible");
                require(images.add(Arrays.hashCode(rgb)), "Distinct skin " + id);
            }
        }
        require(images.size()==18 && triangles==30816, "Complete catalog");
        Range r = new Range();
        int w=800,h=520;
        double sx=r.screenX(r.targetX(0), Range.TARGETS[0][2], w, h);
        double sy=r.screenY(Range.TARGETS[0][1], Range.TARGETS[0][2], h);
        require(r.shoot(sx,sy,w,h) && r.hits==1 && r.ammo==11 && !r.shoot(sx,sy,w,h), "Target and cooldown");
        r.ammo=0; r.cooldown=0;
        require(!r.shoot(0,0,w,h) && r.shots==1, "Empty magazine");
        r.unlimited=true;
        r.shoot(0,0,w,h);
        require(r.ammo==0 && r.shots==2, "Unlimited ammo");
        r.reload(); require(r.ammo==Range.CAPACITY, "Reload");
        r.save();
        for (int i=0;i<30;i++) r.tick(.1,0,1);
        require(r.health<100 && r.z>=Range.HAZARD,"Hazard");
        int health=r.health; r.god=true;
        for (int i=0;i<20;i++) r.tick(.1,0,0);
        require(r.health==health,"Invulnerability");
        r.recall(); r.heal();
        require(r.z==-7.5 && r.health==100,"Checkpoint and healing");
        r.moving=false; double target=r.targetX(1); r.tick(.1,0,0);
        require(target==r.targetX(1),"Freeze targets");
        r.reset(); require(r.shots==0 && r.hits==0 && r.respawn[0]==0, "Round reset");
        System.out.println("OK: 3 models, 18 rendered skins, 30816 triangles, practice controls.");
    }
}
