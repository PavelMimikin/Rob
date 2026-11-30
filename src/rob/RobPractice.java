package rob;

import javax.swing.*;
import javax.swing.border.EmptyBorder;
import java.awt.*;
import java.awt.event.*;
import java.io.IOException;
import java.util.List;
import java.util.function.DoubleConsumer;
import java.util.prefs.Preferences;

public final class RobPractice {
    private final Armory armory;
    private final Preferences prefs = Preferences.userNodeForPackage(RobPractice.class);
    private final Viewport view;
    private final JTabbedPane tabs = new JTabbedPane();
    private final JButton menu = new JButton("Скрыть меню  ·  F1");
    private final JComboBox<String> models;
    private final JComboBox<String> paints = new JComboBox<>();
    private final JFrame frame = new JFrame("Rob Practice");
    private boolean changing;

    private RobPractice() throws IOException {
        armory = new Armory();
        view = new Viewport(armory);
        models = new JComboBox<>(armory.paints.keySet().toArray(String[]::new));
        String old = prefs.get("model", "JP7");
        if (armory.paints.containsKey(old)) models.setSelectedItem(old);
        loadModel();
        models.addActionListener(e -> { if (!changing) loadModel(); });
        paints.addActionListener(e -> { if (!changing) applyPaint(); });

        JPanel top = new JPanel(new BorderLayout(12,0));
        top.setBorder(new EmptyBorder(10,16,10,12));
        JLabel title = new JLabel("Rob Practice");
        title.setFont(title.getFont().deriveFont(Font.BOLD, 20f));
        top.add(title, BorderLayout.WEST);
        menu.addActionListener(e -> toggleMenu());
        top.add(menu, BorderLayout.EAST);
        tabs.addTab("Полигон", scroller(practicePanel()));
        tabs.addTab("Скинченджер", scroller(skinsPanel()));
        tabs.setPreferredSize(new Dimension(275, 490));
        tabs.addChangeListener(e -> setMode());
        frame.add(top, BorderLayout.NORTH);
        frame.add(tabs, BorderLayout.WEST);
        frame.add(view, BorderLayout.CENTER);
        frame.setDefaultCloseOperation(JFrame.EXIT_ON_CLOSE);
        frame.setMinimumSize(new Dimension(760, 510));
        frame.pack();
        frame.setLocationRelativeTo(null);
        JRootPane root = frame.getRootPane();
        root.getInputMap(JComponent.WHEN_IN_FOCUSED_WINDOW).put(KeyStroke.getKeyStroke(KeyEvent.VK_F1,0), "menu");
        root.getActionMap().put("menu", new AbstractAction() {
            public void actionPerformed(ActionEvent e) { toggleMenu(); }
        });
        frame.addWindowFocusListener(new WindowAdapter() {
            @Override public void windowLostFocus(WindowEvent e) { view.keys.clear(); }
        });
        view.mode(false);
    }

    private void toggleMenu() {
        tabs.setVisible(!tabs.isVisible());
        menu.setText(tabs.isVisible() ? "Скрыть меню  ·  F1" : "Меню  ·  F1");
        frame.revalidate();
        setMode();
    }
    private void setMode() {
        view.mode(tabs.isVisible() && tabs.getSelectedIndex()==1);
        SwingUtilities.invokeLater(view::requestFocusInWindow);
    }
    private void loadModel() {
        String name = (String) models.getSelectedItem();
        List<String> options = armory.paints.get(name);
        changing = true;
        try {
            paints.setModel(new DefaultComboBoxModel<>(options.toArray(String[]::new)));
            String saved = prefs.get("paint." + name, options.get(0));
            paints.setSelectedItem(options.contains(saved) ? saved : options.get(0));
        } finally { changing = false; }
        applyPaint();
    }
    private void applyPaint() {
        String name = (String) models.getSelectedItem(), id = (String) paints.getSelectedItem();
        try {
            view.equip(name, id);
            prefs.put("model", name);
            prefs.put("paint." + name, id);
        } catch (IOException e) {
            JOptionPane.showMessageDialog(frame, e.getMessage(), "Не удалось открыть скин", JOptionPane.ERROR_MESSAGE);
        }
    }

    private static JPanel column() {
        JPanel p = new JPanel();
        p.setLayout(new BoxLayout(p, BoxLayout.Y_AXIS));
        p.setBorder(new EmptyBorder(14,12,16,12));
        return p;
    }
    private static void row(JPanel panel, JComponent item) {
        item.setAlignmentX(Component.LEFT_ALIGNMENT);
        Dimension d = item.getPreferredSize();
        item.setMaximumSize(new Dimension(Integer.MAX_VALUE,d.height));
        panel.add(item);
        panel.add(Box.createVerticalStrut(7));
    }
    private static JScrollPane scroller(JPanel panel) {
        JScrollPane s = new JScrollPane(panel, JScrollPane.VERTICAL_SCROLLBAR_AS_NEEDED,
            JScrollPane.HORIZONTAL_SCROLLBAR_NEVER);
        s.setBorder(null);
        s.getVerticalScrollBar().setUnitIncrement(18);
        return s;
    }
    private JButton button(String name, Runnable action) {
        JButton b = new JButton(name);
        b.addActionListener(e -> { action.run(); view.requestFocusInWindow(); view.repaint(); });
        return b;
    }
    private JCheckBox check(String label, boolean initial, java.util.function.Consumer<Boolean> action) {
        JCheckBox c = new JCheckBox(label,initial);
        c.addActionListener(e -> { action.accept(c.isSelected()); view.requestFocusInWindow(); });
        return c;
    }
    private static JPanel pair(JButton a, JButton b) {
        JPanel p = new JPanel(new GridLayout(1,2,5,0));
        p.add(a); p.add(b);
        return p;
    }
    private void slider(JPanel parent, String name, int min, int max, int initial,
                        int divisor, String suffix, DoubleConsumer onChange) {
        JLabel label = new JLabel();
        JSlider slider = new JSlider(min,max,initial);
        Runnable sync = () -> {
            double value = slider.getValue() / (double) divisor;
            String text = divisor == 1 ? Integer.toString((int)value)
                : String.format(java.util.Locale.forLanguageTag("ru"), "%.2f", value);
            label.setText(name + "   " + text + suffix);
            onChange.accept(value);
        };
        sync.run();
        slider.getAccessibleContext().setAccessibleName(name);
        slider.addChangeListener(e -> sync.run());
        row(parent,label); row(parent,slider);
    }
    private JPanel practicePanel() {
        JPanel p = column();
        Range r = view.range;
        row(p,check("Неуязвимость",r.god,v -> r.god=v));
        row(p,check("Бесконечные патроны",r.unlimited,v -> r.unlimited=v));
        row(p,check("Движение мишеней",r.moving,v -> r.moving=v));
        slider(p,"Скорость движения",4,12,4,4,"×",v -> r.speed=v);
        slider(p,"Темп симуляции",1,8,4,4,"×",v -> r.tempo=v);
        slider(p,"Поле зрения",40,85,60,1,"°",v -> r.fov=v);
        row(p,pair(button("Лечение",r::heal),button("Перезарядка",r::reload)));
        row(p,button("Запомнить позицию",r::save));
        row(p,button("Вернуться к позиции",r::recall));
        row(p,button("Новый раунд",r::reset));
        return p;
    }
    private JPanel skinsPanel() {
        JPanel p = column();
        JLabel weapon = new JLabel("Модель"); weapon.setLabelFor(models);
        JLabel skin = new JLabel("Раскраска"); skin.setLabelFor(paints);
        row(p,weapon); row(p,models); row(p,skin); row(p,paints);
        row(p,pair(button("Предыдущая",() -> stepPaint(-1)),button("Следующая",() -> stepPaint(1))));
        row(p,check("Автоповорот",view.autoRotate,v -> view.autoRotate=v));
        row(p,pair(button("Поворот −15°",() -> view.yaw-=15),button("Поворот +15°",() -> view.yaw+=15)));
        row(p,button("Вернуться на полигон",() -> tabs.setSelectedIndex(0)));
        return p;
    }
    private void stepPaint(int step) {
        paints.setSelectedIndex(Math.floorMod(paints.getSelectedIndex()+step, paints.getItemCount()));
    }
    public static void main(String[] args) throws Exception {
        if (args.length == 1 && args[0].equals("--self-test")) { SelfTest.run(); return; }
        UIManager.setLookAndFeel(UIManager.getSystemLookAndFeelClassName());
        SwingUtilities.invokeLater(() -> {
            try {
                RobPractice app = new RobPractice();
                app.frame.setVisible(true);
                app.view.requestFocusInWindow();
            } catch (Exception e) {
                JOptionPane.showMessageDialog(null,e.toString(),"Rob Practice",JOptionPane.ERROR_MESSAGE);
            }
        });
    }
}
