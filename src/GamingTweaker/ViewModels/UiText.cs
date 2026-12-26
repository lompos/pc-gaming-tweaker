using System.Windows.Data;

namespace GamingTweaker.ViewModels;

/// <summary>Die festen Texte des Fensters. In XAML: <c>Text="{vm:Text Close}"</c>. Beim Umschalten der Sprache ändern sie sich sofort.</summary>
public sealed class UiText : Observable
{
    public static UiText Now { get; } = new();
    private UiText() { }

    /// <summary>Ein leerer Name bedeutet für WPF: Alle Eigenschaften neu lesen.</summary>
    public void Refresh() => Raise("");

    // Liste
    public string LowersSecurity => Tr("lowers security", "senkt Sicherheit");
    public string Untested => Tr("untested", "ungetestet");
    public string Variant => Tr("Option", "Variante");
    public string OpenSetting => Tr("Open", "Öffnen");
    public string ShowReason => Tr("Show explanation", "Begründung anzeigen");
    public string OpenSource => Tr("View source", "Quelle öffnen");
    public string Recommended => Tr("Recommended", "Empfohlen");
    public string Optional => Tr("Optional", "Optional");
    public string NotRecommended => Tr("Not recommended", "Nicht empfohlen");
    public string Presets => Tr("Choose a selection", "Auswahl festlegen");
    public string SelectSection => Tr("Select this section", "Diesen Bereich auswählen");
    public string SelectAll => Tr("Select all", "Alle auswählen");
    public string Search => Tr("Search", "Suchen");
    public string StartupIntro => Tr("Ticked programs no longer start with Windows. This is saved the same way Task Manager does it. Apps from the Microsoft Store have to be turned off there.",
        "Angehakte Programme starten nicht mehr mit Windows. Gespeichert wird das wie im Task-Manager. Apps aus dem Microsoft Store schaltest du dort selbst ab.");

    // Kopfzeile und Rahmen
    public string Recheck => Tr("Check again", "Erneut prüfen");
    public string GeneralOnly => Tr("General only", "Nur allgemein");
    public string LanguageChoice => Tr("Language", "Sprache");
    public string OpenDriverPage => Tr("Open driver page", "Treiberseite öffnen");
    public string TestModeBanner => Tr("Test mode: You can see everything, but nothing on your PC will be changed.", "Testmodus: Du siehst alles, aber an deinem PC wird nichts geändert.");
    public string AboutTip => Tr("About this program and licenses", "Über das Programm und Lizenzen");
    public string Sections => Tr("Sections", "Bereiche");
    public string Undo => Tr("Undo changes", "Rückgängig machen");
    public string Checking => Tr("Checking graphics card and driver …", "Grafikkarte und Treiber werden geprüft …");

    // Fortschritt und Ergebnis
    public string Working => Tr("Working", "Läuft");
    public string KeepOpen => Tr("Please keep the program open until it is done.", "Bitte das Programm so lange offen lassen.");
    public string OpenLog => Tr("Open log", "Protokoll öffnen");
    public string RestartNow => Tr("Restart now", "Jetzt neu starten");
    public string RestartLater => Tr("Restart later", "Später neu starten");
    public string Close => Tr("Close", "Schließen");

    // Rückgängig machen
    public string UndoIntro => Tr("Restores the values that were on your PC before each tweak.", "Stellt die Werte wieder her, die vor dem jeweiligen Tweak auf deinem PC standen.");
    public string UndoEmpty => Tr("There is nothing to undo yet. Tweaks show up here once you have applied them.", "Es gibt noch nichts zurückzusetzen. Sobald du Tweaks anwendest, stehen sie hier.");
    public string Restore => Tr("Restore", "Zurücksetzen");

    // Über
    public string AboutIntro => Tr("Free and without warranty. You use this program at your own risk. It does not collect any data about you.",
        "Kostenlos und ohne Gewähr. Du benutzt das Programm auf eigene Gefahr. Es sammelt keine Daten über dich.");
    public string OpenProject => Tr("Open project page", "Projektseite öffnen");
    public string LicencesTitle => Tr("Licenses of the included components", "Lizenzen der mitgelieferten Teile");
    public string Licences => Tr("Licenses", "Lizenzen");

    // Hinweise und Tech Tool
    public string HintsTitle => Tr("Check in the BIOS and in Windows", "Im BIOS und in Windows prüfen");
    public string HintsIntro => Tr("No program can safely change these for you. Here you see what Windows reveals about them. You usually get into the BIOS by pressing Del or F2 right after turning the PC on.",
        "Das kann kein Programm sicher für dich umstellen. Hier siehst du, was Windows darüber verrät. Ins BIOS kommst du meist mit Entf oder F2 direkt nach dem Einschalten.");
    public string ToolWhat => Tr("A free, open source Windows utility by Chris Titus. The videos use it to clean up Windows. You choose there what you want to change.",
        "Ein kostenloses, offenes Windows-Werkzeug von Chris Titus. Die Videos nutzen es, um Windows aufzuräumen. Du wählst dort selbst aus, was du ändern willst.");
    public string ToolSource => Tr("The latest version is always loaded directly from the project. The tool needs an internet connection.",
        "Geladen wird immer die neueste Version direkt vom Projekt. Das Werkzeug ist englisch und braucht Internet.");
    public string ToolWarning => Tr("This program can't undo what you change there. Create a restore point in the tool yourself first.",
        "Was du dort änderst, kann dieses Programm nicht rückgängig machen. Leg im Tool vorher selbst einen Wiederherstellungspunkt an.");
    public string OpenTool => Tr("Open Tech Tool", "Tech Tool öffnen");
}

/// <summary>Bindet an einen Text aus <see cref="UiText"/>.</summary>
public sealed class TextExtension : Binding
{
    public TextExtension(string key) : base(key) => (Source, Mode) = (UiText.Now, BindingMode.OneWay);
}
