package fr.asterion.edge;

import android.app.Activity;
import android.content.Intent;
import android.content.SharedPreferences;
import android.graphics.Color;
import android.net.Uri;
import android.os.Build;
import android.os.Bundle;
import android.os.Handler;
import android.view.Gravity;
import android.view.View;
import android.view.WindowManager;
import android.webkit.WebResourceError;
import android.webkit.WebResourceRequest;
import android.webkit.WebSettings;
import android.webkit.WebView;
import android.webkit.WebViewClient;
import android.widget.Button;
import android.widget.FrameLayout;
import android.widget.LinearLayout;
import android.widget.TextView;
import java.util.regex.Matcher;
import java.util.regex.Pattern;

/** Full-screen window on the cockpit served by the Asterion Companion of the same home network. It opens nothing else. */
public final class MainActivity extends Activity {
    private static final Pattern HOST = Pattern.compile("(?:10(?:\\.\\d{1,3}){3}|192\\.168(?:\\.\\d{1,3}){2}|172\\.(?:1[6-9]|2\\d|3[01])(?:\\.\\d{1,3}){2}):\\d{4,5}");
    private static final Pattern KEY = Pattern.compile("[0-9a-f]{8}\\.[0-9a-f]{32}");
    private final Handler handler = new Handler();
    private WebView web;
    private LinearLayout panel;
    private TextView title, text;
    private Button again;
    private boolean failed;
    private final Runnable retry = new Runnable() { @Override public void run() { load(); } };

    @Override protected void onCreate(Bundle saved) {
        super.onCreate(saved);
        getWindow().addFlags(WindowManager.LayoutParams.FLAG_KEEP_SCREEN_ON);
        FrameLayout root = new FrameLayout(this);
        root.setBackgroundColor(Color.rgb(5, 13, 20));
        web = new WebView(this);
        web.setBackgroundColor(Color.rgb(5, 13, 20));
        web.setOverScrollMode(View.OVER_SCROLL_NEVER);
        web.setLongClickable(false);
        web.setHapticFeedbackEnabled(false);
        web.setOnLongClickListener(new View.OnLongClickListener() { @Override public boolean onLongClick(View v) { return true; } });
        WebSettings s = web.getSettings();
        s.setJavaScriptEnabled(true);
        s.setDomStorageEnabled(true);
        s.setAllowFileAccess(false);
        s.setAllowContentAccess(false);
        s.setTextZoom(100);
        s.setUseWideViewPort(true);
        s.setCacheMode(WebSettings.LOAD_NO_CACHE);
        s.setUserAgentString(s.getUserAgentString() + " AsterionApp/0.4 (" + (Build.MODEL == null ? "Tablette Android" : Build.MODEL.replaceAll("[^A-Za-z0-9 .-]", "")) + ")");
        web.setWebViewClient(new WebViewClient() {
            @Override @SuppressWarnings("deprecation") public boolean shouldOverrideUrlLoading(WebView v, String url) {
                String host = prefs().getString("host", "");
                return host.isEmpty() || !url.startsWith("http://" + host + "/");
            }
            @Override public void onReceivedError(WebView v, WebResourceRequest request, WebResourceError error) {
                if (request.isForMainFrame()) { failed = true; showPanel("PC introuvable", "Vérifie que le PC est allumé, qu’Asterion est lancé, et que la tablette est sur le même Wi-Fi.\nNouvel essai automatique toutes les cinq secondes."); handler.removeCallbacks(retry); handler.postDelayed(retry, 5000); }
            }
            @Override public void onPageFinished(WebView v, String url) { if (!failed) { panel.setVisibility(View.GONE); web.setVisibility(View.VISIBLE); } }
        });
        root.addView(web, new FrameLayout.LayoutParams(-1, -1));

        int pad = Math.round(28 * getResources().getDisplayMetrics().density);
        panel = new LinearLayout(this);
        panel.setOrientation(LinearLayout.VERTICAL);
        panel.setGravity(Gravity.CENTER);
        panel.setPadding(pad, pad, pad, pad);
        title = label(26, Color.WHITE);
        text = label(18, Color.rgb(169, 198, 212));
        again = new Button(this);
        again.setText("Réessayer");
        again.setOnClickListener(new View.OnClickListener() { @Override public void onClick(View v) { load(); } });
        panel.addView(title);
        panel.addView(text);
        panel.addView(again, new LinearLayout.LayoutParams(-2, -2));
        root.addView(panel, new FrameLayout.LayoutParams(-1, -1));
        setContentView(root);
        take(getIntent());
        load();
    }

    private TextView label(int size, int color) {
        TextView t = new TextView(this);
        t.setTextSize(size);
        t.setTextColor(color);
        t.setGravity(Gravity.CENTER);
        t.setPadding(0, 0, 0, Math.round(18 * getResources().getDisplayMetrics().density));
        return t;
    }

    private SharedPreferences prefs() { return getSharedPreferences("asterion", MODE_PRIVATE); }

    /** Reads the link of the page opened by the QR code. Only a home-network address and a well-formed key are kept. */
    private void take(Intent intent) {
        Uri data = intent == null ? null : intent.getData();
        String key = intent == null ? null : intent.getStringExtra("k");
        if (data == null || key == null) return;
        Matcher host = HOST.matcher(String.valueOf(data.getAuthority()));
        if (host.matches() && KEY.matcher(key).matches()) prefs().edit().putString("host", host.group()).putString("key", key).apply();
    }

    private void load() {
        handler.removeCallbacks(retry);
        String host = prefs().getString("host", ""), key = prefs().getString("key", "");
        if (host.isEmpty()) {
            web.setVisibility(View.GONE);
            again.setVisibility(View.GONE);
            showPanel("Connecte la tablette à ton PC", "1. Sur le PC, ouvre Asterion, puis « Connecter une tablette ».\n2. Scanne le QR code avec l’appareil photo de la tablette.\n3. Dans la page qui s’ouvre, touche « Ouvrir Asterion ».");
            return;
        }
        again.setVisibility(View.VISIBLE);
        failed = false;
        // A change of the fragment alone would not reload the page.
        web.loadUrl("about:blank");
        web.loadUrl("http://" + host + "/#k=" + key);
    }

    private void showPanel(String head, String body) {
        title.setText(head);
        text.setText(body);
        panel.setVisibility(View.VISIBLE);
        web.setVisibility(View.GONE);
    }

    @Override protected void onNewIntent(Intent intent) { super.onNewIntent(intent); setIntent(intent); take(intent); load(); }
    @Override protected void onDestroy() { handler.removeCallbacks(retry); web.destroy(); super.onDestroy(); }

    @Override @SuppressWarnings("deprecation") public void onWindowFocusChanged(boolean focused) {
        super.onWindowFocusChanged(focused);
        if (focused) getWindow().getDecorView().setSystemUiVisibility(View.SYSTEM_UI_FLAG_IMMERSIVE_STICKY | View.SYSTEM_UI_FLAG_FULLSCREEN | View.SYSTEM_UI_FLAG_HIDE_NAVIGATION | View.SYSTEM_UI_FLAG_LAYOUT_FULLSCREEN | View.SYSTEM_UI_FLAG_LAYOUT_HIDE_NAVIGATION | View.SYSTEM_UI_FLAG_LAYOUT_STABLE);
    }
}
