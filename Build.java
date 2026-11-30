import java.io.*;
import java.nio.file.*;
import java.util.*;
import java.util.jar.*;
import java.util.stream.Stream;
import javax.tools.ToolProvider;

/** Run with a full JDK: java Build.java [--jar-only]. */
public class Build {
    public static void main(String[] args) throws Exception {
        boolean jarOnly = Arrays.asList(args).contains("--jar-only");
        Path root = Path.of("").toAbsolutePath().normalize();
        Path dist = Files.createDirectories(root.resolve("dist"));
        Path work = Files.createTempDirectory(dist, ".build-");
        boolean windows = System.getProperty("os.name").startsWith("Windows");
        String suffix = windows ? ".exe" : "";
        Path bin = Path.of(System.getProperty("java.home"),"bin");
        try {
            var compiler = ToolProvider.getSystemJavaCompiler();
            if (compiler == null) throw new IOException("Для сборки нужен JDK 17 или новее.");
            Path classes = Files.createDirectory(work.resolve("classes"));
            List<String> options = new ArrayList<>(List.of("-source","17","-target","17","-Xlint:-options",
                "-encoding","UTF-8","-d",classes.toString()));
            try (Stream<Path> sources = Files.walk(root.resolve("src"))) {
                sources.filter(p -> p.toString().endsWith(".java")).sorted().map(Path::toString).forEach(options::add);
            }
            if (compiler.run(null,null,null,options.toArray(String[]::new)) != 0) throw new IOException("Compilation failed");

            Path input = Files.createDirectory(work.resolve("input")), jar = input.resolve("RobPractice.jar");
            Manifest manifest = new Manifest();
            manifest.getMainAttributes().put(Attributes.Name.MANIFEST_VERSION,"1.0");
            manifest.getMainAttributes().put(Attributes.Name.MAIN_CLASS,"rob.RobPractice");
            try (JarOutputStream out = new JarOutputStream(Files.newOutputStream(jar),manifest)) {
                addFiles(out,classes,"");
                addFiles(out,root.resolve("art"),"art/");
            }
            run(List.of(bin.resolve("java"+suffix).toString(),"-Djava.awt.headless=true","-jar",jar.toString(),"--self-test"));
            Files.copy(jar,dist.resolve("RobPractice.jar"),StandardCopyOption.REPLACE_EXISTING);
            System.out.println("JAR: " + dist.resolve("RobPractice.jar"));
            if (jarOnly) return;

            Path packager = bin.resolve("jpackage"+suffix);
            if (!Files.isRegularFile(packager)) throw new IOException("В этом JDK отсутствует jpackage.");
            Path staged = Files.createDirectory(work.resolve("image"));
            run(List.of(packager.toString(),"--type","app-image","--name","RobPractice",
                "--input",input.toString(),"--main-jar","RobPractice.jar","--dest",staged.toString(),
                "--app-version","1.0","--add-modules","java.desktop,java.prefs"));
            Path source;
            try (Stream<Path> entries = Files.list(staged)) { source = entries.findFirst().orElseThrow(); }
            Path target = dist.resolve(source.getFileName());
            Path backup = null;
            if (Files.exists(target)) {
                // Preserve an existing package if it cannot be replaced (e.g. a running EXE).
                backup = dist.resolve(source.getFileName()+"-previous-"+UUID.randomUUID());
                Files.move(target,backup);
            }
            try {
                Files.move(source,target);
            } catch (IOException e) {
                if (backup != null) Files.move(backup,target);
                throw e;
            }
            System.out.println("Application: " + (windows ? target.resolve("RobPractice.exe") : target));
            if (backup != null) System.out.println("Previous build: " + backup);
        } finally {
            try (Stream<Path> files = Files.walk(work)) {
                for (Path p : files.sorted(Comparator.reverseOrder()).toList()) Files.deleteIfExists(p);
            }
        }
    }

    private static void run(List<String> command) throws Exception {
        int code = new ProcessBuilder(command).inheritIO().start().waitFor();
        if (code != 0) throw new IOException("Build step failed ("+code+"): "+command.get(0));
    }
    private static void addFiles(JarOutputStream out, Path directory, String prefix) throws IOException {
        try (Stream<Path> entries = Files.walk(directory)) {
            for (Path file : entries.filter(Files::isRegularFile).sorted().toList()) {
                String name = prefix+directory.relativize(file).toString().replace(File.separatorChar,'/');
                JarEntry entry = new JarEntry(name);
                entry.setTime(0L);
                out.putNextEntry(entry);
                Files.copy(file,out);
                out.closeEntry();
            }
        }
    }
}
