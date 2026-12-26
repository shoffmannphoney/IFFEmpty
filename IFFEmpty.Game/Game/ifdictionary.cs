using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameCore.Core;
using GameCore.Defs;

namespace GameCore;

// ID / TypeID: see IFF.Core/Core/IDTypes.cs

public partial class IFGame : BaseIFGame
{
    IFParseSyntax? PS_G_Take;
    IFParseSyntax? PS_G_Drop;

    IFParseSyntax? PS_E_Take;
    IFParseSyntax? PS_E_Drop;


    IFParseSyntax? PS_S_Take;
    IFParseSyntax? PS_S_Drop;

    public IFParseSyntax? PS_S_Test;

    // Generische IFWords


    public IFWord? Art_G_Der;
    public IFWord? Art_G_Die;
    public IFWord? Art_G_Das;
    public IFWord? Art_G_Den;
    public IFWord? Art_G_Dem;

    public IFWord? Art_G_Ein;
    public IFWord? Art_G_Eine;
    public IFWord? Art_G_Einen;
    public IFWord? Art_G_Einer;

    public IFWord? AP_G_rund;


    public IFWord? N_G_Ich;
    public IFWord? N_G_Hammer;
    public IFWord? N_G_Mir;
    public IFWord? N_G_Mich;
    public IFWord? N_G_Dich;
    public IFWord? VN_G_Ausgaenge;
    public IFWord? N_G_Boden;
    public IFWord? N_G_Bestand;


    public IFWord? VN_G_Notiz;
    public IFWord? N_G_Feuer;

    public IFWord? V_G_Pflanz;
    public IFWord? VN_G_Feuer;


    public IFWord? VN_G_Sitz;
    public IFWord? V_G_Setz;
    public IFWord? V_G_Setze;
    public IFWord? V_G_Zeig;
    public IFWord? NV_G_Paddel;
    public IFWord? NV_G_Ruder;
    public IFWord? V_G_Paddle;
    public IFWord? VN_G_Karte;
    public IFWord? VN_G_Stelle;


    public IFWord? V_G_Hilfe;
    public IFWord? V_G_Hint;
    public IFWord? V_G_Clue;
    public IFWord? V_G_Nimm;
    public IFWord? V_G_Verliere;
    public IFWord? V_G_Lasse;
    public IFWord? V_G_Lass;
    public IFWord? V_G_Untersuche;
    public IFWord? V_G_Betrachte;
    public IFWord? V_G_Schaue;
    public IFWord? V_G_Schau;
    public IFWord? V_G_Sieh;
    public IFWord? NV_G_Pflanze;
    public IFWord? V_G_L;
    public IFWord? V_G_Loc;
    public IFWord? V_G_Ort;
    public IFWord? V_G_Umschauen;
    public IFWord? V_G_Info;
    public IFWord? V_G_Ueber;
    public IFWord? V_G_Score;
    public IFWord? V_G_Warte;
    public IFWord? V_G_Z;

    public IFWord? V_G_I;
    public IFWord? V_G_X;
    public IFWord? V_G_Oeffne;
    public IFWord? V_G_Schliesse;
    public IFWord? V_G_Inv;
    public IFWord? V_G_Inventur;
    public IFWord? V_G_Inventar;
    public IFWord? V_G_Gehe;
    public IFWord? V_G_D;
    public IFWord? V_G_Folge;
    public IFWord? V_G_Geh;
    public IFWord? V_G_Schwimme;
    public IFWord? V_G_Schwimm;
    public IFWord? V_G_Nord;
    public IFWord? V_G_Sued;
    public IFWord? V_G_Nordost;
    public IFWord? V_G_Ost;
    public IFWord? V_G_Suedost;
    public IFWord? V_G_Suedwest;
    public IFWord? V_G_West;
    public IFWord? V_G_Nordwest;
    public IFWord? V_G_Oben;
    public IFWord? V_G_Rauf;
    public IFWord? VP_G_Hinauf;
    public IFWord? V_G_Hinunter;
    public IFWord? P_G_Hinein;
    public IFWord? P_G_Rein;
    public IFWord? V_G_Unten;
    public IFWord? V_G_N;
    public IFWord? V_G_Norden;
    public IFWord? V_G_NE;
    public IFWord? V_G_NO;
    public IFWord? V_G_Nordosten;
    public IFWord? V_G_S;
    public IFWord? V_G_Sueden;
    public IFWord? V_G_O;
    public IFWord? V_G_E;
    public IFWord? V_G_SO;
    public IFWord? V_G_Osten;
    public IFWord? V_G_SE;
    public IFWord? V_G_SW;
    public IFWord? V_G_Suedosten;
    public IFWord? V_G_Suedwesten;
    public IFWord? V_G_W;
    public IFWord? V_G_NW;
    public IFWord? V_G_Westen;
    public IFWord? V_G_Nordwesten;
    public IFWord? V_G_U;
    public IFWord? PV_G_Runter;
    public IFWord? AV_G_Hoch;
    public IFWord? V_G_H;
    public IFWord? V_G_R;
    public IFWord? V_G_Englisch;
    public IFWord? V_G_Deutsch;
    public IFWord? V_G_German;
    public IFWord? V_G_Aleman;
    public IFWord? V_G_Anleitung;
    public IFWord? V_G_English;
    public IFWord? V_G_Ingles;
    public IFWord? V_G_Spanisch;
    public IFWord? V_G_Spanish;
    public IFWord? V_G_Espanol; 
   public IFWord? V_G_Lege;
    public IFWord? V_G_Leg;
    public IFWord? V_G_Stecke;
    public IFWord? V_G_Steck;
    public IFWord? V_G_Stell;
    public IFWord? V_G_Test;
    public IFWord? V_G_Presse;
    public IFWord? V_G_Press;
    public IFWord? V_G_Druecke;
    public IFWord? V_G_Drueck;
    public IFWord? V_G_Beruehre;
    public IFWord? V_G_Beruehr;
    public IFWord? V_G_Ziehe;
    public IFWord? V_G_Hole;
    public IFWord? V_G_Hol;
    public IFWord? V_G_Hebe;
    public IFWord? V_G_Heb;
    public IFWord? V_G_Schiebe;
    public IFWord? V_G_Trage;
    public IFWord? V_G_Trag;
    public IFWord? V_G_Halt;
    public IFWord? V_G_Nehme;
    public IFWord? V_G_Schieb;
    public IFWord? V_G_Zieh;
    public IFWord? V_G_Halte;
    public IFWord? V_G_Bewege;
    public IFWord? V_G_Drehe;
    public IFWord? V_G_Verdrehe;
    public IFWord? V_G_Verdreh;
    public IFWord? V_G_Umwinde;
    public IFWord? V_G_Verdrille;
    public IFWord? V_G_Verzwirre;
    public IFWord? V_G_Verzwirble;
    public IFWord? V_G_Verzwirbel;
    public IFWord? V_G_Flechte;
    public IFWord? V_G_Zwirne;
    public IFWord? V_G_Rolle;
    public IFWord? V_G_Roll;
    public IFWord? V_G_Verschliess;
    public IFWord? V_G_Verschliesse;
    public IFWord? V_G_Mache;
    public IFWord? V_G_Mach;
    public IFWord? V_G_Iss;
    public IFWord? V_G_Trink;
    public IFWord? V_G_Neustart;
    public IFWord? V_G_Restart;
    public IFWord? V_G_Schließe;
    public IFWord? V_G_Optionen;
    public IFWord? V_G_Option;
    public IFWord? V_G_Lese;
    public IFWord? V_G_Lies;
    public IFWord? V_G_Klettere;
    public IFWord? V_G_Kletter;
    public IFWord? V_G_Sprich;
    public IFWord? V_G_Rede;
    public IFWord? V_G_Red;
    public IFWord? V_G_Exits;
    public IFWord? V_G_Gebe;
    public IFWord? V_G_Gib;
    public IFWord? V_G_Kuesse;
    public IFWord? V_G_Rieche;
    public IFWord? V_G_Schneide;
    public IFWord? V_G_Zerschneide;
    public IFWord? V_G_Trinke;
    public IFWord? V_G_Zeige;
    public IFWord? V_G_Speichern;
    public IFWord? NV_G_Speicher;
    public IFWord? V_G_Save;
    public IFWord? V_G_Load;
    public IFWord? NV_G_Laden;
    public IFWord? NV_G_Lade;
    public IFWord? V_G_Loese;
    public IFWord? V_G_Loes;
    public IFWord? V_G_Verknote;
    public IFWord? V_G_Knote;
    public IFWord? V_G_Schiesse;
    public IFWord? V_G_Schiess;
    public IFWord? V_G_Binde;

    public IFWord? V_G_Befestige;
    public IFWord? V_G_Attackiere;
    public IFWord? V_G_Attackier;
    public IFWord? V_G_Greife;
    public IFWord? V_G_Greif;
    public IFWord? V_G_Breche;
    public IFWord? V_G_Brich;
    public IFWord? V_G_Zerbreche;
    public IFWord? V_G_Zerbrich;
    public IFWord? V_G_Stemme;
    public IFWord? V_G_Stemm;
    public IFWord? V_G_Entzuende;
    public IFWord? V_G_Zuende;
    public IFWord? V_G_Brenne;
    public IFWord? V_G_Zuend;
    public IFWord? V_G_Brenn;
    public IFWord? V_G_Verbrenne;
    public IFWord? V_G_Verbrenn; 
    public IFWord? V_G_Leuchte;
    public IFWord? V_G_Beleuchte;
    public IFWord? V_G_Hoere;
    public IFWord? V_G_Lausche;
    public IFWord? V_G_Meditiere;
    public IFWord? V_G_Durchsuche;
    public IFWord? V_G_Suche;
    public IFWord? V_G_Wirf;
    public IFWord? V_G_Werfe;
    public IFWord? V_G_Undo;
    public IFWord? V_G_Wickle;
    public IFWord? V_G_Wickel;
    public IFWord? V_G_Umwickle;
    public IFWord? V_G_Umwickel;
    public IFWord? V_G_Tunke;
    public IFWord? V_G_Tauche;
    public IFWord? V_G_Tauch;
    public IFWord? V_G_Tunk;
    public IFWord? V_G_Rudere;
    public IFWord? V_G_Spanne;
    public IFWord? V_G_Spann;
    public IFWord? V_G_Entferne;
    public IFWord? V_G_Bedecke;
    public IFWord? V_G_Entfern;
    public IFWord? V_G_Stehe;
    public IFWord? V_G_Steh;
    public IFWord? NV_G_Rauch;
    public IFWord? V_G_Rupfe;
    public IFWord? V_G_Rupf;
    public IFWord? V_G_Rauche;
    public IFWord? V_G_Zupfe;
    public IFWord? V_G_Zupf;
    public IFWord? V_G_Streichel;
    public IFWord? V_G_Streichle;
    public IFWord? V_G_Pfluecke;
    public IFWord? V_G_Pflueck;
    public IFWord? V_G_Loesche;
    public IFWord? V_G_Loesch;

    public IFWord? V_G_Lad;
    public IFWord? V_G_Reib;
    public IFWord? V_G_Reibe;
    public IFWord? V_G_Schlaf;
    public IFWord? V_G_Schlafe;
    public IFWord? V_G_Schmier;
    public IFWord? V_G_Schmiere;
    public IFWord? V_G_Steig;
    public IFWord? V_G_Steige;
    public IFWord? V_G_Streu;
    public IFWord? V_G_Streue;

    public IFWord? V_G_Betrete;
    public IFWord? V_G_Betritt;
    public IFWord? V_G_Grabe;
    public IFWord? NV_G_Grab;
    public IFWord? V_G_Fixiere;
    public IFWord? V_G_Belle;
    public IFWord? V_G_Bell;
    public IFWord? V_G_Sei;
    public IFWord? V_G_Verlasse;
    public IFWord? V_G_Verlass;
    public IFWord? V_G_Exit;

    public IFWord? V_G_Words;
    public IFWord? V_G_Credits;
    public IFWord? V_G_Raus;
    public IFWord? V_G_Springe;
    public IFWord? V_G_Spring;
    public IFWord? V_G_Klopfe;
    public IFWord? V_G_Klopf;
    public IFWord? V_G_Benutze;
    public IFWord? V_G_Benutz;
    public IFWord? V_G_Denke;
    public IFWord? V_G_Denk;
    public IFWord? V_G_Toet;
    public IFWord? V_G_Toete;
    public IFWord? V_G_Tret;
    public IFWord? V_G_Trete;
    public IFWord? V_G_Tritt;

    public IFWord? V_G_Schlage;
    public IFWord? V_G_Schlag;
    public IFWord? V_G_Atme;
    public IFWord? V_G_Streiche;
    public IFWord? V_G_Streich;
    public IFWord? V_G_Buerste;
    public IFWord? V_G_Hacke;
    public IFWord? V_G_Hack;
    public IFWord? V_G_Saeubere;
    public IFWord? V_G_Saeuber;
    public IFWord? V_G_Wasche;
    public IFWord? V_G_Wasch;
    public IFWord? V_G_Reinige;
    public IFWord? V_G_Vergleiche;
    public IFWord? V_G_Vergleich;
    public IFWord? V_G_Zaehle;
    public IFWord? V_G_Zaehl;
    public IFWord? V_G_Fange;
    public IFWord? V_G_Fang;
    public IFWord? V_G_Reche;
    public IFWord? V_G_Harke;
    public IFWord? V_G_Fuelle;
    public IFWord? V_G_Fuell;
    public IFWord? V_G_Stopfe;
    public IFWord? V_G_Stopf;
    public IFWord? V_G_Klatsche;
    public IFWord? V_G_Klatsch;
    public IFWord? V_G_Verbeug;
    public IFWord? V_G_Verbeuge;

    public IFWord? V_G_Aktivier;
    public IFWord? V_G_Aktiviere;
    public IFWord? V_G_Deaktivier;
    public IFWord? V_G_Deaktiviere;
    public IFWord? V_G_Feuere;
    public IFWord? V_G_Kipp;
    public IFWord? V_G_Kippe;
    public IFWord? V_G_Schuett;
    public IFWord? V_G_Schuette;
    public IFWord? V_G_Leere;
    public IFWord? V_G_Entleere;
    public IFWord? V_G_Sitze;
    public IFWord? V_G_Start;
    public IFWord? V_G_Starte;
    public IFWord? V_G_Verbinde;
    public IFWord? V_G_Verteile;
    public IFWord? V_G_Verteil;
    public IFWord? V_G_Reparier;
    public IFWord? V_G_Repariere;
    public IFWord? V_G_Schalt;
    public IFWord? V_G_Schalte;
    public IFWord? V_G_Giess;
    public IFWord? V_G_Giesse;

    public IFWord? V_G_Dreh;
    public IFWord? V_G_Bedeck;
    public IFWord? V_G_Decke;
    public IFWord? V_G_Tanze;
    public IFWord? V_G_Tanz;
    public IFWord? V_G_Stampfe;
    public IFWord? V_G_Stampf;
    public IFWord? V_G_Beschmiere;
    public IFWord? V_G_Beschmier;

    public IFWord? V_G_Hebel;
    public IFWord? V_G_Heble;
    public IFWord? V_G_Beiss;
    public IFWord? V_G_Beisse;
    public IFWord? V_G_Bete;
    public IFWord? V_G_Blas;
    public IFWord? V_G_Blase;
    public IFWord? V_G_Erinner;
    public IFWord? V_G_Erinnere;
    public IFWord? V_G_Transcript;
    public IFWord? V_G_Transkript;
    public IFWord? V_G_Download;
    public IFWord? V_G_Teile;
    public IFWord? V_G_Teil;
    public IFWord? V_G_Replay;
    public IFWord? V_G_Map;
    public IFWord? V_G_Schuettle;
    public IFWord? V_G_Schuettel;
    public IFWord? V_G_Sing;
    public IFWord? V_G_Singe;
    public IFWord? V_G_Spiel;
    public IFWord? V_G_Spiele;
    public IFWord? V_G_Spiess;
    public IFWord? V_G_Spiesse;
    public IFWord? V_G_Stak;
    public IFWord? V_G_Stake;
    public IFWord? V_G_Traenk;
    public IFWord? V_G_Traenke;
    public IFWord? V_G_Yoho;
    public IFWord? V_G_Stosse;
    public IFWord? V_G_Stoss;

    public IFWord? V_G_Joho;
    public IFWord? V_G_Johoo;
    public IFWord? V_G_Yoohoo;
    public IFWord? V_G_Yoohoo2;
    public IFWord? V_G_Liege;
    public IFWord? V_G_Lieg;
    public IFWord? V_G_Wische;
    public IFWord? V_G_Wisch;

    public IFWord? P_G_Mit;
    public IFWord? P_G_Ins;
    public IFWord? P_G_Im;
    public IFWord? P_G_Bei;
    public IFWord? P_G_Neben;
    public IFWord? P_G_Hin;
    public IFWord? P_G_Aufs;
    public IFWord? P_G_Nach;
    public IFWord? P_G_Los;
    public IFWord? P_G_Zwischen;
    public IFWord? P_G_Sofort;
    public IFWord? P_G_Zu;
    public IFWord? P_G_Zum;
    public IFWord? P_G_Zur;
    public IFWord? P_G_Zusammen;
    public IFWord? P_G_Rueckwaerts;
    public IFWord? P_G_Vom;
    public IFWord? P_G_Herunter;
    public IFWord? P_G_Hinab;
    public IFWord? P_G_Herum;
    public IFWord? P_G_Ab;
    public IFWord? P_G_Durch;
    public IFWord? P_G_Durchs;
    public IFWord? P_G_Um;
    public IFWord? P_G_Heraus;
    public IFWord? P_G_Am;
    public IFWord? P_G_Ans;
    public IFWord? P_G_Fallen;
    public IFWord? P_G_Liegen;
    public IFWord? P_G_Weg;
    public IFWord? P_G_Gegen;
    public IFWord? P_G_Hier;
    public IFWord? P_G_Beiseite;


    public void Init_German_Dictionary(IF iff)
    {
        try
        {
            Art_G_Der = iff.InitIFWordGerman("der", WordType.article);
            Art_G_Die = iff.InitIFWordGerman("die", WordType.article);
            Art_G_Das = iff.InitIFWordGerman("das", WordType.article);
            Art_G_Den = iff.InitIFWordGerman("den", WordType.article);
            Art_G_Dem = iff.InitIFWordGerman("dem", WordType.article);

            Art_G_Ein = iff.InitIFWordGerman("ein", WordType.article);
            Art_G_Eine = iff.InitIFWordGerman("eine", WordType.article);
            Art_G_Einen = iff.InitIFWordGerman("einen", WordType.article);
            Art_G_Einer = iff.InitIFWordGerman("einer", WordType.article);

            iff.InitIFWordGerman( "er", WordType.pronoun, Sex.male);
            iff.InitIFWordGerman("ihn", WordType.pronoun, Sex.male);
            iff.InitIFWordGerman("ihm", WordType.pronoun, Sex.male);

            iff.InitIFWordGerman("sie", WordType.pronoun, Sex.female);
            iff.InitIFWordGerman("ihr", WordType.pronoun, Sex.female);

            iff.InitIFWordGerman("es", WordType.pronoun, Sex.neuter);

            iff.InitIFWordGerman( "ihnen", WordType.pronoun, Sex.male_pl);

            AP_G_rund = iff.InitIFWordGerman("rund", WordType.adjective);


            NV_G_Pflanze = iff.InitIFWordGerman("Pflanze", WordType.noun | WordType.verb, Sex.female, Predicted.yes);
            N_G_Ich = iff.InitIFWordGerman("ich", WordType.noun);
            N_G_Hammer = iff.InitIFWordGerman("Hammer", WordType.noun, Sex.male);
            N_G_Mir = iff.InitIFWordGerman("mir", WordType.noun, Sex.male);
            N_G_Mich = iff.InitIFWordGerman("mich", WordType.noun, Sex.male);
            N_G_Dich = iff.InitIFWordGerman("dich", WordType.noun, Sex.male);
            VN_G_Ausgaenge = iff.InitIFWordGerman("Ausgänge", WordType.noun);
            N_G_Boden = iff.InitIFWordGerman("Boden", WordType.noun);
            N_G_Bestand = iff.InitIFWordGerman("Bestand", WordType.noun);
            VN_G_Notiz = iff.InitIFWordGerman("Notiz", WordType.noun | WordType.verb, Predicted.yes);
            V_G_Pflanz = iff.InitIFWordGerman("Pflanz", WordType.verb);
            VN_G_Feuer = iff.InitIFWordGerman("Feuer", WordType.noun, Sex.neuter);
            VN_G_Sitz = iff.InitIFWordGerman("Sitz", WordType.noun | WordType.verb, Predicted.yes);
            V_G_Setz = iff.InitIFWordGerman("setz", WordType.verb);
            V_G_Setze = iff.InitIFWordGerman("setze", WordType.verb, Predicted.yes);
            V_G_Zeig = iff.InitIFWordGerman("zeig", WordType.verb);
            NV_G_Paddel = iff.InitIFWordGerman("Paddel", WordType.noun | WordType.verb);
            V_G_Paddle = iff.InitIFWordGerman("paddle", WordType.verb, Predicted.yes);
            NV_G_Ruder = iff.InitIFWordGerman("Ruder", WordType.noun | WordType.verb, Sex.neuter, Predicted.yes);
            VN_G_Karte = iff.InitIFWordGerman("Karte", WordType.noun | WordType.verb, Sex.female, Predicted.yes);


            V_G_Nimm = iff.InitIFWordGerman("nimm", WordType.verb, Predicted.yes);
            V_G_Hilfe = iff.InitIFWordGerman("hilfe", WordType.verb, Predicted.yes);
            V_G_Hint = iff.InitIFWordGerman("hint", WordType.verb);
            V_G_Clue = iff.InitIFWordGerman("clue", WordType.verb);
            V_G_Verliere = iff.InitIFWordGerman("verliere", WordType.verb, Predicted.yes);
            V_G_Lasse = iff.InitIFWordGerman("lasse", WordType.verb, Predicted.yes);
            V_G_Lass = iff.InitIFWordGerman("lass", WordType.verb);
            V_G_Betrachte = iff.InitIFWordGerman("betrachte", WordType.verb, Predicted.yes);
            V_G_Schaue = iff.InitIFWordGerman("schaue", WordType.verb, Predicted.yes);
            V_G_Schau = iff.InitIFWordGerman("schau", WordType.verb);
            V_G_Sieh = iff.InitIFWordGerman("sieh", WordType.verb, Predicted.yes);
            V_G_Untersuche = iff.InitIFWordGerman("untersuche", WordType.verb, Predicted.yes);
            V_G_L = iff.InitIFWordGerman("l", WordType.verb);
            V_G_X = iff.InitIFWordGerman("x", WordType.verb);
            V_G_Oeffne = iff.InitIFWordGerman("öffne", WordType.verb, Predicted.yes);
            V_G_Schliesse = iff.InitIFWordGerman("schließe", WordType.verb, Predicted.yes);
            V_G_Loc = iff.InitIFWordGerman("loc", WordType.verb, Predicted.yes);
            V_G_Ort = iff.InitIFWordGerman("ort", WordType.verb, Predicted.yes);
            V_G_Umschauen = iff.InitIFWordGerman("umschauen", WordType.verb, Predicted.yes);
            V_G_Info = iff.InitIFWordGerman("info", WordType.verb, Predicted.yes);
            V_G_Ueber = iff.InitIFWordGerman("über", WordType.verb, Predicted.yes);
            V_G_Score = iff.InitIFWordGerman("score", WordType.verb, Predicted.yes);
            V_G_Warte = iff.InitIFWordGerman("warte", WordType.verb, Predicted.yes);
            V_G_Z = iff.InitIFWordGerman("z", WordType.verb);
            V_G_I = iff.InitIFWordGerman("i", WordType.verb);
            V_G_Inv = iff.InitIFWordGerman("inv", WordType.verb);
            V_G_Inventur = iff.InitIFWordGerman("inventur", WordType.verb, Predicted.yes);
            V_G_Inventar = iff.InitIFWordGerman("Inventar", WordType.verb);
            V_G_Option = iff.InitIFWordGerman("option", WordType.verb);
            V_G_Optionen = iff.InitIFWordGerman("optionen", WordType.verb);
            V_G_Folge = iff.InitIFWordGerman("folge", WordType.verb, Predicted.yes);
            V_G_Gehe = iff.InitIFWordGerman("gehe", WordType.verb, Predicted.yes);
            V_G_Geh = iff.InitIFWordGerman("geh", WordType.verb);
            V_G_D = iff.InitIFWordGerman("d", WordType.verb);
            V_G_Schwimme = iff.InitIFWordGerman("schwimme", WordType.verb, Predicted.yes);
            V_G_Schwimm = iff.InitIFWordGerman("schwimm", WordType.verb);
            V_G_Nord = iff.InitIFWordGerman("nord", WordType.verb);
            V_G_N = iff.InitIFWordGerman("n", WordType.verb);
            V_G_Norden = iff.InitIFWordGerman("norden", WordType.verb, Predicted.yes);
            V_G_Sued = iff.InitIFWordGerman("süd", WordType.verb);
            V_G_S = iff.InitIFWordGerman("s", WordType.verb);
            V_G_Sueden = iff.InitIFWordGerman("süden", WordType.verb, Predicted.yes);
            V_G_Nordost = iff.InitIFWordGerman("nordost", WordType.verb);
            V_G_NO = iff.InitIFWordGerman("no", WordType.verb);
            V_G_NE = iff.InitIFWordGerman("ne", WordType.verb);
            V_G_Nordosten = iff.InitIFWordGerman("nordosten", WordType.verb, Predicted.yes);
            V_G_Ost = iff.InitIFWordGerman("ost", WordType.verb);
            V_G_O = iff.InitIFWordGerman("o", WordType.verb);
            V_G_E = iff.InitIFWordGerman("e", WordType.verb);
            V_G_Osten = iff.InitIFWordGerman("osten", WordType.verb, Predicted.yes);
            V_G_Suedost = iff.InitIFWordGerman("südost", WordType.verb);
            V_G_SO = iff.InitIFWordGerman("so", WordType.verb);
            V_G_SE = iff.InitIFWordGerman("se", WordType.verb);
            V_G_Suedosten = iff.InitIFWordGerman("südosten", WordType.verb, Predicted.yes);
            V_G_Suedwest = iff.InitIFWordGerman("südwest", WordType.verb);
            V_G_SW = iff.InitIFWordGerman("sw", WordType.verb);
            V_G_Suedwesten = iff.InitIFWordGerman("südwesten", WordType.verb, Predicted.yes);
            V_G_West = iff.InitIFWordGerman("west", WordType.verb);
            V_G_W = iff.InitIFWordGerman("w", WordType.verb);
            V_G_Westen = iff.InitIFWordGerman("westen", WordType.verb);
            V_G_Nordwest = iff.InitIFWordGerman("nordwest", WordType.verb, Predicted.yes);
            V_G_NW = iff.InitIFWordGerman("nw", WordType.verb);
            V_G_Nordwesten = iff.InitIFWordGerman("nordwesten", WordType.verb, Predicted.yes);
            V_G_Oben = iff.InitIFWordGerman("oben", WordType.verb);
            V_G_Rauf = iff.InitIFWordGerman("rauf", WordType.verb);
            VP_G_Hinauf = iff.InitIFWordGerman("hinauf", WordType.verb | WordType.prep, Predicted.yes);
            AV_G_Hoch = iff.InitIFWordGerman("hoch", WordType.verb | WordType.prep, Predicted.yes);
            V_G_H = iff.InitIFWordGerman("h", WordType.verb);
            V_G_R = iff.InitIFWordGerman("r", WordType.verb);
            V_G_Unten = iff.InitIFWordGerman("unten", WordType.verb, Predicted.yes);
            V_G_U = iff.InitIFWordGerman("u", WordType.verb);
            V_G_Hinunter = iff.InitIFWordGerman("hinunter", WordType.verb, Predicted.yes);
            PV_G_Runter = iff.InitIFWordGerman("runter", WordType.verb | WordType.prep, Predicted.yes);
            V_G_Englisch = iff.InitIFWordGerman("englisch", WordType.verb, Predicted.yes);
            V_G_English = iff.InitIFWordGerman("english", WordType.verb);
            V_G_Ingles = iff.InitIFWordGerman("ingles", WordType.verb);
            V_G_Spanisch = iff.InitIFWordGerman("spanisch", WordType.verb, Predicted.yes);
            V_G_Spanish = iff.InitIFWordGerman("spanish", WordType.verb);
            V_G_Espanol = iff.InitIFWordGerman("espanol", WordType.verb);
            V_G_Stecke = iff.InitIFWordGerman("stecke", WordType.verb, Predicted.yes);
            V_G_Steck = iff.InitIFWordGerman("steck", WordType.verb);
            V_G_Lege = iff.InitIFWordGerman("lege", WordType.verb, Predicted.yes);
            V_G_Leg = iff.InitIFWordGerman("leg", WordType.verb);
            VN_G_Stelle = iff.InitIFWordGerman("stelle", WordType.verb | WordType.noun, Predicted.yes);
            V_G_Stell = iff.InitIFWordGerman("stell", WordType.verb);
            V_G_Test = iff.InitIFWordGerman("test", WordType.verb);
            V_G_Presse = iff.InitIFWordGerman("presse", WordType.verb, Predicted.yes);
            V_G_Press = iff.InitIFWordGerman("press", WordType.verb);
            V_G_Druecke = iff.InitIFWordGerman("drücke", WordType.verb, Predicted.yes);
            V_G_Drueck = iff.InitIFWordGerman("drück", WordType.verb);
            V_G_Beruehr = iff.InitIFWordGerman("berühr", WordType.verb);
            V_G_Beruehre = iff.InitIFWordGerman("berühre", WordType.verb, Predicted.yes);
            V_G_Ziehe = iff.InitIFWordGerman("ziehe", WordType.verb, Predicted.yes);
            V_G_Hole = iff.InitIFWordGerman("hole", WordType.verb, Predicted.yes);
            V_G_Hol = iff.InitIFWordGerman("hol", WordType.verb);
            V_G_Hebe = iff.InitIFWordGerman("hebe", WordType.verb, Predicted.yes);
            V_G_Heb = iff.InitIFWordGerman("heb", WordType.verb);
            V_G_Trag = iff.InitIFWordGerman("trag", WordType.verb);
            V_G_Trage = iff.InitIFWordGerman("trage", WordType.verb, Predicted.yes);
            V_G_Schiebe = iff.InitIFWordGerman("schiebe", WordType.verb, Predicted.yes);
            V_G_Halt = iff.InitIFWordGerman("halt", WordType.verb);
            V_G_Halte = iff.InitIFWordGerman("halte", WordType.verb, Predicted.yes);
            V_G_Nehme = iff.InitIFWordGerman("nehme", WordType.verb, Predicted.yes);
            V_G_Schieb = iff.InitIFWordGerman("schieb", WordType.verb);
            V_G_Zieh = iff.InitIFWordGerman("zieh", WordType.verb);
            V_G_Bewege = iff.InitIFWordGerman("bewege", WordType.verb, Predicted.yes);
            V_G_Drehe = iff.InitIFWordGerman("drehe", WordType.verb, Predicted.yes);
            V_G_Verdrehe = iff.InitIFWordGerman("verdrehe", WordType.verb, Predicted.yes);
            V_G_Verdreh = iff.InitIFWordGerman("verdreh", WordType.verb);
            V_G_Umwinde = iff.InitIFWordGerman("umwinde", WordType.verb, Predicted.yes);
            V_G_Verdrille = iff.InitIFWordGerman("verdrille", WordType.verb, Predicted.yes);
            V_G_Verzwirre = iff.InitIFWordGerman("verzwirre", WordType.verb, Predicted.yes);
            V_G_Verzwirble = iff.InitIFWordGerman("verzwirble", WordType.verb, Predicted.yes);
            V_G_Verzwirbel = iff.InitIFWordGerman("verzwirbel", WordType.verb, Predicted.yes);
            V_G_Flechte = iff.InitIFWordGerman("flechte", WordType.verb, Predicted.yes);
            V_G_Zwirne = iff.InitIFWordGerman("zwirne", WordType.verb, Predicted.yes);
            V_G_Rolle = iff.InitIFWordGerman("rolle", WordType.verb, Predicted.yes);
            V_G_Roll = iff.InitIFWordGerman("roll", WordType.verb);
            V_G_Verschliess = iff.InitIFWordGerman("verschliess", WordType.verb);
            V_G_Verschliesse = iff.InitIFWordGerman("verschliesse", WordType.verb, Predicted.yes);
            V_G_Mache = iff.InitIFWordGerman("mache", WordType.verb, Predicted.yes);
            V_G_Mach = iff.InitIFWordGerman("mach", WordType.verb);
            V_G_Iss = iff.InitIFWordGerman("iss", WordType.verb, Predicted.yes);
            V_G_Trink = iff.InitIFWordGerman("trink", WordType.verb);
            V_G_Neustart = iff.InitIFWordGerman("neustart", WordType.verb, Predicted.yes);
            V_G_Restart = iff.InitIFWordGerman("restart", WordType.verb);
            V_G_Deutsch = iff.InitIFWordGerman("deutsch", WordType.verb);
            V_G_German = iff.InitIFWordGerman("german", WordType.verb);
            V_G_Aleman = iff.InitIFWordGerman("aleman", WordType.verb);
            V_G_Anleitung = iff.InitIFWordGerman("Anleitung", WordType.verb, Predicted.yes);
            V_G_Lese = iff.InitIFWordGerman("lese", WordType.verb, Predicted.yes);
            V_G_Lies = iff.InitIFWordGerman("lies", WordType.verb, Predicted.yes);
            V_G_Klettere = iff.InitIFWordGerman("klettere", WordType.verb, Predicted.yes);
            V_G_Kletter = iff.InitIFWordGerman("kletter", WordType.verb);
            V_G_Sprich = iff.InitIFWordGerman("sprich", WordType.verb);
            V_G_Loese = iff.InitIFWordGerman("löse", WordType.verb, Predicted.yes);
            V_G_Loes = iff.InitIFWordGerman("lös", WordType.verb);
            V_G_Verknote = iff.InitIFWordGerman("verknote", WordType.verb, Predicted.yes);
            V_G_Knote = iff.InitIFWordGerman("knote", WordType.verb, Predicted.yes);
            V_G_Binde = iff.InitIFWordGerman("binde", WordType.verb, Predicted.yes);
            V_G_Schiesse = iff.InitIFWordGerman("schieße", WordType.verb, Predicted.yes);
            V_G_Schiess = iff.InitIFWordGerman("schieß", WordType.verb);
            V_G_Rede = iff.InitIFWordGerman("rede", WordType.verb, Predicted.yes);
            V_G_Red = iff.InitIFWordGerman("red", WordType.verb);
            V_G_Exits = iff.InitIFWordGerman("exits", WordType.verb, Predicted.yes);
            V_G_Gebe = iff.InitIFWordGerman("gebe", WordType.verb, Predicted.yes);
            V_G_Gib = iff.InitIFWordGerman("gib", WordType.verb, Predicted.yes);
            V_G_Kuesse = iff.InitIFWordGerman("küsse", WordType.verb, Predicted.yes);
            V_G_Rieche = iff.InitIFWordGerman("rieche", WordType.verb, Predicted.yes);
            V_G_Schneide = iff.InitIFWordGerman("schneide", WordType.verb, Predicted.yes);
            V_G_Zerschneide = iff.InitIFWordGerman("zerschneide", WordType.verb, Predicted.yes);
            V_G_Trinke = iff.InitIFWordGerman("trinke", WordType.verb, Predicted.yes);
            V_G_Zeige = iff.InitIFWordGerman("zeige", WordType.verb, Predicted.yes);
            NV_G_Speicher = iff.InitIFWordGerman("speicher", WordType.verb | WordType.noun, Sex.male, Predicted.yes);
            V_G_Speichern = iff.InitIFWordGerman("speichern", WordType.verb);
            V_G_Save  = iff.InitIFWordGerman("save", WordType.verb, Predicted.yes);
            V_G_Load = iff.InitIFWordGerman("load", WordType.verb, Predicted.yes);
            NV_G_Laden = iff.InitIFWordGerman("laden", WordType.verb | WordType.noun, Sex.male, Predicted.yes);
            NV_G_Lade = iff.InitIFWordGerman("lade", WordType.verb | WordType.noun, Sex.female);
            V_G_Befestige = iff.InitIFWordGerman("befestige", WordType.verb, Predicted.yes);
            V_G_Attackiere = iff.InitIFWordGerman("attackiere", WordType.verb, Predicted.yes);
            V_G_Attackier = iff.InitIFWordGerman("attackier", WordType.verb);
            V_G_Greife = iff.InitIFWordGerman("greife", WordType.verb, Predicted.yes);
            V_G_Greif = iff.InitIFWordGerman("greif", WordType.verb);
            V_G_Breche = iff.InitIFWordGerman("breche", WordType.verb, Predicted.yes);
            V_G_Brich = iff.InitIFWordGerman("brich", WordType.verb);
            V_G_Zerbreche = iff.InitIFWordGerman("zerbreche", WordType.verb, Predicted.yes);
            V_G_Zerbrich = iff.InitIFWordGerman("zerbrich", WordType.verb);
            V_G_Stemme = iff.InitIFWordGerman("stemme", WordType.verb, Predicted.yes);
            V_G_Stemm = iff.InitIFWordGerman("stemm", WordType.verb);
            V_G_Entzuende = iff.InitIFWordGerman("entzünde", WordType.verb, Predicted.yes);
            V_G_Zuende = iff.InitIFWordGerman("zünde", WordType.verb, Predicted.yes);
            V_G_Brenne = iff.InitIFWordGerman("brenne", WordType.verb, Predicted.yes);
            V_G_Zuend = iff.InitIFWordGerman("zünd", WordType.verb);
            V_G_Brenn = iff.InitIFWordGerman("brenn", WordType.verb);
            V_G_Verbrenn = iff.InitIFWordGerman("verbrenn", WordType.verb);
            V_G_Verbrenne = iff.InitIFWordGerman("verbrenne", WordType.verb, Predicted.yes);
            V_G_Loesche = iff.InitIFWordGerman("lösche", WordType.verb, Predicted.yes);
            V_G_Loesch = iff.InitIFWordGerman("lösch", WordType.verb);
            V_G_Leuchte = iff.InitIFWordGerman("leuchte", WordType.verb, Predicted.yes);
            V_G_Beleuchte = iff.InitIFWordGerman("beleuchte", WordType.verb, Predicted.yes);
            V_G_Hoere = iff.InitIFWordGerman("höre", WordType.verb, Predicted.yes);
            V_G_Lausche = iff.InitIFWordGerman("lausche", WordType.verb, Predicted.yes);
            V_G_Meditiere = iff.InitIFWordGerman("meditiere", WordType.verb, Predicted.yes);
            V_G_Durchsuche = iff.InitIFWordGerman("durchsuche", WordType.verb, Predicted.yes);
            V_G_Suche = iff.InitIFWordGerman("suche", WordType.verb, Predicted.yes);
            V_G_Wirf = iff.InitIFWordGerman("wirf", WordType.verb, Predicted.yes);
            V_G_Werfe = iff.InitIFWordGerman("werfe", WordType.verb, Predicted.yes);
            V_G_Undo = iff.InitIFWordGerman("undo", WordType.verb);

            V_G_Grabe = iff.InitIFWordGerman("grabe", WordType.verb, Predicted.yes);
            NV_G_Grab = iff.InitIFWordGerman("Grab", WordType.verb | WordType.noun, Sex.neuter);
            V_G_Betrete = iff.InitIFWordGerman("betrete", WordType.verb, Predicted.yes);
            V_G_Betritt = iff.InitIFWordGerman("betritt", WordType.verb);
            V_G_Fixiere = iff.InitIFWordGerman("fixiere", WordType.verb, Predicted.yes);
            V_G_Belle = iff.InitIFWordGerman("belle", WordType.verb, Predicted.yes);
            V_G_Bell = iff.InitIFWordGerman("bell", WordType.verb);
            V_G_Sei = iff.InitIFWordGerman("sei", WordType.verb);
            V_G_Verlasse = iff.InitIFWordGerman("verlasse", WordType.verb, Predicted.yes);
            V_G_Verlass = iff.InitIFWordGerman("verlass", WordType.verb);
            V_G_Exit = iff.InitIFWordGerman("exit", WordType.verb);

            V_G_Words = iff.InitIFWordGerman("words", WordType.verb);
            V_G_Credits = iff.InitIFWordGerman("credits", WordType.verb, Predicted.yes);
            V_G_Raus = iff.InitIFWordGerman("raus", WordType.verb, Predicted.yes);
            V_G_Springe = iff.InitIFWordGerman("springe", WordType.verb, Predicted.yes);
            V_G_Spring = iff.InitIFWordGerman("spring", WordType.verb);
            V_G_Klopfe = iff.InitIFWordGerman("klopfe", WordType.verb, Predicted.yes);
            V_G_Klopf = iff.InitIFWordGerman("klopf", WordType.verb);
            V_G_Toet = iff.InitIFWordGerman("töt", WordType.verb);
            V_G_Toete = iff.InitIFWordGerman("töte", WordType.verb, Predicted.yes);
            V_G_Tret = iff.InitIFWordGerman("tret", WordType.verb);
            V_G_Trete = iff.InitIFWordGerman("trete", WordType.verb, Predicted.yes);
            V_G_Tritt = iff.InitIFWordGerman("tritt", WordType.verb);
            V_G_Benutze = iff.InitIFWordGerman("benutze", WordType.verb, Predicted.yes);
            V_G_Benutz = iff.InitIFWordGerman("benutz", WordType.verb);
            V_G_Denke = iff.InitIFWordGerman("denke", WordType.verb, Predicted.yes);
            V_G_Denk = iff.InitIFWordGerman("denk", WordType.verb);
            V_G_Schlage = iff.InitIFWordGerman("schlage", WordType.verb, Predicted.yes);
            V_G_Schlag = iff.InitIFWordGerman("schlag", WordType.verb);
            V_G_Atme = iff.InitIFWordGerman("atme", WordType.verb, Predicted.yes);
            V_G_Streiche = iff.InitIFWordGerman("streiche", WordType.verb, Predicted.yes);
            V_G_Streich = iff.InitIFWordGerman("streich", WordType.verb);
            V_G_Buerste = iff.InitIFWordGerman("bürste", WordType.verb, Predicted.yes);
            V_G_Hacke = iff.InitIFWordGerman("hacke", WordType.verb, Predicted.yes);
            V_G_Hack = iff.InitIFWordGerman("hack", WordType.verb);
            V_G_Saeubere = iff.InitIFWordGerman("säubere", WordType.verb, Predicted.yes);
            V_G_Saeuber = iff.InitIFWordGerman("säuber", WordType.verb);
            V_G_Wasche = iff.InitIFWordGerman("wasche", WordType.verb, Predicted.yes);
            V_G_Wasch = iff.InitIFWordGerman("wasch", WordType.verb);
            V_G_Reinige = iff.InitIFWordGerman("reinige", WordType.verb, Predicted.yes);
            V_G_Vergleiche = iff.InitIFWordGerman("vergleiche", WordType.verb, Predicted.yes);
            V_G_Vergleich = iff.InitIFWordGerman("vergleich", WordType.verb);
            V_G_Zaehle = iff.InitIFWordGerman("zähle", WordType.verb, Predicted.yes);
            V_G_Zaehl = iff.InitIFWordGerman("zähl", WordType.verb);
            V_G_Fange = iff.InitIFWordGerman("fange", WordType.verb, Predicted.yes);
            V_G_Fang = iff.InitIFWordGerman("fang", WordType.verb);
            V_G_Reche = iff.InitIFWordGerman("reche", WordType.verb, Predicted.yes);
            V_G_Harke = iff.InitIFWordGerman("harke", WordType.verb, Predicted.yes);
            V_G_Fuelle = iff.InitIFWordGerman("fülle", WordType.verb, Predicted.yes);
            V_G_Fuell = iff.InitIFWordGerman("füll", WordType.verb);
            V_G_Klatsch = iff.InitIFWordGerman("klatsch", WordType.verb);
            V_G_Klatsche = iff.InitIFWordGerman("klatsche", WordType.verb, Predicted.yes);
            V_G_Stopf = iff.InitIFWordGerman("stopf", WordType.verb);
            V_G_Stopfe = iff.InitIFWordGerman("stopfe", WordType.verb, Predicted.yes);
            V_G_Verbeug = iff.InitIFWordGerman("verbeug", WordType.verb);
            V_G_Verbeuge = iff.InitIFWordGerman("verbeuge", WordType.verb, Predicted.yes);

            V_G_Aktivier = iff.InitIFWordGerman("aktivier", WordType.verb);
            V_G_Aktiviere = iff.InitIFWordGerman("aktiviere", WordType.verb, Predicted.yes);
            V_G_Deaktivier = iff.InitIFWordGerman("deaktivier", WordType.verb);
            V_G_Deaktiviere = iff.InitIFWordGerman("deaktiviere", WordType.verb, Predicted.yes);
            V_G_Feuere = iff.InitIFWordGerman("feuere", WordType.verb, Predicted.yes);
            V_G_Kipp = iff.InitIFWordGerman("kipp", WordType.verb);
            V_G_Kippe = iff.InitIFWordGerman("kippe", WordType.verb, Predicted.yes);
            V_G_Schuett = iff.InitIFWordGerman("schütt", WordType.verb);
            V_G_Schuette = iff.InitIFWordGerman("schütte", WordType.verb, Predicted.yes);
            V_G_Leere = iff.InitIFWordGerman("leere", WordType.verb, Predicted.yes);
            V_G_Entleere = iff.InitIFWordGerman("entleere", WordType.verb, Predicted.yes);
            V_G_Giess = iff.InitIFWordGerman("gieß", WordType.verb);
            V_G_Giesse = iff.InitIFWordGerman("gieße", WordType.verb, Predicted.yes);
            V_G_Sitze = iff.InitIFWordGerman("sitze", WordType.verb, Predicted.yes);
            V_G_Start = iff.InitIFWordGerman("start", WordType.verb);
            V_G_Starte = iff.InitIFWordGerman("starte", WordType.verb, Predicted.yes);
            V_G_Verbinde = iff.InitIFWordGerman("verbinde", WordType.verb);
            V_G_Verteile = iff.InitIFWordGerman("verteile", WordType.verb, Predicted.yes);
            V_G_Verteil = iff.InitIFWordGerman("verteil", WordType.verb);

            V_G_Repariere = iff.InitIFWordGerman("repariere", WordType.verb, Predicted.yes);
            V_G_Reparier= iff.InitIFWordGerman("reparier", WordType.verb);
            V_G_Schalt = iff.InitIFWordGerman("schalt", WordType.verb);
            V_G_Schalte = iff.InitIFWordGerman("schalte", WordType.verb, Predicted.yes);

            V_G_Wickle = iff.InitIFWordGerman("wickle", WordType.verb, Predicted.yes);
            V_G_Wickel = iff.InitIFWordGerman("wickel", WordType.verb);
            V_G_Umwickle = iff.InitIFWordGerman("umwickle", WordType.verb, Predicted.yes);
            V_G_Umwickel = iff.InitIFWordGerman("umwickel", WordType.verb);
            V_G_Tunke = iff.InitIFWordGerman("tunke", WordType.verb, Predicted.yes);
            V_G_Tauche = iff.InitIFWordGerman("tauche", WordType.verb, Predicted.yes);
            V_G_Tauch = iff.InitIFWordGerman("tauch", WordType.verb);
            V_G_Tunk = iff.InitIFWordGerman("tunk", WordType.verb);
            V_G_Rudere = iff.InitIFWordGerman("rudere", WordType.verb, Predicted.yes);
            V_G_Spanne = iff.InitIFWordGerman("spanne", WordType.verb, Predicted.yes);
            V_G_Spann = iff.InitIFWordGerman("spann", WordType.verb);
            V_G_Entferne = iff.InitIFWordGerman("entferne", WordType.verb, Predicted.yes);
            V_G_Bedecke = iff.InitIFWordGerman("bedecke", WordType.verb, Predicted.yes);
            V_G_Entfern = iff.InitIFWordGerman("entfern", WordType.verb);
            V_G_Lad = iff.InitIFWordGerman("lad", WordType.verb);
            V_G_Reib = iff.InitIFWordGerman("reib", WordType.verb);
            V_G_Reibe = iff.InitIFWordGerman("reibe", WordType.verb, Predicted.yes);
            V_G_Schlaf = iff.InitIFWordGerman("schlaf", WordType.verb);
            V_G_Schlafe = iff.InitIFWordGerman("schlafe", WordType.verb, Predicted.yes);
            V_G_Schmier = iff.InitIFWordGerman("schmier", WordType.verb);
            V_G_Schmiere = iff.InitIFWordGerman("schmiere", WordType.verb, Predicted.yes);
            V_G_Steig = iff.InitIFWordGerman("steig", WordType.verb);
            V_G_Steige = iff.InitIFWordGerman("steige", WordType.verb, Predicted.yes);
            V_G_Streu = iff.InitIFWordGerman("streu", WordType.verb);
            V_G_Streue = iff.InitIFWordGerman("streue", WordType.verb, Predicted.yes);
            V_G_Steh = iff.InitIFWordGerman("steh", WordType.verb);
            V_G_Stehe = iff.InitIFWordGerman("stehe", WordType.verb, Predicted.yes);
            V_G_Rauche = iff.InitIFWordGerman("rauche", WordType.verb, Predicted.yes);
            V_G_Pfluecke = iff.InitIFWordGerman("pflücke", WordType.verb, Predicted.yes);
            V_G_Pflueck = iff.InitIFWordGerman("pflück", WordType.verb);
            V_G_Rupfe = iff.InitIFWordGerman("rupfe", WordType.verb, Predicted.yes);
            V_G_Rupf = iff.InitIFWordGerman("rupf", WordType.verb);
            V_G_Zupfe = iff.InitIFWordGerman("zupfe", WordType.verb, Predicted.yes);
            V_G_Zupf = iff.InitIFWordGerman("zupf", WordType.verb);
            NV_G_Rauch = iff.InitIFWordGerman("Rauch", WordType.verb);
            V_G_Streichle = iff.InitIFWordGerman("streichle", WordType.verb, Predicted.yes);
            V_G_Streichel = iff.InitIFWordGerman("streichel", WordType.verb);

            V_G_Dreh = iff.InitIFWordGerman("dreh", WordType.verb);
            V_G_Bedeck = iff.InitIFWordGerman("bedeck", WordType.verb);
            V_G_Decke = iff.InitIFWordGerman("decke", WordType.verb, Predicted.yes);
            V_G_Tanze = iff.InitIFWordGerman("tanze", WordType.verb, Predicted.yes);
            V_G_Tanz = iff.InitIFWordGerman("tanz", WordType.verb);
            V_G_Stampfe = iff.InitIFWordGerman("stampfe", WordType.verb, Predicted.yes);
            V_G_Stampf = iff.InitIFWordGerman("stampf", WordType.verb);
            V_G_Beschmiere = iff.InitIFWordGerman("beschmiere", WordType.verb, Predicted.yes);
            V_G_Beschmier = iff.InitIFWordGerman("beschmier", WordType.verb);

            V_G_Hebel = iff.InitIFWordGerman("hebel", WordType.verb);
            V_G_Heble = iff.InitIFWordGerman("heble", WordType.verb, Predicted.yes);
            V_G_Beiss = iff.InitIFWordGerman("beiss", WordType.verb);
            V_G_Beisse = iff.InitIFWordGerman("beisse", WordType.verb, Predicted.yes);
            V_G_Bete = iff.InitIFWordGerman("bete", WordType.verb, Predicted.yes);
            V_G_Blas = iff.InitIFWordGerman("blas", WordType.verb);
            V_G_Blase = iff.InitIFWordGerman("blase", WordType.verb, Predicted.yes);
            V_G_Erinner = iff.InitIFWordGerman("erinner", WordType.verb);
            V_G_Erinnere = iff.InitIFWordGerman("erinnere", WordType.verb, Predicted.yes);
            V_G_Transcript = iff.InitIFWordGerman("transcript", WordType.verb);
            V_G_Transkript = iff.InitIFWordGerman("transkript", WordType.verb, Predicted.yes);
            V_G_Download = iff.InitIFWordGerman("download", WordType.verb, Predicted.yes);
            V_G_Teile = iff.InitIFWordGerman("teile", WordType.verb, Predicted.yes);
            V_G_Teil = iff.InitIFWordGerman("teil", WordType.verb);
            V_G_Replay = iff.InitIFWordGerman("replay", WordType.verb, Predicted.yes);
            V_G_Map = iff.InitIFWordGerman("map", WordType.verb, Predicted.yes);
            V_G_Schuettle = iff.InitIFWordGerman("schüttle", WordType.verb, Predicted.yes);
            V_G_Schuettel = iff.InitIFWordGerman("schüttel", WordType.verb);
            V_G_Sing = iff.InitIFWordGerman("sing", WordType.verb);
            V_G_Singe = iff.InitIFWordGerman("singe", WordType.verb, Predicted.yes);
            V_G_Spiel = iff.InitIFWordGerman("spiel", WordType.verb);
            V_G_Spiele = iff.InitIFWordGerman("spiele", WordType.verb, Predicted.yes);
            V_G_Spiess = iff.InitIFWordGerman("spieß", WordType.verb);
            V_G_Spiesse = iff.InitIFWordGerman("spieße", WordType.verb, Predicted.yes);
            V_G_Stak = iff.InitIFWordGerman("stak", WordType.verb);
            V_G_Stosse = iff.InitIFWordGerman("stoße", WordType.verb, Predicted.yes);
            V_G_Stoss = iff.InitIFWordGerman("stoß", WordType.verb);
            V_G_Stake = iff.InitIFWordGerman("stake", WordType.verb, Predicted.yes);
            V_G_Traenk = iff.InitIFWordGerman("tränk", WordType.verb);
            V_G_Traenke = iff.InitIFWordGerman("tränke", WordType.verb, Predicted.yes);
            V_G_Yoho = iff.InitIFWordGerman("Yoho", WordType.verb, Predicted.yes);
            V_G_Joho = iff.InitIFWordGerman("Joho", WordType.verb);
            V_G_Johoo = iff.InitIFWordGerman("Johoo", WordType.verb);
            V_G_Yoohoo = iff.InitIFWordGerman("Yoohoo", WordType.verb);
            V_G_Yoohoo2 = iff.InitIFWordGerman("Yoo-hoo", WordType.verb);

            V_G_Liege = iff.InitIFWordGerman("liege", WordType.verb, Predicted.yes);
            V_G_Lieg = iff.InitIFWordGerman("lieg", WordType.verb);
            V_G_Wische = iff.InitIFWordGerman("wische", WordType.verb, Predicted.yes);
            V_G_Wisch = iff.InitIFWordGerman("wisch", WordType.verb);

            P_G_Mit = iff.InitIFWordGerman("mit", WordType.prep);
            P_G_Nach = iff.InitIFWordGerman("nach", WordType.prep);
            P_G_In = iff.InitIFWordGerman("in", WordType.prep | WordType.locator);
            P_G_Ins = iff.InitIFWordGerman("ins", WordType.prep | WordType.locator);
            P_G_Im = iff.InitIFWordGerman("im", WordType.prep | WordType.locator);
            P_G_An = iff.InitIFWordGerman("an", WordType.prep | WordType.locator);
            P_G_Am = iff.InitIFWordGerman("am", WordType.prep | WordType.locator);
            P_G_Ans = iff.InitIFWordGerman("ans", WordType.prep | WordType.locator);
            P_G_Auf = iff.InitIFWordGerman("auf", WordType.prep | WordType.locator);
            P_G_Aufs = iff.InitIFWordGerman("aufs", WordType.prep | WordType.locator);
            P_G_Hinter = iff.InitIFWordGerman("hinter", WordType.prep | WordType.locator);
            P_G_Neben = iff.InitIFWordGerman("neben", WordType.prep );
            P_G_Hin = iff.InitIFWordGerman("hin", WordType.prep | WordType.locator);
            P_G_Unter = iff.InitIFWordGerman("unter", WordType.prep | WordType.locator);
            P_G_Bei = iff.InitIFWordGerman("bei", WordType.prep | WordType.locator);
            P_G_Aus = iff.InitIFWordGerman("aus", WordType.prep | WordType.locator);
            P_G_Von = iff.InitIFWordGerman("von", WordType.prep | WordType.locator);
            P_G_Los = iff.InitIFWordGerman("los", WordType.prep );
            P_G_Zwischen = iff.InitIFWordGerman("zwischen", WordType.prep );
            P_G_Sofort = iff.InitIFWordGerman("sofort", WordType.prep);
            P_G_Zu = iff.InitIFWordGerman("zu", WordType.prep);
            P_G_Zum = iff.InitIFWordGerman("zum", WordType.prep);
            P_G_Zur = iff.InitIFWordGerman("zur", WordType.prep);
            P_G_Zusammen = iff.InitIFWordGerman("zusammen", WordType.prep);
            P_G_Rueckwaerts = iff.InitIFWordGerman("rückwärts", WordType.prep);
            P_G_Vom = iff.InitIFWordGerman("vom", WordType.prep | WordType.locator);
            P_G_Ab = iff.InitIFWordGerman("ab", WordType.prep);
            P_G_Herunter = iff.InitIFWordGerman("herunter", WordType.prep);
            P_G_Hinab = iff.InitIFWordGerman("hinab", WordType.prep);
            P_G_Herum = iff.InitIFWordGerman("herum", WordType.prep);
            P_G_Heraus = iff.InitIFWordGerman("heraus", WordType.prep);
            P_G_Hinein = iff.InitIFWordGerman("hinein", WordType.prep);
            P_G_Rein = iff.InitIFWordGerman("rein", WordType.prep);
            P_G_Durch = iff.InitIFWordGerman("durch", WordType.prep);
            P_G_Durchs = iff.InitIFWordGerman("durchs", WordType.prep);
            P_G_Um = iff.InitIFWordGerman("um", WordType.prep);
            P_G_Fallen = iff.InitIFWordGerman("fallen", WordType.prep);
            P_G_Liegen = iff.InitIFWordGerman("liegen", WordType.prep);
            P_G_Weg = iff.InitIFWordGerman("weg", WordType.prep);
            P_G_Gegen = iff.InitIFWordGerman("gegen", WordType.prep);
            P_G_Hier = iff.InitIFWordGerman("hier", WordType.prep);
            P_G_Beiseite = iff.InitIFWordGerman("beiseite", WordType.prep);
        }
        catch ( Exception ex)
        {
            GameCore.Core.GlobalSpecs.AddLog("Init_German_Dictionary: " + ex.Message, GameCore.Defs.ProtMode.Crisp);

        }
    }

    public IFOrder? O_Take;
    public IFOrder? O_Take_With;
    public IFOrder? O_Hold_Out;
    public IFOrder? O_Move_With;
    public IFOrder? O_Pull_With;
    public IFOrder? O_Pull_Out;
    public IFOrder? O_Pull_Out_Of;
    public IFOrder? O_Lift_With;
    public IFOrder? O_Lift;
    public IFOrder? O_Pry;
    public IFOrder? O_Pry_With;

    public IFOrder? O_Drop;
    public IFOrder? O_Help;
    public IFOrder? O_Examine;
    public IFOrder? O_Examine_Item_Ground;
    public IFOrder? O_Examine_Item_Inv;
    public IFOrder? O_Examine_Item_Under;
    public IFOrder? O_Examine_Item_On;
    public IFOrder? O_Examine_Item_In;
    public IFOrder? O_Examine_Item_Behind;
    public IFOrder? O_Examine_Item_At;
    public IFOrder? O_Examine_Under;
    public IFOrder? O_Examine_On;
    public IFOrder? O_Examine_In;
    public IFOrder? O_Examine_Behind;
    public IFOrder? O_Examine_At;
    public IFOrder? O_Examine_Through;
    public IFOrder? O_Plant_In;
    public IFOrder? O_Pick;
    public IFOrder? O_Unwind;
    public IFOrder? O_Disable;
    public IFOrder? O_Stretch_Over;
    public IFOrder? O_Seal_With;
    public IFOrder? O_Pull_To;
    public IFOrder? O_Loc;
    public IFOrder? O_Inv;
    public IFOrder? O_South;
    public IFOrder? O_North;
    public IFOrder? O_Northeast;
    public IFOrder? O_East;
    public IFOrder? O_Southeast;
    public IFOrder? O_Southwest;
    public IFOrder? O_West;
    public IFOrder? O_Northwest;
    public IFOrder? O_Up;
    public IFOrder? O_Down;
    public IFOrder? O_Go;
    public IFOrder? O_Swim;
    public IFOrder? O_Swim_Solo;
    public IFOrder? O_Follow;
    public IFOrder? O_Go_To;
    public IFOrder? O_Go_Through;
    public IFOrder? O_Go_Behind;
    public IFOrder? O_Kick;
    public IFOrder? O_Kill;
    public IFOrder? O_Kill_With;
    public IFOrder? O_German;
    public IFOrder? O_English;
    public IFOrder? O_Spanish;
    public IFOrder? O_Open;
    public IFOrder? O_Touch;
    public IFOrder? O_Touch_With;
    public IFOrder? O_Open_With;
    public IFOrder? O_Close;
    public IFOrder? O_Put_In;
    public IFOrder? O_Put_On;
    public IFOrder? O_Put_At;
    public IFOrder? O_Put_Behind;
    public IFOrder? O_Put_Beside;
    public IFOrder? O_Put_Under;
    public IFOrder? O_Test;
    public IFOrder? O_Press;
    public IFOrder? O_Push;
    public IFOrder? O_Push_Up;
    public IFOrder? O_Pull;
    public IFOrder? O_Dress;
    public IFOrder? O_Take_MC;
    public IFOrder? O_Drop_MC;
    public IFOrder? O_Turn_To_Number;
    public IFOrder? O_Take_Off;
    public IFOrder? O_Take_From;
    public IFOrder? O_Take_Out;
    public IFOrder? O_Take_Under;
    public IFOrder? O_Take_Behind;
    public IFOrder? O_Take_Ground;
    public IFOrder? O_Eat;
    public IFOrder? O_Drink;
    public IFOrder? O_Restart;
    public IFOrder? O_Restart_NoAsk;
    public IFOrder? O_Restart_NoAskGerman;
    public IFOrder? O_Restart_NoAskEnglish;
    public IFOrder? O_Restart_NoAskSpanish;
    public IFOrder? O_Unlock_With;
    public IFOrder? O_Lock_With;
    public IFOrder? O_Lock_With2;
    public IFOrder? O_Options;
    public IFOrder? O_Info;
    public IFOrder? O_Score;
    public IFOrder? O_Wait;
    public IFOrder? O_Push_To;
    public IFOrder? O_Push_With;
    public IFOrder? O_Hit_With;
    public IFOrder? O_Push_Aside;
    public IFOrder? O_Read;
    public IFOrder? O_Read_With;
    public IFOrder? O_Climb;
    public IFOrder? O_Climb_In;
    public IFOrder? O_Climb_At;
    public IFOrder? O_Climb_On;
    public IFOrder? O_Climb_Up;
    public IFOrder? O_Climb_Up_To;
    public IFOrder? O_Climb_Out;
    public IFOrder? O_Climb_Down;
    public IFOrder? O_Climb_Down_From;
    public IFOrder? O_Climb_Through;
    public IFOrder? O_Talk;
    public IFOrder? O_Untie;
    public IFOrder? O_Untie_From;
    public IFOrder? O_Tie;
    public IFOrder? O_Tie_With;
    public IFOrder? O_Shoot_With_At;
    public IFOrder? O_Shoot_With;
    public IFOrder? O_Shoot_At;

    public IFOrder? O_Cut;
    public IFOrder? O_Cut_With;
    public IFOrder? O_Drink_From;
    public IFOrder? O_Exits;
    public IFOrder? O_Give_To;
    public IFOrder? O_Give;
    public IFOrder? O_Show_To;
    public IFOrder? O_Show;
    public IFOrder? O_Kiss;
    public IFOrder? O_Lock;
    public IFOrder? O_Unlock;
    public IFOrder? O_Move;
    public IFOrder? O_Smell;
    public IFOrder? O_Load;
    public IFOrder? O_Save;
    public IFOrder? O_Manual;
    public IFOrder? O_Attach_To;
    public IFOrder? O_Attach_To_With;
    public IFOrder? O_Attach_With_To;
    public IFOrder? O_Break;
    public IFOrder? O_Break_With;
    public IFOrder? O_Light_With;
    public IFOrder? O_Extinguish_With;
    public IFOrder? O_Extinguish;
    public IFOrder? O_Light;
    public IFOrder? O_Shine_At;
    public IFOrder? O_Shine_At2;
    public IFOrder? O_Shine;
    public IFOrder? O_Illuminate_With;
    public IFOrder? O_Listen_To;
    public IFOrder? O_Search;
    public IFOrder? O_Throw_At;
    public IFOrder? O_Throw;
    public IFOrder? O_Search_With;
    public IFOrder? O_Meditate_Solo;
    public IFOrder? O_Undo;
    public IFOrder? O_Dig;
    public IFOrder? O_Dig_Solo;
    public IFOrder? O_Dig_With;
    public IFOrder? O_Enter;
    public IFOrder? O_Enter_Solo;
    public IFOrder? O_Fixate;
    public IFOrder? O_Fixate_With;
    // public IFOrder? O_Attach;
    public IFOrder? O_Bark;
    public IFOrder? O_Bark_At;
    public IFOrder? O_Be;
    public IFOrder? O_Leave_Solo;
    public IFOrder? O_Leave;
    public IFOrder? O_Listen;

    public IFOrder? O_Words;
    public IFOrder? O_Credits;
    public IFOrder? O_Get_Out_Solo;
    public IFOrder? O_Jump_Solo;
    public IFOrder? O_Jump;
    public IFOrder? O_Jump_In;
    public IFOrder? O_Jump_With;
    public IFOrder? O_Jump_On;
    public IFOrder? O_Jump_Out;
    public IFOrder? O_Jump_At;
    public IFOrder? O_Jump_Through;
    public IFOrder? O_Knock;
    public IFOrder? O_Knock_On;
    public IFOrder? O_Knock_At;
    public IFOrder? O_Use;
    public IFOrder? O_UseW;
    public IFOrder? O_Think;

    public IFOrder? O_Beat;
    public IFOrder? O_Beat_With;
    public IFOrder? O_Breath_Solo;
    public IFOrder? O_Brush;
    public IFOrder? O_Brush_With;
    public IFOrder? O_Chop;
    public IFOrder? O_Chop_With;
    public IFOrder? O_Clean;
    public IFOrder? O_Clean_With;
    public IFOrder? O_Compare;
    public IFOrder? O_Compare_With;
    public IFOrder? O_Count;
    public IFOrder? O_Count_Ground;
    public IFOrder? O_Count_Inv;
    public IFOrder? O_Count_Under;
    public IFOrder? O_Count_On;
    public IFOrder? O_Count_In;
    public IFOrder? O_Count_Behind;
    public IFOrder? O_Count_At;
    public IFOrder? O_Catch;
    public IFOrder? O_Catch_With;
    public IFOrder? O_Rake;
    public IFOrder? O_Rake_With;
    public IFOrder? O_Fill_With;
    public IFOrder? O_Fill_In;
    public IFOrder? O_Fill;
    public IFOrder? O_Note_Loc;
    public IFOrder? O_Note_Item;
    public IFOrder? O_Note_Me;

    public IFOrder? O_Activate;
    public IFOrder? O_Deactivate;
    public IFOrder? O_Connect_With;
    public IFOrder? O_Fire;
    public IFOrder? O_Pour;
    public IFOrder? O_Pour_In;
    public IFOrder? O_Pour_Solo;
    public IFOrder? O_Empty_At;
    public IFOrder? O_Empty;
    public IFOrder? O_Empty_In;
    public IFOrder? O_Empty_Solo;
    public IFOrder? O_Tip_Solo;

    public IFOrder? O_Sit;
    public IFOrder? O_Sit2;
    public IFOrder? O_Sit3;
    public IFOrder? O_Spread_On;
    public IFOrder? O_Spread;
    public IFOrder? O_Start;
    public IFOrder? O_Tip_At;
    public IFOrder? O_Tip_In;
    public IFOrder? O_Repair;
    public IFOrder? O_Repair_With;
    public IFOrder? O_Switch_On;
    public IFOrder? O_Switch_Off;
    public IFOrder? O_Stop;
    public IFOrder? O_Paddle;
    public IFOrder? O_Unmoor;
    public IFOrder? O_Unmoor_Solo;
    public IFOrder? O_Paddle_To;
    public IFOrder? O_Paddle_Solo;
    public IFOrder? O_Stretch;

    public IFOrder? O_Wrap_Around;
    public IFOrder? O_Wrap_Around2;
    public IFOrder? O_Wrap;
    public IFOrder? O_Wrap_In;
    public IFOrder? O_Turn;
    public IFOrder? O_Turn_On;
    public IFOrder? O_Twist;
    public IFOrder? O_Remove_From;
    public IFOrder? O_Remove;
    public IFOrder? O_Pull_From;
    public IFOrder? O_Pull_Off;
    public IFOrder? O_Dive;
    public IFOrder? O_Dive_Solo;
    public IFOrder? O_Dip_In;
    public IFOrder? O_Cover_With;
    public IFOrder? O_Turn_Solo;
    public IFOrder? O_Stomp_Solo;
    public IFOrder? O_Grease_With;
    public IFOrder? O_Dance_With;
    public IFOrder? O_Dance_Solo;
    public IFOrder? O_Plug_With;
    public IFOrder? O_Plug_In;
    public IFOrder? O_Bow;
    public IFOrder? O_Bow2;
    public IFOrder? O_Clap;
    public IFOrder? O_Clap_In;
    public IFOrder? O_Sit_On;
    public IFOrder? O_Lie_On;
    public IFOrder? O_Stuff_In;

    public IFOrder? O_Get_Out;
    public IFOrder? O_Grease_At;
    public IFOrder? O_Charge_With;
    public IFOrder? O_Charge;
    public IFOrder? O_Rub_At;
    public IFOrder? O_Rub_With;
    public IFOrder? O_Scatter_At;
    public IFOrder? O_Sleep;
    public IFOrder? O_Sleep_Solo;
    public IFOrder? O_Surface;
    public IFOrder? O_Stand_Up;
    public IFOrder? O_Smoke;
    public IFOrder? O_Stroke;
    public IFOrder? O_Pluck;

    public IFOrder? O_Shake;
    public IFOrder? O_Wipe_Off;
    public IFOrder? O_Sprinkle;
    public IFOrder? O_Lever_With;
    public IFOrder? O_Lever;
    public IFOrder? O_Bite;
    public IFOrder? O_Dig_Up;
    public IFOrder? O_Blow;
    public IFOrder? O_Play;
    public IFOrder? O_Push_Under;
    public IFOrder? O_Spear;
    public IFOrder? O_Spear_With;
    public IFOrder? O_Pole;
    public IFOrder? O_Pole2;
    public IFOrder? O_Soak;
    public IFOrder? O_Soak_With;
    public IFOrder? O_Yoho;
    public IFOrder? O_Sing;
    public IFOrder? O_Pray;
    public IFOrder? O_Remember;
    public IFOrder? O_Transcript;
    public IFOrder? O_Share_Transcript;
    public IFOrder? O_Map;
    public IFOrder? O_Attack;
    public IFOrder? O_Attack_With;


    public IFOrder? O_Nothing;

    public void Init_Orders(IF iff )
    {
        O_Nothing = new(DoNothing);
        O_Take = new(DoTake);
        O_Take_With = new(DoTakeWith);
        O_Pull_With = new(DoPullWith);
        O_Lift_With = new(DoLiftWith);
        O_Lift = new(DoLift);
        O_Pry = new(DoPry);
        O_Pry_With = new(DoPryWith);
        O_Move_With = new(DoMoveWith);
        O_Hold_Out = new(DoHoldOut);
        O_Take_MC = IFOrder.CreateIFOrderSys(DoTakeMC);
        O_Drop_MC = IFOrder.CreateIFOrderSys(DoDropMC);
        O_Drop = new(DoDrop);
        O_Help = new(DoHelp);
        O_Examine = new(DoExamine);
        O_Examine_Item_Ground = new(DoExamineItemGround);
        O_Examine_Item_Inv = new(DoExamineItemInv);
        O_Examine_Item_Under = new(DoExamineItemUnder);
        O_Examine_Item_On = new(DoExamineItemOn);
        O_Examine_Item_In = new(DoExamineItemIn);
        O_Examine_Item_Behind = new(DoExamineItemBehind);
        O_Examine_Item_At = new(DoExamineItemAt);
        O_Examine_Under = new(DoExamineUnder);
        O_Examine_On = new(DoExamineOn);
        O_Examine_In = new(DoExamineIn);
        O_Examine_Behind = new(DoExamineBehind);
        O_Examine_At = new(DoExamineAt);
        O_Examine_Through = new(DoExamineThrough);
        O_Loc = new (DoLocation);
        O_Inv = new(DoInventory);
        O_North = new(DoNorth);
        O_Northeast = new(DoNortheast);
        O_East = new(DoEast);
        O_Southeast = new(DoSoutheast);
        O_South = new(DoSouth);
        O_Southwest= new(DoSouthwest);
        O_West = new(DoWest);
        O_Northwest = new(DoNorthwest);
        O_Up = new(DoUp);
        O_Down = new(DoDown );
        O_Go = new(DoGo );
        O_Go_To = new(DoGoTo);
        O_Swim_Solo= new(DoSwimSolo);
        O_Swim = new(DoSwim);
        O_Follow = new(DoFollow);
        O_Go_Through = new(DoGoThrough);
        O_Go_Behind = new(DoGoBehind);
        O_Kick = new(DoKick);
        O_Kill = new(DoKill);
        O_Kill_With = new(DoKillWith);
        O_German = new(DoGerman);
        O_English = new(DoEnglish);
        O_Spanish= new(DoSpanish);
        O_Open = new(DoOpen);
        O_Open_With = new(DoOpenWith);
        O_Close = new(DoClose);
        O_Put_In = new(DoPutIn);
        O_Put_On = new(DoPutOn);
        O_Put_At = new(DoPutAt);
        O_Put_Behind = new(DoPutBehind);
        O_Put_Beside = new(DoPutBeside);
        O_Put_Under = new(DoPutUnder);
        O_Test = IFOrder.CreateIFOrderSys(DoTest);
        O_Push = new(DoPush);
        O_Push_Up = new(DoPushUp);
        O_Press = new(DoPress);
        O_Touch = new(DoTouch);
        O_Touch_With = new(DoTouchWith);
        O_Pull = new(DoPull);
        O_Pick = new(DoPick);
        O_Unwind = new(DoUnwind);
        O_Disable = new(DoDisable);
        O_Stretch_Over = new(DoStretchOver);
        O_Seal_With = new(DoSealWith);
        O_Pull_To = new(DoPullTo);
        O_Pull_Out = new (DoPullOut);
        O_Pull_Out_Of = new(DoPullOutOf);
        O_Dress = new(DoDress);
        O_Undress = new(DoUndress );
        O_Item_MC = IFOrder.CreateIFOrderSys(DoItemMC);
        O_Item_MC_Ground = IFOrder.CreateIFOrderSys(DoItemMCGround);
        O_Item_MC_Inv = IFOrder.CreateIFOrderSys(DoItemMCInv);
        O_Item_MC_Under = IFOrder.CreateIFOrderSys(DoItemMCUnder);
        O_Item_MC_Out = IFOrder.CreateIFOrderSys(DoItemMCOut);
        O_Item_MC_Off = IFOrder.CreateIFOrderSys(DoItemMCOff);
        O_Item_MC_From = IFOrder.CreateIFOrderSys(DoItemMCFrom);
        O_Item_MC_Behind = IFOrder.CreateIFOrderSys(DoItemMCBehind);
        O_Turn_To_Number = IFOrder.CreateIFOrderSys(DoTurnToNumber);
        O_Take_Off = new(DoTakeOff);
        O_Take_From = new(DoTakeFrom);
        O_Take_Out = new(DoTakeOut);
        O_Take_Under = new(DoTakeUnder);
        O_Take_Behind = new(DoTakeBehind);
        O_Take_Ground = new(DoTake);
        O_Eat = new(DoEat);
        O_Drink = new(DoDrink);
        O_Restart = IFOrder.CreateIFOrderSys(DoRestart);
        O_Restart_NoAsk = IFOrder.CreateIFOrderSys(DoRestartNoAsk);
        O_Restart_NoAskGerman = IFOrder.CreateIFOrderSys(DoRestartNoAskGerman);
        O_Restart_NoAskEnglish = IFOrder.CreateIFOrderSys( DoRestartNoAskEnglish);
        O_Restart_NoAskSpanish = IFOrder.CreateIFOrderSys(DoRestartNoAskSpanish);
        O_Unlock_With = new(DoUnlockWith);
        O_Lock_With = new(DoLockWith);
        O_Lock_With2 = new(DoLockWith2);
        O_Options = IFOrder.CreateIFOrderSys(DoOptions);
        O_Info = new(DoInfo );
        O_Score = new(DoScore );
        O_Wait = new(DoWait );
        O_Push_To = new(DoPushTo);
        O_Push_With = new(DoPushWith);
        O_Hit_With = new(DoHitWith);
        O_Push_Aside = new(DoPushWith);
        O_Read = new(DoRead);
        O_Read_With = new(DoReadWith);
        O_Climb = new(DoClimb);
        O_Climb_In = new(DoClimbIn);
        O_Climb_At = new(DoClimbAt);
        O_Climb_Out = new(DoClimbOut);
        O_Climb_On = new(DoClimbOn);
        O_Climb_Down = new(DoClimbDown);
        O_Climb_Up = new(DoClimbUp);
        O_Climb_Through = new(DoClimbThrough);
        O_Talk = new(DoTalk);
        O_Untie = new(DoUntie );
        O_Untie_From = new(DoUntie);
        O_Tie = new(DoTie);
        O_Tie_With = new(DoTieWith);
        O_Shoot_With_At = new(DoShootWithAt);
        O_Shoot_At = new(DoShootAt);
        O_Shoot_With = new(DoShootWith);

        O_Cut = new(DoCut);
        O_Cut_With = new(DoCutWith);
        O_Drink_From = new(DoDrinkFrom);
        O_Exits = new(DoExits);
        O_Give_To = new(DoGiveTo);
        O_Show_To = new(DoShowTo);
        O_Give = new(DoGive);
        O_Show = new(DoShow);
        O_Kiss = new(DoKiss);
        O_Lock = new(DoLock);
        O_Unlock = new(DoUnlock);
        O_Move = new(DoMove);
        O_Smell = new(DoSmell);
        O_Load = IFOrder.CreateIFOrderSys(DoLoad);
        O_Save = IFOrder.CreateIFOrderSys(DoSave );
        O_Manual = new(DoManual );

        O_Attach_To = new(DoAttachTo);
        O_Attach_To_With = new(DoAttachToWith);
        O_Attach_With_To = new(DoAttachToWith);
        O_Break = new(DoBreak);
        O_Break_With = new(DoBreakWith);
        O_Light_With = new(DoLightWith);
        O_Extinguish_With = new(DoExtinguishWith);
        O_Extinguish = new(DoExtinguish);
        O_Light = new(DoLight);
        O_Shine_At = new(DoShineAt);
        O_Shine_At2 = new(DoShineAt2);
        O_Shine = new(DoShine);
        O_Illuminate_With = new(DoIlluminateWith);
        O_Listen_To = new(DoListenTo);
        O_Search = new(DoSearch);
        O_Search_With = new(DoSearchWith);
        O_Throw_At = new(DoThrowAt);
        O_Throw = new(DoThrow);
        O_Meditate_Solo = new(DoMeditateSolo);
        O_Undo = IFOrder.CreateIFOrderSys(DoUndo);

        O_Dig = new(DoDig);
        O_Dig_Solo = new(DoDigSolo);
        O_Dig_With = new(DoDigWith);
        O_Enter = new(DoEnter);
        O_Enter_Solo = new(DoEnterSolo);
        O_Fixate = new(DoFixate);
        O_Fixate_With = new(DoFixateWith);
        // O_Attach = new(DoAttach);
        O_Bark = new(DoBarkSolo);
        O_Bark_At = new(DoBarkAt);
        O_Be = new(DoBeSolo);
        O_Leave_Solo = new(DoLeaveSolo);
        O_Leave = new(DoLeave);
        O_Listen = new(DoListenSolo);

        O_Words = IFOrder.CreateIFOrderSys(DoWords);
        O_Credits = new(DoCredits);
        O_Get_Out_Solo = new(DoGetOutSolo);
        O_Jump_Solo = new(DoJumpSolo);
        O_Jump = new(DoJump);
        O_Jump_In = new(DoJumpIn);
        O_Jump_On = new(DoJumpOn);
        O_Jump_With = new(DoJumpWith);
        O_Jump_Out = new(DoJumpOut);
        O_Jump_At = new(DoJumpAt);
        O_Jump_Through = new(DoJumpThrough );
        O_Knock = new(DoKnock);
        O_Knock_On = new(DoKnockOn);
        O_Knock_At = new(DoKnockAt);
        O_Use = new(DoUse);
        O_UseW = new(DoUseW);
        O_Think = new(DoThink);
        O_Catch = new(DoCatch);
        O_Catch_With = new(DoCatchWith);

        O_Beat = new(DoBeat);
        O_Beat_With = new(DoBeatWith);
        O_Breath_Solo = new(DoBreathSolo);
        O_Brush = new(DoBrush);
        O_Brush_With = new(DoBrushWith);
        O_Chop = new(DoChop);
        O_Chop_With = new(DoChopWith);
        O_Clean = new(DoClean);
        O_Clean_With = new(DoCleanWith);
        O_Compare = new(DoCompare);
        O_Compare_With = new(DoCompareWith);
        O_Count = new(DoCount );
        O_Count_Ground = new(DoCountGround);
        O_Count_Inv = new(DoCountInv);
        O_Count_Under = new(DoCountUnder);
        O_Count_On = new(DoCountOn);
        O_Count_In = new(DoCountIn);
        O_Count_Behind = new(DoCountBehind);
        O_Count_At = new(DoCountAt);

        O_Rake = new(DoRake);
        O_Rake_With = new(DoRakeWith);
        O_Fill_With= new(DoFillWith);

        O_Activate = new(DoActivate);
        O_Deactivate = new(DoDeactivate);
        O_Connect_With = new(DoConnectWith);
        O_Fire = new(DoFire);
        O_Pour = new(DoPour);
        O_Pour_At = new(DoPourAt);
        O_Pour_In = new(DoPourIn);
        O_Empty = new(DoEmpty);
        O_Empty_At = new(DoEmptyAt);
        O_Empty_In= new(DoEmptyIn);
        O_Empty_Solo = new(DoEmptySolo);
        O_Pour_Solo = new(DoPourSolo);
        O_Sit = new(DoSit);
        O_Sit2 = new(DoSit2);
        O_Sit3 = new(DoSit3);
        O_Spread_On = new(DoSpreadOn);
        O_Spread = new(DoSpread);
        O_Start = new(DoStart);
        O_Tip_At = new(DoTipAt);
        O_Tip_In = new(DoTipIn);
        O_Pour_Solo = new(DoPourSolo);
        O_Tip_Solo = new(DoTipSolo);

        O_Repair = new(DoRepair);
        O_Repair_With = new(DoRepairWith);
        O_Switch_Off = new(DoSwitchOff);
        O_Switch_On = new(DoSwitchOn);
        O_Stop = new(DoStop );

        O_Unmoor = new(DoUnmoor);
        O_Unmoor_Solo = new(DoUnmoorSolo);
        O_Paddle = new(DoPaddle);
        O_Paddle_To = new(DoPaddleTo);
        O_Paddle_Solo = new(DoPaddleSolo);
        O_Stretch = new(DoStretchBetween );
        O_Stretch_Over = new(DoStretchOver);

        O_Wrap_Around = new(DoWrapAround);
        O_Wrap_Around2 = new(DoWrapAround2);
        O_Wrap = new(DoWrap);
        O_Wrap_In = new(DoWrapIn);
        O_Turn = new(DoTurn);
        O_Turn_On = new(DoTurnOn);
        O_Twist = new(DoTwist);

        O_Shake = new(DoShake);
        O_Wipe_Off = new(DoWipeOff);
        // O_Sprinkle = new(DoSprinkle);
        O_Lever_With = new(DoLeverWith);
        O_Lever = new(DoLever);
        O_Bite = new(DoBite);
        O_Dig_Up = new(DoDigUp);
        O_Blow = new(DoBlow );
        O_Play = new(DoPlay);
        O_Push_Under = new(DoPushUnder);
        O_Spear = new(DoSpear);
        O_Spear_With = new(DoSpearWith);
        O_Pole = new(DoPole);
        O_Pole2 = new(DoPole2);
        O_Soak = new(DoSoak);
        O_Soak_With = new(DoSoakWith);
        O_Yoho = new(DoYoho);
        O_Sing = new(DoSing);
        O_Pray = new(DoPray);
        O_Remember = new(DoRemember);
        O_Transcript = IFOrder.CreateIFOrderSys(DoTranscript);
        O_Share_Transcript = IFOrder.CreateIFOrderSys(DoShareTranscript);
        O_Map = IFOrder.CreateIFOrderSys(DoMap);
        O_Attack = new(DoAttack);
        O_Attack_With = new(DoAttackWith);

        O_Remove_From = new(DoRemoveFrom);
        O_Remove = new(DoRemove);
        O_Pull_From = new(DoPullFrom);
        O_Pull_Off = new(DoPullOff);
        O_Dive = new(DoDive);
        O_Dive_Solo = new(DoDiveSolo);
        O_Surface = new(DoSurface);
        O_Dip_In = new(DoDipIn);
        O_Cover_With = new(DoCoverWith);

        O_Turn_Solo = new( DoTurnSolo);
        O_Stomp_Solo = new( DoStompSolo);
        O_Dance_With = new( DoDanceWith);
        O_Grease_With = new(DoGreaseWith);
        O_Dance_Solo = new(DoDanceSolo);

        O_Fill_In = new(DoFillIn);
        O_Fill = new(DoFill);
        O_Plug_With = new(DoPlugWith);
        O_Plug_In = new(DoPlugIn);
        O_Bow = new(DoBow);
        O_Bow2 = new(DoBow2);
        O_Clap = new(DoClap);
        O_Clap_In = new(DoClapIn);
        O_Sit_On = new(DoSitOn);
        O_Lie_On = new(DoLieOn);
        O_Stuff_In = new(DoStuffIn);

        O_Get_Out = new(DoGetOut);
        O_Grease_At = new(DoGreaseAt);
        O_Charge_With = new(DoChargeWith);
        O_Charge = new(DoCharge);
        O_Rub_At = new(DoRubAt);
        O_Rub_With = new(DoRubWith);
        O_Scatter_At = new(DoScatterAt);
        O_Sleep = new(DoSleep);
        O_Sleep_Solo = new(DoSleepSolo);
        O_Stand_Up = new(DoStandUp);

        O_Pluck = new(DoPluck);
        O_Stroke = new(DoStroke);
        O_Smoke = new(DoSmoke);
        O_Plant_In= new(DoPlantIn);
        O_Note_Item = new(DoNoteItem);
        O_Note_Loc = new(DoNoteLoc);
        O_Note_Me = new(DoNoteMe);
    }

    public bool DoNothing( IFOrderSummary Order)
    {
        return true;
    }

    public void Init_German_Parse_Syntaxes( IF iff)
    {
        try
        {
            PS_G_Take = iff.InitIFParseSyntaxG(O_Take, false, V_G_Nimm, O_Item_Takeable);
            iff.InitIFParseSyntaxG(O_Take_MC, false, V_G_Nimm);
            PS_G_Drop = iff.InitIFParseSyntaxG(O_Drop, V_G_Verliere, O_Item_Dropable);
            iff.InitIFParseSyntaxG(O_Help, V_G_Hilfe);
            iff.InitIFParseSyntaxG(O_Help, V_G_Hint);
            iff.InitIFParseSyntaxG(O_Help, V_G_Clue);
            iff.InitIFParseSyntaxG(O_Drop, V_G_Verliere, O_Item_Dropable, P_G_Aus, O_Global_Item_Inv);
            iff.InitIFParseSyntaxG(O_Drop, false, V_G_Lasse, O_Item_Dropable, P_G_Fallen);
            iff.InitIFParseSyntaxG(O_Drop, false, V_G_Lasse, O_Item_Dropable, P_G_Liegen);
            iff.InitIFParseSyntaxG(O_Drop, false, V_G_Lass, O_Item_Dropable, P_G_Fallen);
            iff.InitIFParseSyntaxG(O_Drop, false, V_G_Lass, O_Item_Dropable, P_G_Liegen);
            iff.InitIFParseSyntaxG(O_Drop, false, VN_G_Stelle, O_Item_Dropable, P_G_Ab);
            iff.InitIFParseSyntaxG(O_Drop, false, V_G_Stell, O_Item_Dropable, P_G_Ab );
            iff.InitIFParseSyntaxG(O_Drop, false, VN_G_Stelle, O_Item_Dropable, P_G_Hin);
            iff.InitIFParseSyntaxG(O_Drop, false, V_G_Stell, O_Item_Dropable, P_G_Hin);
            iff.InitIFParseSyntaxG(O_Drop, false, VN_G_Stelle, O_Item_Dropable);
            iff.InitIFParseSyntaxG(O_Drop, false, V_G_Stell, O_Item_Dropable );
            iff.InitIFParseSyntaxG(O_Drop, false, V_G_Lege, O_Item_Dropable, P_G_Ab );
            iff.InitIFParseSyntaxG(O_Drop, false, V_G_Leg, O_Item_Dropable, P_G_Ab);
            iff.InitIFParseSyntaxG(O_Drop, false, V_G_Lege, O_Item_Dropable, P_G_Hin);
            iff.InitIFParseSyntaxG(O_Drop, false, V_G_Leg, O_Item_Dropable, P_G_Hin);
            iff.InitIFParseSyntaxG(O_Drop, false, V_G_Lege, O_Item_Dropable, P_G_Weg);
            iff.InitIFParseSyntaxG(O_Drop, false, V_G_Leg, O_Item_Dropable, P_G_Weg);
            iff.InitIFParseSyntaxGCase(O_Drop, "AA", V_G_Verliere, O_Item_Dropable, P_G_In, O_Global_Item_Inv);
            iff.InitIFParseSyntaxGCase(O_Drop, "AA", V_G_Verliere, O_Item_Dropable, P_G_Im, O_Global_Item_Inv);
            iff.InitIFParseSyntaxGCase(O_Drop, "AA", V_G_Verliere, O_Item_Dropable, P_G_Ins, O_Global_Item_Inv);
            iff.InitIFParseSyntaxG(O_Drop_MC, V_G_Verliere);
            iff.InitIFParseSyntaxG(O_Examine, V_G_Betrachte, O_Item_Here);
            iff.InitIFParseSyntaxG(O_Examine, V_G_Untersuche, O_Item_Here);
            iff.InitIFParseSyntaxG(O_Examine, V_G_L, O_Item_Here);
            iff.InitIFParseSyntaxG(O_Examine, V_G_U, O_Item_Here);
            iff.InitIFParseSyntaxG(O_Examine, V_G_X, O_Item_Here);
            iff.InitIFParseSyntaxG(O_Examine, V_G_Schaue, O_Item_Here);
            iff.InitIFParseSyntaxG(O_Examine, V_G_Schau, O_Item_Here);
            iff.InitIFParseSyntaxG(O_Examine, V_G_Sieh, O_Item_Here);
            iff.InitIFParseSyntaxG(O_Examine, V_G_Schaue, O_Item_Here, P_G_An);
            iff.InitIFParseSyntaxG(O_Examine, V_G_Schau, O_Item_Here, P_G_An);
            iff.InitIFParseSyntaxG(O_Examine, V_G_Sieh, O_Item_Here, P_G_An);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Ground, "AD", V_G_Untersuche, O_Item_Ground, P_G_Auf, O_Global_Item_Ground);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Ground, "AD", V_G_L, O_Item_Takeable, P_G_Auf, O_Global_Item_Ground);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Ground, "AD", V_G_X, O_Item_Takeable, P_G_Auf, O_Global_Item_Ground);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Ground, "AD", V_G_U, O_Item_Takeable, P_G_Auf, O_Global_Item_Ground);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Ground, "AD", V_G_Schaue, O_Item_Ground, P_G_Auf, O_Global_Item_Ground);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Ground, "AD", V_G_Schau, O_Item_Ground, P_G_Auf, O_Global_Item_Ground);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Ground, "AD", V_G_Sieh, O_Item_Ground, P_G_Auf, O_Global_Item_Ground);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Ground, "AD", V_G_Schaue, P_G_Auf, O_Item_Ground, P_G_Auf, O_Global_Item_Ground);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Ground, "AD", V_G_Schau, P_G_Auf, O_Item_Ground, P_G_Auf, O_Global_Item_Ground);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Ground, "AD", V_G_Sieh, P_G_Aufs, O_Item_Ground, P_G_Auf, O_Global_Item_Ground);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Ground, "AD", V_G_Schaue, P_G_Auf, O_Item_Ground, P_G_Auf, O_Global_Item_Ground);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Ground, "AD", V_G_Schau, P_G_Aufs, O_Item_Ground, P_G_Auf, O_Global_Item_Ground);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Ground, "AD", V_G_Sieh, P_G_Auf, O_Item_Ground, P_G_Auf, O_Global_Item_Ground);


            iff.InitIFParseSyntaxGCase(O_Examine_Item_Ground, "AD", V_G_Untersuche, O_Item_Ground, P_G_Aufs, O_Global_Item_Ground);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Ground, "AD", V_G_L, O_Item_Takeable, P_G_Aufs, O_Global_Item_Ground);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Ground, "AD", V_G_X, O_Item_Takeable, P_G_Aufs, O_Global_Item_Ground);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Ground, "AD", V_G_U, O_Item_Takeable, P_G_Aufs, O_Global_Item_Ground);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Ground, "AD", V_G_Schaue, O_Item_Ground, P_G_Aufs, O_Global_Item_Ground);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Ground, "AD", V_G_Schau, O_Item_Ground, P_G_Aufs, O_Global_Item_Ground);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Ground, "AD", V_G_Sieh, O_Item_Ground, P_G_Aufs, O_Global_Item_Ground);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Ground, "AD", V_G_Schaue, P_G_Auf, O_Item_Ground, P_G_Aufs, O_Global_Item_Ground);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Ground, "AD", V_G_Schau, P_G_Auf, O_Item_Ground, P_G_Aufs, O_Global_Item_Ground);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Ground, "AD", V_G_Sieh, P_G_Aufs, O_Item_Ground, P_G_Aufs, O_Global_Item_Ground);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Ground, "AD", V_G_Schaue, P_G_Auf, O_Item_Ground, P_G_Aufs, O_Global_Item_Ground);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Ground, "AD", V_G_Schau, P_G_Aufs, O_Item_Ground, P_G_Aufs, O_Global_Item_Ground);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Ground, "AD", V_G_Sieh, P_G_Auf, O_Item_Ground, P_G_Aufs, O_Global_Item_Ground);

            iff.InitIFParseSyntaxGCase(O_Examine_Item_Inv, "AD", V_G_Untersuche, O_Item_Dropable, P_G_In, O_Global_Item_Inv);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Inv, "AD", V_G_L, O_Item_Dropable, P_G_In, O_Global_Item_Inv);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Inv, "AD", V_G_X, O_Item_Dropable, P_G_In, O_Global_Item_Inv);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Inv, "AD", V_G_U, O_Item_Dropable, P_G_In, O_Global_Item_Inv);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Inv, "AD", V_G_Untersuche, O_Item_Dropable, P_G_Im, O_Global_Item_Inv);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Inv, "AD", V_G_L, O_Item_Dropable, P_G_Im, O_Global_Item_Inv);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Inv, "AD", V_G_X, O_Item_Dropable, P_G_Im, O_Global_Item_Inv);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Inv, "AD", V_G_U, O_Item_Dropable, P_G_Im, O_Global_Item_Inv);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Inv, "AD", V_G_Schaue, O_Item_Dropable, P_G_In, O_Global_Item_Inv);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Inv, "AD", V_G_Schau, O_Item_Dropable, P_G_In, O_Global_Item_Inv);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Inv, "AD", V_G_Sieh, O_Item_Dropable, P_G_In, O_Global_Item_Inv);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Inv, "AD", V_G_Schaue, P_G_Auf, O_Item_Dropable, P_G_In, O_Global_Item_Inv);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Inv, "AD", V_G_Schau, P_G_Auf, O_Item_Dropable, P_G_In, O_Global_Item_Inv);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Inv, "AD", V_G_Sieh, P_G_Auf, O_Item_Dropable, P_G_In, O_Global_Item_Inv);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Inv, "AD", V_G_Schaue, P_G_Aufs, O_Item_Dropable, P_G_In, O_Global_Item_Inv);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Inv, "AD", V_G_Schau, P_G_Aufs, O_Item_Dropable, P_G_In, O_Global_Item_Inv);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Inv, "AD", V_G_Sieh, P_G_Aufs, O_Item_Dropable, P_G_In, O_Global_Item_Inv);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Inv, "AD", V_G_Schaue, O_Item_Dropable, P_G_Im, O_Global_Item_Inv);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Inv, "AD", V_G_Schau, O_Item_Dropable, P_G_Im, O_Global_Item_Inv);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Inv, "AD", V_G_Sieh, O_Item_Dropable, P_G_Im, O_Global_Item_Inv);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Inv, "AD", V_G_Schaue, P_G_Auf, O_Item_Dropable, P_G_Im, O_Global_Item_Inv);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Inv, "AD", V_G_Schau, P_G_Auf, O_Item_Dropable, P_G_Im, O_Global_Item_Inv);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Inv, "AD", V_G_Sieh, P_G_Auf, O_Item_Dropable, P_G_Im, O_Global_Item_Inv);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Inv, "AD", V_G_Schaue, P_G_Aufs, O_Item_Dropable, P_G_Im, O_Global_Item_Inv);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Inv, "AD", V_G_Schau, P_G_Aufs, O_Item_Dropable, P_G_Im, O_Global_Item_Inv);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Inv, "AD", V_G_Sieh, P_G_Aufs, O_Item_Dropable, P_G_Im, O_Global_Item_Inv);

            iff.InitIFParseSyntaxGCase(O_Examine_Item_In, "AD", V_G_Untersuche, O_Item_In, P_G_In, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_In, "AD", V_G_L, O_Item_In, P_G_In, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_In, "AD", V_G_X, O_Item_In, P_G_In, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_In, "AD", V_G_U, O_Item_In, P_G_In, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_In, "AD", V_G_Schaue, O_Item_In, P_G_In, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_In, "AD", V_G_Schau, O_Item_In, P_G_In, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_In, "AD", V_G_Sieh, O_Item_In, P_G_In, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_In, "AD", V_G_Schaue, P_G_Auf, O_Item_In, P_G_In, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_In, "AD", V_G_Schau, P_G_Auf, O_Item_In, P_G_In, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_In, "AD", V_G_Sieh, P_G_Auf, O_Item_In, P_G_In, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_In, "AD", V_G_Schaue, P_G_Aufs, O_Item_In, P_G_In, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_In, "AD", V_G_Schau, P_G_Aufs, O_Item_In, P_G_In, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_In, "AD", V_G_Sieh, P_G_Aufs, O_Item_In, P_G_In, O_Item_Here);


            iff.InitIFParseSyntaxGCase(O_Examine_Item_On, "AD", V_G_Untersuche, O_Item_On, P_G_Auf, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_On, "AD", V_G_L, O_Item_On, P_G_Auf, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_On, "AD", V_G_X, O_Item_On, P_G_Auf, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_On, "AD", V_G_U, O_Item_On, P_G_Auf, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_On, "AD", V_G_Schaue, O_Item_On, P_G_Auf, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_On, "AD", V_G_Schau, O_Item_On, P_G_Auf, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_On, "AD", V_G_Sieh, O_Item_On, P_G_Auf, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_On, "AD", V_G_Schaue, P_G_Auf, O_Item_On, P_G_Auf, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_On, "AD", V_G_Schau, P_G_Auf, O_Item_On, P_G_Auf, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_On, "AD", V_G_Sieh, P_G_Auf, O_Item_On, P_G_Auf, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_On, "AD", V_G_Schaue, P_G_Aufs, O_Item_On, P_G_Auf, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_On, "AD", V_G_Schau, P_G_Aufs, O_Item_On, P_G_Auf, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_On, "AD", V_G_Sieh, P_G_Aufs, O_Item_On, P_G_Auf, O_Item_Here);

            iff.InitIFParseSyntaxGCase(O_Examine_Item_At, "AD", V_G_Untersuche, O_Item_At, P_G_An, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_At, "AD", V_G_Untersuche, O_Item_At, P_G_Am, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_At, "AD", V_G_L, O_Item_At, P_G_An, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_At, "AD", V_G_X, O_Item_At, P_G_An, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_At, "AD", V_G_X, O_Item_At, P_G_Am, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_At, "AD", V_G_U, O_Item_At, P_G_An, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_At, "AD", V_G_U, O_Item_At, P_G_Am, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_At, "AD", V_G_Schaue, O_Item_At, P_G_An, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_At, "AD", V_G_Sieh, O_Item_At, P_G_An, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_At, "AD", V_G_Schaue, O_Item_At, P_G_Am, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_At, "AD", V_G_Sieh, O_Item_At, P_G_Am, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_At, "AD", V_G_Schau, O_Item_At, P_G_An, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_At, "AD", V_G_Schau, O_Item_At, P_G_Am, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_At, "AD", V_G_Schaue, P_G_Auf, O_Item_At, P_G_An, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_At, "AD", V_G_Sieh, P_G_Auf, O_Item_At, P_G_An, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_At, "AD", V_G_Schaue, P_G_Auf, O_Item_At, P_G_Am, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_At, "AD", V_G_Sieh, P_G_Auf, O_Item_At, P_G_Am, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_At, "AD", V_G_Schau, P_G_Auf, O_Item_At, P_G_An, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_At, "AD", V_G_Schau, P_G_Auf, O_Item_At, P_G_Am, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_At, "AD", V_G_Schaue, P_G_Aufs, O_Item_At, P_G_An, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_At, "AD", V_G_Sieh, P_G_Aufs, O_Item_At, P_G_An, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_At, "AD", V_G_Schaue, P_G_Aufs, O_Item_At, P_G_Am, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_At, "AD", V_G_Sieh, P_G_Aufs, O_Item_At, P_G_Am, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_At, "AD", V_G_Schau, P_G_Aufs, O_Item_At, P_G_An, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_At, "AD", V_G_Schau, P_G_Aufs, O_Item_At, P_G_Am, O_Item_Here);

            iff.InitIFParseSyntaxGCase(O_Examine_Item_Under, "AD", V_G_Untersuche, O_Item_Under, P_G_Unter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Under, "AD", V_G_L, O_Item_Under, P_G_Unter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Under, "AD", V_G_X, O_Item_Under, P_G_Unter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Under, "AD", V_G_U, O_Item_Under, P_G_Unter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Under, "AD", V_G_Schaue, O_Item_Under, P_G_Unter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Under, "AD", V_G_Sieh, O_Item_Under, P_G_Unter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Under, "AD", V_G_Schau, O_Item_Under, P_G_Unter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Under, "AD", V_G_Schaue, P_G_Auf, O_Item_Under, P_G_Unter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Under, "AD", V_G_Sieh, P_G_Auf, O_Item_Under, P_G_Unter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Under, "AD", V_G_Schau, P_G_Auf, O_Item_Under, P_G_Unter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Under, "AD", V_G_Schaue, P_G_Aufs, O_Item_Under, P_G_Unter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Under, "AD", V_G_Sieh, P_G_Aufs, O_Item_Under, P_G_Unter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Under, "AD", V_G_Schau, P_G_Aufs, O_Item_Under, P_G_Unter, O_Item_Here);

            iff.InitIFParseSyntaxGCase(O_Examine_Item_Behind, "AD", V_G_Untersuche, O_Item_Behind, P_G_Hinter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Behind, "AD", V_G_L, O_Item_Behind, P_G_Hinter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Behind, "AD", V_G_X, O_Item_Behind, P_G_Hinter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Behind, "AD", V_G_U, O_Item_Behind, P_G_Hinter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Behind, "AD", V_G_Schaue, O_Item_Behind, P_G_Hinter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Behind, "AD", V_G_Sieh, O_Item_Behind, P_G_Hinter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Behind, "AD", V_G_Schau, O_Item_Behind, P_G_Hinter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Behind, "AD", V_G_Schaue, P_G_Auf, O_Item_Behind, P_G_Hinter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Behind, "AD", V_G_Sieh, P_G_Auf, O_Item_Behind, P_G_Hinter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Behind, "AD", V_G_Schau, P_G_Auf, O_Item_Behind, P_G_Hinter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Behind, "AD", V_G_Schaue, P_G_Aufs, O_Item_Behind, P_G_Hinter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Behind, "AD", V_G_Sieh, P_G_Aufs, O_Item_Behind, P_G_Hinter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Item_Behind, "AD", V_G_Schau, P_G_Aufs, O_Item_Behind, P_G_Hinter, O_Item_Here);

            iff.InitIFParseSyntaxGCase(O_Examine_Under, "AD", V_G_Untersuche, P_G_Unter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Under, "AD", V_G_L, P_G_Unter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Under, "AD", V_G_X, P_G_Unter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Under, "AD", V_G_U, P_G_Unter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Under, "AD", V_G_Schaue, P_G_Unter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Under, "AD", V_G_Schau, P_G_Unter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Under, "AD", V_G_Sieh, P_G_Unter, O_Item_Here);

            iff.InitIFParseSyntaxGCase(O_Examine_In, "AD", V_G_Untersuche, P_G_In, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_In, "AD", V_G_L, P_G_In, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_In, "AD", V_G_X, P_G_In, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_In, "AD", V_G_U, P_G_In, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_In, "AD", V_G_Schaue, P_G_In, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_In, "AD", V_G_Sieh, P_G_In, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_In, "AD", V_G_Schau, P_G_In, O_Item_Here);

            iff.InitIFParseSyntaxGCase(O_Examine_On, "AD", V_G_Untersuche, P_G_Auf, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_On, "AD", V_G_Untersuche, P_G_Aufs, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_On, "AD", V_G_L, P_G_Auf, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_On, "AD", V_G_X, P_G_Auf, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_On, "AD", V_G_U, P_G_Auf, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_On, "AD", V_G_Schaue, P_G_Auf, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_On, "AD", V_G_Sieh, P_G_Auf, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_On, "AD", V_G_Schau, P_G_Auf, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_On, "AD", V_G_Schaue, P_G_Aufs, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_On, "AD", V_G_Schau, P_G_Auf, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_On, "AD", V_G_Sieh, P_G_Aufs, O_Item_Here);

            iff.InitIFParseSyntaxGCase(O_Examine_At, "AD", V_G_Untersuche, P_G_An, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_At, "AD", V_G_Untersuche, P_G_Am, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_At, "AD", V_G_L, P_G_An, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_At, "AD", V_G_L, P_G_Am, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_At, "AD", V_G_X, P_G_An, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_At, "AD", V_G_X, P_G_Am, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_At, "AD", V_G_U, P_G_An, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_At, "AD", V_G_U, P_G_Am, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_At, "AD", V_G_Schaue, P_G_An, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_At, "AD", V_G_Sieh, P_G_An, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_At, "AD", V_G_Schaue, P_G_Am, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_At, "AD", V_G_Sieh, P_G_Am, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_At, "AD", V_G_Schau, P_G_An, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_At, "AD", V_G_Schau, P_G_Am, O_Item_Here);

            iff.InitIFParseSyntaxG(O_Examine_Through, V_G_Untersuche, P_G_Durch, O_Item_Examinethroughable);
            iff.InitIFParseSyntaxG(O_Examine_Through, V_G_L, P_G_Durch, O_Item_Examinethroughable);
            iff.InitIFParseSyntaxG(O_Examine_Through, V_G_X, P_G_Durch, O_Item_Examinethroughable);
            iff.InitIFParseSyntaxG(O_Examine_Through, V_G_U, P_G_Durch, O_Item_Examinethroughable);
            iff.InitIFParseSyntaxG(O_Examine_Through, V_G_Schaue, P_G_Durch, O_Item_Examinethroughable);
            iff.InitIFParseSyntaxG(O_Examine_Through, V_G_Sieh, P_G_Durch, O_Item_Examinethroughable);
            iff.InitIFParseSyntaxG(O_Examine_Through, V_G_Schau, P_G_Durch, O_Item_Examinethroughable);

            iff.InitIFParseSyntaxG(O_Examine_Through, V_G_Untersuche, P_G_Aus, O_Item_Examinethroughable);
            iff.InitIFParseSyntaxG(O_Examine_Through, V_G_L, P_G_Aus, O_Item_Examinethroughable);
            iff.InitIFParseSyntaxG(O_Examine_Through, V_G_X, P_G_Aus, O_Item_Examinethroughable);
            iff.InitIFParseSyntaxG(O_Examine_Through, V_G_U, P_G_Aus, O_Item_Examinethroughable);
            iff.InitIFParseSyntaxG(O_Examine_Through, V_G_Schaue, P_G_Aus, O_Item_Examinethroughable);
            iff.InitIFParseSyntaxG(O_Examine_Through, V_G_Sieh, P_G_Aus, O_Item_Examinethroughable);
            iff.InitIFParseSyntaxG(O_Examine_Through, V_G_Schau, P_G_Aus, O_Item_Examinethroughable);

            iff.InitIFParseSyntaxGCase(O_Examine_Behind, "AD", V_G_Untersuche, P_G_Hinter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Behind, "AD", V_G_L, P_G_Hinter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Behind, "AD", V_G_X, P_G_Hinter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Behind, "AD", V_G_U, P_G_Hinter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Behind, "AD", V_G_Schaue, P_G_Hinter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Behind, "AD", V_G_Sieh, P_G_Hinter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Examine_Behind, "AD", V_G_Schau, P_G_Hinter, O_Item_Here);

            iff.InitIFParseSyntaxGCase( O_Plant_In, "AA", NV_G_Pflanze, O_Item_Plantable, P_G_In, O_Item_Plantcontainer);
            GlobalSpecs.CurrentGame!.IFParseSyntaxG[GlobalSpecs.CurrentGame!.IFParseSyntaxG.Count - 1].IFParseElements[0].Probability = 2.0d;
            iff.InitIFParseSyntaxGCase(O_Plant_In, "AA", NV_G_Pflanze, O_Item_Plantable, P_G_Ins, O_Item_Plantcontainer);
            GlobalSpecs.CurrentGame!.IFParseSyntaxG[GlobalSpecs.CurrentGame!.IFParseSyntaxG.Count - 1].IFParseElements[0].Probability = 2.0d;
            iff.InitIFParseSyntaxGCase(O_Plant_In, "AA", V_G_Pflanz, O_Item_Plantable, P_G_In, O_Item_Plantcontainer);
            GlobalSpecs.CurrentGame!.IFParseSyntaxG[GlobalSpecs.CurrentGame!.IFParseSyntaxG.Count - 1].IFParseElements[0].Probability = 2.0d;
            iff.InitIFParseSyntaxGCase(O_Plant_In, "AA", V_G_Pflanz, O_Item_Plantable, P_G_Ins, O_Item_Plantcontainer);
            GlobalSpecs.CurrentGame!.IFParseSyntaxG[GlobalSpecs.CurrentGame!.IFParseSyntaxG.Count - 1].IFParseElements[0].Probability = 2.0d;
            iff.InitIFParseSyntaxG(O_Open, V_G_Oeffne, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Open_With, "AD", V_G_Oeffne, O_Item_Here, P_G_Mit, O_Item_OpenTool);
            iff.InitIFParseSyntaxG(O_Close, V_G_Schliesse, O_Item_Here);
            iff.InitIFParseSyntaxG(O_Loc, V_G_L);
            iff.InitIFParseSyntaxG(O_Loc, V_G_X);
            iff.InitIFParseSyntaxG(O_Loc, V_G_U);
            iff.InitIFParseSyntaxG(O_Loc, V_G_Loc);
            iff.InitIFParseSyntaxG(O_Loc, V_G_Ort);
            iff.InitIFParseSyntaxG(O_Loc, V_G_Umschauen);
            iff.InitIFParseSyntaxG(O_Loc, V_G_Schaue);
            iff.InitIFParseSyntaxG(O_Loc, V_G_Schau);
            iff.InitIFParseSyntaxG(O_Inv, V_G_Inv);
            iff.InitIFParseSyntaxG(O_Inv, V_G_Inventur);
            iff.InitIFParseSyntaxG(O_Inv, V_G_Inventar);
            iff.InitIFParseSyntaxG(O_Inv, V_G_I);
            iff.InitIFParseSyntaxG(O_Loc, V_G_Sieh, N_G_Dich, P_G_Um );
            iff.InitIFParseSyntaxG(O_Loc, V_G_Schau, N_G_Dich, P_G_Um);
            iff.InitIFParseSyntaxG(O_Loc, V_G_Schaue, N_G_Dich, P_G_Um);
            iff.InitIFParseSyntaxG(O_Loc, V_G_Sieh, O_Item_Talkable, P_G_Um);
            iff.InitIFParseSyntaxG(O_Loc, V_G_Schau, O_Item_Talkable, P_G_Um);
            iff.InitIFParseSyntaxG(O_Loc, V_G_Schaue, O_Item_Talkable, P_G_Um);
            iff.InitIFParseSyntaxG(O_Options, V_G_Option);
            iff.InitIFParseSyntaxG(O_Options, V_G_Optionen);
            iff.InitIFParseSyntaxG(O_Go, V_G_Gehe);
            iff.InitIFParseSyntaxGCase(O_Go_To, "AD", V_G_Gehe, P_G_Zu, O_Item_Here );
            iff.InitIFParseSyntaxGCase(O_Go_To, "AD", V_G_Gehe, P_G_Zum, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Go_To, "AD", V_G_Gehe, P_G_Zur, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Follow, "AD", V_G_Folge, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Take_With, "AD", V_G_Nimm, O_Item_Here, P_G_Mit, O_Item_TakeTool );
            iff.InitIFParseSyntaxGCase(O_Take_With, "AD", V_G_Nehme, O_Item_Here, P_G_Mit, O_Item_TakeTool);
            iff.InitIFParseSyntaxGCase(O_Pull_With, "AD", V_G_Ziehe, O_Item_Here, P_G_Mit, O_Item_PullTool);
            iff.InitIFParseSyntaxGCase(O_Pull_With, "AD", V_G_Zieh, O_Item_Here, P_G_Mit, O_Item_PullTool);
            iff.InitIFParseSyntaxGCase(O_Pull_With, "AD", V_G_Hole, O_Item_Here, P_G_Mit, O_Item_PullTool);
            iff.InitIFParseSyntaxGCase(O_Pull_With, "AD", V_G_Hol, O_Item_Here, P_G_Mit, O_Item_PullTool);
            iff.InitIFParseSyntaxGCase(O_Pull_With, "AD", V_G_Ziehe, P_G_An, O_Item_Here, P_G_Mit, O_Item_PullTool);
            iff.InitIFParseSyntaxGCase(O_Pull_With, "AD", V_G_Zieh, P_G_An, O_Item_Here, P_G_Mit, O_Item_PullTool);
            iff.InitIFParseSyntaxG(O_Lift, V_G_Hebe, O_Item_Here);
            iff.InitIFParseSyntaxG(O_Lift, V_G_Heb, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Lift_With, "AD", V_G_Hebe, O_Item_Here, P_G_Mit, O_Item_LiftTool);
            iff.InitIFParseSyntaxGCase(O_Lift_With, "AD", V_G_Heb, O_Item_Here, P_G_Mit, O_Item_LiftTool);
            iff.InitIFParseSyntaxGCase(O_Move_With, "AD", V_G_Bewege, O_Item_Here, P_G_Mit, O_Item_MoveTool);
            iff.InitIFParseSyntaxGCase(O_Move_With, "AD", V_G_Bewege, O_Item_Here, P_G_Mit, O_Item_MoveTool);
            iff.InitIFParseSyntaxGCase(O_Hold_Out, "AD", V_G_Halte, O_Item_Here, P_G_Mit, O_Item_HoldoutTarget, P_G_Aus );
            iff.InitIFParseSyntaxGCase(O_Hold_Out, "AD", V_G_Halt, O_Item_Here, P_G_Mit, O_Item_HoldoutTarget, P_G_Aus);
            iff.InitIFParseSyntaxGCase(O_Hold_Out, "AD", V_G_Halte, O_Item_Here, P_G_Mit, O_Item_HoldoutTarget);
            iff.InitIFParseSyntaxGCase(O_Hold_Out, "AD", V_G_Halt, O_Item_Here, P_G_Mit, O_Item_HoldoutTarget);
            iff.InitIFParseSyntaxG(O_Swim, V_G_Schwimme, P_G_In, O_Item_Here);
            iff.InitIFParseSyntaxG(O_Swim, V_G_Schwimm, P_G_In, O_Item_Here);
            iff.InitIFParseSyntaxG(O_Swim, V_G_Schwimme, P_G_Im, O_Item_Here);
            iff.InitIFParseSyntaxG(O_Swim, V_G_Schwimm, P_G_Im, O_Item_Here);
            iff.InitIFParseSyntaxG(O_Swim, V_G_Schwimme, O_Item_Here);
            iff.InitIFParseSyntaxG(O_Swim, V_G_Schwimm, O_Item_Here);
            iff.InitIFParseSyntaxG(O_Swim_Solo, V_G_Schwimm );
            iff.InitIFParseSyntaxG(O_Swim_Solo, V_G_Schwimme);
            iff.InitIFParseSyntaxG(O_Go_Through, V_G_Gehe, P_G_Durch, O_Item_Here);
            iff.InitIFParseSyntaxG(O_Go_Through, V_G_Geh, P_G_Durch, O_Item_Here);
            iff.InitIFParseSyntaxG(O_Go_Through, V_G_Gehe, P_G_Durchs, O_Item_Here);
            iff.InitIFParseSyntaxG(O_Go_Through, V_G_Geh, P_G_Durchs, O_Item_Here);
            iff.InitIFParseSyntaxG(O_Go_Behind, V_G_Gehe, P_G_Hinter, O_Item_Here);
            iff.InitIFParseSyntaxG(O_Go_Behind, V_G_Geh, P_G_Hinter, O_Item_Here);
            // iff.InitIFParseSyntaxG(O_North, V_G_Nord );
            // iff.InitIFParseSyntaxG(O_South, V_G_Sued );
            iff.InitIFParseSyntaxG(O_North, V_G_Nord);
            iff.InitIFParseSyntaxG(O_North, V_G_Gehe, V_G_Nord);
            iff.InitIFParseSyntaxG(O_North, V_G_Gehe, P_G_Nach, V_G_Nord);
            iff.InitIFParseSyntaxG(O_North, V_G_N);
            iff.InitIFParseSyntaxG(O_North, V_G_Gehe, V_G_N);
            iff.InitIFParseSyntaxG(O_North, V_G_Gehe, P_G_Nach, V_G_N);
            iff.InitIFParseSyntaxG(O_North, V_G_Norden);
            iff.InitIFParseSyntaxG(O_North, V_G_Gehe, V_G_Norden);
            iff.InitIFParseSyntaxG(O_North, V_G_Gehe, P_G_Nach, V_G_Norden);

            iff.InitIFParseSyntaxG(O_Northeast, V_G_Nordost);
            iff.InitIFParseSyntaxG(O_Northeast, V_G_Gehe, V_G_Nordost);
            iff.InitIFParseSyntaxG(O_Northeast, V_G_Gehe, P_G_Nach, V_G_Nordost);
            iff.InitIFParseSyntaxG(O_Northeast, V_G_Nordosten);
            iff.InitIFParseSyntaxG(O_Northeast, V_G_Gehe, V_G_Nordosten);
            iff.InitIFParseSyntaxG(O_Northeast, V_G_Gehe, P_G_Nach, V_G_Nordosten);
            iff.InitIFParseSyntaxG(O_Northeast, V_G_NO);
            iff.InitIFParseSyntaxG(O_Northeast, V_G_Gehe, V_G_NO);
            iff.InitIFParseSyntaxG(O_Northeast, V_G_Gehe, P_G_Nach, V_G_NO);
            iff.InitIFParseSyntaxG(O_Northeast, V_G_NE);
            iff.InitIFParseSyntaxG(O_Northeast, V_G_Gehe, V_G_NE);
            iff.InitIFParseSyntaxG(O_Northeast, V_G_Gehe, P_G_Nach, V_G_NE);

            iff.InitIFParseSyntaxG(O_East, V_G_Ost);
            iff.InitIFParseSyntaxG(O_East, V_G_Gehe, V_G_Ost);
            iff.InitIFParseSyntaxG(O_East, V_G_Gehe, P_G_Nach, V_G_Ost);
            iff.InitIFParseSyntaxG(O_East, V_G_Osten);
            iff.InitIFParseSyntaxG(O_East, V_G_Gehe, V_G_Osten);
            iff.InitIFParseSyntaxG(O_East, V_G_Gehe, P_G_Nach, V_G_Osten);
            iff.InitIFParseSyntaxG(O_East, V_G_O);
            iff.InitIFParseSyntaxG(O_East, V_G_Gehe, V_G_O);
            iff.InitIFParseSyntaxG(O_East, V_G_Gehe, P_G_Nach, V_G_O);
            iff.InitIFParseSyntaxG(O_East, V_G_E);
            iff.InitIFParseSyntaxG(O_East, V_G_Gehe, V_G_E);
            iff.InitIFParseSyntaxG(O_East, V_G_Gehe, P_G_Nach, V_G_E);

            iff.InitIFParseSyntaxG(O_Southeast, V_G_Suedost);
            iff.InitIFParseSyntaxG(O_Southeast, V_G_Gehe, V_G_Suedost);
            iff.InitIFParseSyntaxG(O_Southeast, V_G_Gehe, P_G_Nach, V_G_Suedost);
            iff.InitIFParseSyntaxG(O_Southeast, V_G_Suedosten);
            iff.InitIFParseSyntaxG(O_Southeast, V_G_Gehe, V_G_Suedosten);
            iff.InitIFParseSyntaxG(O_Southeast, V_G_Gehe, P_G_Nach, V_G_Suedosten);
            iff.InitIFParseSyntaxG(O_Southeast, V_G_SO);
            iff.InitIFParseSyntaxG(O_Southeast, V_G_Gehe, V_G_SO);
            iff.InitIFParseSyntaxG(O_Southeast, V_G_Gehe, P_G_Nach, V_G_SO);
            iff.InitIFParseSyntaxG(O_Southeast, V_G_SE);
            iff.InitIFParseSyntaxG(O_Southeast, V_G_Gehe, V_G_SE);
            iff.InitIFParseSyntaxG(O_Southeast, V_G_Gehe, P_G_Nach, V_G_SE);

            iff.InitIFParseSyntaxG(O_South, V_G_Sued);
            iff.InitIFParseSyntaxG(O_South, V_G_Gehe, V_G_Sued);
            iff.InitIFParseSyntaxG(O_South, V_G_Gehe, P_G_Nach, V_G_Sued);
            iff.InitIFParseSyntaxG(O_South, V_G_Sueden);
            iff.InitIFParseSyntaxG(O_South, V_G_Gehe, V_G_Sueden);
            iff.InitIFParseSyntaxG(O_South, V_G_Gehe, P_G_Nach, V_G_Sueden);
            iff.InitIFParseSyntaxG(O_South, V_G_S);
            iff.InitIFParseSyntaxG(O_South, V_G_Gehe, V_G_S);
            iff.InitIFParseSyntaxG(O_South, V_G_Gehe, P_G_Nach, V_G_S);

            iff.InitIFParseSyntaxG(O_Southwest, V_G_Suedwest);
            iff.InitIFParseSyntaxG(O_Southwest, V_G_Gehe, V_G_Suedwest);
            iff.InitIFParseSyntaxG(O_Southwest, V_G_Gehe, P_G_Nach, V_G_Suedwest);
            iff.InitIFParseSyntaxG(O_Southwest, V_G_Suedwesten);
            iff.InitIFParseSyntaxG(O_Southwest, V_G_Gehe, V_G_Suedwesten);
            iff.InitIFParseSyntaxG(O_Southwest, V_G_Gehe, P_G_Nach, V_G_Suedwesten);
            iff.InitIFParseSyntaxG(O_Southwest, V_G_SW);
            iff.InitIFParseSyntaxG(O_Southwest, V_G_Gehe, V_G_SW);
            iff.InitIFParseSyntaxG(O_Southwest, V_G_Gehe, P_G_Nach, V_G_SW);

            iff.InitIFParseSyntaxG(O_West, V_G_West);
            iff.InitIFParseSyntaxG(O_West, V_G_Gehe, V_G_West);
            iff.InitIFParseSyntaxG(O_West, V_G_Gehe, P_G_Nach, V_G_West);
            iff.InitIFParseSyntaxG(O_West, V_G_Westen);
            iff.InitIFParseSyntaxG(O_West, V_G_Gehe, V_G_Westen);
            iff.InitIFParseSyntaxG(O_West, V_G_Gehe, P_G_Nach, V_G_Westen);
            iff.InitIFParseSyntaxG(O_West, V_G_W);
            iff.InitIFParseSyntaxG(O_West, V_G_Gehe, V_G_W);
            iff.InitIFParseSyntaxG(O_West, V_G_Gehe, P_G_Nach, V_G_W);

            iff.InitIFParseSyntaxG(O_Northwest, V_G_Nordwest);
            iff.InitIFParseSyntaxG(O_Northwest, V_G_Gehe, V_G_Nordwest);
            iff.InitIFParseSyntaxG(O_Northwest, V_G_Gehe, P_G_Nach, V_G_Nordwest);
            iff.InitIFParseSyntaxG(O_Northwest, V_G_Nordwesten);
            iff.InitIFParseSyntaxG(O_Northwest, V_G_Gehe, V_G_Nordwesten);
            iff.InitIFParseSyntaxG(O_Northwest, V_G_Gehe, P_G_Nach, V_G_Nordwesten);
            iff.InitIFParseSyntaxG(O_Northwest, V_G_NW);
            iff.InitIFParseSyntaxG(O_Northwest, V_G_Gehe, V_G_NW);
            iff.InitIFParseSyntaxG(O_Northwest, V_G_Gehe, P_G_Nach, V_G_NW);

            iff.InitIFParseSyntaxG(O_Up, V_G_Oben);
            iff.InitIFParseSyntaxG(O_Up, V_G_Rauf);
            iff.InitIFParseSyntaxG(O_Up, VP_G_Hinauf);
            iff.InitIFParseSyntaxG(O_Up, AV_G_Hoch);
            iff.InitIFParseSyntaxG(O_Up, V_G_Gehe, V_G_Oben);
            iff.InitIFParseSyntaxG(O_Up, V_G_Gehe, V_G_Rauf);
            iff.InitIFParseSyntaxG(O_Up, V_G_Gehe, AV_G_Hoch);
            iff.InitIFParseSyntaxG(O_Up, V_G_Gehe, VP_G_Hinauf);
            iff.InitIFParseSyntaxG(O_Up, V_G_Gehe, P_G_Nach, V_G_Oben);
            iff.InitIFParseSyntaxG(O_Up, V_G_Gehe, V_G_O);
            iff.InitIFParseSyntaxG(O_Up, V_G_Gehe, P_G_Nach, V_G_O);
            iff.InitIFParseSyntaxG(O_Up, V_G_Klettere, V_G_Oben);
            iff.InitIFParseSyntaxG(O_Up, V_G_Klettere, V_G_Rauf);
            iff.InitIFParseSyntaxG(O_Up, V_G_Klettere, AV_G_Hoch);
            iff.InitIFParseSyntaxG(O_Up, V_G_Klettere, VP_G_Hinauf);
            iff.InitIFParseSyntaxG(O_Up, V_G_Klettere, P_G_Nach, V_G_Oben);
            iff.InitIFParseSyntaxG(O_Up, V_G_Klettere, V_G_O);
            iff.InitIFParseSyntaxG(O_Up, V_G_Klettere, P_G_Nach, V_G_O);
            iff.InitIFParseSyntaxG(O_Up, V_G_Kletter, V_G_Oben);
            iff.InitIFParseSyntaxG(O_Up, V_G_Kletter, V_G_Rauf);
            iff.InitIFParseSyntaxG(O_Up, V_G_Kletter, AV_G_Hoch);
            iff.InitIFParseSyntaxG(O_Up, V_G_Kletter, VP_G_Hinauf);
            iff.InitIFParseSyntaxG(O_Up, V_G_Kletter, P_G_Nach, V_G_Oben);
            iff.InitIFParseSyntaxG(O_Up, V_G_Kletter, V_G_O);
            iff.InitIFParseSyntaxG(O_Up, V_G_Kletter, P_G_Nach, V_G_O);
            iff.InitIFParseSyntaxG(O_Up, V_G_H);

            iff.InitIFParseSyntaxG(O_Down, V_G_Unten);
            iff.InitIFParseSyntaxG(O_Down, V_G_Hinunter);
            iff.InitIFParseSyntaxG(O_Down, P_G_Herunter);
            iff.InitIFParseSyntaxG(O_Down, P_G_Hinab);
            iff.InitIFParseSyntaxG(O_Down, V_G_Gehe, V_G_Unten);
            iff.InitIFParseSyntaxG(O_Down, V_G_Gehe, PV_G_Runter );
            iff.InitIFParseSyntaxG(O_Down, V_G_Gehe, V_G_Hinunter);
            iff.InitIFParseSyntaxG(O_Down, V_G_Gehe, P_G_Hinab);
            iff.InitIFParseSyntaxG(O_Down, V_G_Gehe, P_G_Herunter);
            iff.InitIFParseSyntaxG(O_Down, V_G_Gehe, P_G_Nach, V_G_Unten);
            iff.InitIFParseSyntaxG(O_Down, V_G_Gehe, V_G_U);
            iff.InitIFParseSyntaxG(O_Down, V_G_Gehe, P_G_Nach, V_G_U);

            iff.InitIFParseSyntaxG(O_Down, V_G_Klettere, V_G_Unten);
            iff.InitIFParseSyntaxG(O_Down, V_G_Klettere, PV_G_Runter);
            iff.InitIFParseSyntaxG(O_Down, V_G_Klettere, V_G_Hinunter);
            iff.InitIFParseSyntaxG(O_Down, V_G_Klettere, P_G_Hinab);
            iff.InitIFParseSyntaxG(O_Down, V_G_Klettere, P_G_Herunter);
            iff.InitIFParseSyntaxG(O_Down, V_G_Klettere, P_G_Nach, V_G_Unten);
            iff.InitIFParseSyntaxG(O_Down, V_G_Klettere, V_G_U);
            iff.InitIFParseSyntaxG(O_Down, V_G_Klettere, P_G_Nach, V_G_U);

            iff.InitIFParseSyntaxG(O_Down, V_G_Kletter, V_G_Unten);
            iff.InitIFParseSyntaxG(O_Down, V_G_Kletter, PV_G_Runter);
            iff.InitIFParseSyntaxG(O_Down, V_G_Kletter, V_G_Hinunter);
            iff.InitIFParseSyntaxG(O_Down, V_G_Kletter, P_G_Hinab);
            iff.InitIFParseSyntaxG(O_Down, V_G_Kletter, P_G_Herunter);
            iff.InitIFParseSyntaxG(O_Down, V_G_Kletter, P_G_Nach, V_G_Unten);
            iff.InitIFParseSyntaxG(O_Down, V_G_Kletter, V_G_U);
            iff.InitIFParseSyntaxG(O_Down, V_G_Kletter, P_G_Nach, V_G_U);

            iff.InitIFParseSyntaxG(O_Down, V_G_D);
            iff.InitIFParseSyntaxG(O_Down, V_G_R);
            iff.InitIFParseSyntaxG(O_Down, PV_G_Runter);

            iff.InitIFParseSyntaxG(O_English, V_G_Englisch);
            iff.InitIFParseSyntaxG(O_English, V_G_English);
            iff.InitIFParseSyntaxG(O_English, V_G_Ingles);

            iff.InitIFParseSyntaxG(O_Spanish, V_G_Spanisch);
            iff.InitIFParseSyntaxG(O_Spanish, V_G_Spanish);
            iff.InitIFParseSyntaxG(O_Spanish, V_G_Espanol );

            iff.InitIFParseSyntaxG(O_German, V_G_Deutsch);
            iff.InitIFParseSyntaxG(O_German, V_G_German);
            iff.InitIFParseSyntaxG(O_German, V_G_Aleman);


            iff.InitIFParseSyntaxGCase(O_Put_In, "AD", V_G_Steck, O_Item_Dropable, P_G_In, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_In, "AD", V_G_Steck, O_Item_Dropable, P_G_Ins, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_On, "AD", V_G_Steck, O_Item_Dropable, P_G_Auf, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_On, "AD", V_G_Steck, O_Item_Dropable, P_G_Aufs, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_At, "AD", V_G_Steck, O_Item_Dropable, P_G_An, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_At, "AD", V_G_Steck, O_Item_Dropable, P_G_Am, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_At, "AD", V_G_Steck, O_Item_Dropable, P_G_Ans, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_Under, "AD", V_G_Steck, O_Item_Dropable, P_G_Unter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_Behind, "AD", V_G_Steck, O_Item_Dropable, P_G_Hinter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_Beside, "AD", V_G_Steck, O_Item_Dropable, P_G_Neben, O_Item_Here);

            iff.InitIFParseSyntaxGCase(O_Put_In, "AD", V_G_Stecke, O_Item_Dropable, P_G_In, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_In, "AD", V_G_Stecke, O_Item_Dropable, P_G_Ins, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_On, "AD", V_G_Stecke, O_Item_Dropable, P_G_Auf, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_On, "AD", V_G_Stecke, O_Item_Dropable, P_G_Aufs, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_At, "AD", V_G_Stecke, O_Item_Dropable, P_G_An, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_At, "AD", V_G_Stecke, O_Item_Dropable, P_G_Am, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_At, "AD", V_G_Stecke, O_Item_Dropable, P_G_Ans, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_Under, "AD", V_G_Stecke, O_Item_Dropable, P_G_Unter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_Behind, "AD", V_G_Stecke, O_Item_Dropable, P_G_Hinter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_Beside, "AD", V_G_Stecke, O_Item_Dropable, P_G_Neben, O_Item_Here);

            iff.InitIFParseSyntaxGCase(O_Put_In, "AD", V_G_Lege, O_Item_Dropable, P_G_In, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_In, "AD", V_G_Lege, O_Item_Dropable, P_G_Ins, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_On, "AD", V_G_Lege, O_Item_Dropable, P_G_Auf, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_On, "AD", V_G_Lege, O_Item_Dropable, P_G_Aufs, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_At, "AD", V_G_Lege, O_Item_Dropable, P_G_An, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_At, "AD", V_G_Lege, O_Item_Dropable, P_G_Am, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_At, "AD", V_G_Lege, O_Item_Dropable, P_G_Ans, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_Under, "AD", V_G_Lege, O_Item_Dropable, P_G_Unter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_Behind, "AD", V_G_Lege, O_Item_Dropable, P_G_Hinter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_Beside, "AD", V_G_Lege, O_Item_Dropable, P_G_Neben, O_Item_Here);

            iff.InitIFParseSyntaxGCase(O_Put_In, "AD", V_G_Lege, O_Item_Dropable, P_G_In, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Put_In, "AD", V_G_Lege, O_Item_Dropable, P_G_Ins, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Put_On, "AD", V_G_Lege, O_Item_Dropable, P_G_Auf, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Put_On, "AD", V_G_Lege, O_Item_Dropable, P_G_Aufs, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Put_At, "AD", V_G_Lege, O_Item_Dropable, P_G_An, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Put_At, "AD", V_G_Lege, O_Item_Dropable, P_G_Am, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Put_At, "AD", V_G_Lege, O_Item_Dropable, P_G_Ans, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Put_Under, "AD", V_G_Lege, O_Item_Dropable, P_G_Unter, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Put_Behind, "AD", V_G_Lege, O_Item_Dropable, P_G_Hinter, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Put_Beside, "AD", V_G_Lege, O_Item_Dropable, P_G_Neben, O_Item_Here, P_G_Ab);

            iff.InitIFParseSyntaxGCase(O_Put_In, "AD", V_G_Leg, O_Item_Dropable, P_G_In, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_In, "AD", V_G_Leg, O_Item_Dropable, P_G_Ins, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_On, "AD", V_G_Leg, O_Item_Dropable, P_G_Auf, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_On, "AD", V_G_Leg, O_Item_Dropable, P_G_Aufs, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_At, "AD", V_G_Leg, O_Item_Dropable, P_G_An, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_At, "AD", V_G_Leg, O_Item_Dropable, P_G_Am, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_At, "AD", V_G_Leg, O_Item_Dropable, P_G_Ans, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_Under, "AD", V_G_Leg, O_Item_Dropable, P_G_Unter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_Behind, "AD", V_G_Leg, O_Item_Dropable, P_G_Hinter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_Beside, "AD", V_G_Leg, O_Item_Dropable, P_G_Neben, O_Item_Here);

            iff.InitIFParseSyntaxGCase(O_Put_In, "AD", V_G_Leg, O_Item_Dropable, P_G_In, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Put_In, "AD", V_G_Leg, O_Item_Dropable, P_G_Ins, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Put_On, "AD", V_G_Leg, O_Item_Dropable, P_G_Auf, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Put_On, "AD", V_G_Leg, O_Item_Dropable, P_G_Aufs, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Put_At, "AD", V_G_Leg, O_Item_Dropable, P_G_An, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Put_At, "AD", V_G_Leg, O_Item_Dropable, P_G_Am, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Put_At, "AD", V_G_Leg, O_Item_Dropable, P_G_Ans, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Put_Under, "AD", V_G_Leg, O_Item_Dropable, P_G_Unter, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Put_Behind, "AD", V_G_Leg, O_Item_Dropable, P_G_Hinter, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Put_Beside, "AD", V_G_Leg, O_Item_Dropable, P_G_Neben, O_Item_Here);

            iff.InitIFParseSyntaxGCase(O_Put_In, "AD", VN_G_Stelle, O_Item_Dropable, P_G_In, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_In, "AD", VN_G_Stelle, O_Item_Dropable, P_G_In, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Put_In, "AD", VN_G_Stelle, O_Item_Dropable, P_G_Ins, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_In, "AD", VN_G_Stelle, O_Item_Dropable, P_G_Ins, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Put_On, "AD", VN_G_Stelle, O_Item_Dropable, P_G_Auf, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_On, "AD", VN_G_Stelle, O_Item_Dropable, P_G_Auf, O_Item_Here, P_G_Ab );
            iff.InitIFParseSyntaxGCase(O_Put_On, "AD", VN_G_Stelle, O_Item_Dropable, P_G_Aufs, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_On, "AD", VN_G_Stelle, O_Item_Dropable, P_G_Aufs, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Put_At, "AD", VN_G_Stelle, O_Item_Dropable, P_G_An, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_At, "AD", VN_G_Stelle, O_Item_Dropable, P_G_Am, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_At, "AD", VN_G_Stelle, O_Item_Dropable, P_G_Ans, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_At, "AD", VN_G_Stelle, O_Item_Dropable, P_G_An, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Put_At, "AD", VN_G_Stelle, O_Item_Dropable, P_G_Am, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Put_At, "AD", VN_G_Stelle, O_Item_Dropable, P_G_Ans, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Put_Under, "AD", VN_G_Stelle, O_Item_Dropable, P_G_Unter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_Under, "AD", VN_G_Stelle, O_Item_Dropable, P_G_Unter, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Put_Behind, "AD", VN_G_Stelle, O_Item_Dropable, P_G_Hinter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_Behind, "AD", VN_G_Stelle, O_Item_Dropable, P_G_Hinter, O_Item_Here, P_G_Ab );
            iff.InitIFParseSyntaxGCase(O_Put_Beside, "AD", VN_G_Stelle, O_Item_Dropable, P_G_Neben, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_Beside, "AD", VN_G_Stelle, O_Item_Dropable, P_G_Neben, O_Item_Here, P_G_Ab);

            iff.InitIFParseSyntaxGCase(O_Put_In, "AD", V_G_Stell, O_Item_Dropable, P_G_In, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_In, "AD", V_G_Stell, O_Item_Dropable, P_G_Ins, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_On, "AD", V_G_Stell, O_Item_Dropable, P_G_Auf, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_On, "AD", V_G_Stell, O_Item_Dropable, P_G_Aufs, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_At, "AD", V_G_Stell, O_Item_Dropable, P_G_An, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_At, "AD", V_G_Stell, O_Item_Dropable, P_G_Am, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_At, "AD", V_G_Stell, O_Item_Dropable, P_G_Ans, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_Under, "AD", V_G_Stell, O_Item_Dropable, P_G_Unter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_Behind, "AD", V_G_Stell, O_Item_Dropable, P_G_Hinter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Put_Beside, "AD", V_G_Stell, O_Item_Dropable, P_G_Neben, O_Item_Here);

            iff.InitIFParseSyntaxGCase(O_Put_In, "AD", V_G_Stell, O_Item_Dropable, P_G_In, O_Item_Here, P_G_Ab );
            iff.InitIFParseSyntaxGCase(O_Put_In, "AD", V_G_Stell, O_Item_Dropable, P_G_Ins, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Put_On, "AD", V_G_Stell, O_Item_Dropable, P_G_Auf, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Put_On, "AD", V_G_Stell, O_Item_Dropable, P_G_Aufs, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Put_At, "AD", V_G_Stell, O_Item_Dropable, P_G_An, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Put_At, "AD", V_G_Stell, O_Item_Dropable, P_G_Am, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Put_At, "AD", V_G_Stell, O_Item_Dropable, P_G_Ans, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Put_Under, "AD", V_G_Stell, O_Item_Dropable, P_G_Unter, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Put_Behind, "AD", V_G_Stell, O_Item_Dropable, P_G_Hinter, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Put_Beside, "AD", V_G_Stell, O_Item_Dropable, P_G_Neben, O_Item_Here, P_G_Ab);


            iff.InitIFParseSyntaxG(O_Test, V_G_Test);
            iff.InitIFParseSyntaxG(O_Press, V_G_Presse, O_Item_Pressable);
            iff.InitIFParseSyntaxG(O_Press, V_G_Press, O_Item_Pressable);
            iff.InitIFParseSyntaxG(O_Press, V_G_Druecke, O_Item_Pressable);
            iff.InitIFParseSyntaxG(O_Press, V_G_Drueck, O_Item_Pressable);

            iff.InitIFParseSyntaxG(O_Press, V_G_Presse, P_G_Gegen, O_Item_Pressable);
            iff.InitIFParseSyntaxG(O_Press, V_G_Press, P_G_Gegen, O_Item_Pressable);
            iff.InitIFParseSyntaxG(O_Press, V_G_Druecke, P_G_Gegen, O_Item_Pressable);
            iff.InitIFParseSyntaxG(O_Press, V_G_Drueck, P_G_Gegen, O_Item_Pressable);

            iff.InitIFParseSyntaxG(O_Press, V_G_Presse, P_G_Auf, O_Item_Pressable);
            iff.InitIFParseSyntaxG(O_Press, V_G_Press, P_G_Auf, O_Item_Pressable);
            iff.InitIFParseSyntaxG(O_Press, V_G_Druecke, P_G_Auf, O_Item_Pressable);
            iff.InitIFParseSyntaxG(O_Press, V_G_Drueck, P_G_Auf, O_Item_Pressable);

            iff.InitIFParseSyntaxG(O_Press, V_G_Presse, P_G_Aufs, O_Item_Pressable);
            iff.InitIFParseSyntaxG(O_Press, V_G_Press, P_G_Aufs, O_Item_Pressable);
            iff.InitIFParseSyntaxG(O_Press, V_G_Druecke, P_G_Aufs, O_Item_Pressable);
            iff.InitIFParseSyntaxG(O_Press, V_G_Drueck, P_G_Aufs, O_Item_Pressable);

            iff.InitIFParseSyntaxG(O_Touch, V_G_Beruehre, O_Item_Touchable);
            iff.InitIFParseSyntaxG(O_Touch, V_G_Beruehr, O_Item_Touchable);
            iff.InitIFParseSyntaxGCase(O_Touch_With, "AD", V_G_Beruehre, O_Item_Touchable, P_G_Mit, O_Item_TouchTool);
            iff.InitIFParseSyntaxGCase(O_Touch_With, "AD", V_G_Beruehr, O_Item_Touchable, P_G_Mit, O_Item_TouchTool);
            iff.InitIFParseSyntaxG(O_Push, V_G_Schiebe, O_Item_Pushable);
            iff.InitIFParseSyntaxG(O_Push, V_G_Schieb, O_Item_Pushable);
            iff.InitIFParseSyntaxG(O_Push, V_G_Schiebe, O_Item_Pushable, P_G_Weg);
            iff.InitIFParseSyntaxG(O_Push, V_G_Schieb, O_Item_Pushable, P_G_Weg);
            iff.InitIFParseSyntaxG(O_Push, V_G_Schiebe, O_Item_Pushable, P_G_Beiseite);
            iff.InitIFParseSyntaxG(O_Push, V_G_Schieb, O_Item_Pushable, P_G_Beiseite);
            iff.InitIFParseSyntaxG(O_Push_Up, V_G_Schiebe, O_Item_Pushable, P_G_Nach, V_G_Oben);
            iff.InitIFParseSyntaxG(O_Push_Up, V_G_Schieb, O_Item_Pushable, P_G_Nach, V_G_Oben);
            iff.InitIFParseSyntaxG(O_Push_To, V_G_Schiebe, O_Item_Pushable, P_G_Nach, O_Item_Pushtarget);
            iff.InitIFParseSyntaxG(O_Push_To, V_G_Schiebe, O_Item_Pushable, P_G_Zu, O_Item_Pushtarget);
            iff.InitIFParseSyntaxG(O_Push_To, V_G_Schiebe, O_Item_Pushable, P_G_Zum, O_Item_Pushtarget);
            iff.InitIFParseSyntaxG(O_Push_To, V_G_Schiebe, O_Item_Pushable, P_G_Zur, O_Item_Pushtarget);
            iff.InitIFParseSyntaxG(O_Push_To, V_G_Schiebe, O_Item_Pushable, P_G_In, O_Item_Pushtarget);
            iff.InitIFParseSyntaxGCase(O_Push_With, "AD", V_G_Schiebe, O_Item_Pushable, P_G_Mit, O_Item_Pushtool);
            iff.InitIFParseSyntaxGCase(O_Push_Aside, "AD", V_G_Schiebe, O_Item_Pushable, P_G_Mit, O_Item_Pushtool, P_G_Weg );
            iff.InitIFParseSyntaxGCase(O_Push_Aside, "AD", V_G_Schiebe, O_Item_Pushable, P_G_Mit, O_Item_Pushtool, P_G_Beiseite);
            iff.InitIFParseSyntaxGCase(O_Push_Aside, "AD", V_G_Schiebe, O_Item_Pushable, P_G_Weg, P_G_Mit, O_Item_Pushtool );
            iff.InitIFParseSyntaxG(O_Push_To, V_G_Schieb, O_Item_Pushable, P_G_Nach, O_Item_Pushtarget);
            iff.InitIFParseSyntaxG(O_Push_To, V_G_Schieb, O_Item_Pushable, P_G_Zu, O_Item_Pushtarget);
            iff.InitIFParseSyntaxG(O_Push_To, V_G_Schieb, O_Item_Pushable, P_G_Zum, O_Item_Pushtarget);
            iff.InitIFParseSyntaxG(O_Push_To, V_G_Schieb, O_Item_Pushable, P_G_Zur, O_Item_Pushtarget);
            iff.InitIFParseSyntaxG(O_Push_To, V_G_Schieb, O_Item_Pushable, P_G_In, O_Item_Pushtarget);
            iff.InitIFParseSyntaxGCase(O_Push_With, "AD", V_G_Schieb, O_Item_Pushable, P_G_Mit, O_Item_Pushtool);
            iff.InitIFParseSyntaxGCase(O_Push_Aside, "AD", V_G_Schieb, O_Item_Pushable, P_G_Mit, O_Item_Pushtool, P_G_Weg);
            iff.InitIFParseSyntaxGCase(O_Push_Aside, "AD", V_G_Schieb, O_Item_Pushable, P_G_Mit, O_Item_Pushtool, P_G_Beiseite);
            iff.InitIFParseSyntaxGCase(O_Push_Aside, "AD", V_G_Schieb, O_Item_Pushable, P_G_Weg, P_G_Mit, O_Item_Pushtool);
            iff.InitIFParseSyntaxG(O_Read, V_G_Lese, O_Item_Readable);
            iff.InitIFParseSyntaxGCase(O_Read_With, "AD", V_G_Lese, O_Item_Readable, P_G_Mit, O_Item_Readtool);
            iff.InitIFParseSyntaxG(O_Read, V_G_Lies, O_Item_Readable);
            iff.InitIFParseSyntaxGCase(O_Read_With, "AD", V_G_Lies, O_Item_Readable, P_G_Mit, O_Item_Readtool);
            iff.InitIFParseSyntaxG(O_Pick, V_G_Pfluecke, O_Item_Pickable);
            iff.InitIFParseSyntaxG(O_Pick, V_G_Pflueck, O_Item_Pickable);
            iff.InitIFParseSyntaxG(O_Pull, V_G_Ziehe, O_Item_Pullable);
            iff.InitIFParseSyntaxG(O_Disable, V_G_Deaktiviere, O_Item_Here);
            iff.InitIFParseSyntaxG(O_Disable, V_G_Deaktivier, O_Item_Here);
            iff.InitIFParseSyntaxG(O_Pull_To, V_G_Ziehe, O_Item_Pullable, P_G_Zu, O_Item_Here);
            iff.InitIFParseSyntaxG(O_Pull_To, V_G_Zieh, O_Item_Pullable, P_G_Zu, O_Item_Here);
            iff.InitIFParseSyntaxG(O_Pull_To, V_G_Ziehe, O_Item_Pullable, P_G_Zum, O_Item_Here);
            iff.InitIFParseSyntaxG(O_Pull_To, V_G_Zieh, O_Item_Pullable, P_G_Zum, O_Item_Here);
            iff.InitIFParseSyntaxG(O_Seal_With, V_G_Verschliesse, O_Item_Coverable, P_G_Mit, O_Item_CoverTool);
            iff.InitIFParseSyntaxG(O_Seal_With, V_G_Verschliess, O_Item_Coverable, P_G_Mit, O_Item_CoverTool);
            iff.InitIFParseSyntaxG(O_Unwind, V_G_Wickle, O_Item_Here);
            iff.InitIFParseSyntaxG(O_Unwind, V_G_Wickel, O_Item_Here);
            iff.InitIFParseSyntaxG(O_Unwind, V_G_Wickle, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxG(O_Unwind, V_G_Wickel, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxG(O_Unwind, V_G_Rolle, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxG(O_Unwind, V_G_Roll, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxG(O_Pull, V_G_Ziehe, P_G_An, O_Item_Pullable);
            iff.InitIFParseSyntaxG(O_Pull, V_G_Ziehe, P_G_Am, O_Item_Pullable);
            iff.InitIFParseSyntaxG(O_Pull, V_G_Ziehe, P_G_Ans, O_Item_Pullable);
            iff.InitIFParseSyntaxG(O_Pull, V_G_Ziehe, O_Item_Pullable, P_G_Herunter);
            iff.InitIFParseSyntaxG(O_Pull, V_G_Ziehe, O_Item_Pullable, V_G_Hinunter);
            iff.InitIFParseSyntaxG(O_Pull_Out, V_G_Ziehe, O_Item_Pullable, P_G_Heraus);
            iff.InitIFParseSyntaxG(O_Pull_Out_Of, V_G_Ziehe, O_Item_Pullable, P_G_Aus, O_Item_Here, P_G_Heraus);

            iff.InitIFParseSyntaxG(O_Pull, V_G_Zieh, O_Item_Pullable);
            iff.InitIFParseSyntaxG(O_Pull, V_G_Zieh, P_G_An, O_Item_Pullable);
            iff.InitIFParseSyntaxG(O_Pull, V_G_Zieh, P_G_Am, O_Item_Pullable);
            iff.InitIFParseSyntaxG(O_Pull, V_G_Zieh, P_G_Ans, O_Item_Pullable);
            iff.InitIFParseSyntaxG(O_Pull, V_G_Zieh, O_Item_Pullable, P_G_Herunter);
            iff.InitIFParseSyntaxG(O_Pull, V_G_Zieh, O_Item_Pullable, V_G_Hinunter);
            iff.InitIFParseSyntaxG(O_Pull_Out, V_G_Zieh, O_Item_Pullable, P_G_Heraus);
            iff.InitIFParseSyntaxG(O_Pull_Out_Of, V_G_Zieh, O_Item_Pullable, P_G_Aus, O_Item_Here, P_G_Heraus);

            iff.InitIFParseSyntaxG(O_Dress, V_G_Ziehe, O_Item_Dressable, P_G_An);
            iff.InitIFParseSyntaxG(O_Dress, V_G_Zieh, O_Item_Dressable, P_G_An);
            iff.InitIFParseSyntaxG(O_Dress, V_G_Ziehe, O_Item_Dressable, P_G_Auf);
            iff.InitIFParseSyntaxG(O_Dress, V_G_Zieh, O_Item_Dressable, P_G_Auf);
            iff.InitIFParseSyntaxG(O_Dress, V_G_Trage, O_Item_Dressable);
            iff.InitIFParseSyntaxG(O_Dress, V_G_Setze, O_Item_Dressable, P_G_Auf);
            iff.InitIFParseSyntaxG(O_Dress, V_G_Setz, O_Item_Dressable, P_G_Auf);
            iff.InitIFParseSyntaxG(O_Dress, V_G_Trag, O_Item_Dressable);
            iff.InitIFParseSyntaxG(O_Undress, V_G_Zieh, O_Item_Dressed, P_G_Aus);
            iff.InitIFParseSyntaxG(O_Undress, V_G_Ziehe, O_Item_Dressed, P_G_Aus);
            iff.InitIFParseSyntaxG(O_Undress, V_G_Setze, O_Item_Dressable, P_G_Ab);
            iff.InitIFParseSyntaxG(O_Undress, V_G_Setz, O_Item_Dressable, P_G_Ab);

            iff.InitIFParseSyntaxGCase(O_Item_MC, "AD", O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Item_MC_Ground, "AD", O_Item_Takeable, P_G_Auf, O_Global_Item_Ground);
            iff.InitIFParseSyntaxGCase(O_Item_MC_Ground, "AD", O_Item_Takeable, P_G_Von, O_Global_Item_Ground);
            iff.InitIFParseSyntaxGCase(O_Item_MC_Ground, "AD", O_Item_Takeable, P_G_Vom, O_Global_Item_Ground);
            iff.InitIFParseSyntaxGCase(O_Item_MC_Inv, "AD", O_Item_Dropable, P_G_Im, O_Global_Item_Inv);
            iff.InitIFParseSyntaxGCase(O_Item_MC_Inv, "AD", O_Item_Dropable, P_G_In, O_Global_Item_Inv);
            iff.InitIFParseSyntaxGCase(O_Item_MC_Inv, "AD", O_Item_Dropable, P_G_Ins, O_Global_Item_Inv);
            iff.InitIFParseSyntaxGCase(O_Item_MC_Inv, "AD", O_Item_Dropable, P_G_Aus, O_Global_Item_Inv);
            iff.InitIFParseSyntaxGCase(O_Item_MC_Off, "AD", O_Item_On, P_G_Auf, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Item_MC_Off, "AD", O_Item_On, P_G_Aus, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Item_MC_Out, "AD", O_Item_In, P_G_Aus, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Item_MC_Out, "AD", O_Item_In, P_G_In, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Item_MC_Out, "AD", O_Item_In, P_G_Ins, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Item_MC_From, "AD", O_Item_At, P_G_An, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Item_MC_From, "AD", O_Item_At, P_G_Am, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Item_MC_From, "AD", O_Item_At, P_G_Ans, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Item_MC_From, "AD", O_Item_At, P_G_Von, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Item_MC_From, "AD", O_Item_At, P_G_Vom, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Item_MC_Behind, "AD", O_Item_Behind, P_G_Hinter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Item_MC_Under, "AD", O_Item_Under, P_G_Unter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Turn_To_Number, "AD", V_G_Drehe, O_Item_Here, P_G_Zu, O_Number);
            iff.InitIFParseSyntaxGCase(O_Turn_To_Number, "AD", V_G_Drehe, O_Item_Here, P_G_Zum, O_Number);
            iff.InitIFParseSyntaxGCase(O_Turn_To_Number, "AD", V_G_Drehe, O_Item_Here, P_G_Zur, O_Number);
            // From: At --> an, von
            // Out: In --> in, aus
            // Off: On --> auf, aus
            iff.InitIFParseSyntaxGCase(O_Take_Ground, "AD", V_G_Nimm, O_Item_Takeable, P_G_Auf, O_Global_Item_Ground);
            iff.InitIFParseSyntaxGCase(O_Take_Ground, "AD", V_G_Nimm, O_Item_Takeable, P_G_Von, O_Global_Item_Ground);
            iff.InitIFParseSyntaxGCase(O_Take_Ground, "AD", V_G_Nimm, O_Item_Takeable, P_G_Vom, O_Global_Item_Ground);
           iff.InitIFParseSyntaxGCase(O_Take_From, "AD", V_G_Nimm, O_Item_Here, P_G_Von, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Take_From, "AD", V_G_Nimm, O_Item_Here, P_G_Von, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Take_From, "AD", V_G_Nimm, O_Item_Here, P_G_Vom, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Take_From, "AD", V_G_Nimm, O_Item_Here, P_G_Vom, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Take_From, "AD", V_G_Nimm, O_Item_Here, P_G_An, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Take_From, "AD", V_G_Nimm, O_Item_Here, P_G_Am, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Take_From, "AD", V_G_Nimm, O_Item_Here, P_G_An, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Take_From, "AD", V_G_Nimm, O_Item_Here, P_G_Am, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Take_Out, "AD", V_G_Nimm, O_Item_Here, P_G_Aus, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Take_Out, "AD", V_G_Nimm, O_Item_Here, P_G_In, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Take_Out, "AD", V_G_Nimm, O_Item_Here, P_G_Im, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Take_Off, "AD", V_G_Nimm, O_Item_Here, P_G_Auf, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Take_Off, "AD", V_G_Nimm, O_Item_Here, P_G_Auf, O_Item_Here, P_G_Herunter);
            iff.InitIFParseSyntaxGCase(O_Take_Off, "AD", V_G_Nimm, O_Item_Here, P_G_Aus, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Take_Off, "AD", V_G_Nimm, O_Item_Here, P_G_Aus, O_Item_Here, P_G_Herunter);
            iff.InitIFParseSyntaxGCase(O_Take_Behind, "AD", V_G_Nimm, O_Item_Here, P_G_Hinter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Take_Under, "AD", V_G_Nimm, O_Item_Here, P_G_Unter, O_Item_Here);

            iff.InitIFParseSyntaxGCase(O_Take_Ground, "AD", V_G_Nehme, O_Item_Takeable, P_G_Auf, O_Global_Item_Ground);
            iff.InitIFParseSyntaxGCase(O_Take_Ground, "AD", V_G_Nehme, O_Item_Takeable, P_G_Von, O_Global_Item_Ground);
            iff.InitIFParseSyntaxGCase(O_Take_Ground, "AD", V_G_Nehme, O_Item_Takeable, P_G_Vom, O_Global_Item_Ground);
            iff.InitIFParseSyntaxGCase(O_Take_From, "AD", V_G_Nehme, O_Item_Here, P_G_Von, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Take_From, "AD", V_G_Nehme, O_Item_Here, P_G_Von, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Take_From, "AD", V_G_Nehme, O_Item_Here, P_G_Vom, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Take_From, "AD", V_G_Nehme, O_Item_Here, P_G_Vom, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Take_From, "AD", V_G_Nehme, O_Item_Here, P_G_An, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Take_From, "AD", V_G_Nehme, O_Item_Here, P_G_Am, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Take_From, "AD", V_G_Nehme, O_Item_Here, P_G_An, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Take_From, "AD", V_G_Nehme, O_Item_Here, P_G_Am, O_Item_Here, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Take_Out, "AD", V_G_Nehme, O_Item_Here, P_G_Aus, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Take_Out, "AD", V_G_Nehme, O_Item_Here, P_G_In, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Take_Out, "AD", V_G_Nehme, O_Item_Here, P_G_Im, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Take_Off, "AD", V_G_Nehme, O_Item_Here, P_G_Auf, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Take_Off, "AD", V_G_Nehme, O_Item_Here, P_G_Auf, O_Item_Here, P_G_Herunter);
            iff.InitIFParseSyntaxGCase(O_Take_Off, "AD", V_G_Nehme, O_Item_On, P_G_Aus, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Take_Off, "AD", V_G_Nehme, O_Item_On, P_G_Aus, O_Item_Here, P_G_Herunter);
            iff.InitIFParseSyntaxGCase(O_Take_Behind, "AD", V_G_Nehme, O_Item_Behind, P_G_Hinter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Take_Under, "AD", V_G_Nehme, O_Item_Under, P_G_Unter, O_Item_Here);

            iff.InitIFParseSyntaxG(O_Eat, V_G_Iss, O_Item_Eatable);
            iff.InitIFParseSyntaxG(O_Drink, V_G_Trink, O_Item_Drinkable);
            iff.InitIFParseSyntaxG(O_Drink, V_G_Trinke, O_Item_Drinkable);

            iff.InitIFParseSyntaxGCase(O_Unlock_With, "AD", V_G_Schliesse, O_Item_Lock, P_G_Mit, O_Item_Key, P_G_Auf);
            iff.InitIFParseSyntaxGCase(O_Lock_With, "AD", V_G_Schliesse, O_Item_Lock, P_G_Mit, O_Item_Key, P_G_Zu);
            iff.InitIFParseSyntaxGCase(O_Lock_With, "AD", V_G_Schliesse, O_Item_Lock, P_G_Mit, O_Item_Key);

            iff.InitIFParseSyntaxG(O_Restart, V_G_Neustart);
            iff.InitIFParseSyntaxG(O_Restart_NoAsk, V_G_Neustart, P_G_Sofort);
            iff.InitIFParseSyntaxG(O_Restart_NoAskGerman, V_G_Neustart, V_G_Deutsch);
            iff.InitIFParseSyntaxG(O_Restart_NoAskEnglish, V_G_Neustart, V_G_Englisch);

            iff.InitIFParseSyntaxG(O_Restart, V_G_Restart);
            iff.InitIFParseSyntaxG(O_Restart_NoAsk, V_G_Restart, P_G_Sofort);
            iff.InitIFParseSyntaxG(O_Restart_NoAskGerman, V_G_Restart, V_G_Deutsch);
            iff.InitIFParseSyntaxG(O_Restart_NoAskEnglish, V_G_Restart, V_G_Englisch);

            iff.InitIFParseSyntaxG(O_Save, V_G_Save);
            iff.InitIFParseSyntaxG(O_Save, V_G_Speichern);
            iff.InitIFParseSyntaxG(O_Save, NV_G_Speicher);
            iff.InitIFParseSyntaxG(O_Load, V_G_Load);
            iff.InitIFParseSyntaxG(O_Load, NV_G_Laden);
            iff.InitIFParseSyntaxG(O_Load, NV_G_Lade);
            iff.InitIFParseSyntaxG(O_Manual, V_G_Anleitung);

            iff.InitIFParseSyntaxG(O_Info, V_G_Info);
            iff.InitIFParseSyntaxG(O_Info, V_G_Ueber);
            iff.InitIFParseSyntaxG(O_Score, V_G_Score);
            iff.InitIFParseSyntaxG(O_Wait, V_G_Warte);
            iff.InitIFParseSyntaxG(O_Wait, V_G_Z);

            iff.InitIFParseSyntaxG(O_Climb_Through, V_G_Klettere, P_G_Durch, O_Item_Climbthroughable);
            iff.InitIFParseSyntaxG(O_Climb_Through, V_G_Kletter, P_G_Durch, O_Item_Climbthroughable);
            iff.InitIFParseSyntaxG(O_Climb_Through, V_G_Klettere, P_G_Durchs, O_Item_Climbthroughable);
            iff.InitIFParseSyntaxG(O_Climb_Through, V_G_Kletter, P_G_Durchs, O_Item_Climbthroughable);
            iff.InitIFParseSyntaxG(O_Climb, V_G_Klettere, O_Item_Climbable);
            iff.InitIFParseSyntaxG(O_Climb, V_G_Kletter, O_Item_Climbable);
            iff.InitIFParseSyntaxG(O_Climb, V_G_Steig, O_Item_Climbable);
            iff.InitIFParseSyntaxG(O_Climb, V_G_Steige, O_Item_Climbable);
            iff.InitIFParseSyntaxG(O_Climb, V_G_Klettere, P_G_Zu, O_Item_Climbable);
            iff.InitIFParseSyntaxG(O_Climb, V_G_Kletter, P_G_Zu, O_Item_Climbable);
            iff.InitIFParseSyntaxG(O_Climb, V_G_Klettere, P_G_Zum, O_Item_Climbable);
            iff.InitIFParseSyntaxG(O_Climb, V_G_Kletter, P_G_Zum, O_Item_Climbable);
            iff.InitIFParseSyntaxG(O_Climb, V_G_Klettere, P_G_Zur, O_Item_Climbable);
            iff.InitIFParseSyntaxG(O_Climb, V_G_Kletter, P_G_Zur, O_Item_Climbable);
            iff.InitIFParseSyntaxG(O_Climb_Up, V_G_Klettere, O_Item_Climbupable, AV_G_Hoch);
            iff.InitIFParseSyntaxG(O_Climb_Up, V_G_Kletter, O_Item_Climbupable, AV_G_Hoch);
            iff.InitIFParseSyntaxG(O_Climb_Up, V_G_Klettere, P_G_An, O_Item_Climbupable, AV_G_Hoch);
            iff.InitIFParseSyntaxG(O_Climb_Up, V_G_Kletter, P_G_An, O_Item_Climbupable, AV_G_Hoch);
            iff.InitIFParseSyntaxG(O_Climb_Up, V_G_Klettere, P_G_Am, O_Item_Climbupable, AV_G_Hoch);
            iff.InitIFParseSyntaxG(O_Climb_Up, V_G_Kletter, P_G_Am, O_Item_Climbupable, AV_G_Hoch);
            iff.InitIFParseSyntaxG(O_Climb_Up, V_G_Klettere, P_G_Ans, O_Item_Climbupable, AV_G_Hoch);
            iff.InitIFParseSyntaxG(O_Climb_Up, V_G_Kletter, P_G_Ans, O_Item_Climbupable, AV_G_Hoch);
            iff.InitIFParseSyntaxG(O_Climb_Up, V_G_Steige, O_Item_Climbupable, AV_G_Hoch);
            iff.InitIFParseSyntaxG(O_Climb_Up, V_G_Steig, O_Item_Climbupable, AV_G_Hoch);
            iff.InitIFParseSyntaxG(O_Climb_Up, V_G_Klettere, O_Item_Climbupable, VP_G_Hinauf);
            iff.InitIFParseSyntaxG(O_Climb_Up, V_G_Kletter, O_Item_Climbupable, VP_G_Hinauf);
            iff.InitIFParseSyntaxG(O_Climb_Up, V_G_Steige, O_Item_Climbupable, VP_G_Hinauf);
            iff.InitIFParseSyntaxG(O_Climb_Up, V_G_Steig, O_Item_Climbupable, VP_G_Hinauf);

            iff.InitIFParseSyntaxG(O_Climb_Up, V_G_Klettere, P_G_Zu, O_Item_Climbupable, AV_G_Hoch);
            iff.InitIFParseSyntaxG(O_Climb_Up, V_G_Kletter, P_G_Zu, O_Item_Climbupable, AV_G_Hoch);
            iff.InitIFParseSyntaxG(O_Climb_Up, V_G_Steige, P_G_Zu, O_Item_Climbupable, AV_G_Hoch);
            iff.InitIFParseSyntaxG(O_Climb_Up, V_G_Steig, P_G_Zu, O_Item_Climbupable, AV_G_Hoch);
            iff.InitIFParseSyntaxG(O_Climb_Up, V_G_Klettere, P_G_Zu, O_Item_Climbupable, VP_G_Hinauf);
            iff.InitIFParseSyntaxG(O_Climb_Up, V_G_Kletter, P_G_Zu, O_Item_Climbupable, VP_G_Hinauf);
            iff.InitIFParseSyntaxG(O_Climb_Up, V_G_Steige, P_G_Zu, O_Item_Climbupable, VP_G_Hinauf);
            iff.InitIFParseSyntaxG(O_Climb_Up, V_G_Steig, P_G_Zu, O_Item_Climbupable, VP_G_Hinauf);

            iff.InitIFParseSyntaxG(O_Climb_Up, V_G_Klettere, P_G_Zum, O_Item_Climbupable, AV_G_Hoch);
            iff.InitIFParseSyntaxG(O_Climb_Up, V_G_Kletter, P_G_Zum, O_Item_Climbupable, AV_G_Hoch);
            iff.InitIFParseSyntaxG(O_Climb_Up, V_G_Steige, P_G_Zum, O_Item_Climbupable, AV_G_Hoch);
            iff.InitIFParseSyntaxG(O_Climb_Up, V_G_Steig, P_G_Zum, O_Item_Climbupable, AV_G_Hoch);
            iff.InitIFParseSyntaxG(O_Climb_Up, V_G_Klettere, P_G_Zum, O_Item_Climbupable, VP_G_Hinauf);
            iff.InitIFParseSyntaxG(O_Climb_Up, V_G_Kletter, P_G_Zum, O_Item_Climbupable, VP_G_Hinauf);
            iff.InitIFParseSyntaxG(O_Climb_Up, V_G_Steige, P_G_Zum, O_Item_Climbupable, VP_G_Hinauf);
            iff.InitIFParseSyntaxG(O_Climb_Up, V_G_Steig, P_G_Zum, O_Item_Climbupable, VP_G_Hinauf);

            iff.InitIFParseSyntaxG(O_Climb_Up, V_G_Klettere, P_G_Zur, O_Item_Climbupable, AV_G_Hoch);
            iff.InitIFParseSyntaxG(O_Climb_Up, V_G_Kletter, P_G_Zur, O_Item_Climbupable, AV_G_Hoch);
            iff.InitIFParseSyntaxG(O_Climb_Up, V_G_Steige, P_G_Zur, O_Item_Climbupable, AV_G_Hoch);
            iff.InitIFParseSyntaxG(O_Climb_Up, V_G_Steig, P_G_Zur, O_Item_Climbupable, AV_G_Hoch);
            iff.InitIFParseSyntaxG(O_Climb_Up, V_G_Klettere, P_G_Zur, O_Item_Climbupable, VP_G_Hinauf);
            iff.InitIFParseSyntaxG(O_Climb_Up, V_G_Kletter, P_G_Zur, O_Item_Climbupable, VP_G_Hinauf);
            iff.InitIFParseSyntaxG(O_Climb_Up, V_G_Steige, P_G_Zur, O_Item_Climbupable, VP_G_Hinauf);
            iff.InitIFParseSyntaxG(O_Climb_Up, V_G_Steig, P_G_Zur, O_Item_Climbupable, VP_G_Hinauf);

            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Klettere, O_Item_Climbdownable, PV_G_Runter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Kletter, O_Item_Climbdownable, PV_G_Runter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Steige, O_Item_Climbdownable, PV_G_Runter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Steig, O_Item_Climbdownable, PV_G_Runter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Klettere, O_Item_Climbdownable, V_G_Hinunter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Kletter, O_Item_Climbdownable, V_G_Hinunter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Steige, O_Item_Climbdownable, V_G_Hinunter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Steig, O_Item_Climbdownable, V_G_Hinunter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Klettere, O_Item_Climbdownable, P_G_Herunter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Kletter, O_Item_Climbdownable, P_G_Herunter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Steige, O_Item_Climbdownable, P_G_Herunter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Steig, O_Item_Climbdownable, P_G_Herunter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Klettere, O_Item_Climbdownable, P_G_Hinab);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Kletter, O_Item_Climbdownable, P_G_Hinab);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Steige, O_Item_Climbdownable, P_G_Hinab);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Steig, O_Item_Climbdownable, P_G_Hinab);

            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Klettere, P_G_Zu, O_Item_Climbdownable, PV_G_Runter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Kletter, P_G_Zu, O_Item_Climbdownable, PV_G_Runter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Steige, P_G_Zu, O_Item_Climbdownable, PV_G_Runter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Steig, P_G_Zu, O_Item_Climbdownable, PV_G_Runter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Klettere, P_G_Zu, O_Item_Climbdownable, V_G_Hinunter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Kletter, P_G_Zu, O_Item_Climbdownable, V_G_Hinunter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Steige, P_G_Zu, O_Item_Climbdownable, V_G_Hinunter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Steig, P_G_Zu, O_Item_Climbdownable, V_G_Hinunter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Klettere, P_G_Zu, O_Item_Climbdownable, P_G_Herunter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Kletter, P_G_Zu, O_Item_Climbdownable, P_G_Herunter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Steige, P_G_Zu, O_Item_Climbdownable, P_G_Herunter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Steig, P_G_Zu, O_Item_Climbdownable, P_G_Herunter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Klettere, P_G_Zu, O_Item_Climbdownable, P_G_Hinab);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Kletter, P_G_Zu, O_Item_Climbdownable, P_G_Hinab);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Steige, P_G_Zu, O_Item_Climbdownable, P_G_Hinab);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Steig, P_G_Zu, O_Item_Climbdownable, P_G_Hinab);

            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Klettere, P_G_Zum, O_Item_Climbdownable, PV_G_Runter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Kletter, P_G_Zum, O_Item_Climbdownable, PV_G_Runter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Steige, P_G_Zum, O_Item_Climbdownable, PV_G_Runter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Steig, P_G_Zum, O_Item_Climbdownable, PV_G_Runter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Klettere, P_G_Zum, O_Item_Climbdownable, V_G_Hinunter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Kletter, P_G_Zum, O_Item_Climbdownable, V_G_Hinunter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Steige, P_G_Zum, O_Item_Climbdownable, V_G_Hinunter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Steig, P_G_Zum, O_Item_Climbdownable, V_G_Hinunter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Klettere, P_G_Zum, O_Item_Climbdownable, P_G_Herunter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Kletter, P_G_Zum, O_Item_Climbdownable, P_G_Herunter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Steige, P_G_Zum, O_Item_Climbdownable, P_G_Herunter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Steig, P_G_Zum, O_Item_Climbdownable, P_G_Herunter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Klettere, P_G_Zum, O_Item_Climbdownable, P_G_Hinab);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Kletter, P_G_Zum, O_Item_Climbdownable, P_G_Hinab);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Steige, P_G_Zum, O_Item_Climbdownable, P_G_Hinab);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Steig, P_G_Zum, O_Item_Climbdownable, P_G_Hinab);

            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Klettere, P_G_Zur, O_Item_Climbdownable, PV_G_Runter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Kletter, P_G_Zur, O_Item_Climbdownable, PV_G_Runter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Steige, P_G_Zur, O_Item_Climbdownable, PV_G_Runter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Steig, P_G_Zur, O_Item_Climbdownable, PV_G_Runter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Klettere, P_G_Zur, O_Item_Climbdownable, V_G_Hinunter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Kletter, P_G_Zur, O_Item_Climbdownable, V_G_Hinunter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Steige, P_G_Zur, O_Item_Climbdownable, V_G_Hinunter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Steig, P_G_Zur, O_Item_Climbdownable, V_G_Hinunter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Klettere, P_G_Zur, O_Item_Climbdownable, P_G_Herunter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Kletter, P_G_Zur, O_Item_Climbdownable, P_G_Herunter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Steige, P_G_Zur, O_Item_Climbdownable, P_G_Herunter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Steig, P_G_Zur, O_Item_Climbdownable, P_G_Herunter);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Klettere, P_G_Zur, O_Item_Climbdownable, P_G_Hinab);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Kletter, P_G_Zur, O_Item_Climbdownable, P_G_Hinab);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Steige, P_G_Zur, O_Item_Climbdownable, P_G_Hinab);
            iff.InitIFParseSyntaxG(O_Climb_Down, V_G_Steig, P_G_Zur, O_Item_Climbdownable, P_G_Hinab);

            iff.InitIFParseSyntaxGCase(O_Climb_In, "AD", V_G_Klettere, P_G_In, O_Item_Climbinable);
            iff.InitIFParseSyntaxGCase(O_Climb_In, "AD", V_G_Kletter, P_G_In, O_Item_Climbinable);
            iff.InitIFParseSyntaxGCase(O_Climb_In, "AD", V_G_Klettere, P_G_Ins, O_Item_Climbinable);
            iff.InitIFParseSyntaxGCase(O_Climb_In, "AD", V_G_Kletter, P_G_Ins, O_Item_Climbinable);
            iff.InitIFParseSyntaxGCase(O_Climb_In, "AD", V_G_Steige, P_G_In, O_Item_Climbinable);
            iff.InitIFParseSyntaxGCase(O_Climb_In, "AD", V_G_Steig, P_G_In, O_Item_Climbinable);
            iff.InitIFParseSyntaxGCase(O_Climb_In, "AD", V_G_Steige, P_G_Ins, O_Item_Climbinable);
            iff.InitIFParseSyntaxGCase(O_Climb_In, "AD", V_G_Steig, P_G_Ins, O_Item_Climbinable);

            iff.InitIFParseSyntaxGCase(O_Climb_On, "AD", V_G_Klettere, P_G_Auf, O_Item_Climbonable);
            iff.InitIFParseSyntaxGCase(O_Climb_On, "AD", V_G_Kletter, P_G_Auf, O_Item_Climbonable);
            iff.InitIFParseSyntaxGCase(O_Climb_On, "AD", V_G_Klettere, P_G_Aufs, O_Item_Climbonable);
            iff.InitIFParseSyntaxGCase(O_Climb_On, "AD", V_G_Kletter, P_G_Aufs, O_Item_Climbonable);
            iff.InitIFParseSyntaxGCase(O_Climb_On, "AD", V_G_Steige, P_G_Auf, O_Item_Climbonable);
            iff.InitIFParseSyntaxGCase(O_Climb_On, "AD", V_G_Steig, P_G_Auf, O_Item_Climbonable);
            iff.InitIFParseSyntaxGCase(O_Climb_On, "AD", V_G_Steige, P_G_Aufs, O_Item_Climbonable);
            iff.InitIFParseSyntaxGCase(O_Climb_On, "AD", V_G_Steig, P_G_Aufs, O_Item_Climbonable);

            iff.InitIFParseSyntaxGCase(O_Climb, "AD", V_G_Klettere, P_G_An, O_Item_Climbonable);
            iff.InitIFParseSyntaxGCase(O_Climb, "AD", V_G_Kletter, P_G_An, O_Item_Climbonable);
            iff.InitIFParseSyntaxGCase(O_Climb, "AD", V_G_Klettere, P_G_Am, O_Item_Climbonable);
            iff.InitIFParseSyntaxGCase(O_Climb, "AD", V_G_Kletter, P_G_Am, O_Item_Climbonable);
            iff.InitIFParseSyntaxGCase(O_Climb, "AD", V_G_Klettere, P_G_Ans, O_Item_Climbonable);
            iff.InitIFParseSyntaxGCase(O_Climb, "AD", V_G_Kletter, P_G_Ans, O_Item_Climbonable);
            iff.InitIFParseSyntaxGCase(O_Climb, "AD", V_G_Steige, P_G_An, O_Item_Climbonable);
            iff.InitIFParseSyntaxGCase(O_Climb, "AD", V_G_Steig, P_G_An, O_Item_Climbonable);
            iff.InitIFParseSyntaxGCase(O_Climb, "AD", V_G_Steige, P_G_Am, O_Item_Climbonable);
            iff.InitIFParseSyntaxGCase(O_Climb, "AD", V_G_Steig, P_G_Am, O_Item_Climbonable);
            iff.InitIFParseSyntaxGCase(O_Climb, "AD", V_G_Steige, P_G_Ans, O_Item_Climbonable);
            iff.InitIFParseSyntaxGCase(O_Climb, "AD", V_G_Steig, P_G_Ans, O_Item_Climbonable);

            iff.InitIFParseSyntaxGCase(O_Climb, "AD", V_G_Klettere, V_G_Ueber, O_Item_Climbonable);
            iff.InitIFParseSyntaxGCase(O_Climb, "AD", V_G_Kletter, V_G_Ueber, O_Item_Climbonable);
            iff.InitIFParseSyntaxGCase(O_Climb, "AD", V_G_Steige, V_G_Ueber, O_Item_Climbonable);
            iff.InitIFParseSyntaxGCase(O_Climb, "AD", V_G_Steig, V_G_Ueber, O_Item_Climbonable);

            iff.InitIFParseSyntaxGCase(O_Talk, "D", V_G_Rede, P_G_Mit, O_Item_Talkable);
            iff.InitIFParseSyntaxGCase(O_Talk, "D", V_G_Red, P_G_Mit, O_Item_Talkable);
            iff.InitIFParseSyntaxGCase(O_Talk, "D", V_G_Sprich, P_G_Mit, O_Item_Talkable);
            iff.InitIFParseSyntaxGCase(O_Talk, "D", V_G_Rede, O_Item_Talkable);
            iff.InitIFParseSyntaxGCase(O_Talk, "D", V_G_Red, O_Item_Talkable);
            iff.InitIFParseSyntaxGCase(O_Talk, "D", V_G_Sprich, O_Item_Talkable);

            iff.InitIFParseSyntaxG(O_Untie, V_G_Loese, O_Item_Untieable);
            iff.InitIFParseSyntaxG(O_Untie, V_G_Loes, O_Item_Untieable);
            iff.InitIFParseSyntaxG(O_Untie_From, V_G_Loese, O_Item_Untieable, P_G_Von, O_Item_TieTarget);
            iff.InitIFParseSyntaxG(O_Untie_From, V_G_Loes, O_Item_Untieable, P_G_Von, O_Item_TieTarget);
            iff.InitIFParseSyntaxG(O_Untie_From, V_G_Loese, O_Item_Untieable, P_G_Von, O_Item_TieTarget, P_G_Los);
            iff.InitIFParseSyntaxG(O_Untie_From, V_G_Loes, O_Item_Untieable, P_G_Von, O_Item_TieTarget, P_G_Los);
            iff.InitIFParseSyntaxG(O_Tie, false, V_G_Verknote, O_Item_Tieable);
            iff.InitIFParseSyntaxG(O_Tie, false, V_G_Knote, O_Item_Tieable);
            iff.InitIFParseSyntaxG(O_Tie, false, V_G_Binde, O_Item_Tieable);
            iff.InitIFParseSyntaxGCase(O_Tie_With, "AD", V_G_Verknote, O_Item_Tieable, P_G_Mit, O_Item_TieTarget);
            iff.InitIFParseSyntaxGCase(O_Tie_With, "AD", V_G_Knote, O_Item_Tieable, P_G_Mit, O_Item_TieTarget);
            iff.InitIFParseSyntaxG(O_Tie_With, V_G_Verknote, O_Item_Tieable, P_G_An, O_Item_TieTarget);
            iff.InitIFParseSyntaxG(O_Tie_With, V_G_Verknote, O_Item_Tieable, P_G_Am, O_Item_TieTarget);
            iff.InitIFParseSyntaxG(O_Tie_With, V_G_Verknote, O_Item_Tieable, P_G_Ans, O_Item_TieTarget);
            iff.InitIFParseSyntaxG(O_Tie_With, V_G_Binde, O_Item_Tieable, P_G_An, O_Item_TieTarget);
            iff.InitIFParseSyntaxG(O_Tie_With, V_G_Binde, O_Item_Tieable, P_G_Am, O_Item_TieTarget);
            iff.InitIFParseSyntaxG(O_Tie_With, V_G_Knote, O_Item_Tieable, P_G_An, O_Item_TieTarget);
            iff.InitIFParseSyntaxG(O_Tie_With, V_G_Knote, O_Item_Tieable, P_G_Am, O_Item_TieTarget);
            iff.InitIFParseSyntaxG(O_Tie_With, V_G_Knote, O_Item_Tieable, P_G_Ans, O_Item_TieTarget);

            iff.InitIFParseSyntaxG(O_Shoot_With_At, V_G_Schiesse, O_Item_Shootable, P_G_Auf, O_Item_ShootTarget);
            iff.InitIFParseSyntaxG(O_Shoot_With_At, V_G_Schiess, O_Item_Shootable, P_G_Auf, O_Item_ShootTarget);
            iff.InitIFParseSyntaxG(O_Shoot_With_At, V_G_Schiesse, O_Item_Shootable, P_G_Aufs, O_Item_ShootTarget);
            iff.InitIFParseSyntaxG(O_Shoot_With_At, V_G_Schiess, O_Item_Shootable, P_G_Aufs, O_Item_ShootTarget);

            iff.InitIFParseSyntaxG(O_Shoot_At, V_G_Schiesse, P_G_Auf, O_Item_ShootTarget);
            iff.InitIFParseSyntaxG(O_Shoot_At, V_G_Schiess, P_G_Auf, O_Item_ShootTarget);
            iff.InitIFParseSyntaxG(O_Shoot_At, V_G_Schiesse, P_G_Aufs, O_Item_ShootTarget);
            iff.InitIFParseSyntaxG(O_Shoot_At, V_G_Schiess, P_G_Aufs, O_Item_ShootTarget);

            iff.InitIFParseSyntaxGCase(O_Give, "AA", V_G_Gib, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Give, "AA", V_G_Gebe, O_Item_Here);

            iff.InitIFParseSyntaxGCase(O_Show, "AA", V_G_Zeige, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Show, "AA", V_G_Zeig, O_Item_Here);

            iff.InitIFParseSyntaxGCase(O_Give_To, "AA", V_G_Gib, O_Item_Here, P_G_An, O_Item_Talkable);
            iff.InitIFParseSyntaxGCase(O_Give_To, "AA", V_G_Gib, O_Item_Here, P_G_Am, O_Item_Talkable);
            iff.InitIFParseSyntaxGCase(O_Give_To, "AA", V_G_Gib, O_Item_Here, P_G_Ans, O_Item_Talkable);
            iff.InitIFParseSyntaxGCase(O_Give_To, "AA", V_G_Gib, O_Item_Here, O_Item_Talkable);
            iff.InitIFParseSyntaxGCase(O_Give_To, "AA", V_G_Gebe, O_Item_Here, P_G_An, O_Item_Talkable);
            iff.InitIFParseSyntaxGCase(O_Give_To, "AA", V_G_Gebe, O_Item_Here, P_G_Am, O_Item_Talkable);
            iff.InitIFParseSyntaxGCase(O_Give_To, "AA", V_G_Gebe, O_Item_Here, P_G_Ans, O_Item_Talkable);
            iff.InitIFParseSyntaxGCase(O_Give_To, "AA", V_G_Gebe, O_Item_Here, O_Item_Talkable);
            iff.InitIFParseSyntaxGCase(O_Show_To, "AA", V_G_Zeige, O_Item_Here, P_G_An, O_Item_Talkable);
            iff.InitIFParseSyntaxGCase(O_Show_To, "AA", V_G_Zeige, O_Item_Here, P_G_Am, O_Item_Talkable);
            iff.InitIFParseSyntaxGCase(O_Show_To, "AA", V_G_Zeige, O_Item_Here, P_G_Ans, O_Item_Talkable);
            iff.InitIFParseSyntaxGCase(O_Show_To, "AA", V_G_Zeige, O_Item_Here, O_Item_Talkable);
            iff.InitIFParseSyntaxGCase(O_Show_To, "AA", V_G_Zeig, O_Item_Here, P_G_An, O_Item_Talkable);
            iff.InitIFParseSyntaxGCase(O_Show_To, "AA", V_G_Zeig, O_Item_Here, P_G_Am, O_Item_Talkable);
            iff.InitIFParseSyntaxGCase(O_Show_To, "AA", V_G_Zeig, O_Item_Here, P_G_Ans, O_Item_Talkable);
            iff.InitIFParseSyntaxGCase(O_Show_To, "AA", V_G_Zeig, O_Item_Here, O_Item_Talkable);

            iff.InitIFParseSyntaxG(O_Cut, V_G_Schneide, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Cut_With, "AD", V_G_Schneide, O_Item_Cuttable, P_G_Mit, O_Item_Cuttool);
            iff.InitIFParseSyntaxG(O_Cut, V_G_Zerschneide, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Cut_With, "AD", V_G_Zerschneide, O_Item_Cuttable, P_G_Mit, O_Item_Cuttool);

            iff.InitIFParseSyntaxG(O_Drink_From, V_G_Trink, P_G_Aus, O_Item_Drinkable);
            iff.InitIFParseSyntaxG(O_Drink_From, V_G_Trinke, P_G_Aus, O_Item_Drinkable);
            iff.InitIFParseSyntaxG(O_Drink_From, V_G_Trink, P_G_Von, O_Item_Drinkable);
            iff.InitIFParseSyntaxG(O_Drink_From, V_G_Trinke, P_G_Von, O_Item_Drinkable);
            iff.InitIFParseSyntaxG(O_Drink_From, V_G_Trink, P_G_Vom, O_Item_Drinkable);
            iff.InitIFParseSyntaxG(O_Drink_From, V_G_Trinke, P_G_Vom, O_Item_Drinkable);

            iff.InitIFParseSyntaxG(O_Exits, VN_G_Ausgaenge);
            iff.InitIFParseSyntaxG(O_Exits, V_G_Exits);
            iff.InitIFParseSyntaxG(O_Move, V_G_Bewege, O_Item_Moveable);
            iff.InitIFParseSyntaxG(O_Smell, V_G_Rieche, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Smell, "AD", V_G_Rieche, P_G_An, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Smell, "AD", V_G_Rieche, P_G_Am, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Smell, "AD", V_G_Rieche, P_G_Ans, O_Item_Here);
            iff.InitIFParseSyntaxG(O_Kiss, V_G_Kuesse, O_Item_Talkable);
            iff.InitIFParseSyntaxGCase(O_Unlock, "AD", V_G_Schliesse, O_Item_Lock, P_G_Auf);
            iff.InitIFParseSyntaxG(O_Lock, V_G_Schliesse, O_Item_Lock, P_G_Zu );

            iff.InitIFParseSyntaxG(O_Attack, V_G_Attackiere, O_Item_Talkable);
            iff.InitIFParseSyntaxG(O_Attack, V_G_Attackier, O_Item_Talkable);
            iff.InitIFParseSyntaxG(O_Attack, V_G_Greife, O_Item_Talkable, P_G_An);
            iff.InitIFParseSyntaxG(O_Attack, V_G_Greif, O_Item_Talkable, P_G_An);
            iff.InitIFParseSyntaxGCase(O_Attack_With, "AD", V_G_Attackiere, O_Item_Talkable, P_G_Mit, O_Item_Weapon);
            iff.InitIFParseSyntaxGCase(O_Attack_With, "AD", V_G_Attackier, O_Item_Talkable, P_G_Mit, O_Item_Weapon);
            iff.InitIFParseSyntaxGCase(O_Attack_With, "AD", V_G_Greife, O_Item_Talkable, P_G_Mit, O_Item_Weapon, P_G_An);
            iff.InitIFParseSyntaxGCase(O_Attack_With, "AD", V_G_Greif, O_Item_Talkable, P_G_Mit, O_Item_Weapon, P_G_An);

            iff.InitIFParseSyntaxG(O_Attach_To, V_G_Befestige, O_Item_Attachable, P_G_An, O_Item_AttachTarget );
            iff.InitIFParseSyntaxG(O_Attach_To, V_G_Befestige, O_Item_Attachable, P_G_Am, O_Item_AttachTarget);
            iff.InitIFParseSyntaxG(O_Attach_To, V_G_Befestige, O_Item_Attachable, P_G_Ans, O_Item_AttachTarget);
            iff.InitIFParseSyntaxGCase(O_Attach_To_With, "ADD", V_G_Befestige, O_Item_Attachable, P_G_An, O_Item_AttachTarget, P_G_Mit, O_Item_AttachTool );
            iff.InitIFParseSyntaxGCase(O_Attach_To_With, "ADD", V_G_Befestige, O_Item_Attachable, P_G_Am, O_Item_AttachTarget, P_G_Mit, O_Item_AttachTool);
            iff.InitIFParseSyntaxGCase(O_Attach_To_With, "ADD", V_G_Befestige, O_Item_Attachable, P_G_Ans, O_Item_AttachTarget, P_G_Mit, O_Item_AttachTool);
            iff.InitIFParseSyntaxGCase(O_Attach_With_To, "ADD", V_G_Befestige, O_Item_Attachable, P_G_Mit, O_Item_AttachTool, P_G_An, O_Item_AttachTarget);
            iff.InitIFParseSyntaxGCase(O_Attach_With_To, "ADD", V_G_Befestige, O_Item_Attachable, P_G_Mit, O_Item_AttachTool, P_G_Am, O_Item_AttachTarget);
            iff.InitIFParseSyntaxG(O_Break, V_G_Breche, O_Item_Breakable );
            iff.InitIFParseSyntaxG(O_Break, V_G_Brich, O_Item_Breakable);
            iff.InitIFParseSyntaxG(O_Break, V_G_Breche, O_Item_Breakable, P_G_Auf);
            iff.InitIFParseSyntaxG(O_Break, V_G_Brich, O_Item_Breakable, P_G_Auf);
            iff.InitIFParseSyntaxG(O_Break, V_G_Breche, O_Item_Breakable, P_G_Ab);
            iff.InitIFParseSyntaxG(O_Break, V_G_Brich, O_Item_Breakable, P_G_Ab);
            iff.InitIFParseSyntaxG(O_Break, V_G_Breche, O_Item_Breakable, P_G_Durch);
            iff.InitIFParseSyntaxG(O_Break, V_G_Brich, O_Item_Breakable, P_G_Durch);
            iff.InitIFParseSyntaxG(O_Break, V_G_Zerbreche, O_Item_Breakable);
            iff.InitIFParseSyntaxG(O_Break, V_G_Zerbrich, O_Item_Breakable);
            iff.InitIFParseSyntaxG(O_Break, V_G_Zerbreche, O_Item_Breakable, P_G_Durch);
            iff.InitIFParseSyntaxG(O_Break, V_G_Zerbrich, O_Item_Breakable, P_G_Durch);
            iff.InitIFParseSyntaxGCase(O_Break_With, "AD", V_G_Breche, O_Item_Breakable, P_G_Mit, O_Item_BreakTool);
            iff.InitIFParseSyntaxGCase(O_Break_With, "AD", V_G_Brich, O_Item_Breakable, P_G_Mit, O_Item_BreakTool);
            iff.InitIFParseSyntaxGCase(O_Break_With, "AD", V_G_Breche, O_Item_Breakable, P_G_Mit, O_Item_BreakTool, P_G_Auf);
            iff.InitIFParseSyntaxGCase(O_Break_With, "AD", V_G_Brich, O_Item_Breakable, P_G_Mit, O_Item_BreakTool, P_G_Auf);
            iff.InitIFParseSyntaxGCase(O_Break_With, "AD", V_G_Zerbreche, O_Item_Breakable, P_G_Mit, O_Item_BreakTool);
            iff.InitIFParseSyntaxGCase(O_Break_With, "AD", V_G_Zerbrich, O_Item_Breakable, P_G_Mit, O_Item_BreakTool);
            iff.InitIFParseSyntaxGCase(O_Break_With, "AD", V_G_Zerbreche, O_Item_Breakable, P_G_Mit, O_Item_BreakTool, P_G_Auf);
            iff.InitIFParseSyntaxGCase(O_Break_With, "AD", V_G_Zerbrich, O_Item_Breakable, P_G_Mit, O_Item_BreakTool, P_G_Auf);
            iff.InitIFParseSyntaxGCase(O_Break_With, "AD", V_G_Stemme, O_Item_Breakable, P_G_Mit, O_Item_BreakTool);
            iff.InitIFParseSyntaxGCase(O_Break_With, "AD", V_G_Stemm, O_Item_Breakable, P_G_Mit, O_Item_BreakTool);
            iff.InitIFParseSyntaxGCase(O_Break_With, "AD", V_G_Stemme, O_Item_Breakable, P_G_Mit, O_Item_BreakTool, P_G_Auf);
            iff.InitIFParseSyntaxGCase(O_Break_With, "AD", V_G_Stemm, O_Item_Breakable, P_G_Mit, O_Item_BreakTool, P_G_Auf);
            iff.InitIFParseSyntaxGCase(O_Light_With, "AD", V_G_Entzuende, O_Item_Lightable, P_G_Mit, O_Item_Lighter );
            iff.InitIFParseSyntaxG(O_Light_With, V_G_Zuende, O_Item_Lightable, P_G_An, P_G_Mit, O_Item_Lighter);
            iff.InitIFParseSyntaxGCase(O_Light_With, "AD", V_G_Brenn, O_Item_Lightable, P_G_Mit, O_Item_Lighter);
            iff.InitIFParseSyntaxGCase(O_Light_With, "AD", V_G_Brenne, O_Item_Lightable, P_G_An, P_G_Mit, O_Item_Lighter);
            iff.InitIFParseSyntaxGCase(O_Light_With, "AD", V_G_Verbrenn, O_Item_Lightable, P_G_Mit, O_Item_Lighter);
            iff.InitIFParseSyntaxGCase(O_Light_With, "AD", V_G_Beleuchte, O_Item_Lightable, P_G_Mit, O_Item_Lighter);
            iff.InitIFParseSyntaxGCase(O_Light_With, "AD", V_G_Leuchte, O_Item_Lightable, P_G_Mit, O_Item_Lighter);
            iff.InitIFParseSyntaxGCase(O_Light_With, "AD", V_G_Leuchte, O_Item_Lightable, P_G_Mit, O_Item_Lighter, P_G_An);
            iff.InitIFParseSyntaxG(O_Light_With, V_G_Verbrenne, O_Item_Lightable, P_G_An, P_G_Mit, O_Item_Lighter);
            iff.InitIFParseSyntaxG(O_Light, V_G_Entzuende, O_Item_Lightable);
            iff.InitIFParseSyntaxG(O_Light, V_G_Zuende, O_Item_Lightable);
            iff.InitIFParseSyntaxG(O_Light, V_G_Zuende, O_Item_Lightable, P_G_An);
            iff.InitIFParseSyntaxG(O_Light, V_G_Brenn, O_Item_Lightable);
            iff.InitIFParseSyntaxG(O_Light, V_G_Brenne, O_Item_Lightable);
            iff.InitIFParseSyntaxG(O_Light, V_G_Verbrenn, O_Item_Lightable);
            iff.InitIFParseSyntaxG(O_Light, V_G_Verbrenne, O_Item_Lightable);
            iff.InitIFParseSyntaxGCase(O_Extinguish_With, "AD", V_G_Loesche, O_Item_Extinguishable, P_G_Mit, O_Item_Extinguisher);
            iff.InitIFParseSyntaxGCase(O_Extinguish_With, "AD", V_G_Loesch, O_Item_Extinguishable, P_G_Mit, O_Item_Extinguisher);
            iff.InitIFParseSyntaxG(O_Extinguish, V_G_Loesche, O_Item_Extinguishable);
            iff.InitIFParseSyntaxG(O_Extinguish, V_G_Loesch, O_Item_Extinguishable);
            iff.InitIFParseSyntaxG(O_Shine_At, V_G_Leuchte, P_G_Mit, O_Item_Shineable, P_G_Auf, O_Item_ShineTarget );
            iff.InitIFParseSyntaxG(O_Shine_At, V_G_Leuchte, O_Item_Shineable, P_G_Auf, O_Item_ShineTarget);
            iff.InitIFParseSyntaxG(O_Shine_At, V_G_Leuchte, P_G_Mit, O_Item_Shineable, P_G_Aufs, 
O_Item_ShineTarget);
            iff.InitIFParseSyntaxG(O_Shine_At, V_G_Leuchte, O_Item_Shineable, P_G_Aufs, O_Item_ShineTarget);

            iff.InitIFParseSyntaxG(O_Shine, V_G_Leuchte, P_G_Auf, O_Item_ShineTarget);
            iff.InitIFParseSyntaxG(O_Shine, V_G_Leuchte, P_G_Aufs, O_Item_ShineTarget);
            iff.InitIFParseSyntaxG(O_Shine, V_G_Leuchte, O_Item_ShineTarget);
            iff.InitIFParseSyntaxG(O_Shine, V_G_Beleuchte, O_Item_ShineTarget);


            iff.InitIFParseSyntaxGCase(O_Illuminate_With, "AD", V_G_Beleuchte, O_Item_ShineTarget, P_G_Mit, O_Item_Shineable );
            iff.InitIFParseSyntaxGCase(O_Illuminate_With, "AD", V_G_Leuchte, O_Item_ShineTarget, P_G_Mit, O_Item_Shineable);

            iff.InitIFParseSyntaxG(O_Listen_To, V_G_Hoere, O_Item_SoundEmitter, P_G_Zu );
            iff.InitIFParseSyntaxG(O_Listen_To, V_G_Hoere, P_G_An, O_Item_SoundEmitter);
            iff.InitIFParseSyntaxG(O_Listen_To, V_G_Hoere, P_G_Ans, O_Item_SoundEmitter);
            iff.InitIFParseSyntaxG(O_Listen_To, V_G_Hoere, P_G_Am, O_Item_SoundEmitter);
            iff.InitIFParseSyntaxG(O_Listen_To, V_G_Hoere, P_G_Auf, O_Item_SoundEmitter);
            iff.InitIFParseSyntaxG(O_Listen_To, V_G_Hoere, P_G_Aufs, O_Item_SoundEmitter);
            iff.InitIFParseSyntaxG(O_Listen_To, V_G_Lausche, O_Item_SoundEmitter);
            iff.InitIFParseSyntaxG(O_Listen_To, V_G_Lausche, P_G_An, O_Item_SoundEmitter);
            iff.InitIFParseSyntaxG(O_Meditate_Solo, V_G_Meditiere );
            iff.InitIFParseSyntaxG(O_Search, V_G_Durchsuche, O_Item_Searchable );
            iff.InitIFParseSyntaxGCase(O_Search_With, "AD", V_G_Durchsuche, O_Item_Searchable, P_G_Mit, O_Item_SearchTool );
            iff.InitIFParseSyntaxG(O_Search, V_G_Suche, O_Item_Searchable);
            iff.InitIFParseSyntaxG(O_Search, V_G_Suche, P_G_Unter, O_Item_Searchable);
            iff.InitIFParseSyntaxG(O_Search, V_G_Suche, P_G_Hinter, O_Item_Searchable);
            iff.InitIFParseSyntaxGCase(O_Search_With, "AD", V_G_Suche, O_Item_Searchable, P_G_Mit, O_Item_SearchTool);
            iff.InitIFParseSyntaxG(O_Throw, V_G_Wirf, O_Item_Throwable );
            iff.InitIFParseSyntaxG(O_Throw, V_G_Werfe, O_Item_Throwable );
            iff.InitIFParseSyntaxGCase(O_Throw_At, "AD", V_G_Wirf, O_Item_Throwable, P_G_Nach, O_Item_ThrowTarget);
            iff.InitIFParseSyntaxGCase(O_Throw_At, "AD", V_G_Werfe, O_Item_Throwable, P_G_Nach, O_Item_ThrowTarget);
            iff.InitIFParseSyntaxGCase(O_Throw_At, "AD", V_G_Wirf, O_Item_Throwable, P_G_Auf, O_Item_ThrowTarget);
            iff.InitIFParseSyntaxGCase(O_Throw_At, "AD", V_G_Werfe, O_Item_Throwable, P_G_Auf, O_Item_ThrowTarget);
            iff.InitIFParseSyntaxGCase(O_Throw_At, "AD", V_G_Wirf, O_Item_Throwable, P_G_Aufs, O_Item_ThrowTarget);
            iff.InitIFParseSyntaxGCase(O_Throw_At, "AD", V_G_Werfe, O_Item_Throwable, P_G_Aufs, O_Item_ThrowTarget);
            iff.InitIFParseSyntaxGCase(O_Throw_At, "AD", V_G_Wirf, O_Item_Throwable, P_G_Zu, O_Item_ThrowTarget);
            iff.InitIFParseSyntaxGCase(O_Throw_At, "AD", V_G_Werfe, O_Item_Throwable, P_G_Zu, O_Item_ThrowTarget);
            iff.InitIFParseSyntaxGCase(O_Throw_At, "AD", V_G_Wirf, O_Item_Throwable, V_G_Ueber, O_Item_ThrowTarget);
            iff.InitIFParseSyntaxGCase(O_Throw_At, "AD", V_G_Werfe, O_Item_Throwable, V_G_Ueber, O_Item_ThrowTarget);
            iff.InitIFParseSyntaxG(O_Undo, V_G_Undo);

            iff.InitIFParseSyntaxGCase(O_Dig, "D", V_G_Grabe, O_Item_Digable );
            iff.InitIFParseSyntaxGCase(O_Dig, "D", NV_G_Grab, O_Item_Digable );
            iff.InitIFParseSyntaxGCase(O_Dig, "D", V_G_Grabe, P_G_In, O_Item_Digable);
            iff.InitIFParseSyntaxGCase(O_Dig, "D", NV_G_Grab, P_G_In, O_Item_Digable);
            iff.InitIFParseSyntaxGCase(O_Dig, "D", V_G_Grabe, P_G_Unter, O_Item_Digable);
            iff.InitIFParseSyntaxGCase(O_Dig, "D", NV_G_Grab, P_G_Unter, O_Item_Digable);
            iff.InitIFParseSyntaxGCase(O_Dig, "D", V_G_Grabe, P_G_Bei, O_Item_Digable);
            iff.InitIFParseSyntaxGCase(O_Dig, "D", NV_G_Grab, P_G_Bei, O_Item_Digable);
            iff.InitIFParseSyntaxGCase(O_Dig, "D", V_G_Grabe, P_G_Im, O_Item_Digable);
            iff.InitIFParseSyntaxGCase(O_Dig, "D", NV_G_Grab, P_G_Im, O_Item_Digable);
            iff.InitIFParseSyntaxGCase(O_Dig, "D", V_G_Grabe, P_G_Ins, O_Item_Digable);
            iff.InitIFParseSyntaxGCase(O_Dig, "D", NV_G_Grab, P_G_Ins, O_Item_Digable);
            iff.InitIFParseSyntaxG(O_Dig_Solo, V_G_Grabe );
            iff.InitIFParseSyntaxG(O_Dig_Solo, NV_G_Grab );
            iff.InitIFParseSyntaxGCase(O_Dig_With, "AD", V_G_Grabe, O_Item_Digable, P_G_Mit, O_Item_DigTool );
            iff.InitIFParseSyntaxGCase(O_Dig_With, "AD", NV_G_Grab, O_Item_Digable, P_G_Mit, O_Item_DigTool);
            iff.InitIFParseSyntaxGCase(O_Dig_With, "AD", V_G_Grabe, P_G_In, O_Item_Digable, P_G_Mit, O_Item_DigTool);
            iff.InitIFParseSyntaxGCase(O_Dig_With, "AD", NV_G_Grab, P_G_In, O_Item_Digable, P_G_Mit, O_Item_DigTool);
            iff.InitIFParseSyntaxG(O_Enter_Solo, V_G_Betrete);
            iff.InitIFParseSyntaxG(O_Enter_Solo, V_G_Betritt);
            iff.InitIFParseSyntaxG(O_Enter_Solo, P_G_Rein);
            iff.InitIFParseSyntaxG(O_Enter_Solo, P_G_Hinein);
            iff.InitIFParseSyntaxG(O_Enter, V_G_Betrete, O_Item_Enterable);
            iff.InitIFParseSyntaxG(O_Enter, V_G_Betritt, O_Item_Enterable);
            iff.InitIFParseSyntaxG(O_Enter, V_G_Gehe, P_G_In, O_Item_Enterable);
            iff.InitIFParseSyntaxG(O_Enter, V_G_Geh, P_G_In, O_Item_Enterable);
            iff.InitIFParseSyntaxG(O_Enter, V_G_Gehe, P_G_In, O_Item_Enterable, P_G_Rein);
            iff.InitIFParseSyntaxG(O_Enter, V_G_Geh, P_G_In, O_Item_Enterable, P_G_Rein);
            iff.InitIFParseSyntaxG(O_Enter, V_G_Gehe, P_G_In, O_Item_Enterable, P_G_Hinein);
            iff.InitIFParseSyntaxG(O_Enter, V_G_Geh, P_G_In, O_Item_Enterable, P_G_Hinein);
            iff.InitIFParseSyntaxG(O_Enter, V_G_Gehe, P_G_Ins, O_Item_Enterable);
            iff.InitIFParseSyntaxG(O_Enter, V_G_Geh, P_G_Ins, O_Item_Enterable);
            iff.InitIFParseSyntaxG(O_Enter, V_G_Gehe, P_G_Ins, O_Item_Enterable, P_G_Rein);
            iff.InitIFParseSyntaxG(O_Enter, V_G_Geh, P_G_Ins, O_Item_Enterable, P_G_Rein);
            iff.InitIFParseSyntaxG(O_Enter, V_G_Gehe, P_G_Ins, O_Item_Enterable, P_G_Hinein);
            iff.InitIFParseSyntaxG(O_Enter, V_G_Geh, P_G_Ins, O_Item_Enterable, P_G_Hinein);
            iff.InitIFParseSyntaxG(O_Fixate, V_G_Fixiere, O_Item_Attachable);
            iff.InitIFParseSyntaxGCase(O_Fixate_With, "AD", V_G_Fixiere, O_Item_Attachable, P_G_Mit, O_Item_AttachTool);
            // iff.InitIFParseSyntaxG(O_Attach, V_G_Befestige, O_Item_Attachable);
            iff.InitIFParseSyntaxG(O_Bark, V_G_Belle );
            iff.InitIFParseSyntaxG(O_Bark_At, V_G_Belle, O_Item_Barkable, P_G_An );
            iff.InitIFParseSyntaxG(O_Bark_At, V_G_Belle, O_Item_Barkable );
            iff.InitIFParseSyntaxG(O_Be, V_G_Sei);
            iff.InitIFParseSyntaxG(O_Leave_Solo, V_G_Verlasse);
            iff.InitIFParseSyntaxG(O_Leave_Solo, V_G_Exit);
            iff.InitIFParseSyntaxG(O_Listen, V_G_Lausche);
            iff.InitIFParseSyntaxG(O_Listen, V_G_Hoere);

            iff.InitIFParseSyntaxG(O_Words, V_G_Words);
            iff.InitIFParseSyntaxG(O_Credits, V_G_Credits);
            iff.InitIFParseSyntaxG(O_Get_Out_Solo, V_G_Raus);
            iff.InitIFParseSyntaxG(O_Jump_Solo, V_G_Springe);
            iff.InitIFParseSyntaxG(O_Jump_Solo, V_G_Spring);
            iff.InitIFParseSyntaxG(O_Jump, V_G_Springe, O_Item_Jumpable);
            iff.InitIFParseSyntaxG(O_Jump, V_G_Spring, O_Item_Jumpable);
            iff.InitIFParseSyntaxGCase(O_Jump_In, "AD", V_G_Springe, P_G_Ins, O_Item_Jumpinable);
            iff.InitIFParseSyntaxGCase(O_Jump_In, "AD", V_G_Spring, P_G_Ins, O_Item_Jumpinable);
            iff.InitIFParseSyntaxGCase(O_Jump_In, "AD", V_G_Springe, P_G_In, O_Item_Jumpinable);
            iff.InitIFParseSyntaxGCase(O_Jump_In, "AD", V_G_Spring, P_G_In, O_Item_Jumpinable);
            iff.InitIFParseSyntaxGCase(O_Jump_On, "AD", V_G_Springe, P_G_Auf, O_Item_Jumponable);
            iff.InitIFParseSyntaxGCase(O_Jump_On, "AD", V_G_Spring, P_G_Auf, O_Item_Jumponable);
            iff.InitIFParseSyntaxGCase(O_Jump_On, "AD", V_G_Springe, P_G_Aufs, O_Item_Jumponable);
            iff.InitIFParseSyntaxGCase(O_Jump_On, "AD", V_G_Spring, P_G_Aufs, O_Item_Jumponable);
            iff.InitIFParseSyntaxGCase(O_Jump_Out, "AD", V_G_Springe, P_G_Aus, O_Item_Jumponable);
            iff.InitIFParseSyntaxGCase(O_Jump_Out, "AD", V_G_Spring, P_G_Aus, O_Item_Jumponable);
            iff.InitIFParseSyntaxGCase(O_Jump_At, "AD", V_G_Springe, P_G_Zu, O_Item_Jumpatable);
            iff.InitIFParseSyntaxGCase(O_Jump_At, "AD", V_G_Spring, P_G_Zu, O_Item_Jumpatable); ;
            iff.InitIFParseSyntaxGCase(O_Jump_At, "AD", V_G_Springe, P_G_Zum, O_Item_Jumpatable);
            iff.InitIFParseSyntaxGCase(O_Jump_At, "AD", V_G_Spring, P_G_Zum, O_Item_Jumpatable);
            iff.InitIFParseSyntaxGCase(O_Jump_At, "AD", V_G_Springe, P_G_Zur, O_Item_Jumpatable);
            iff.InitIFParseSyntaxGCase(O_Jump_At, "AD", V_G_Spring, P_G_Zur, O_Item_Jumpatable);
            iff.InitIFParseSyntaxGCase(O_Jump_At, "AD", V_G_Springe, P_G_Nach, O_Item_Jumpatable);
            iff.InitIFParseSyntaxGCase(O_Jump_At, "AD", V_G_Spring, P_G_Nach, O_Item_Jumpatable); ;


            iff.InitIFParseSyntaxGCase(O_Jump_With, "AD", V_G_Springe, P_G_Mit, O_Item_Jumpwithable);
            iff.InitIFParseSyntaxGCase(O_Jump_With, "AD", V_G_Spring, P_G_Mit, O_Item_Jumpwithable);
            iff.InitIFParseSyntaxGCase(O_Jump_With, "AD", V_G_Springe, P_G_Mit, O_Item_Jumpwithable);
            iff.InitIFParseSyntaxGCase(O_Jump_With, "AD", V_G_Spring, P_G_Mit, O_Item_Jumpwithable);

            iff.InitIFParseSyntaxG(O_Jump_Through, V_G_Springe, P_G_Durch, O_Item_Jumpthroughable);
            iff.InitIFParseSyntaxG(O_Jump_Through, V_G_Spring, P_G_Durch, O_Item_Jumpthroughable);
            iff.InitIFParseSyntaxG(O_Jump_Through, V_G_Springe, P_G_Durchs, O_Item_Jumpthroughable);
            iff.InitIFParseSyntaxG(O_Jump_Through, V_G_Spring, P_G_Durchs, O_Item_Jumpthroughable);
            iff.InitIFParseSyntaxG(O_Knock, V_G_Klopfe, O_Item_Knockable);
            iff.InitIFParseSyntaxG(O_Knock, V_G_Klopf, O_Item_Knockable);
            iff.InitIFParseSyntaxG(O_Knock_On, V_G_Klopfe, P_G_An, O_Item_Knockable);
            iff.InitIFParseSyntaxG(O_Knock_On, V_G_Klopfe, P_G_Am, O_Item_Knockable);
            iff.InitIFParseSyntaxG(O_Knock_On, V_G_Klopfe, P_G_Ans, O_Item_Knockable);
            iff.InitIFParseSyntaxG(O_Knock_On, V_G_Klopf, P_G_An, O_Item_Knockable);
            iff.InitIFParseSyntaxG(O_Knock_On, V_G_Klopf, P_G_Am, O_Item_Knockable);
            iff.InitIFParseSyntaxG(O_Knock_On, V_G_Klopf, P_G_Ans, O_Item_Knockable);
            iff.InitIFParseSyntaxG(O_Knock_On, V_G_Klopfe, P_G_Auf, O_Item_Knockable);
            iff.InitIFParseSyntaxG(O_Knock_On, V_G_Klopf, P_G_Auf, O_Item_Knockable);
            iff.InitIFParseSyntaxG(O_Knock_On, V_G_Klopfe, P_G_Aufs, O_Item_Knockable);
            iff.InitIFParseSyntaxG(O_Knock_On, V_G_Klopf, P_G_Aufs, O_Item_Knockable);
            iff.InitIFParseSyntaxG(O_Kick, V_G_Trete, O_Item_Kickable);
            iff.InitIFParseSyntaxG(O_Kick, V_G_Tret, O_Item_Kickable);
            iff.InitIFParseSyntaxG(O_Kick, V_G_Tritt, O_Item_Kickable);
            iff.InitIFParseSyntaxG(O_Kick, V_G_Trete, P_G_Gegen, O_Item_Kickable);
            iff.InitIFParseSyntaxG(O_Kick, V_G_Tret, P_G_Gegen, O_Item_Kickable);
            iff.InitIFParseSyntaxG(O_Kick, V_G_Tritt, P_G_Gegen, O_Item_Kickable);
            iff.InitIFParseSyntaxG(O_Kick, V_G_Trete, P_G_Nach, O_Item_Kickable);
            iff.InitIFParseSyntaxG(O_Kick, V_G_Tret, P_G_Nach, O_Item_Kickable);
            iff.InitIFParseSyntaxG(O_Kick, V_G_Tritt, P_G_Nach, O_Item_Kickable);
            iff.InitIFParseSyntaxG(O_Kick, V_G_Trete, O_Item_Kickable, Art_G_Ein);
            iff.InitIFParseSyntaxG(O_Kick, V_G_Tret, O_Item_Kickable, Art_G_Ein);
            iff.InitIFParseSyntaxG(O_Kick, V_G_Tritt, O_Item_Kickable, Art_G_Ein);
            iff.InitIFParseSyntaxG(O_Kill, V_G_Toete, O_Item_Killable);
            iff.InitIFParseSyntaxG(O_Kill, V_G_Toet, O_Item_Killable);
            iff.InitIFParseSyntaxGCase(O_Kill_With, "AD", V_G_Toete, O_Item_Killable, P_G_Mit, O_Item_Killtool);
            iff.InitIFParseSyntaxGCase(O_Kill_With, "AD", V_G_Toet, O_Item_Killable, P_G_Mit, O_Item_Killtool);
            iff.InitIFParseSyntaxG(O_Use, V_G_Benutze, O_Item_Usable );
            iff.InitIFParseSyntaxG(O_Use, V_G_Benutz, O_Item_Usable);
            iff.InitIFParseSyntaxGCase(O_UseW, "AD", V_G_Benutze, O_Item_Usable, P_G_Mit, O_Item_Usetarget);
            iff.InitIFParseSyntaxGCase(O_UseW, "AD", V_G_Benutz, O_Item_Usable, P_G_Mit, O_Item_Usetarget);
            iff.InitIFParseSyntaxG(O_Think, V_G_Denke);
            iff.InitIFParseSyntaxG(O_Think, V_G_Denk);
            iff.InitIFParseSyntaxG(O_Think, V_G_Denke, P_G_Nach);
            iff.InitIFParseSyntaxG(O_Think, V_G_Denk, P_G_Nach);

            iff.InitIFParseSyntaxG(O_Beat, V_G_Schlage, O_Item_Beatable);
            iff.InitIFParseSyntaxG(O_Beat, V_G_Schlag, O_Item_Beatable);
            iff.InitIFParseSyntaxG(O_Beat, V_G_Schlage, O_Item_Beatable, P_G_Zusammen);
            iff.InitIFParseSyntaxG(O_Beat, V_G_Schlag, O_Item_Beatable, P_G_Zusammen);
            iff.InitIFParseSyntaxGCase(O_Beat_With, "AD", V_G_Schlage, O_Item_Beatable, P_G_Mit, O_Item_BeatTool );
            iff.InitIFParseSyntaxGCase(O_Beat_With, "AD", V_G_Schlag, O_Item_Beatable, P_G_Mit, O_Item_BeatTool);
            iff.InitIFParseSyntaxGCase(O_Beat_With, "AD", V_G_Schlage, O_Item_Beatable, P_G_Mit, O_Item_BeatTool, P_G_Weg);
            iff.InitIFParseSyntaxGCase(O_Beat_With, "AD", V_G_Schlag, O_Item_Beatable, P_G_Mit, O_Item_BeatTool, P_G_Weg);
            iff.InitIFParseSyntaxGCase(O_Beat_With, "AD", V_G_Schlage, O_Item_Beatable, P_G_Mit, O_Item_BeatTool, P_G_Zusammen);
            iff.InitIFParseSyntaxGCase(O_Beat_With, "AD", V_G_Schlag, O_Item_Beatable, P_G_Mit, O_Item_BeatTool, P_G_Zusammen);
            iff.InitIFParseSyntaxG(O_Breath_Solo, V_G_Atme);
            iff.InitIFParseSyntaxG(O_Brush, V_G_Streiche, O_Item_Brushable);
            iff.InitIFParseSyntaxG(O_Brush, V_G_Streich, O_Item_Brushable);
            iff.InitIFParseSyntaxG(O_Brush, V_G_Buerste, O_Item_Brushable);
            iff.InitIFParseSyntaxGCase(O_Brush_With, "AD", V_G_Streiche, O_Item_Brushable, P_G_Mit, O_Item_BrushTool );
            iff.InitIFParseSyntaxGCase(O_Brush_With, "AD", V_G_Streich, O_Item_Brushable, P_G_Mit, O_Item_BrushTool);
            iff.InitIFParseSyntaxGCase(O_Brush_With, "AD", V_G_Buerste, O_Item_Brushable, P_G_Mit, O_Item_BrushTool);
            iff.InitIFParseSyntaxG(O_Chop, V_G_Hacke, O_Item_Chopable);
            iff.InitIFParseSyntaxG(O_Chop, V_G_Hack, O_Item_Chopable);
            iff.InitIFParseSyntaxGCase(O_Chop_With, "AD", V_G_Hacke, O_Item_Chopable, P_G_Mit, O_Item_ChopTool);
            iff.InitIFParseSyntaxGCase(O_Chop_With, "AD", V_G_Hack, O_Item_Chopable, P_G_Mit, O_Item_ChopTool);

            iff.InitIFParseSyntaxG(O_Clean, V_G_Saeubere, O_Item_Cleanable);
            iff.InitIFParseSyntaxG(O_Clean, V_G_Saeuber, O_Item_Cleanable);
            iff.InitIFParseSyntaxG(O_Clean, V_G_Reinige, O_Item_Cleanable);
            iff.InitIFParseSyntaxG(O_Clean, V_G_Reinige, O_Item_Cleanable);

            iff.InitIFParseSyntaxG(O_Clean, V_G_Wasche, O_Item_Cleanable);
            iff.InitIFParseSyntaxG(O_Clean, V_G_Wasch, O_Item_Cleanable);

            iff.InitIFParseSyntaxG(O_Note_Item, VN_G_Notiz, O_Item_Here);
            iff.InitIFParseSyntaxG(O_Note_Loc, VN_G_Notiz, P_G_Hier);


            iff.InitIFParseSyntaxGCase(O_Clean_With, "AD", V_G_Saeubere, O_Item_Cleanable, P_G_Mit, O_Item_CleanTool);
            iff.InitIFParseSyntaxGCase(O_Clean_With, "AD", V_G_Saeuber, O_Item_Cleanable, P_G_Mit, O_Item_CleanTool);
            iff.InitIFParseSyntaxGCase(O_Clean_With, "AD", V_G_Reinige, O_Item_Cleanable, P_G_Mit, O_Item_CleanTool);
            iff.InitIFParseSyntaxGCase(O_Clean_With, "AD", V_G_Reinige, O_Item_Cleanable, P_G_Mit, O_Item_CleanTool);
            iff.InitIFParseSyntaxG(O_Clean_With, V_G_Saeubere, O_Item_Cleanable, P_G_In, O_Item_CleanTool);
            iff.InitIFParseSyntaxG(O_Clean_With, V_G_Saeuber, O_Item_Cleanable, P_G_In, O_Item_CleanTool);
            iff.InitIFParseSyntaxG(O_Clean_With, V_G_Reinige, O_Item_Cleanable, P_G_In, O_Item_CleanTool);
            iff.InitIFParseSyntaxG(O_Clean_With, V_G_Reinige, O_Item_Cleanable, P_G_In, O_Item_CleanTool);
            iff.InitIFParseSyntaxG(O_Clean_With, V_G_Saeubere, O_Item_Cleanable, P_G_Im, O_Item_CleanTool);
            iff.InitIFParseSyntaxG(O_Clean_With, V_G_Saeuber, O_Item_Cleanable, P_G_Im, O_Item_CleanTool);
            iff.InitIFParseSyntaxG(O_Clean_With, V_G_Reinige, O_Item_Cleanable, P_G_Im, O_Item_CleanTool);
            iff.InitIFParseSyntaxG(O_Clean_With, V_G_Reinige, O_Item_Cleanable, P_G_Im, O_Item_CleanTool);

            iff.InitIFParseSyntaxGCase(O_Clean_With, "AD", V_G_Wasche, O_Item_Cleanable, P_G_Mit, O_Item_CleanTool);
            iff.InitIFParseSyntaxGCase(O_Clean_With, "AD", V_G_Wasch, O_Item_Cleanable, P_G_Mit, O_Item_CleanTool);
            iff.InitIFParseSyntaxG(O_Clean_With, V_G_Wasche, O_Item_Cleanable, P_G_In, O_Item_CleanTool);
            iff.InitIFParseSyntaxG(O_Clean_With, V_G_Wasch, O_Item_Cleanable, P_G_In, O_Item_CleanTool);
            iff.InitIFParseSyntaxG(O_Clean_With, V_G_Wasche, O_Item_Cleanable, P_G_Im, O_Item_CleanTool);
            iff.InitIFParseSyntaxG(O_Clean_With, V_G_Wasch, O_Item_Cleanable, P_G_Im, O_Item_CleanTool);

            iff.InitIFParseSyntaxG(O_Compare, V_G_Vergleiche, O_Item_Comparable);
            iff.InitIFParseSyntaxG(O_Compare, V_G_Vergleich, O_Item_Comparable );
            iff.InitIFParseSyntaxGCase(O_Compare_With, "AD", V_G_Vergleiche, O_Item_Comparable, P_G_Mit, O_Item_CompareTarget);
            iff.InitIFParseSyntaxGCase(O_Compare_With, "AD", V_G_Vergleich, O_Item_Comparable, P_G_Mit, O_Item_CompareTarget);
            iff.InitIFParseSyntaxG(O_Count, V_G_Zaehle, O_Item_Countable);
            iff.InitIFParseSyntaxG(O_Count, V_G_Zaehl, O_Item_Countable);
            iff.InitIFParseSyntaxGCase(O_Count_Ground, "AD", V_G_Zaehle, O_Item_Ground, P_G_Auf, O_Global_Item_Ground);
            iff.InitIFParseSyntaxGCase(O_Count_Ground, "AD", V_G_Zaehl, O_Item_Takeable, P_G_Auf, O_Global_Item_Ground);
            iff.InitIFParseSyntaxGCase(O_Count_Ground, "AD", V_G_Zaehle, O_Item_Ground, P_G_Aufs, O_Global_Item_Ground);
            iff.InitIFParseSyntaxGCase(O_Count_Ground, "AD", V_G_Zaehl, O_Item_Takeable, P_G_Aufs, O_Global_Item_Ground);
            iff.InitIFParseSyntaxGCase(O_Count_Inv, "AD", V_G_Zaehle, O_Item_Dropable, P_G_In, O_Global_Item_Inv);
            iff.InitIFParseSyntaxGCase(O_Count_Inv, "AD", V_G_Zaehl, O_Item_Dropable, P_G_In, O_Global_Item_Inv);
            iff.InitIFParseSyntaxGCase(O_Count_Inv, "AD", V_G_Zaehle, O_Item_Dropable, P_G_Im, O_Global_Item_Inv);
            iff.InitIFParseSyntaxGCase(O_Count_Inv, "AD", V_G_Zaehl, O_Item_Dropable, P_G_Im, O_Global_Item_Inv);
            iff.InitIFParseSyntaxGCase(O_Count_In, "AD", V_G_Zaehle, O_Item_In, P_G_In, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Count_In, "AD", V_G_Zaehl, O_Item_In, P_G_In, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Count_On, "AD", V_G_Zaehle, O_Item_On, P_G_Auf, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Count_On, "AD", V_G_Zaehl, O_Item_On, P_G_Auf, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Count_On, "AD", V_G_Zaehle, O_Item_On, P_G_Aufs, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Count_On, "AD", V_G_Zaehl, O_Item_On, P_G_Aufs, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Count_At, "AD", V_G_Zaehle, O_Item_At, P_G_An, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Count_At, "AD", V_G_Zaehle, O_Item_At, P_G_Am, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Count_At, "AD", V_G_Zaehl, O_Item_At, P_G_An, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Count_At, "AD", V_G_Zaehl, O_Item_At, P_G_Am, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Count_Under, "AD", V_G_Zaehle, O_Item_Under, P_G_Unter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Count_Under, "AD", V_G_Zaehl, O_Item_Under, P_G_Unter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Count_Behind, "AD", V_G_Zaehle, O_Item_Behind, P_G_Hinter, O_Item_Here);
            iff.InitIFParseSyntaxGCase(O_Count_Behind, "AD", V_G_Zaehl, O_Item_Behind, P_G_Hinter, O_Item_Here);

            iff.InitIFParseSyntaxG(O_Catch, V_G_Fange, O_Item_Catchable );
            iff.InitIFParseSyntaxG(O_Catch, V_G_Fang, O_Item_Catchable);
            iff.InitIFParseSyntaxGCase(O_Catch_With, "AD", V_G_Fange, O_Item_Catchable, P_G_Mit, O_Item_CatchTool );
            iff.InitIFParseSyntaxGCase(O_Catch_With, "AD", V_G_Fang, O_Item_Catchable, P_G_Mit, O_Item_CatchTool);

            iff.InitIFParseSyntaxG(O_Rake, V_G_Reche, O_Item_Rakeable);
            iff.InitIFParseSyntaxGCase(O_Rake_With, "AD", V_G_Reche, O_Item_Rakeable, P_G_Mit, O_Item_RakeTool);
            iff.InitIFParseSyntaxG(O_Rake, V_G_Harke, O_Item_Rakeable);
            iff.InitIFParseSyntaxGCase(O_Rake_With, "AD", V_G_Harke, O_Item_Rakeable, P_G_Mit, O_Item_RakeTool);

            iff.InitIFParseSyntaxGCase(O_Fill_With, "AD", V_G_Fuelle, O_Item_Fillable, P_G_Mit, O_Item_FillItem);
            iff.InitIFParseSyntaxGCase(O_Fill_With, "AD", V_G_Fuell, O_Item_Fillable, P_G_Mit, O_Item_FillItem);
            iff.InitIFParseSyntaxG(O_Fill_With, false, V_G_Fuelle, O_Item_Fillable, P_G_An, O_Item_FillItem);
            iff.InitIFParseSyntaxG(O_Fill_With, false, V_G_Fuelle, O_Item_Fillable, P_G_Am, O_Item_FillItem);
            iff.InitIFParseSyntaxG(O_Fill_With, false, V_G_Fuelle, O_Item_Fillable, P_G_Ans, O_Item_FillItem);
            iff.InitIFParseSyntaxG(O_Fill_With, false, V_G_Fuell, O_Item_Fillable, P_G_An, O_Item_FillItem);
            iff.InitIFParseSyntaxG(O_Fill_With, false, V_G_Fuell, O_Item_Fillable, P_G_Am, O_Item_FillItem);
            iff.InitIFParseSyntaxG(O_Fill_With, false, V_G_Fuell, O_Item_Fillable, P_G_Ans, O_Item_FillItem);

            iff.InitIFParseSyntaxG(O_Pour, V_G_Schuette, O_Item_Pourable);
            iff.InitIFParseSyntaxG(O_Pour, V_G_Schuett, O_Item_Pourable);

            iff.InitIFParseSyntaxG(O_Pour_At, false, V_G_Schuette, O_Item_Pourable, P_G_Auf, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Pour_At, false, V_G_Schuette, O_Item_Pourable, P_G_Aufs, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Pour_At, false, V_G_Schuette, O_Item_Pourable, AP_G_rund, P_G_Um, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Pour_At, false, V_G_Schuett, O_Item_Pourable, P_G_Auf, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Pour_At, false, V_G_Schuett, O_Item_Pourable, P_G_Aufs, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Pour_At, false, V_G_Schuett, O_Item_Pourable, AP_G_rund, P_G_Um, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Pour_At, false, V_G_Schuette, O_Item_Pourable, P_G_An, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Pour_At, false, V_G_Schuette, O_Item_Pourable, P_G_Am, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Pour_At, false, V_G_Schuette, O_Item_Pourable, P_G_Ans, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Pour_At, false, V_G_Schuett, O_Item_Pourable, P_G_An, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Pour_At, false, V_G_Schuett, O_Item_Pourable, P_G_Am, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Pour_At, false, V_G_Schuett, O_Item_Pourable, P_G_Ans, O_Item_PourTarget);


            iff.InitIFParseSyntaxG(O_Pour_At, false, V_G_Giesse, O_Item_Pourable, P_G_Auf, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Pour_At, false, V_G_Giesse, O_Item_Pourable, P_G_Aufs, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Pour_At, false, V_G_Giesse, O_Item_Pourable, AP_G_rund, P_G_Um, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Pour_At, false, V_G_Giess, O_Item_Pourable, P_G_Auf, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Pour_At, false, V_G_Giess, O_Item_Pourable, P_G_Aufs, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Pour_At, false, V_G_Giess, O_Item_Pourable, AP_G_rund, P_G_Um, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Pour_At, false, V_G_Giesse, O_Item_Pourable, P_G_An, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Pour_At, false, V_G_Giesse, O_Item_Pourable, P_G_Am, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Pour_At, false, V_G_Giesse, O_Item_Pourable, P_G_Ans, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Pour_At, false, V_G_Giess, O_Item_Pourable, P_G_An, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Pour_At, false, V_G_Giess, O_Item_Pourable, P_G_Am, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Pour_At, false, V_G_Giess, O_Item_Pourable, P_G_Ans, O_Item_PourTarget);

            iff.InitIFParseSyntaxG(O_Empty, V_G_Leere, O_Item_Pourable );
            iff.InitIFParseSyntaxG(O_Empty, V_G_Entleere, O_Item_Pourable);

            iff.InitIFParseSyntaxG(O_Empty_At, false, V_G_Leere, O_Item_Pourable, P_G_Auf, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Empty_At, false, V_G_Leere, O_Item_Pourable, P_G_Aufs, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Empty_At, false, V_G_Leere, O_Item_Pourable, AP_G_rund, P_G_Um, O_Item_PourTarget);
            // iff.InitIFParseSyntaxG(O_Empty_At, false, V_G_Leere, O_Item_Pourable, P_G_Auf, O_Item_PourTarget);
            // iff.InitIFParseSyntaxG(O_Empty_At, false, V_G_Leere, O_Item_Pourable, P_G_Aufs, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Empty_At, false, V_G_Leere, O_Item_Pourable, AP_G_rund, P_G_Um, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Empty_At, false, V_G_Leere, O_Item_Pourable, P_G_An, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Empty_At, false, V_G_Leere, O_Item_Pourable, P_G_Am, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Empty_At, false, V_G_Leere, O_Item_Pourable, P_G_Ans, O_Item_PourTarget);

            iff.InitIFParseSyntaxG(O_Empty_At, false, V_G_Entleere, O_Item_Pourable, P_G_Auf, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Empty_At, false, V_G_Entleere, O_Item_Pourable, P_G_Aufs, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Empty_At, false, V_G_Entleere, O_Item_Pourable, AP_G_rund, P_G_Um, O_Item_PourTarget);
            // iff.InitIFParseSyntaxG(O_Empty_At, false, V_G_Leere, O_Item_Pourable, P_G_Auf, O_Item_PourTarget);
            // iff.InitIFParseSyntaxG(O_Empty_At, false, V_G_Leere, O_Item_Pourable, P_G_Aufs, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Empty_At, false, V_G_Entleere, O_Item_Pourable, AP_G_rund, P_G_Um, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Empty_At, false, V_G_Entleere, O_Item_Pourable, P_G_An, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Empty_At, false, V_G_Entleere, O_Item_Pourable, P_G_Am, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Empty_At, false, V_G_Entleere, O_Item_Pourable, P_G_Ans, O_Item_PourTarget);


            iff.InitIFParseSyntaxG(O_Pour_At, false, V_G_Schuette, O_Item_Pourable, P_G_Um, O_Item_PourTarget, P_G_Herum);
            iff.InitIFParseSyntaxG(O_Pour_At, false, V_G_Schuette, O_Item_Pourable, P_G_Um, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Pour_At, false, V_G_Schuett, O_Item_Pourable, P_G_Um, O_Item_PourTarget, P_G_Herum);
            iff.InitIFParseSyntaxG(O_Pour_At, false, V_G_Schuett, O_Item_Pourable, P_G_Um, O_Item_PourTarget);

            iff.InitIFParseSyntaxG(O_Pour_At, false, V_G_Giesse, O_Item_Pourable, P_G_Um, O_Item_PourTarget, P_G_Herum);
            iff.InitIFParseSyntaxG(O_Pour_At, false, V_G_Giesse, O_Item_Pourable, P_G_Um, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Pour_At, false, V_G_Giess, O_Item_Pourable, P_G_Um, O_Item_PourTarget, P_G_Herum);
            iff.InitIFParseSyntaxG(O_Pour_At, false, V_G_Giess, O_Item_Pourable, P_G_Um, O_Item_PourTarget);

            iff.InitIFParseSyntaxG(O_Pour_In, false, V_G_Schuette, O_Item_Pourable, P_G_In, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Pour_In, false, V_G_Schuett, O_Item_Pourable, P_G_In, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Pour_In, false, V_G_Schuette, O_Item_Pourable, P_G_In, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Pour_In, false, V_G_Schuett, O_Item_Pourable, P_G_In, O_Item_PourTarget);

            iff.InitIFParseSyntaxG(O_Pour_In, false, V_G_Schuette, O_Item_Pourable, P_G_Ins, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Pour_In, false, V_G_Schuett, O_Item_Pourable, P_G_Ins, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Pour_In, false, V_G_Schuette, O_Item_Pourable, P_G_Ins, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Pour_In, false, V_G_Schuett, O_Item_Pourable, P_G_Ins, O_Item_PourTarget);

            iff.InitIFParseSyntaxG(O_Pour_In, false, V_G_Giesse, O_Item_Pourable, P_G_In, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Pour_In, false, V_G_Giess, O_Item_Pourable, P_G_In, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Pour_In, false, V_G_Giesse, O_Item_Pourable, P_G_In, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Pour_In, false, V_G_Giess, O_Item_Pourable, P_G_In, O_Item_PourTarget);

            iff.InitIFParseSyntaxG(O_Pour_In, false, V_G_Giesse, O_Item_Pourable, P_G_Ins, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Pour_In, false, V_G_Giess, O_Item_Pourable, P_G_Ins, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Pour_In, false, V_G_Giesse, O_Item_Pourable, P_G_Ins, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Pour_In, false, V_G_Giess, O_Item_Pourable, P_G_Ins, O_Item_PourTarget);

            iff.InitIFParseSyntaxG(O_Pour_Solo, V_G_Schuette, O_Item_Pourable, P_G_Aus);
            iff.InitIFParseSyntaxG(O_Pour_Solo, V_G_Schuett, O_Item_Pourable, P_G_Aus);
            iff.InitIFParseSyntaxG(O_Pour_Solo, V_G_Giesse, O_Item_Pourable, P_G_Aus);
            iff.InitIFParseSyntaxG(O_Pour_Solo, V_G_Giess, O_Item_Pourable, P_G_Aus);

            iff.InitIFParseSyntaxG(O_Empty_At, false, V_G_Leere, O_Item_Pourable, P_G_Um, O_Item_PourTarget, P_G_Herum);
            iff.InitIFParseSyntaxG(O_Empty_At, false, V_G_Leere, O_Item_Pourable, P_G_Um, O_Item_PourTarget);

            iff.InitIFParseSyntaxG(O_Empty_In, false, V_G_Leere, O_Item_Pourable, P_G_In, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Empty_In, false, V_G_Leere, O_Item_Pourable, P_G_Ins, O_Item_PourTarget);

            iff.InitIFParseSyntaxG(O_Empty_Solo, V_G_Leere, O_Item_Pourable, P_G_Aus);

            iff.InitIFParseSyntaxG(O_Empty_At, false, V_G_Entleere, O_Item_Pourable, P_G_Um, O_Item_PourTarget, P_G_Herum);
            iff.InitIFParseSyntaxG(O_Empty_At, false, V_G_Entleere, O_Item_Pourable, P_G_Um, O_Item_PourTarget);

            iff.InitIFParseSyntaxG(O_Empty_In, false, V_G_Entleere, O_Item_Pourable, P_G_In, O_Item_PourTarget);
            iff.InitIFParseSyntaxG(O_Empty_In, false, V_G_Entleere, O_Item_Pourable, P_G_Ins, O_Item_PourTarget);

            // iff.InitIFParseSyntaxG(O_Empty_Solo, V_G_Entleere, O_Item_Pourable);

            iff.InitIFParseSyntaxG(O_Tip_At, false, V_G_Kippe, O_Item_Tipable, P_G_Auf, O_Item_TipTarget);
            iff.InitIFParseSyntaxG(O_Tip_At, false, V_G_Kipp, O_Item_Tipable, P_G_Auf, O_Item_TipTarget);
            iff.InitIFParseSyntaxG(O_Tip_At, false, V_G_Kippe, O_Item_Tipable, P_G_Aufs, O_Item_TipTarget);
            iff.InitIFParseSyntaxG(O_Tip_At, false, V_G_Kipp, O_Item_Tipable, P_G_Aufs, O_Item_TipTarget);
            iff.InitIFParseSyntaxG(O_Tip_At, false, V_G_Kippe, O_Item_Tipable, P_G_An, O_Item_TipTarget);
            iff.InitIFParseSyntaxG(O_Tip_At, false, V_G_Kippe, O_Item_Tipable, P_G_Am, O_Item_TipTarget);
            iff.InitIFParseSyntaxG(O_Tip_At, false, V_G_Kippe, O_Item_Tipable, P_G_Ans, O_Item_TipTarget);
            iff.InitIFParseSyntaxG(O_Tip_At, false, V_G_Kipp, O_Item_Tipable, P_G_An, O_Item_TipTarget);
            iff.InitIFParseSyntaxG(O_Tip_At, false, V_G_Kipp, O_Item_Tipable, P_G_Am, O_Item_TipTarget);
            iff.InitIFParseSyntaxG(O_Tip_At, false, V_G_Kipp, O_Item_Tipable, P_G_Ans, O_Item_TipTarget);
            iff.InitIFParseSyntaxG(O_Tip_At, false, V_G_Kippe, O_Item_Tipable, P_G_Unter, O_Item_TipTarget);
            iff.InitIFParseSyntaxG(O_Tip_At, false, V_G_Kipp, O_Item_Tipable, P_G_Unter, O_Item_TipTarget);

            iff.InitIFParseSyntaxG(O_Tip_In, false, V_G_Kippe, O_Item_Tipable, P_G_In, O_Item_TipTarget);
            iff.InitIFParseSyntaxG(O_Tip_In, false, V_G_Kipp, O_Item_Tipable, P_G_In, O_Item_TipTarget);
            iff.InitIFParseSyntaxG(O_Tip_In, false, V_G_Kippe, O_Item_Tipable, P_G_Ins, O_Item_TipTarget);
            iff.InitIFParseSyntaxG(O_Tip_In, false, V_G_Kipp, O_Item_Tipable, P_G_Ins, O_Item_TipTarget);

            iff.InitIFParseSyntaxG(O_Tip_Solo, false, V_G_Kippe, O_Item_Tipable, P_G_Aus);
            iff.InitIFParseSyntaxG(O_Tip_Solo, false, V_G_Kipp, O_Item_Tipable, P_G_Aus );

            iff.InitIFParseSyntaxG(O_Spread, false, V_G_Verteile, O_Item_Spreadable);
            iff.InitIFParseSyntaxG(O_Spread, false,  V_G_Verteil, O_Item_Spreadable);

            iff.InitIFParseSyntaxG(O_Spread_On, false, "AA", V_G_Verteile, O_Item_Spreadable, P_G_Um, O_Item_SpreadTarget);
            iff.InitIFParseSyntaxG(O_Spread_On, false, "AA", V_G_Verteil, O_Item_Spreadable, P_G_Um, O_Item_SpreadTarget);
            iff.InitIFParseSyntaxG(O_Spread_On, false, "AA", V_G_Verteile, O_Item_Spreadable, P_G_Auf, O_Item_SpreadTarget);
            iff.InitIFParseSyntaxG(O_Spread_On, false, "AA", V_G_Verteil, O_Item_Spreadable, P_G_Auf, O_Item_SpreadTarget);
            iff.InitIFParseSyntaxG(O_Spread_On, false, "AA", V_G_Verteile, O_Item_Spreadable, P_G_Aufs, O_Item_SpreadTarget);
            iff.InitIFParseSyntaxG(O_Spread_On, false, "AA", V_G_Verteil, O_Item_Spreadable, P_G_Aufs, O_Item_SpreadTarget);
            iff.InitIFParseSyntaxG(O_Spread_On, false, "AA", V_G_Verteile, O_Item_Spreadable, P_G_An, O_Item_SpreadTarget);
            iff.InitIFParseSyntaxG(O_Spread_On, false, "AA", V_G_Verteile, O_Item_Spreadable, P_G_Am, O_Item_SpreadTarget);
            iff.InitIFParseSyntaxG(O_Spread_On, false, "AA", V_G_Verteile, O_Item_Spreadable, P_G_Ans, O_Item_SpreadTarget);
            iff.InitIFParseSyntaxG(O_Spread_On, false, "AA", V_G_Verteil, O_Item_Spreadable, P_G_An, O_Item_SpreadTarget);
            iff.InitIFParseSyntaxG(O_Spread_On, false, "AA", V_G_Verteil, O_Item_Spreadable, P_G_Am, O_Item_SpreadTarget);
            iff.InitIFParseSyntaxG(O_Spread_On, false, "AA", V_G_Verteil, O_Item_Spreadable, P_G_Ans, O_Item_SpreadTarget);

            iff.InitIFParseSyntaxG(O_Spread_On, false, "AA", V_G_Verteile, O_Item_Spreadable, P_G_Um, O_Item_SpreadTarget, P_G_Herum);
            iff.InitIFParseSyntaxG(O_Spread_On, false, "AA", V_G_Verteil, O_Item_Spreadable, P_G_Um, O_Item_SpreadTarget, P_G_Herum);

            iff.InitIFParseSyntaxG(O_Fire, false, V_G_Feuere, O_Item_Fireable);
            iff.InitIFParseSyntaxG(O_Fire, false, V_G_Feuere, O_Item_Fireable, P_G_Ab);
            iff.InitIFParseSyntaxG(O_Fire, false, VN_G_Feuer, O_Item_Fireable);
            iff.InitIFParseSyntaxG(O_Fire, false, VN_G_Feuer, O_Item_Fireable, P_G_Ab);

            iff.InitIFParseSyntaxG(O_Sit, false, V_G_Sitze, O_Item_Sitable);
            iff.InitIFParseSyntaxG(O_Sit, false, VN_G_Sitz, O_Item_Sitable );
            iff.InitIFParseSyntaxG(O_Sit, false, V_G_Setze, O_Item_Sitable);
            iff.InitIFParseSyntaxG(O_Sit, false, V_G_Setz, O_Item_Sitable);
            iff.InitIFParseSyntaxG(O_Sit, false, V_G_Setze, O_Item_Talkable );
            iff.InitIFParseSyntaxG(O_Sit, false, V_G_Setz, O_Item_Talkable);
            iff.InitIFParseSyntaxG(O_Sit, false, V_G_Sitze, P_G_In, O_Item_Sitable);
            iff.InitIFParseSyntaxG(O_Sit, false, VN_G_Sitz, P_G_In, O_Item_Sitable);
            iff.InitIFParseSyntaxG(O_Sit, false, V_G_Setze, P_G_In, O_Item_Sitable);
            iff.InitIFParseSyntaxG(O_Sit, false, V_G_Setz, P_G_In, O_Item_Sitable);
            iff.InitIFParseSyntaxG(O_Sit, false, V_G_Sitze, P_G_Im, O_Item_Sitable);
            iff.InitIFParseSyntaxG(O_Sit, false, VN_G_Sitz, P_G_Im, O_Item_Sitable);
            iff.InitIFParseSyntaxG(O_Sit, false, V_G_Setze, P_G_Im, O_Item_Sitable);
            iff.InitIFParseSyntaxG(O_Sit, false, V_G_Setz, P_G_Im, O_Item_Sitable);

            iff.InitIFParseSyntaxG(O_Sit3, false, V_G_Sitze, O_Item_Talkable, O_Item_Sitable);
            iff.InitIFParseSyntaxG(O_Sit3, false, VN_G_Sitz, O_Item_Talkable, O_Item_Sitable);
            iff.InitIFParseSyntaxG(O_Sit3, false, V_G_Setze, O_Item_Talkable, O_Item_Sitable);
            iff.InitIFParseSyntaxG(O_Sit3, false, V_G_Setz, O_Item_Talkable, O_Item_Sitable);
            iff.InitIFParseSyntaxG(O_Sit3, false, V_G_Setze, O_Item_Talkable, O_Item_Talkable);
            iff.InitIFParseSyntaxG(O_Sit3, false, V_G_Setz, O_Item_Talkable, O_Item_Talkable);
            iff.InitIFParseSyntaxG(O_Sit3, false, "AA", V_G_Sitze, O_Item_Talkable, P_G_In, O_Item_Sitable);
            iff.InitIFParseSyntaxG(O_Sit3, false, "AA", VN_G_Sitz, O_Item_Talkable, P_G_In, O_Item_Sitable);
            iff.InitIFParseSyntaxG(O_Sit3, false, "AA", V_G_Setze, O_Item_Talkable, P_G_In, O_Item_Sitable);
            iff.InitIFParseSyntaxG(O_Sit3, false, "AA", V_G_Setz, O_Item_Talkable, P_G_In, O_Item_Sitable);
            iff.InitIFParseSyntaxG(O_Sit3, false, "AA", V_G_Sitze, O_Item_Talkable, P_G_Im, O_Item_Sitable);
            iff.InitIFParseSyntaxG(O_Sit3, false, "AA", VN_G_Sitz, O_Item_Talkable, P_G_Im, O_Item_Sitable);
            iff.InitIFParseSyntaxG(O_Sit3, false, "AA", V_G_Setze, O_Item_Talkable, P_G_Im, O_Item_Sitable);
            iff.InitIFParseSyntaxG(O_Sit3, false, "AA", V_G_Setz, O_Item_Talkable, P_G_Im, O_Item_Sitable);

            iff.InitIFParseSyntaxG(O_Sit3, false, "AA", V_G_Sitze, O_Item_Talkable, P_G_Auf, O_Item_Sitable);
            iff.InitIFParseSyntaxG(O_Sit3, false, "AA", VN_G_Sitz, O_Item_Talkable, P_G_Auf, O_Item_Sitable);
            iff.InitIFParseSyntaxG(O_Sit3, false, "AA", V_G_Setze, O_Item_Talkable, P_G_Auf, O_Item_Sitable);
            iff.InitIFParseSyntaxG(O_Sit3, false, "AA", V_G_Setz, O_Item_Talkable, P_G_Auf, O_Item_Sitable);

            iff.InitIFParseSyntaxG(O_Sit3, false, "AA", V_G_Sitze, O_Item_Talkable, P_G_Aufs, O_Item_Sitable);
            iff.InitIFParseSyntaxG(O_Sit3, false, "AA", VN_G_Sitz, O_Item_Talkable, P_G_Aufs, O_Item_Sitable);
            iff.InitIFParseSyntaxG(O_Sit3, false, "AA", V_G_Setze, O_Item_Talkable, P_G_Aufs, O_Item_Sitable);
            iff.InitIFParseSyntaxG(O_Sit3, false, "AA", V_G_Setz, O_Item_Talkable, P_G_Aufs, O_Item_Sitable);

            iff.InitIFParseSyntaxG(O_Sit2, false, V_G_Setze, O_Item_Talkable, P_G_Hin );
            iff.InitIFParseSyntaxG(O_Sit2, false, V_G_Setz, O_Item_Talkable, P_G_Hin);

            iff.InitIFParseSyntaxG(O_Activate, V_G_Aktiviere, O_Item_Activateable);
            iff.InitIFParseSyntaxG(O_Activate, V_G_Aktivier, O_Item_Activateable);
            iff.InitIFParseSyntaxG(O_Deactivate, V_G_Deaktiviere, O_Item_Activateable);
            iff.InitIFParseSyntaxG(O_Deactivate, V_G_Deaktivier, O_Item_Activateable);

            iff.InitIFParseSyntaxG(O_Start, V_G_Starte, O_Item_Startable);
            iff.InitIFParseSyntaxG(O_Start, V_G_Start, O_Item_Startable);

            iff.InitIFParseSyntaxGCase(O_Connect_With, "AD", V_G_Verbinde, O_Item_Connectable, P_G_Mit, O_Item_ConnectTarget );
            iff.InitIFParseSyntaxGCase(O_Connect_With, "AD", V_G_Verbinde, O_Item_Connectable, P_G_An, O_Item_ConnectTarget);
            iff.InitIFParseSyntaxGCase(O_Connect_With, "AD", V_G_Verbinde, O_Item_Connectable, P_G_Am, O_Item_ConnectTarget);
            iff.InitIFParseSyntaxGCase(O_Connect_With, "AD", V_G_Verbinde, O_Item_Connectable, P_G_Ans, O_Item_ConnectTarget);

            iff.InitIFParseSyntaxG(O_Leave, V_G_Verlasse, O_Item_Leaveable);
            iff.InitIFParseSyntaxG(O_Leave, V_G_Verlass, O_Item_Leaveable);

            iff.InitIFParseSyntaxG(O_Climb_Out, V_G_Klettere, P_G_Aus, O_Item_Climboutable);
            iff.InitIFParseSyntaxG(O_Climb_Out, V_G_Kletter, P_G_Aus, O_Item_Climboutable);

            iff.InitIFParseSyntaxG(O_Repair, V_G_Repariere, O_Item_Repairable);
            iff.InitIFParseSyntaxG(O_Repair, V_G_Reparier, O_Item_Repairable);
            iff.InitIFParseSyntaxG(O_Repair_With, V_G_Repariere, O_Item_Repairable, P_G_Mit, O_Item_RepairTool );
            iff.InitIFParseSyntaxG(O_Repair_With, V_G_Reparier, O_Item_Repairable, P_G_Mit, O_Item_RepairTool);

            iff.InitIFParseSyntaxG(O_Switch_On, V_G_Schalte, O_Item_Switchonable, P_G_An);
            iff.InitIFParseSyntaxG(O_Switch_On, V_G_Schalte, O_Item_Switchonable, Art_G_Ein);
            iff.InitIFParseSyntaxG(O_Switch_On, V_G_Schalte, P_G_An, O_Item_Switchonable);
            iff.InitIFParseSyntaxG(O_Switch_On, V_G_Schalt, O_Item_Switchonable, P_G_An);
            iff.InitIFParseSyntaxG(O_Switch_On, V_G_Schalt, O_Item_Switchonable, Art_G_Ein);
            iff.InitIFParseSyntaxG(O_Switch_On, V_G_Schalt, P_G_An, O_Item_Switchonable);

            iff.InitIFParseSyntaxG(O_Switch_Off, V_G_Schalte, O_Item_Switchonable, P_G_Aus);
            iff.InitIFParseSyntaxG(O_Switch_Off, V_G_Schalte, P_G_Aus, O_Item_Switchonable);
            iff.InitIFParseSyntaxG(O_Switch_Off, V_G_Schalt, O_Item_Switchonable, P_G_Aus);
            iff.InitIFParseSyntaxG(O_Switch_Off, V_G_Schalt, P_G_Aus, O_Item_Switchonable);

            iff.InitIFParseSyntaxG(O_Stop, V_G_Halte, O_Item_Switchonable, P_G_An );
            iff.InitIFParseSyntaxG(O_Stop, V_G_Halt, O_Item_Switchonable, P_G_An);

            iff.InitIFParseSyntaxG(O_Paddle_Solo, NV_G_Paddel );
            GlobalSpecs.CurrentGame!.IFParseSyntaxG[GlobalSpecs.CurrentGame!.IFParseSyntaxG.Count - 1].IFParseElements[0].Probability = 2.0d;
            iff.InitIFParseSyntaxGCase(O_Paddle, false, "AD", NV_G_Paddel, P_G_Mit, O_Item_Paddleable );
            iff.InitIFParseSyntaxG(O_Paddle_Solo, false, V_G_Paddle);
            iff.InitIFParseSyntaxGCase(O_Paddle, false, "AD", V_G_Paddle, P_G_Mit, O_Item_Paddleable);
            iff.InitIFParseSyntaxG(O_Unmoor_Solo, false, V_G_Lege, P_G_Ab );
            iff.InitIFParseSyntaxG(O_Unmoor_Solo, false, V_G_Leg, P_G_Ab);

            iff.InitIFParseSyntaxG(O_Paddle_Solo, false, NV_G_Ruder);
            GlobalSpecs.CurrentGame!.IFParseSyntaxG[GlobalSpecs.CurrentGame!.IFParseSyntaxG.Count - 1].IFParseElements[0].Probability = 2.0d;
            iff.InitIFParseSyntaxGCase(O_Paddle, false, "AD", NV_G_Ruder, P_G_Mit, O_Item_Paddleable);
            iff.InitIFParseSyntaxG(O_Paddle_Solo, false, V_G_Rudere);
            iff.InitIFParseSyntaxGCase(O_Paddle, false, "AD", V_G_Rudere, P_G_Mit, O_Item_Paddleable);

            iff.InitIFParseSyntaxG(O_Paddle_To, false, NV_G_Paddel, P_G_Zu, O_Item_PaddleTarget);
            iff.InitIFParseSyntaxG(O_Paddle_To, false, V_G_Paddle, P_G_Zu, O_Item_PaddleTarget);
            iff.InitIFParseSyntaxG(O_Paddle_To, false, NV_G_Ruder, P_G_Zu, O_Item_PaddleTarget);
            iff.InitIFParseSyntaxG(O_Paddle_To, false, V_G_Rudere, P_G_Zu, O_Item_PaddleTarget);
            iff.InitIFParseSyntaxG(O_Paddle_To, false, NV_G_Paddel, P_G_Zum, O_Item_PaddleTarget);
            iff.InitIFParseSyntaxG(O_Paddle_To, false, V_G_Paddle, P_G_Zum, O_Item_PaddleTarget);
            iff.InitIFParseSyntaxG(O_Paddle_To, false, NV_G_Ruder, P_G_Zum, O_Item_PaddleTarget);
            iff.InitIFParseSyntaxG(O_Paddle_To, false, V_G_Rudere, P_G_Zum, O_Item_PaddleTarget);
            iff.InitIFParseSyntaxG(O_Paddle_To, false, NV_G_Paddel, P_G_Zur, O_Item_PaddleTarget);
            iff.InitIFParseSyntaxG(O_Paddle_To, false, V_G_Paddle, P_G_Zur, O_Item_PaddleTarget);
            iff.InitIFParseSyntaxG(O_Paddle_To, false, NV_G_Ruder, P_G_Zur, O_Item_PaddleTarget);
            iff.InitIFParseSyntaxG(O_Paddle_To, false, V_G_Rudere, P_G_Zur, O_Item_PaddleTarget);
            iff.InitIFParseSyntaxG(O_Paddle_To, false, NV_G_Paddel, O_Item_PaddleTarget);
            iff.InitIFParseSyntaxG(O_Paddle_To, false, V_G_Paddle, O_Item_PaddleTarget);
            iff.InitIFParseSyntaxG(O_Paddle_To, false, NV_G_Ruder, O_Item_PaddleTarget);
            iff.InitIFParseSyntaxG(O_Paddle_To, false, V_G_Rudere, O_Item_PaddleTarget);


            iff.InitIFParseSyntaxG(O_Stretch, V_G_Spann, O_Item_Stretchable, P_G_Zwischen, O_Item_StretchTarget );
            iff.InitIFParseSyntaxG(O_Stretch, V_G_Spanne, O_Item_Stretchable, P_G_Zwischen, O_Item_StretchTarget);

            iff.InitIFParseSyntaxG(O_Stretch_Over, V_G_Spann, O_Item_Stretchable, V_G_Ueber, O_Item_StretchTarget);
            iff.InitIFParseSyntaxG(O_Stretch_Over, V_G_Spanne, O_Item_Stretchable, V_G_Ueber, O_Item_StretchTarget);

            iff.InitIFParseSyntaxG(O_Pull_From, V_G_Ziehe, O_Item_Pullable, P_G_Von, O_Item_Pullsource);
            iff.InitIFParseSyntaxG(O_Pull_From, V_G_Zieh, O_Item_Pullable, P_G_Von, O_Item_Pullsource);
            iff.InitIFParseSyntaxG(O_Pull_From, V_G_Ziehe, O_Item_Pullable, P_G_Aus, O_Item_Pullsource);
            iff.InitIFParseSyntaxG(O_Pull_From, V_G_Zieh, O_Item_Pullable, P_G_Aus, O_Item_Pullsource);
            iff.InitIFParseSyntaxG(O_Remove_From, V_G_Entferne, O_Item_Removeable, P_G_Von, O_Item_Removesource);
            iff.InitIFParseSyntaxG(O_Remove_From, V_G_Entfern, O_Item_Removeable, P_G_Von, O_Item_Removesource);
            iff.InitIFParseSyntaxG(O_Pull_From, V_G_Ziehe, O_Item_Pullable, P_G_Vom, O_Item_Pullsource);
            iff.InitIFParseSyntaxG(O_Pull_From, V_G_Zieh, O_Item_Pullable, P_G_Vom, O_Item_Pullsource);
            iff.InitIFParseSyntaxG(O_Remove_From, V_G_Entferne, O_Item_Removeable, P_G_Vom, O_Item_Removesource);
            iff.InitIFParseSyntaxG(O_Remove_From, V_G_Entfern, O_Item_Removeable, P_G_Vom, O_Item_Removesource);
            iff.InitIFParseSyntaxG(O_Remove, V_G_Entferne, O_Item_Removeable);
            iff.InitIFParseSyntaxG(O_Remove, V_G_Entfern, O_Item_Removeable);
            iff.InitIFParseSyntaxG(O_Pull_Off, V_G_Ziehe, O_Item_Pullable, P_G_Ab );
            iff.InitIFParseSyntaxG(O_Pull_Off, V_G_Zieh, O_Item_Pullable, P_G_Ab);

            iff.InitIFParseSyntaxG(O_Surface, V_G_Tauche, P_G_Auf);
            iff.InitIFParseSyntaxG(O_Surface, V_G_Tauch, P_G_Auf);
            iff.InitIFParseSyntaxG(O_Sleep_Solo, V_G_Schlafe);
            iff.InitIFParseSyntaxG(O_Sleep, V_G_Schlafe, O_Item_Sleepable);
            iff.InitIFParseSyntaxG(O_Sleep, V_G_Schlaf, O_Item_Sleepable );
            iff.InitIFParseSyntaxG(O_Sleep, V_G_Schlafe, P_G_In, O_Item_Sleepable);
            iff.InitIFParseSyntaxG(O_Sleep, V_G_Schlaf, P_G_In, O_Item_Sleepable);
            iff.InitIFParseSyntaxG(O_Sleep, V_G_Schlafe, P_G_Im, O_Item_Sleepable);
            iff.InitIFParseSyntaxG(O_Sleep, V_G_Schlaf, P_G_Im, O_Item_Sleepable);
            iff.InitIFParseSyntaxG(O_Sleep, V_G_Schlafe, P_G_Auf, O_Item_Sleepable);
            iff.InitIFParseSyntaxG(O_Sleep, V_G_Schlaf, P_G_Auf, O_Item_Sleepable);
            iff.InitIFParseSyntaxG(O_Sleep, V_G_Schlafe, P_G_Aufs, O_Item_Sleepable);
            iff.InitIFParseSyntaxG(O_Sleep, V_G_Schlaf, P_G_Aufs, O_Item_Sleepable);
            iff.InitIFParseSyntaxG(O_Scatter_At, V_G_Streue, O_Item_Scatterable, P_G_Auf, O_Item_ScatterTarget);
            iff.InitIFParseSyntaxG(O_Scatter_At, V_G_Streu, O_Item_Scatterable, P_G_Auf, O_Item_ScatterTarget);
            iff.InitIFParseSyntaxG(O_Scatter_At, V_G_Streue, O_Item_Scatterable, P_G_Aufs, O_Item_ScatterTarget);
            iff.InitIFParseSyntaxG(O_Scatter_At, V_G_Streu, O_Item_Scatterable, P_G_Aufs, O_Item_ScatterTarget);
            iff.InitIFParseSyntaxG(O_Scatter_At, V_G_Streue, O_Item_Scatterable, P_G_Um, O_Item_ScatterTarget, P_G_Herum);
            iff.InitIFParseSyntaxG(O_Scatter_At, V_G_Streu, O_Item_Scatterable, P_G_Um, O_Item_ScatterTarget, P_G_Herum);
            iff.InitIFParseSyntaxG(O_Scatter_At, V_G_Streue, O_Item_Scatterable, P_G_Um, O_Item_ScatterTarget);
            iff.InitIFParseSyntaxG(O_Scatter_At, V_G_Streu, O_Item_Scatterable, P_G_Um, O_Item_ScatterTarget);
            iff.InitIFParseSyntaxG(O_Scatter_At, V_G_Streue, O_Item_Scatterable, P_G_An, O_Item_ScatterTarget);
            iff.InitIFParseSyntaxG(O_Scatter_At, V_G_Streue, O_Item_Scatterable, P_G_Am, O_Item_ScatterTarget);
            iff.InitIFParseSyntaxG(O_Scatter_At, V_G_Streue, O_Item_Scatterable, P_G_Ans, O_Item_ScatterTarget);
            iff.InitIFParseSyntaxG(O_Scatter_At, V_G_Streu, O_Item_Scatterable, P_G_An, O_Item_ScatterTarget);
            iff.InitIFParseSyntaxG(O_Scatter_At, V_G_Streu, O_Item_Scatterable, P_G_Am, O_Item_ScatterTarget);
            iff.InitIFParseSyntaxG(O_Scatter_At, V_G_Streu, O_Item_Scatterable, P_G_Ans, O_Item_ScatterTarget);

            iff.InitIFParseSyntaxG(O_Charge, NV_G_Lade, O_Item_Loadable );
            iff.InitIFParseSyntaxG(O_Charge, V_G_Lad, O_Item_Loadable );

            iff.InitIFParseSyntaxGCase(O_Charge_With, "AD", NV_G_Lade, O_Item_Loadable, P_G_Mit, O_Item_LoadTool);
            iff.InitIFParseSyntaxGCase(O_Charge_With, "AD", V_G_Lad, O_Item_Loadable, P_G_Mit, O_Item_LoadTool);
            iff.InitIFParseSyntaxG(O_Charge_With, NV_G_Lade, O_Item_Loadable, P_G_An, O_Item_LoadTool);
            iff.InitIFParseSyntaxG(O_Charge_With, NV_G_Lade, O_Item_Loadable, P_G_Am, O_Item_LoadTool);
            iff.InitIFParseSyntaxG(O_Charge_With, NV_G_Lade, O_Item_Loadable, P_G_Ans, O_Item_LoadTool);
            iff.InitIFParseSyntaxG(O_Charge_With, V_G_Lad, O_Item_Loadable, P_G_An, O_Item_LoadTool);
            iff.InitIFParseSyntaxG(O_Charge_With, V_G_Lad, O_Item_Loadable, P_G_Am, O_Item_LoadTool);
            iff.InitIFParseSyntaxG(O_Charge_With, V_G_Lad, O_Item_Loadable, P_G_Ans, O_Item_LoadTool);
            iff.InitIFParseSyntaxGCase(O_Charge_With, "AD", NV_G_Lade, O_Item_Loadable, P_G_Mit, O_Item_LoadTool, P_G_Auf);
            iff.InitIFParseSyntaxGCase(O_Charge_With, "AD", V_G_Lad, O_Item_Loadable, P_G_Mit, O_Item_LoadTool, P_G_Auf);
            iff.InitIFParseSyntaxG(O_Charge_With, NV_G_Lade, O_Item_Loadable, P_G_An, O_Item_LoadTool, P_G_Auf);
            iff.InitIFParseSyntaxG(O_Charge_With, NV_G_Lade, O_Item_Loadable, P_G_Am, O_Item_LoadTool, P_G_Auf);
            iff.InitIFParseSyntaxG(O_Charge_With, V_G_Lad, O_Item_Loadable, P_G_An, O_Item_LoadTool, P_G_Auf);
            iff.InitIFParseSyntaxG(O_Charge_With, V_G_Lad, O_Item_Loadable, P_G_Am, O_Item_LoadTool, P_G_Auf);
            iff.InitIFParseSyntaxG(O_Get_Out, V_G_Steige, P_G_Aus, O_Item_Climboutable);
            iff.InitIFParseSyntaxG(O_Get_Out, V_G_Steig, P_G_Aus, O_Item_Climboutable);
            iff.InitIFParseSyntaxG(O_Get_Out, V_G_Steige, P_G_Aus, O_Item_Climboutable, P_G_Aus);
            iff.InitIFParseSyntaxG(O_Get_Out, V_G_Steig, P_G_Aus, O_Item_Climboutable, P_G_Aus);
            iff.InitIFParseSyntaxG(O_Grease_At, V_G_Schmiere, O_Item_Greaseable, P_G_Auf, O_Item_GreaseTarget );
            iff.InitIFParseSyntaxG(O_Grease_At, V_G_Schmier, O_Item_Greaseable, P_G_Auf, O_Item_GreaseTarget );
            iff.InitIFParseSyntaxG(O_Grease_At, V_G_Schmiere, O_Item_Greaseable, P_G_Aufs, O_Item_GreaseTarget);
            iff.InitIFParseSyntaxG(O_Grease_At, V_G_Schmier, O_Item_Greaseable, P_G_Aufs, O_Item_GreaseTarget);
            iff.InitIFParseSyntaxG(O_Grease_At, V_G_Schmiere, O_Item_Greaseable, P_G_An, O_Item_GreaseTarget);
            iff.InitIFParseSyntaxG(O_Grease_At, V_G_Schmiere, O_Item_Greaseable, P_G_Am, O_Item_GreaseTarget);
            iff.InitIFParseSyntaxG(O_Grease_At, V_G_Schmiere, O_Item_Greaseable, P_G_Ans, O_Item_GreaseTarget);
            iff.InitIFParseSyntaxG(O_Grease_At, V_G_Schmier, O_Item_Greaseable, P_G_An, O_Item_GreaseTarget);
            iff.InitIFParseSyntaxG(O_Grease_At, V_G_Schmier, O_Item_Greaseable, P_G_Am, O_Item_GreaseTarget);
            iff.InitIFParseSyntaxG(O_Grease_At, V_G_Schmier, O_Item_Greaseable, P_G_Ans, O_Item_GreaseTarget);
            iff.InitIFParseSyntaxG(O_Rub_At, V_G_Reibe, O_Item_Rubable, P_G_Auf, O_Item_RubTarget);
            iff.InitIFParseSyntaxG(O_Rub_At, V_G_Reib, O_Item_Rubable, P_G_Auf, O_Item_RubTarget);
            iff.InitIFParseSyntaxG(O_Rub_At, V_G_Reibe, O_Item_Rubable, P_G_Aufs, O_Item_RubTarget);
            iff.InitIFParseSyntaxG(O_Rub_At, V_G_Reib, O_Item_Rubable, P_G_Aufs, O_Item_RubTarget);
            iff.InitIFParseSyntaxGCase(O_Rub_With, "AD", V_G_Reibe, O_Item_RubTarget, P_G_Mit, O_Item_Rubable );
            iff.InitIFParseSyntaxGCase(O_Rub_With, "AD", V_G_Reib, O_Item_RubTarget, P_G_Mit, O_Item_Rubable);
            iff.InitIFParseSyntaxGCase(O_Rub_With, "AD", V_G_Reibe, O_Item_RubTarget, P_G_Mit, O_Item_Rubable, Art_G_Ein );
            iff.InitIFParseSyntaxGCase(O_Rub_With, "AD", V_G_Reib, O_Item_RubTarget, P_G_Mit, O_Item_Rubable, Art_G_Ein);
            iff.InitIFParseSyntaxG(O_Stand_Up, V_G_Stehe, P_G_Auf);
            iff.InitIFParseSyntaxG(O_Stand_Up, V_G_Steh, P_G_Auf);
            iff.InitIFParseSyntaxG(O_Pluck, V_G_Zupfe, O_Item_Pluckable );
            iff.InitIFParseSyntaxG(O_Pluck, V_G_Zupfe, O_Item_Pluckable, P_G_Ab );
            iff.InitIFParseSyntaxG(O_Pluck, V_G_Zupf, O_Item_Pluckable);
            iff.InitIFParseSyntaxG(O_Pluck, V_G_Zupf, O_Item_Pluckable, P_G_Ab);
            iff.InitIFParseSyntaxG(O_Pluck, V_G_Rupfe, O_Item_Pluckable);
            iff.InitIFParseSyntaxG(O_Pluck, V_G_Rupfe, O_Item_Pluckable, P_G_Ab);
            iff.InitIFParseSyntaxG(O_Pluck, V_G_Rupf, O_Item_Pluckable);
            iff.InitIFParseSyntaxG(O_Pluck, V_G_Rupf, O_Item_Pluckable, P_G_Ab);
            iff.InitIFParseSyntaxG(O_Pluck, V_G_Rupfe, O_Item_Pluckable);
            iff.InitIFParseSyntaxG(O_Pluck, V_G_Rupfe, O_Item_Pluckable, P_G_Aus);
            iff.InitIFParseSyntaxG(O_Pluck, V_G_Rupf, O_Item_Pluckable);
            iff.InitIFParseSyntaxG(O_Pluck, V_G_Rupf, O_Item_Pluckable, P_G_Aus);
            iff.InitIFParseSyntaxG(O_Smoke, V_G_Rauche, O_Item_Smokeable);
            iff.InitIFParseSyntaxG(O_Smoke, NV_G_Rauch, O_Item_Smokeable);
            iff.InitIFParseSyntaxG(O_Stroke, V_G_Streichle, O_Item_Strokeable);
            iff.InitIFParseSyntaxG(O_Stroke, V_G_Streichel, O_Item_Strokeable);

            iff.InitIFParseSyntaxG(O_Dip_In, V_G_Tauche, O_Item_Dipable, P_G_In, O_Item_DipTarget);
            iff.InitIFParseSyntaxG(O_Dip_In, V_G_Tauch, O_Item_Dipable, P_G_In, O_Item_DipTarget);
            iff.InitIFParseSyntaxG(O_Dip_In, V_G_Tunke, O_Item_Dipable, P_G_In, O_Item_DipTarget);
            iff.InitIFParseSyntaxG(O_Dip_In, V_G_Tunk, O_Item_Dipable, P_G_In, O_Item_DipTarget);
            iff.InitIFParseSyntaxG(O_Dip_In, V_G_Tauche, O_Item_Dipable, P_G_Im, O_Item_DipTarget);
            iff.InitIFParseSyntaxG(O_Dip_In, V_G_Tauch, O_Item_Dipable, P_G_Im, O_Item_DipTarget);
            iff.InitIFParseSyntaxG(O_Dip_In, V_G_Tunke, O_Item_Dipable, P_G_Im, O_Item_DipTarget);
            iff.InitIFParseSyntaxG(O_Dip_In, V_G_Tunk, O_Item_Dipable, P_G_Im, O_Item_DipTarget);

            iff.InitIFParseSyntaxG(O_Wrap_Around, V_G_Wickle, O_Item_Wrapable, P_G_Um, O_Item_WrapTarget);
            iff.InitIFParseSyntaxG(O_Wrap_Around, V_G_Wickel, O_Item_Wrapable, P_G_Um, O_Item_WrapTarget);
            iff.InitIFParseSyntaxG(O_Wrap_Around2, V_G_Umwickle, O_Item_WrapTarget, P_G_Mit, O_Item_Wrapable);
            iff.InitIFParseSyntaxG(O_Wrap_Around2, V_G_Umwickel, O_Item_WrapTarget, P_G_Mit, O_Item_Wrapable);

            iff.InitIFParseSyntaxG(O_Wrap, false, V_G_Wickle, O_Item_WrapTarget);
            iff.InitIFParseSyntaxG(O_Wrap, false, V_G_Wickel, O_Item_WrapTarget);

            iff.InitIFParseSyntaxG(O_Wrap_In, V_G_Wickle, O_Item_WrapTarget, P_G_In, O_Item_Wrapable);
            iff.InitIFParseSyntaxG(O_Wrap_In, V_G_Wickel, O_Item_WrapTarget, P_G_In, O_Item_Wrapable);
            iff.InitIFParseSyntaxG(O_Wrap_In, V_G_Wickle, O_Item_WrapTarget, P_G_In, O_Item_Wrapable, Art_G_Ein);
            iff.InitIFParseSyntaxG(O_Wrap_In, V_G_Wickel, O_Item_WrapTarget, P_G_In, O_Item_Wrapable, Art_G_Ein);

            iff.InitIFParseSyntaxGCase(O_Cover_With, "AD", V_G_Decke, O_Item_Coverable, P_G_Mit, O_Item_CoverTool, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Cover_With, "AD", V_G_Bedecke, O_Item_Coverable, P_G_Mit, O_Item_CoverTool);
            iff.InitIFParseSyntaxGCase(O_Cover_With, "AD", V_G_Bedeck, O_Item_Coverable, P_G_Mit, O_Item_CoverTool);

            iff.InitIFParseSyntaxG(O_Dive, V_G_Tauche, O_Item_Diveable);
            iff.InitIFParseSyntaxG(O_Dive, V_G_Tauche, P_G_In, O_Item_Diveable);
            iff.InitIFParseSyntaxG(O_Dive, V_G_Tauche, P_G_Im, O_Item_Diveable);
            iff.InitIFParseSyntaxG(O_Dive, V_G_Tauche, P_G_Ins, O_Item_Diveable);
            iff.InitIFParseSyntaxG(O_Dive, V_G_Tauch, O_Item_Diveable);
            iff.InitIFParseSyntaxG(O_Dive, V_G_Tauch, P_G_In, O_Item_Diveable);
            iff.InitIFParseSyntaxG(O_Dive, V_G_Tauch, P_G_Im, O_Item_Diveable);
            iff.InitIFParseSyntaxG(O_Dive, V_G_Tauch, P_G_Ins, O_Item_Diveable);
            iff.InitIFParseSyntaxG(O_Dive_Solo, V_G_Tauche);
            iff.InitIFParseSyntaxG(O_Dive_Solo, V_G_Tauch);

            iff.InitIFParseSyntaxG(O_Turn, V_G_Drehe, O_Item_Turnable);
            iff.InitIFParseSyntaxG(O_Turn, V_G_Dreh, O_Item_Turnable);
            iff.InitIFParseSyntaxG(O_Turn, V_G_Drehe, O_Item_Turnable, P_G_Zusammen);
            iff.InitIFParseSyntaxG(O_Turn, V_G_Dreh, O_Item_Turnable, P_G_Zusammen);
            iff.InitIFParseSyntaxG(O_Turn, V_G_Drehe, O_Item_Turnable, P_G_Rueckwaerts);
            iff.InitIFParseSyntaxG(O_Turn, V_G_Dreh, O_Item_Turnable, P_G_Rueckwaerts);
            iff.InitIFParseSyntaxG(O_Turn, V_G_Drehe, P_G_An, O_Item_Turnable);
            iff.InitIFParseSyntaxG(O_Turn, V_G_Drehe, P_G_Am, O_Item_Turnable);
            iff.InitIFParseSyntaxG(O_Turn, V_G_Dreh, P_G_An, O_Item_Turnable);
            iff.InitIFParseSyntaxG(O_Turn, V_G_Drehe, P_G_Am, O_Item_Turnable);
            iff.InitIFParseSyntaxG(O_Turn, V_G_Drehe, P_G_Am, O_Item_Turnable);

            iff.InitIFParseSyntaxG(O_Twist, V_G_Verdrehe, O_Item_Turnable);
            iff.InitIFParseSyntaxG(O_Twist, V_G_Verdreh, O_Item_Turnable);
            iff.InitIFParseSyntaxG(O_Twist, V_G_Umwinde, O_Item_Turnable);
            iff.InitIFParseSyntaxG(O_Twist, V_G_Verdrille, O_Item_Turnable);
            iff.InitIFParseSyntaxG(O_Twist, V_G_Verzwirre, O_Item_Turnable);
            iff.InitIFParseSyntaxG(O_Twist, V_G_Verzwirble, O_Item_Turnable);
            iff.InitIFParseSyntaxG(O_Twist, V_G_Verzwirbel, O_Item_Turnable);
            iff.InitIFParseSyntaxG(O_Twist, V_G_Flechte, O_Item_Turnable);
            iff.InitIFParseSyntaxG(O_Twist, V_G_Zwirne, O_Item_Turnable);
            iff.InitIFParseSyntaxG(O_Twist, V_G_Rolle, O_Item_Turnable);
            iff.InitIFParseSyntaxG(O_Twist, V_G_Roll, O_Item_Turnable);

            iff.InitIFParseSyntaxG(O_Turn_On, V_G_Mache, O_Item_Turnonable, P_G_An);
            iff.InitIFParseSyntaxG(O_Turn_On, V_G_Mach, O_Item_Turnonable, P_G_An);


            iff.InitIFParseSyntaxG(O_Turn, V_G_Drehe, O_Item_Turnable);
            iff.InitIFParseSyntaxG(O_Turn, V_G_Dreh, O_Item_Turnable);

            iff.InitIFParseSyntaxG(O_Turn_Solo, V_G_Drehe );
            iff.InitIFParseSyntaxG(O_Turn_Solo, V_G_Dreh );

            iff.InitIFParseSyntaxG(O_Stomp_Solo, V_G_Stampfe );
            iff.InitIFParseSyntaxG(O_Stomp_Solo, V_G_Stampf );

            iff.InitIFParseSyntaxGCase(O_Dance_With, "AD", V_G_Tanze, P_G_Mit, O_Item_Danceable);
            iff.InitIFParseSyntaxGCase(O_Dance_With, "AD", V_G_Tanz, P_G_Mit, O_Item_Danceable);
            iff.InitIFParseSyntaxG(O_Dance_With, V_G_Tanze, O_Item_Danceable);
            iff.InitIFParseSyntaxG(O_Dance_With, V_G_Tanz, O_Item_Danceable);

            iff.InitIFParseSyntaxG(O_Dance_Solo, V_G_Tanze);
            iff.InitIFParseSyntaxG(O_Dance_Solo, V_G_Tanz);

            iff.InitIFParseSyntaxG(O_Grease_With, V_G_Beschmiere, O_Item_GreaseTarget, P_G_Mit, O_Item_Greaseable);
            iff.InitIFParseSyntaxG(O_Grease_With, V_G_Beschmier, O_Item_GreaseTarget, P_G_Mit, O_Item_Greaseable);
            iff.InitIFParseSyntaxG(O_Grease_With, V_G_Schmiere, O_Item_GreaseTarget, P_G_Mit, O_Item_Greaseable);
            iff.InitIFParseSyntaxGCase(O_Grease_With, "AD", V_G_Schmier, O_Item_GreaseTarget, P_G_Mit, O_Item_Greaseable);
            iff.InitIFParseSyntaxGCase(O_Grease_With, "AD", V_G_Schmiere, O_Item_GreaseTarget, P_G_Mit, O_Item_Greaseable, Art_G_Ein);
            iff.InitIFParseSyntaxGCase(O_Grease_With, "AD", V_G_Schmier, O_Item_GreaseTarget, P_G_Mit, O_Item_Greaseable, Art_G_Ein);

            iff.InitIFParseSyntaxG(O_Fill, false, V_G_Fuelle, O_Item_Fillable);
            iff.InitIFParseSyntaxG(O_Fill, false, V_G_Fuell, O_Item_Fillable);

            iff.InitIFParseSyntaxG(O_Fill_In, V_G_Fuelle, O_Item_FillItem, P_G_In, O_Item_Fillable );
            iff.InitIFParseSyntaxG(O_Fill_In, V_G_Fuell, O_Item_FillItem, P_G_In, O_Item_Fillable );
            iff.InitIFParseSyntaxG(O_Fill_In, V_G_Fuelle, O_Item_FillItem, P_G_Ins, O_Item_Fillable);
            iff.InitIFParseSyntaxG(O_Fill_In, V_G_Fuell, O_Item_FillItem, P_G_Ins, O_Item_Fillable);

            iff.InitIFParseSyntaxGCase(O_Plug_With, "AD", V_G_Stopfe, O_Item_Plugable, P_G_Mit, O_Item_PlugItem );
            iff.InitIFParseSyntaxGCase(O_Plug_With, "AD", V_G_Stopf, O_Item_Plugable, P_G_Mit, O_Item_PlugItem);
            iff.InitIFParseSyntaxG(O_Plug_In, V_G_Stopfe, O_Item_PlugItem, P_G_In, O_Item_Plugable );
            iff.InitIFParseSyntaxG(O_Plug_In, V_G_Stopf, O_Item_PlugItem, P_G_In, O_Item_Plugable );
            iff.InitIFParseSyntaxG(O_Plug_In, V_G_Stopfe, O_Item_PlugItem, P_G_Ins, O_Item_Plugable);
            iff.InitIFParseSyntaxG(O_Plug_In, V_G_Stopf, O_Item_PlugItem, P_G_Ins, O_Item_Plugable);

            iff.InitIFParseSyntaxG(O_Bow, V_G_Verbeuge);
            iff.InitIFParseSyntaxG(O_Bow, V_G_Verbeug);

            iff.InitIFParseSyntaxG(O_Bow2, V_G_Verbeuge, O_Item_Talkable);
            iff.InitIFParseSyntaxG(O_Bow2, V_G_Verbeug, O_Item_Talkable);

            iff.InitIFParseSyntaxG(O_Clap, V_G_Klatsche);
            iff.InitIFParseSyntaxG(O_Clap, V_G_Klatsch);

            iff.InitIFParseSyntaxG(O_Clap_In, V_G_Klatsche, P_G_In, O_Item_Touchable);
            iff.InitIFParseSyntaxG(O_Clap_In, V_G_Klatsch, P_G_In, O_Item_Touchable);
            iff.InitIFParseSyntaxG(O_Clap_In, V_G_Klatsche, O_Item_Touchable);
            iff.InitIFParseSyntaxG(O_Clap_In, V_G_Klatsch, O_Item_Touchable);

            iff.InitIFParseSyntaxGCase(O_Sit_On, false, "DD", V_G_Sitze, P_G_Auf, O_Item_Sitable );
            iff.InitIFParseSyntaxGCase(O_Sit_On, false, "DD", VN_G_Sitz, P_G_Auf, O_Item_Sitable);
            iff.InitIFParseSyntaxGCase(O_Sit_On, false, "DD", V_G_Setze, P_G_Auf, O_Item_Sitable);
            iff.InitIFParseSyntaxGCase(O_Sit_On, false, "DD", V_G_Setz, P_G_Auf, O_Item_Sitable);

            iff.InitIFParseSyntaxGCase(O_Lie_On, false, "DD", V_G_Liege, P_G_Auf, O_Item_Sitable);
            iff.InitIFParseSyntaxGCase(O_Lie_On, false, "DD", V_G_Lieg, P_G_Auf, O_Item_Sitable);

            iff.InitIFParseSyntaxGCase(O_Sit_On, false, "DD", V_G_Sitze, P_G_Aufs, O_Item_Sitable);
            iff.InitIFParseSyntaxGCase(O_Sit_On, false, "DD", VN_G_Sitz, P_G_Aufs, O_Item_Sitable);
            iff.InitIFParseSyntaxGCase(O_Sit_On, false, "DD", V_G_Setze, P_G_Aufs, O_Item_Sitable);
            iff.InitIFParseSyntaxGCase(O_Sit_On, false, "DD", V_G_Setz, P_G_Aufs, O_Item_Sitable);

            iff.InitIFParseSyntaxGCase(O_Lie_On, false, "DD", V_G_Liege, P_G_Aufs, O_Item_Sitable);
            iff.InitIFParseSyntaxGCase(O_Lie_On, false, "DD", V_G_Lieg, P_G_Aufs, O_Item_Sitable);

            // iff.InitIFParseSyntaxG(O_Stuff_In, V_G_Stopfe, O_Item_Stuffable, P_G_In, O_Item_StuffTarget);
            // iff.InitIFParseSyntaxG(O_Stuff_In, V_G_Stopf, O_Item_Stuffable, P_G_In, O_Item_StuffTarget);
            // iff.InitIFParseSyntaxG(O_Stuff_In, V_G_Stopfe, O_Item_Stuffable, P_G_Ins, O_Item_StuffTarget);
            // iff.InitIFParseSyntaxG(O_Stuff_In, V_G_Stopf, O_Item_Stuffable, P_G_Ins, O_Item_StuffTarget);

            iff.InitIFParseSyntaxG(O_Shake, V_G_Schuettel, O_Item_Shakeable);
            iff.InitIFParseSyntaxG(O_Shake, V_G_Schuettle, O_Item_Shakeable);

            iff.InitIFParseSyntaxG(O_Wipe_Off, V_G_Wische, O_Item_Wipeoffable, P_G_Ab );
            iff.InitIFParseSyntaxG(O_Wipe_Off, V_G_Wisch, O_Item_Wipeoffable, P_G_Ab);
            iff.InitIFParseSyntaxG(O_Wipe_Off, V_G_Wische, O_Item_Wipeoffable);
            iff.InitIFParseSyntaxG(O_Wipe_Off, V_G_Wisch, O_Item_Wipeoffable);

            iff.InitIFParseSyntaxGCase(O_Lever_With, "AD", V_G_Hebel, O_Item_Leverable, P_G_Mit, O_Item_Leaveable );
            iff.InitIFParseSyntaxGCase(O_Lever_With, "AD", V_G_Heble, O_Item_Leverable, P_G_Mit, O_Item_Leaveable);

            iff.InitIFParseSyntaxG(O_Lever, V_G_Hebel, O_Item_Leverable);
            iff.InitIFParseSyntaxG(O_Lever, V_G_Heble, O_Item_Leverable );

            iff.InitIFParseSyntaxG(O_Bite, V_G_Beisse, O_Item_Biteable);
            iff.InitIFParseSyntaxG(O_Bite, V_G_Beiss, O_Item_Biteable);

            iff.InitIFParseSyntaxG(O_Dig_Up, NV_G_Grab, O_Item_Digupable, P_G_Aus);
            iff.InitIFParseSyntaxG(O_Dig_Up, V_G_Grabe, O_Item_Digupable, P_G_Aus);

            iff.InitIFParseSyntaxG(O_Blow, V_G_Blase, O_Item_Blowable);
            iff.InitIFParseSyntaxG(O_Blow, V_G_Blas, O_Item_Blowable);

            iff.InitIFParseSyntaxG(O_Play, V_G_Spiele, O_Item_Playable);
            iff.InitIFParseSyntaxG(O_Play, V_G_Spiel, O_Item_Playable);

            iff.InitIFParseSyntaxG(O_Push_Under, V_G_Schiebe, O_Item_Pushunderable, P_G_Unter, O_Item_PushunderItem );
            iff.InitIFParseSyntaxG(O_Push_Under, V_G_Schieb, O_Item_Pushunderable, P_G_Unter, O_Item_PushunderItem );

            iff.InitIFParseSyntaxGCase(O_Spear_With, "AD", V_G_Spiesse, O_Item_Spearable, P_G_Mit, O_Item_SpearTool);
            iff.InitIFParseSyntaxGCase(O_Spear_With, "AD", V_G_Spiess, O_Item_Spearable, P_G_Mit, O_Item_SpearTool);
            iff.InitIFParseSyntaxGCase(O_Spear_With, "AD", V_G_Spiesse, O_Item_Spearable, P_G_Mit, O_Item_SpearTool, P_G_Auf);
            iff.InitIFParseSyntaxGCase(O_Spear_With, "AD", V_G_Spiess, O_Item_Spearable, P_G_Mit, O_Item_SpearTool, P_G_Auf);

            iff.InitIFParseSyntaxG(O_Spear, V_G_Spiesse, O_Item_Spearable);
            iff.InitIFParseSyntaxG(O_Spear, V_G_Spiess, O_Item_Spearable);
            iff.InitIFParseSyntaxG(O_Spear, V_G_Spiesse, O_Item_Spearable, P_G_Auf);
            iff.InitIFParseSyntaxG(O_Spear, V_G_Spiess, O_Item_Spearable, P_G_Auf);

            iff.InitIFParseSyntaxG(O_Pole, V_G_Stake, O_Item_Poleable);
            iff.InitIFParseSyntaxG(O_Pole, V_G_Stak, O_Item_Poleable);
            iff.InitIFParseSyntaxGCase(O_Pole, "AD", V_G_Stake, P_G_Mit, O_Item_Poleable);
            iff.InitIFParseSyntaxGCase(O_Pole, "AD", V_G_Stak, P_G_Mit, O_Item_Poleable);
            iff.InitIFParseSyntaxGCase(O_Pole, "AD", V_G_Stosse, P_G_Mit, O_Item_Poleable);
            iff.InitIFParseSyntaxGCase(O_Pole, "AD", V_G_Stoss, P_G_Mit, O_Item_Poleable);
            iff.InitIFParseSyntaxGCase(O_Pole, "AD", V_G_Stosse, P_G_Mit, O_Item_Poleable, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Pole, "AD", V_G_Stoss, P_G_Mit, O_Item_Poleable, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Pole2, "AD", V_G_Stosse, O_Item_Talkable, P_G_Mit, O_Item_Poleable);
            iff.InitIFParseSyntaxGCase(O_Pole2, "AD", V_G_Stoss, O_Item_Talkable, P_G_Mit, O_Item_Poleable);
            iff.InitIFParseSyntaxGCase(O_Pole2, "AD", V_G_Stosse, O_Item_Talkable, P_G_Mit, O_Item_Poleable, P_G_Ab);
            iff.InitIFParseSyntaxGCase(O_Pole2, "AD", V_G_Stoss, O_Item_Talkable, P_G_Mit, O_Item_Poleable, P_G_Ab);

            iff.InitIFParseSyntaxGCase(O_Soak_With, "AD", V_G_Traenke, O_Item_Soakable, P_G_Mit, O_Item_SoakItem);
            iff.InitIFParseSyntaxGCase(O_Soak_With, "AD", V_G_Traenk, O_Item_Soakable, P_G_Mit, O_Item_SoakItem);

            iff.InitIFParseSyntaxG(O_Yoho, V_G_Yoho );
            iff.InitIFParseSyntaxG(O_Yoho, V_G_Joho);
            iff.InitIFParseSyntaxG(O_Yoho, V_G_Johoo);
            iff.InitIFParseSyntaxG(O_Yoho, V_G_Yoohoo);
            iff.InitIFParseSyntaxG(O_Yoho, V_G_Yoohoo2);

            iff.InitIFParseSyntaxG(O_Sing, V_G_Singe);
            iff.InitIFParseSyntaxG(O_Sing, V_G_Sing);

            iff.InitIFParseSyntaxG(O_Pray, V_G_Bete);

            iff.InitIFParseSyntaxG(O_Remember, V_G_Erinnere );
            iff.InitIFParseSyntaxG(O_Remember, V_G_Erinner );
            iff.InitIFParseSyntaxG(O_Remember, V_G_Erinnere, O_Item_Talkable);
            iff.InitIFParseSyntaxG(O_Remember, V_G_Erinner, O_Item_Talkable);

            iff.InitIFParseSyntaxG(O_Transcript, V_G_Transcript);
            iff.InitIFParseSyntaxG(O_Transcript, V_G_Transkript);
            iff.InitIFParseSyntaxG(O_Transcript, V_G_Replay);
            iff.InitIFParseSyntaxG(O_Transcript, V_G_Download, V_G_Transcript);
            iff.InitIFParseSyntaxG(O_Transcript, V_G_Download, V_G_Transkript);
            iff.InitIFParseSyntaxG(O_Transcript, V_G_Download, V_G_Replay);

            iff.InitIFParseSyntaxG(O_Share_Transcript, V_G_Teile, V_G_Transcript);
            iff.InitIFParseSyntaxG(O_Share_Transcript, V_G_Teile, V_G_Transkript);
            iff.InitIFParseSyntaxG(O_Share_Transcript, V_G_Teile, V_G_Replay);

            iff.InitIFParseSyntaxG(O_Share_Transcript, V_G_Teil, V_G_Transcript);
            iff.InitIFParseSyntaxG(O_Share_Transcript, V_G_Teil, V_G_Transkript);
            iff.InitIFParseSyntaxG(O_Share_Transcript, V_G_Teil, V_G_Replay);

            iff.InitIFParseSyntaxG(O_Map, VN_G_Karte);
            GlobalSpecs.CurrentGame!.IFParseSyntaxG[GlobalSpecs.CurrentGame!.IFParseSyntaxG.Count - 1].IFParseElements[0].Probability = 10.0d;
            iff.InitIFParseSyntaxG(O_Map, V_G_Map);
            GlobalSpecs.CurrentGame!.IFParseSyntaxG[GlobalSpecs.CurrentGame!.IFParseSyntaxG.Count - 1].IFParseElements[0].Probability = 10.0d;
        }
        catch ( Exception ex)
        {
            GlobalSpecs.AddLog("Init_German_Parse_Syntaxes" + ex.Message, ProtMode.Crisp);

        }
    }
    public void Init_English_Parse_Syntaxes(IF iff)
    {
        try
        {
            PS_E_Take = iff.InitIFParseSyntaxE(O_Take, false, V_E_Take, O_Item_Takeable);
            iff.InitIFParseSyntaxE(O_Take, false, V_E_Get, O_Item_Takeable);
            iff.InitIFParseSyntaxE(O_Take_MC, false, V_E_Take);
            iff.InitIFParseSyntaxE(O_Take, false, V_E_Ta, O_Item_Takeable);
            iff.InitIFParseSyntaxE(O_Take_MC, false, V_E_Ta);
            iff.InitIFParseSyntaxE(O_Take_MC, false, V_E_Get);
            PS_E_Drop = iff.InitIFParseSyntaxE(O_Drop, V_E_Drop, O_Item_Dropable);
            iff.InitIFParseSyntaxECase(O_Drop, "AA", V_E_Drop, O_Item_Dropable, P_E_From, O_Global_Item_Inv);
            iff.InitIFParseSyntaxECase(O_Drop, "AA", V_E_Drop, O_Item_Dropable, P_E_In, O_Global_Item_Inv);
            iff.InitIFParseSyntaxECase(O_Drop, "AA", V_E_Drop, O_Item_Dropable, P_E_Into, O_Global_Item_Inv);
            iff.InitIFParseSyntaxE(O_Drop, VN_E_Dr, O_Item_Dropable);
            iff.InitIFParseSyntaxECase(O_Drop, "AA", VN_E_Dr, O_Item_Dropable, P_E_From, O_Global_Item_Inv);
            iff.InitIFParseSyntaxECase(O_Drop, "AA", VN_E_Dr, O_Item_Dropable, P_E_In, O_Global_Item_Inv);
            iff.InitIFParseSyntaxECase(O_Drop, "AA", VN_E_Dr, O_Item_Dropable, P_E_Into, O_Global_Item_Inv);
            iff.InitIFParseSyntaxE(O_Help, V_E_Help);
            iff.InitIFParseSyntaxE(O_Help, V_E_Hint);
            iff.InitIFParseSyntaxE(O_Help, V_E_Clue);
            iff.InitIFParseSyntaxE(O_Drop_MC, V_E_Drop);
            iff.InitIFParseSyntaxE(O_Drop_MC, VN_E_Dr);
            iff.InitIFParseSyntaxE(O_Examine, V_E_Examine, O_Item_Here);
            iff.InitIFParseSyntaxE(O_Examine, V_E_Look, O_Item_Here);
            iff.InitIFParseSyntaxE(O_Examine, V_E_L, O_Item_Here);
            iff.InitIFParseSyntaxE(O_Examine, V_E_X, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_Item_Ground, "AD", V_E_Examine, O_Item_Ground, P_E_On, O_Global_Item_Ground);
            iff.InitIFParseSyntaxECase(O_Examine_Item_Ground, "AD", V_E_L, O_Item_Takeable, P_E_On, O_Global_Item_Ground);
            iff.InitIFParseSyntaxECase(O_Examine_Item_Ground, "AD", V_E_X, O_Item_Takeable, P_E_On, O_Global_Item_Ground);
            iff.InitIFParseSyntaxECase(O_Examine_Item_Ground, "AD", V_E_Examine, O_Item_Ground, P_E_From, O_Global_Item_Ground);
            iff.InitIFParseSyntaxECase(O_Examine_Item_Ground, "AD", V_E_L, O_Item_Takeable, P_E_From, O_Global_Item_Ground);
            iff.InitIFParseSyntaxECase(O_Examine_Item_Ground, "AD", V_E_X, O_Item_Takeable, P_E_From, O_Global_Item_Ground);
            iff.InitIFParseSyntaxECase(O_Examine_Item_Inv, "AD", V_E_Examine, O_Item_Dropable, P_E_In, O_Global_Item_Inv);
            iff.InitIFParseSyntaxECase(O_Examine_Item_Inv, "AD", V_E_L, O_Item_Dropable, P_E_In, O_Global_Item_Inv);
            iff.InitIFParseSyntaxECase(O_Examine_Item_Inv, "AD", V_E_X, O_Item_Dropable, P_E_In, O_Global_Item_Inv);
            iff.InitIFParseSyntaxECase(O_Examine_Item_Inv, "AD", V_E_Examine, O_Item_Dropable, P_E_From, O_Global_Item_Inv);
            iff.InitIFParseSyntaxECase(O_Examine_Item_Inv, "AD", V_E_L, O_Item_Dropable, P_E_From, O_Global_Item_Inv);
            iff.InitIFParseSyntaxECase(O_Examine_Item_Inv, "AD", V_E_X, O_Item_Dropable, P_E_From, O_Global_Item_Inv);
            iff.InitIFParseSyntaxECase(O_Examine_Item_In, "AD", V_E_Examine, O_Item_In, P_E_In, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_Item_In, "AD", V_E_L, O_Item_In, P_E_In, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_Item_In, "AD", V_E_X, O_Item_In, P_E_In, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_Item_On, "AD", V_E_Examine, O_Item_On, P_E_On, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_Item_On, "AD", V_E_L, O_Item_On, P_E_On, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_Item_On, "AD", V_E_X, O_Item_On, P_E_On, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_Item_At, "AD", V_E_Examine, O_Item_At, P_E_At, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_Item_At, "AD", V_E_L, O_Item_At, P_E_At, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_Item_At, "AD", V_E_X, O_Item_At, P_E_At, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_Item_Under, "AD", V_E_Examine, O_Item_Under, P_E_Under, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_Item_Under, "AD", V_E_L, O_Item_Under, P_E_Under, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_Item_Under, "AD", V_E_X, O_Item_Under, P_E_Under, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_Item_Behind, "AD", V_E_Examine, O_Item_Behind, P_E_Behind, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_Item_Behind, "AD", V_E_L, O_Item_Behind, P_E_Behind, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_Item_Behind, "AD", V_E_X, O_Item_Behind, P_E_Behind, O_Item_Here);

            iff.InitIFParseSyntaxECase(O_Examine_Under, "AD", V_E_Examine, P_E_Under, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_Under, "AD", V_E_L, P_E_Under, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_Under, "AD", V_E_X, P_E_Under, O_Item_Here);

            iff.InitIFParseSyntaxECase(O_Examine_In, "AD", V_E_Examine, P_E_In, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_In, "AD", V_E_L, P_E_In, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_In, "AD", V_E_X, P_E_In, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_On, "AD", V_E_Examine, P_E_On, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_On, "AD", V_E_L, P_E_On, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_On, "AD", V_E_X, P_E_On, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_At, "AD", V_E_Examine, P_E_At, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_At, "AD", V_E_L, P_E_At, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_At, "AD", V_E_X, P_E_At, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_Behind, "AD", V_E_Examine, P_E_Behind, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_Behind, "AD", V_E_L, P_E_Behind, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_Behind, "AD", V_E_X, P_E_Behind, O_Item_Here);

            iff.InitIFParseSyntaxECase(O_Examine_Item_Ground, "AD", V_E_Look, O_Item_Ground, P_E_On, O_Global_Item_Ground);
            iff.InitIFParseSyntaxECase(O_Examine_Item_Ground, "AD", V_E_Look, O_Item_Ground, P_E_From, O_Global_Item_Ground);
            iff.InitIFParseSyntaxECase(O_Examine_Item_Inv, "AD", V_E_Look, O_Item_Dropable, P_E_In, O_Global_Item_Inv);
            iff.InitIFParseSyntaxECase(O_Examine_Item_Inv, "AD", V_E_Look, O_Item_Dropable, P_E_From, O_Global_Item_Inv);
            iff.InitIFParseSyntaxECase(O_Examine_Item_In, "AD", V_E_Look, O_Item_In, P_E_In, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_Item_On, "AD", V_E_Look, O_Item_On, P_E_On, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_Item_At, "AD", V_E_Look, O_Item_At, P_E_At, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_Item_Under, "AD", V_E_Look, O_Item_Under, P_E_Under, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_Item_Behind, "AD", V_E_Look, O_Item_Behind, P_E_Behind, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_Under, "AD", V_E_Look, P_E_Under, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_In, "AD", V_E_Look, P_E_In, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_On, "AD", V_E_Look, P_E_On, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_At, "AD", V_E_Look, P_E_At, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_Behind, "AD", V_E_Look, P_E_Behind, O_Item_Here);

            iff.InitIFParseSyntaxECase(O_Examine_Through, "AD", V_E_Examine, P_E_Through, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_Through, "AD", V_E_X, P_E_Through, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_Through, "AD", V_E_L, P_E_Through, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_Through, "AD", V_E_Look, P_E_Through, O_Item_Here);

            iff.InitIFParseSyntaxECase(O_Examine_Through, "AD", V_E_Examine, P_E_Out, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_Through, "AD", V_E_X, P_E_Out, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_Through, "AD", V_E_L, P_E_Out, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_Through, "AD", V_E_Look, P_E_Out, O_Item_Here);

            iff.InitIFParseSyntaxECase(O_Examine_Through, "AD", V_E_Examine, P_E_Out, P_E_Of, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_Through, "AD", V_E_X, P_E_Out, P_E_Of, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_Through, "AD", V_E_L, P_E_Out, P_E_Of, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Examine_Through, "AD", V_E_Look, P_E_Out, P_E_Of, O_Item_Here);

            iff.InitIFParseSyntaxE(O_Open, V_E_Open, O_Item_Here);
            iff.InitIFParseSyntaxE(O_Open_With, V_E_Open, O_Item_Here, P_E_With, O_Item_OpenTool);
            iff.InitIFParseSyntaxE(O_Open, V_E_Op, O_Item_Here);
            iff.InitIFParseSyntaxE(O_Open_With, V_E_Op, O_Item_Here, P_E_With, O_Item_OpenTool);
            iff.InitIFParseSyntaxE(O_Close, V_E_Close, O_Item_Here);
            iff.InitIFParseSyntaxE(O_Close, V_E_Cl, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Plant_In, "AA", NV_E_Plant, O_Item_Plantable, P_E_In, O_Item_Plantcontainer);
            iff.InitIFParseSyntaxECase(O_Plant_In, "AA", NV_E_Plant, O_Item_Plantable, P_E_Into, O_Item_Plantcontainer);
            iff.InitIFParseSyntaxE(O_Loc, V_E_L);
            iff.InitIFParseSyntaxE(O_Loc, V_E_Look);
            iff.InitIFParseSyntaxE(O_Loc, V_E_X);
            iff.InitIFParseSyntaxE(O_Loc, V_E_Loc);
            iff.InitIFParseSyntaxE(O_Inv, V_E_Inv);
            iff.InitIFParseSyntaxE(O_Inv, V_E_Inventory);
            iff.InitIFParseSyntaxE(O_Inv, VN_E_I);
            iff.InitIFParseSyntaxE(O_Options, V_E_Options);
            iff.InitIFParseSyntaxE(O_Info, V_E_Info);
            iff.InitIFParseSyntaxE(O_Info, V_E_About);
            iff.InitIFParseSyntaxE(O_Score, V_E_Score);
            iff.InitIFParseSyntaxE(O_Wait, V_E_Wait);
            iff.InitIFParseSyntaxE(O_Wait, V_E_Z);

            iff.InitIFParseSyntaxE(O_Go, V_E_Go);
            iff.InitIFParseSyntaxE(O_Go_To, V_E_Go, P_E_To, O_Item_Here);
            iff.InitIFParseSyntaxE(O_Go_Through, V_E_Go, P_E_Through, O_Item_Here);
            iff.InitIFParseSyntaxE(O_Go_Behind, V_E_Go, P_E_Behind, O_Item_Here);
            iff.InitIFParseSyntaxE(O_Follow, V_E_Follow, O_Item_Here);
            iff.InitIFParseSyntaxE(O_Take_With, false, V_E_Take, O_Item_Here, P_E_With, O_Item_TakeTool);
            iff.InitIFParseSyntaxE(O_Take_With, false, V_E_Ta, O_Item_Here, P_E_With, O_Item_TakeTool);
            iff.InitIFParseSyntaxE(O_Take_With, false, V_E_Get, O_Item_Here, P_E_With, O_Item_TakeTool);
            iff.InitIFParseSyntaxE(O_Pull_With, V_E_Pull, O_Item_Here, P_E_With, O_Item_PullTool);
            iff.InitIFParseSyntaxE(O_Lift, V_E_Lift, O_Item_Here);
            iff.InitIFParseSyntaxE(O_Lift_With, V_E_Lift, O_Item_Here, P_E_With, O_Item_LiftTool);
            iff.InitIFParseSyntaxE(O_Pry, V_E_Pry, O_Item_Here);
            iff.InitIFParseSyntaxE(O_Pry_With, V_E_Pry, O_Item_Here, P_E_With, O_Item_LiftTool);
            iff.InitIFParseSyntaxE(O_Move_With, V_E_Move, O_Item_Here, P_E_With, O_Item_MoveTool);
            iff.InitIFParseSyntaxE(O_Hold_Out, V_E_Hold, P_E_Out, O_Item_Here, P_E_To, O_Item_HoldoutTarget);
            iff.InitIFParseSyntaxE(O_Hold_Out, V_E_Hold, O_Item_Here, P_E_To, O_Item_HoldoutTarget);
            iff.InitIFParseSyntaxE(O_Swim, V_E_Swim, P_E_In, O_Item_Here);
            iff.InitIFParseSyntaxE(O_Swim, V_E_Swim, P_E_Into, O_Item_Here);
            iff.InitIFParseSyntaxE(O_Swim, V_E_Swim, O_Item_Here);
            iff.InitIFParseSyntaxE(O_Swim_Solo, V_E_Swim);

            iff.InitIFParseSyntaxE(O_North, V_E_North);
            iff.InitIFParseSyntaxE(O_North, V_E_Go, V_E_North);
            iff.InitIFParseSyntaxE(O_North, V_E_Go, P_E_To, V_E_North);
            iff.InitIFParseSyntaxE(O_North, V_E_Go, P_E_To, Art_E_The, V_E_North);
            iff.InitIFParseSyntaxE(O_North, V_E_N);
            iff.InitIFParseSyntaxE(O_North, V_E_Go, V_E_N);
            iff.InitIFParseSyntaxE(O_North, V_E_Go, P_E_To, V_E_N);
            iff.InitIFParseSyntaxE(O_North, V_E_Go, P_E_To, Art_E_The, V_E_N);

            iff.InitIFParseSyntaxE(O_Northeast, V_E_Northeast);
            iff.InitIFParseSyntaxE(O_Northeast, V_E_Go, V_E_Northeast);
            iff.InitIFParseSyntaxE(O_Northeast, V_E_Go, P_E_To, V_E_Northeast);
            iff.InitIFParseSyntaxE(O_Northeast, V_E_Go, P_E_To, Art_E_The, V_E_Northeast);
            iff.InitIFParseSyntaxE(O_Northeast, V_E_North, V_E_East);
            iff.InitIFParseSyntaxE(O_Northeast, V_E_Go, V_E_North, V_E_East);
            iff.InitIFParseSyntaxE(O_Northeast, V_E_Go, P_E_To, V_E_North, V_E_East);
            iff.InitIFParseSyntaxE(O_Northeast, V_E_Go, P_E_To, Art_E_The, V_E_North, V_E_East);
            iff.InitIFParseSyntaxE(O_Northeast, V_E_NE);
            iff.InitIFParseSyntaxE(O_Northeast, V_E_Go, V_E_NE);
            iff.InitIFParseSyntaxE(O_Northeast, V_E_Go, P_E_To, V_E_NE);
            iff.InitIFParseSyntaxE(O_Northeast, V_E_Go, P_E_To, Art_E_The, V_E_NE);

            iff.InitIFParseSyntaxE(O_East, V_E_East);
            iff.InitIFParseSyntaxE(O_East, V_E_Go, V_E_East);
            iff.InitIFParseSyntaxE(O_East, V_E_Go, P_E_To, V_E_East);
            iff.InitIFParseSyntaxE(O_East, V_E_Go, P_E_To, Art_E_The, V_E_East);
            iff.InitIFParseSyntaxE(O_East, V_E_E);
            iff.InitIFParseSyntaxE(O_East, V_E_Go, V_E_E);
            iff.InitIFParseSyntaxE(O_East, V_E_Go, P_E_To, V_E_E);
            iff.InitIFParseSyntaxE(O_East, V_E_Go, P_E_To, Art_E_The, V_E_E);

            iff.InitIFParseSyntaxE(O_Southeast, V_E_Southeast);
            iff.InitIFParseSyntaxE(O_Southeast, V_E_Go, V_E_Southeast);
            iff.InitIFParseSyntaxE(O_Southeast, V_E_Go, P_E_To, V_E_Southeast);
            iff.InitIFParseSyntaxE(O_Southeast, V_E_Go, P_E_To, Art_E_The, V_E_Southeast);
            iff.InitIFParseSyntaxE(O_Southeast, V_E_South, V_E_East);
            iff.InitIFParseSyntaxE(O_Southeast, V_E_Go, V_E_South, V_E_East);
            iff.InitIFParseSyntaxE(O_Southeast, V_E_Go, P_E_To, V_E_South, V_E_East);
            iff.InitIFParseSyntaxE(O_Southeast, V_E_Go, P_E_To, Art_E_The, V_E_South, V_E_East);
            iff.InitIFParseSyntaxE(O_Southeast, V_E_SE);
            iff.InitIFParseSyntaxE(O_Southeast, V_E_Go, V_E_SE);
            iff.InitIFParseSyntaxE(O_Southeast, V_E_Go, P_E_To, V_E_SE);
            iff.InitIFParseSyntaxE(O_Southeast, V_E_Go, P_E_To, Art_E_The, V_E_SE);

            iff.InitIFParseSyntaxE(O_South, V_E_South);
            iff.InitIFParseSyntaxE(O_South, V_E_Go, V_E_South);
            iff.InitIFParseSyntaxE(O_South, V_E_Go, P_E_To, V_E_South);
            iff.InitIFParseSyntaxE(O_South, V_E_Go, P_E_To, Art_E_The, V_E_South);
            iff.InitIFParseSyntaxE(O_South, V_E_S);
            iff.InitIFParseSyntaxE(O_South, V_E_Go, V_E_S);
            iff.InitIFParseSyntaxE(O_South, V_E_Go, P_E_To, V_E_S);
            iff.InitIFParseSyntaxE(O_South, V_E_Go, P_E_To, Art_E_The, V_E_S);

            iff.InitIFParseSyntaxE(O_Southwest, V_E_Southwest);
            iff.InitIFParseSyntaxE(O_Southwest, V_E_Go, V_E_Southwest);
            iff.InitIFParseSyntaxE(O_Southwest, V_E_Go, P_E_To, V_E_Southwest);
            iff.InitIFParseSyntaxE(O_Southwest, V_E_Go, P_E_To, Art_E_The, V_E_Southwest);
            iff.InitIFParseSyntaxE(O_Southwest, V_E_South, V_E_West);
            iff.InitIFParseSyntaxE(O_Southwest, V_E_Go, V_E_South, V_E_West);
            iff.InitIFParseSyntaxE(O_Southwest, V_E_Go, P_E_To, V_E_South, V_E_West);
            iff.InitIFParseSyntaxE(O_Southwest, V_E_Go, P_E_To, Art_E_The, V_E_South, V_E_West);
            iff.InitIFParseSyntaxE(O_Southwest, V_E_SW);
            iff.InitIFParseSyntaxE(O_Southwest, V_E_Go, V_E_SW);
            iff.InitIFParseSyntaxE(O_Southwest, V_E_Go, P_E_To, V_E_SW);
            iff.InitIFParseSyntaxE(O_Southwest, V_E_Go, P_E_To, Art_E_The, V_E_SW);

            iff.InitIFParseSyntaxE(O_West, V_E_West);
            iff.InitIFParseSyntaxE(O_West, V_E_Go, V_E_West);
            iff.InitIFParseSyntaxE(O_West, V_E_Go, P_E_To, V_E_West);
            iff.InitIFParseSyntaxE(O_West, V_E_Go, P_E_To, Art_E_The, V_E_West);
            iff.InitIFParseSyntaxE(O_West, V_E_W);
            iff.InitIFParseSyntaxE(O_West, V_E_Go, V_E_W);
            iff.InitIFParseSyntaxE(O_West, V_E_Go, P_E_To, V_E_W);
            iff.InitIFParseSyntaxE(O_West, V_E_Go, P_E_To, Art_E_The, V_E_W);

            iff.InitIFParseSyntaxE(O_Northwest, V_E_Northwest);
            iff.InitIFParseSyntaxE(O_Northwest, V_E_Go, V_E_Northwest);
            iff.InitIFParseSyntaxE(O_Northwest, V_E_Go, P_E_To, V_E_Northwest);
            iff.InitIFParseSyntaxE(O_Northwest, V_E_Go, P_E_To, Art_E_The, V_E_Northwest);
            iff.InitIFParseSyntaxE(O_Northwest, V_E_North, V_E_West);
            iff.InitIFParseSyntaxE(O_Northwest, V_E_Go, V_E_North, V_E_West);
            iff.InitIFParseSyntaxE(O_Northwest, V_E_Go, P_E_To, V_E_North, V_E_West);
            iff.InitIFParseSyntaxE(O_Northwest, V_E_Go, P_E_To, Art_E_The, V_E_North, V_E_West);
            iff.InitIFParseSyntaxE(O_Northwest, V_E_NW);
            iff.InitIFParseSyntaxE(O_Northwest, V_E_Go, V_E_NW);
            iff.InitIFParseSyntaxE(O_Northwest, V_E_Go, P_E_To, V_E_NW);
            iff.InitIFParseSyntaxE(O_Northwest, V_E_Go, P_E_To, Art_E_The, V_E_NW);

            iff.InitIFParseSyntaxE(O_Up, V_E_Up);
            iff.InitIFParseSyntaxE(O_Up, V_E_Go, V_E_Up);
            iff.InitIFParseSyntaxE(O_Up, V_E_Go, P_E_To, V_E_Up);
            iff.InitIFParseSyntaxE(O_Up, V_E_Go, V_E_U);
            iff.InitIFParseSyntaxE(O_Up, V_E_Go, P_E_To, V_E_U);
            iff.InitIFParseSyntaxE(O_Up, V_E_Climb, V_E_Up);
            iff.InitIFParseSyntaxE(O_Up, V_E_Climb, V_E_U);
            iff.InitIFParseSyntaxE(O_Up, V_E_U);

            iff.InitIFParseSyntaxE(O_Down, V_E_Down);
            iff.InitIFParseSyntaxE(O_Down, V_E_Go, V_E_Down);
            iff.InitIFParseSyntaxE(O_Down, V_E_Go, P_E_To, V_E_Down);
            iff.InitIFParseSyntaxE(O_Down, V_E_D);
            iff.InitIFParseSyntaxE(O_Down, V_E_Go, V_E_D);
            iff.InitIFParseSyntaxE(O_Down, V_E_Go, P_E_To, V_E_D);
            iff.InitIFParseSyntaxE(O_Down, V_E_Climb, V_E_Down);
            iff.InitIFParseSyntaxE(O_Down, V_E_Climb, V_E_D);

            iff.InitIFParseSyntaxE(O_German, V_E_Deutsch);
            iff.InitIFParseSyntaxE(O_German, V_E_German);
            iff.InitIFParseSyntaxE(O_German, V_E_Aleman);

            iff.InitIFParseSyntaxE(O_Spanish, V_E_Spanish);
            iff.InitIFParseSyntaxE(O_Spanish, V_E_Spanisch);
            iff.InitIFParseSyntaxE(O_Spanish, V_E_Espanol);

            iff.InitIFParseSyntaxE(O_English, V_E_Englisch);
            iff.InitIFParseSyntaxE(O_English, V_E_English);
            iff.InitIFParseSyntaxE(O_English, V_E_Ingles);

            iff.InitIFParseSyntaxECase(O_Put_In, "AD", V_E_Put, O_Item_Dropable, P_E_In, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Put_In, "AD", V_E_Put, O_Item_Dropable, P_E_Into, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Put_On, "AD", V_E_Put, O_Item_Dropable, P_E_On, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Put_At, "AD", V_E_Put, O_Item_Dropable, P_E_At, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Put_Behind, "AD", V_E_Put, O_Item_Dropable, P_E_Behind, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Put_Under, "AD", V_E_Put, O_Item_Dropable, P_E_Under, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Put_Beside, "AD", V_E_Put, O_Item_Dropable, P_E_Beside, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Put_Beside, "AD", V_E_Put, O_Item_Dropable, P_E_Next, P_E_To, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Put_Beside, "AD", V_E_Put, O_Item_Dropable, P_E_By, O_Item_Here);

            iff.InitIFParseSyntaxECase(O_Put_In, "AD", V_E_Place, O_Item_Dropable, P_E_In, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Put_In, "AD", V_E_Place, O_Item_Dropable, P_E_Into, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Put_On, "AD", V_E_Place, O_Item_Dropable, P_E_On, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Put_At, "AD", V_E_Place, O_Item_Dropable, P_E_At, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Put_Behind, "AD", V_E_Place, O_Item_Dropable, P_E_Behind, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Put_Under, "AD", V_E_Place, O_Item_Dropable, P_E_Under, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Put_Beside, "AD", V_E_Place, O_Item_Dropable, P_E_Beside, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Put_Beside, "AD", V_E_Place, O_Item_Dropable, P_E_Next, P_E_To, O_Item_Here);

            iff.InitIFParseSyntaxECase(O_Put_In, "AD", V_E_Lay, O_Item_Dropable, P_E_In, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Put_In, "AD", V_E_Lay, O_Item_Dropable, P_E_Into, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Put_On, "AD", V_E_Lay, O_Item_Dropable, P_E_On, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Put_At, "AD", V_E_Lay, O_Item_Dropable, P_E_At, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Put_Behind, "AD", V_E_Lay, O_Item_Dropable, P_E_Behind, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Put_Under, "AD", V_E_Lay, O_Item_Dropable, P_E_Under, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Put_Beside, "AD", V_E_Lay, O_Item_Dropable, P_E_Beside, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Put_Beside, "AD", V_E_Lay, O_Item_Dropable, P_E_Next, P_E_To, O_Item_Here);

            iff.InitIFParseSyntaxE(O_Test, V_E_Test);
            iff.InitIFParseSyntaxE(O_Press, V_E_Press, O_Item_Pressable);
            iff.InitIFParseSyntaxE(O_Press, V_E_Press, P_E_On, O_Item_Pressable);
            iff.InitIFParseSyntaxE(O_Press, V_E_Press, P_E_Against, O_Item_Pressable);
            iff.InitIFParseSyntaxE(O_Touch, V_E_Touch, O_Item_Touchable);
            iff.InitIFParseSyntaxE(O_Touch_With, V_E_Touch, O_Item_Touchable, P_E_With, O_Item_TouchTool );
            iff.InitIFParseSyntaxE(O_Push, V_E_Push, O_Item_Pushable);
            iff.InitIFParseSyntaxE(O_Push, V_E_Push, O_Item_Pushable, P_E_Aside);
            iff.InitIFParseSyntaxE(O_Push_Up, V_E_Push, O_Item_Pushable, V_E_Up);
            iff.InitIFParseSyntaxE(O_Push_To, V_E_Push, O_Item_Pushable, P_E_To, O_Item_Pushtarget);
            iff.InitIFParseSyntaxE(O_Push_To, V_E_Push, O_Item_Pushable, P_E_In, O_Item_Pushtarget);
            iff.InitIFParseSyntaxE(O_Push_With, V_E_Push, O_Item_Pushable, P_E_With, O_Item_Pushtool);
            iff.InitIFParseSyntaxE(O_Push_Aside, V_E_Push, O_Item_Pushable, P_E_Aside, P_E_With, O_Item_Pushtool);
            iff.InitIFParseSyntaxE(O_Push_Aside, V_E_Push, P_E_Aside, O_Item_Pushable, P_E_With, O_Item_Pushtool);
            iff.InitIFParseSyntaxE(O_Push_Aside, V_E_Push, O_Item_Pushable, P_E_With, O_Item_Pushtool, P_E_Aside);
            iff.InitIFParseSyntaxE(O_Push_Aside, V_E_Push, O_Item_Pushable, P_E_Away, P_E_With, O_Item_Pushtool);
            iff.InitIFParseSyntaxE(O_Push_Aside, V_E_Push, P_E_Away, O_Item_Pushable, P_E_With, O_Item_Pushtool);
            iff.InitIFParseSyntaxE(O_Push_Aside, V_E_Push, O_Item_Pushable, P_E_With, O_Item_Pushtool, P_E_Away);

            iff.InitIFParseSyntaxE(O_Push, V_E_Poke, O_Item_Pushable);
            iff.InitIFParseSyntaxE(O_Push, V_E_Poke, O_Item_Pushable, P_E_Aside);
            iff.InitIFParseSyntaxE(O_Push_Up, V_E_Poke, O_Item_Pushable, V_E_Up);
            iff.InitIFParseSyntaxE(O_Push_To, V_E_Poke, O_Item_Pushable, P_E_To, O_Item_Pushtarget);
            iff.InitIFParseSyntaxE(O_Push_To, V_E_Poke, O_Item_Pushable, P_E_In, O_Item_Pushtarget);
            iff.InitIFParseSyntaxE(O_Push_With, V_E_Poke, O_Item_Pushable, P_E_With, O_Item_Pushtool);
            iff.InitIFParseSyntaxE(O_Push_Aside, V_E_Poke, O_Item_Pushable, P_E_Aside, P_E_With, O_Item_Pushtool);
            iff.InitIFParseSyntaxE(O_Push_Aside, V_E_Poke, P_E_Aside, O_Item_Pushable, P_E_With, O_Item_Pushtool);
            iff.InitIFParseSyntaxE(O_Push_Aside, V_E_Poke, O_Item_Pushable, P_E_With, O_Item_Pushtool, P_E_Aside);
            iff.InitIFParseSyntaxE(O_Push_Aside, V_E_Poke, O_Item_Pushable, P_E_Away, P_E_With, O_Item_Pushtool);
            iff.InitIFParseSyntaxE(O_Push_Aside, V_E_Poke, P_E_Away, O_Item_Pushable, P_E_With, O_Item_Pushtool);
            iff.InitIFParseSyntaxE(O_Push_Aside, V_E_Poke, O_Item_Pushable, P_E_With, O_Item_Pushtool, P_E_Away);

            iff.InitIFParseSyntaxE(O_Read, V_E_Read, O_Item_Readable);
            iff.InitIFParseSyntaxE(O_Read_With, V_E_Read, O_Item_Readable, P_E_With, O_Item_Readtool);
            iff.InitIFParseSyntaxE(O_Read, V_E_R, O_Item_Readable);
            iff.InitIFParseSyntaxE(O_Read_With, V_E_R, O_Item_Readable, P_E_With, O_Item_Readtool);
            iff.InitIFParseSyntaxE(O_Pick, V_E_Pick, O_Item_Pickable);
            iff.InitIFParseSyntaxE(O_Pull, V_E_Pull, O_Item_Pullable);
            iff.InitIFParseSyntaxE(O_Pull, V_E_Pull, P_E_At, O_Item_Pullable);
            iff.InitIFParseSyntaxE(O_Pull, V_E_Pull, O_Item_Pullable, V_E_Down );
            iff.InitIFParseSyntaxE(O_Pull, V_E_Pull, V_E_Down, O_Item_Pullable);
            // iff.InitIFParseSyntaxE(O_Pull, V_E_Pull, O_Item_Pullable, P_E_Out );
            iff.InitIFParseSyntaxE(O_Pull_Out, V_E_Pull, P_E_Out, O_Item_Pullable);
            iff.InitIFParseSyntaxE(O_Pull_Out, V_E_Pull, O_Item_Pullable, P_E_Out);
            iff.InitIFParseSyntaxE(O_Pull_Out_Of, V_E_Pull, O_Item_Pullable, P_E_Out, P_E_Of, O_Item_Here );
            iff.InitIFParseSyntaxE(O_Pull_Out_Of, V_E_Pull, O_Item_Pullable, P_E_Out, O_Item_Here);
            iff.InitIFParseSyntaxE(O_Dress, V_E_Dress, O_Item_Dressable);
            iff.InitIFParseSyntaxE(O_Dress, V_E_Wear, O_Item_Dressable);
            iff.InitIFParseSyntaxE(O_Dress, V_E_Put, P_E_On, O_Item_Dressable);
            iff.InitIFParseSyntaxE(O_Undress, V_E_Undress, O_Item_Dressed);
            iff.InitIFParseSyntaxE(O_Undress, V_E_Take, P_E_Off, O_Item_Dressed);
            iff.InitIFParseSyntaxE(O_Undress, V_E_Ta, P_E_Off, O_Item_Dressed);
            iff.InitIFParseSyntaxE(O_Undress, V_E_Get, P_E_Off, O_Item_Dressed);

            iff.InitIFParseSyntaxE(O_Disable, V_E_Disable, O_Item_Here);
            iff.InitIFParseSyntaxE(O_Pull_To, V_E_Pull, O_Item_Pullable, P_E_To, O_Item_Here);
            iff.InitIFParseSyntaxE(O_Seal_With, V_E_Seal, O_Item_Here, P_E_With, O_Item_Here);
            iff.InitIFParseSyntaxE(O_Unwind, V_E_Unwind, O_Item_Here);
            iff.InitIFParseSyntaxE(O_Unwind, V_E_Roll, O_Item_Here);


            // From: At --> an, von
            // Out: In --> in, aus
            // Off: On --> auf, aus

            iff.InitIFParseSyntaxE(O_Item_MC, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Item_MC_Ground, "AD", O_Item_Takeable, P_E_From, O_Global_Item_Ground);
            iff.InitIFParseSyntaxECase(O_Item_MC_Ground, "AD", O_Item_Takeable, P_E_On, O_Global_Item_Ground);
            iff.InitIFParseSyntaxECase(O_Item_MC_Inv, "AD", O_Item_Dropable, P_E_In, O_Global_Item_Inv);
            iff.InitIFParseSyntaxECase(O_Item_MC_Inv, "AD", O_Item_Dropable, P_E_From, O_Global_Item_Inv);
            iff.InitIFParseSyntaxECase(O_Item_MC_Off, "AD", O_Item_On, P_E_On, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Item_MC_Off, "AD", O_Item_On, P_E_Off, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Item_MC_From, "AD", O_Item_At, P_E_At, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Item_MC_From, "AD", O_Item_At, P_E_From, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Item_MC_Out, "AD", O_Item_In, P_E_Out, P_E_Of, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Item_MC_Out, "AD", O_Item_In, P_E_Out, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Item_MC_Out, "AD", O_Item_In, P_E_In, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Item_MC_Behind, "AD", O_Item_Behind, P_E_Behind, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Item_MC_Under, "AD", O_Item_Under, P_E_Under, O_Item_Here);
            iff.InitIFParseSyntaxE(O_Turn_To_Number, V_E_Turn, O_Item_Here, P_E_To, O_Number);

            iff.InitIFParseSyntaxECase(O_Take_Ground, false, "AD", V_E_Take, O_Item_Takeable, P_E_From, O_Global_Item_Ground);
            iff.InitIFParseSyntaxECase(O_Take_Ground, false, "AD", V_E_Take, O_Item_Takeable, P_E_On, O_Global_Item_Ground);
            iff.InitIFParseSyntaxECase(O_Take_Off, false, "AD", V_E_Take, O_Item_Here, P_E_Off, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Take_From, false,  "AD", V_E_Take, O_Item_Here, P_E_From, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Take_Out, false, "AD", V_E_Take, O_Item_Here, P_E_Out, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Take_Out, false, "AD", V_E_Take, O_Item_Here, P_E_Out, P_E_Of, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Take_Off, false, "AD", V_E_Take, O_Item_Here, P_E_On, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Take_From, false, "AD", V_E_Take, O_Item_Here, P_E_At, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Take_Out, false, "AD", V_E_Take, O_Item_Here, P_E_In, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Take_Out, false, "AD", V_E_Take, O_Item_Here, P_E_In, P_E_Of, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Take_Behind, false, "AD", V_E_Take, O_Item_Here, P_E_Behind, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Take_Under, false, "AD", V_E_Take, O_Item_Here, P_E_Under, O_Item_Here);

            iff.InitIFParseSyntaxECase(O_Take_Ground, false, "AD", V_E_Ta, O_Item_Takeable, P_E_From, O_Global_Item_Ground);
            iff.InitIFParseSyntaxECase(O_Take_Ground, false, "AD", V_E_Ta, O_Item_Takeable, P_E_On, O_Global_Item_Ground);
            iff.InitIFParseSyntaxECase(O_Take_Off, false, "AD", V_E_Ta, O_Item_Here, P_E_Off, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Take_From, false, "AD", V_E_Ta, O_Item_Here, P_E_From, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Take_Out, false, "AD", V_E_Ta, O_Item_Here, P_E_Out, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Take_Out, false, "AD", V_E_Ta, O_Item_Here, P_E_Out, P_E_Of, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Take_Off, false, "AD", V_E_Ta, O_Item_Here, P_E_On, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Take_From, false, "AD", V_E_Ta, O_Item_Here, P_E_At, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Take_Out, false, "AD", V_E_Ta, O_Item_Here, P_E_In, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Take_Out, false, "AD", V_E_Ta, O_Item_Here, P_E_In, P_E_Of, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Take_Behind, false, "AD", V_E_Ta, O_Item_Here, P_E_Behind, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Take_Under, false, "AD", V_E_Ta, O_Item_Here, P_E_Under, O_Item_Here);
            // iff.InitIFParseSyntaxE(O_Take_Off, V_E_Take, O_Item_At, P_E_From, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Take_Ground, false, "AD", V_E_Get, O_Item_Takeable, P_E_From, O_Global_Item_Ground);
            iff.InitIFParseSyntaxECase(O_Take_Ground, false, "AD", V_E_Get, O_Item_Takeable, P_E_On, O_Global_Item_Ground);
            iff.InitIFParseSyntaxECase(O_Take_Off, false, "AD", V_E_Get, O_Item_Here, P_E_Off, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Take_From, false, "AD", V_E_Get, O_Item_Here, P_E_From, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Take_Out, false, "AD", V_E_Get, O_Item_Here, P_E_Out, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Take_Out, false, "AD", V_E_Get, O_Item_Here, P_E_Out, P_E_Of, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Take_Off, false, "AD", V_E_Get, O_Item_Here, P_E_On, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Take_From, false, "AD", V_E_Get, O_Item_Here, P_E_At, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Take_Out, false, "AD", V_E_Get, O_Item_Here, P_E_In, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Take_Out, false, "AD", V_E_Get, O_Item_Here, P_E_In, P_E_Of, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Take_Behind, false, "AD", V_E_Get, O_Item_Here, P_E_Behind, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Take_Under, false, "AD", V_E_Get, O_Item_Under, P_E_Under, O_Item_Here);

            iff.InitIFParseSyntaxE(O_Eat, V_E_Eat, O_Item_Eatable);
            iff.InitIFParseSyntaxE(O_Drink, V_E_Drink, O_Item_Drinkable);

            iff.InitIFParseSyntaxE(O_Unlock_With, V_E_Unlock, O_Item_Lock, P_E_With, O_Item_Key);
            iff.InitIFParseSyntaxE(O_Lock_With, VN_E_Lock, O_Item_Lock, P_E_With, O_Item_Key);

            iff.InitIFParseSyntaxE(O_Restart, V_E_Restart);
            iff.InitIFParseSyntaxE(O_Restart_NoAsk, V_E_Restart, P_E_Instant);
            iff.InitIFParseSyntaxE(O_Restart_NoAskGerman, V_E_Restart, V_E_German);
            iff.InitIFParseSyntaxE(O_Restart_NoAskEnglish, V_E_Restart, V_E_English);
            iff.InitIFParseSyntaxE(O_Save, V_E_Save);
            iff.InitIFParseSyntaxE(O_Manual, V_E_Manual);
            iff.InitIFParseSyntaxE(O_Save, V_E_Store);
            iff.InitIFParseSyntaxE(O_Load, V_E_Load);
            iff.InitIFParseSyntaxE(O_Load, V_E_Restore );


            iff.InitIFParseSyntaxE(O_Climb, V_E_Climb, O_Item_Climbable);
            iff.InitIFParseSyntaxE(O_Climb, V_E_Climb, P_E_Over, O_Item_Climbable);
            iff.InitIFParseSyntaxE(O_Climb_Up, V_E_Climb, O_Item_Climbupable, V_E_Up);
            iff.InitIFParseSyntaxE(O_Climb_Up, V_E_Climb, V_E_Up, O_Item_Climbupable );
            iff.InitIFParseSyntaxE(O_Climb_Up, V_E_Climb, V_E_Up, P_E_To, O_Item_Climbupable);
            iff.InitIFParseSyntaxE(O_Climb_Down, V_E_Climb, O_Item_Climbdownable, V_E_Down);
            iff.InitIFParseSyntaxE(O_Climb_Down, V_E_Climb, V_E_Down, O_Item_Climbdownable);
            iff.InitIFParseSyntaxE(O_Climb_Down, V_E_Climb, V_E_Down, P_E_From, O_Item_Climbdownable);
            iff.InitIFParseSyntaxECase(O_Climb_In, "AA", V_E_Climb, P_E_In, O_Item_Climbinable);
            iff.InitIFParseSyntaxECase(O_Climb_In, "AA", V_E_Climb, P_E_Into, O_Item_Climbinable);
            iff.InitIFParseSyntaxECase(O_Climb, "AA", V_E_Climb, P_E_At, O_Item_Climbinable);
            iff.InitIFParseSyntaxECase(O_Climb_On, "AA", V_E_Climb, P_E_On, O_Item_Climbonable);
            iff.InitIFParseSyntaxE(O_Climb_Through, V_E_Climb, P_E_Through, O_Item_Climbthroughable);

            iff.InitIFParseSyntaxE(O_Talk, V_E_Talk, P_E_To, O_Item_Talkable);
            iff.InitIFParseSyntaxE(O_Talk, V_E_Speak, P_E_To, O_Item_Talkable);
            iff.InitIFParseSyntaxE(O_Talk, V_E_Talk, O_Item_Talkable);
            iff.InitIFParseSyntaxE(O_Talk, V_E_Speak, O_Item_Talkable);

            iff.InitIFParseSyntaxE(O_Untie, V_E_Untie, O_Item_Untieable);
            iff.InitIFParseSyntaxE(O_Untie, V_E_Untie, O_Item_Untieable, P_E_From, O_Item_TieTarget);
            iff.InitIFParseSyntaxE(O_Tie, V_E_Tie, O_Item_Tieable);
            iff.InitIFParseSyntaxE(O_Tie, V_E_Tie, O_Item_Tieable, P_E_Together );
            iff.InitIFParseSyntaxE(O_Tie_With, V_E_Tie, O_Item_Tieable, P_E_With, O_Item_TieTarget);
            iff.InitIFParseSyntaxE(O_Tie_With, V_E_Tie, O_Item_Tieable, P_E_To, O_Item_TieTarget);
            iff.InitIFParseSyntaxE(O_Shoot_With_At, NV_E_Shoot, O_Item_Shootable, P_E_At, O_Item_ShootTarget);
            iff.InitIFParseSyntaxE(O_Shoot_With, NV_E_Shoot, O_Item_ShootTarget, P_E_With, O_Item_Shootable);
            iff.InitIFParseSyntaxE(O_Shoot_At, NV_E_Shoot, P_E_At, O_Item_ShootTarget);
            iff.InitIFParseSyntaxE(O_Shoot_At, NV_E_Shoot, P_E_To, O_Item_ShootTarget);

            iff.InitIFParseSyntaxE(O_Shoot_At, NV_E_Shoot, O_Item_ShootTarget, P_E_With,  O_Item_Shootable );
            iff.InitIFParseSyntaxE(O_Shoot_At, NV_E_Shoot, P_E_At, O_Item_ShootTarget, P_E_With, O_Item_Shootable);
            iff.InitIFParseSyntaxE(O_Shoot_At, NV_E_Shoot, P_E_To, O_Item_ShootTarget, P_E_With, O_Item_Shootable);

            iff.InitIFParseSyntaxE(O_Give, V_E_Give, O_Item_Here);

            iff.InitIFParseSyntaxE(O_Show, V_E_Show, O_Item_Here);

            iff.InitIFParseSyntaxE(O_Give_To, V_E_Give, O_Item_Here, P_E_To, O_Item_Talkable);
            iff.InitIFParseSyntaxE(O_Give_To, V_E_Give, O_Item_Here, O_Item_Talkable);
            iff.InitIFParseSyntaxE(O_Show_To, V_E_Show, O_Item_Here, P_E_To, O_Item_Talkable);
            iff.InitIFParseSyntaxE(O_Show_To, V_E_Show, O_Item_Here, O_Item_Talkable);

            iff.InitIFParseSyntaxE(O_Cut, V_E_Cut, O_Item_Here );
            iff.InitIFParseSyntaxE(O_Cut_With, V_E_Cut, O_Item_Cuttable, P_E_With, O_Item_Cuttool );
            iff.InitIFParseSyntaxE(O_Cut, V_E_Cu, O_Item_Here);
            iff.InitIFParseSyntaxE(O_Cut_With, V_E_Cu, O_Item_Cuttable, P_E_With, O_Item_Cuttool);

            iff.InitIFParseSyntaxE(O_Drink_From, V_E_Drink, P_E_From, O_Item_Drinkable);

            iff.InitIFParseSyntaxE(O_Exits, VN_E_Exits );
            iff.InitIFParseSyntaxE(O_Move, V_E_Move, O_Item_Moveable);
            iff.InitIFParseSyntaxE(O_Smell, V_E_Smell, O_Item_Here );
            iff.InitIFParseSyntaxE(O_Kiss, V_E_Kiss, O_Item_Talkable);
            iff.InitIFParseSyntaxE(O_Unlock, V_E_Unlock, O_Item_Lock);
            iff.InitIFParseSyntaxE(O_Lock, VN_E_Lock, O_Item_Lock);

            iff.InitIFParseSyntaxE(O_Attack, V_E_Attack, O_Item_Talkable);
            iff.InitIFParseSyntaxE(O_Attack_With, V_E_Attack, O_Item_Talkable, P_E_With, O_Item_Weapon);

            iff.InitIFParseSyntaxE(O_Attach_To, V_E_Attach, O_Item_Attachable, P_E_At, O_Item_AttachTarget);
            iff.InitIFParseSyntaxE(O_Attach_To, V_E_Attach, O_Item_Attachable, P_E_To, O_Item_AttachTarget);
            iff.InitIFParseSyntaxE(O_Attach_To_With, V_E_Attach, O_Item_Attachable, P_E_At, O_Item_AttachTarget, P_E_With, O_Item_AttachTool);
            iff.InitIFParseSyntaxE(O_Attach_With_To, V_E_Attach, O_Item_Attachable, P_E_With, O_Item_AttachTool, P_E_At, O_Item_AttachTarget);
            iff.InitIFParseSyntaxE(O_Attach_To_With, V_E_Attach, O_Item_Attachable, P_E_To, O_Item_AttachTarget, P_E_With, O_Item_AttachTool);
            iff.InitIFParseSyntaxE(O_Attach_With_To, V_E_Attach, O_Item_Attachable, P_E_With, O_Item_AttachTool, P_E_To, O_Item_AttachTarget);
            iff.InitIFParseSyntaxE(O_Break, V_E_Break, O_Item_Breakable);
            iff.InitIFParseSyntaxE(O_Break, V_E_Break, V_E_Open, O_Item_Breakable);
            iff.InitIFParseSyntaxE(O_Break, V_E_Break, V_E_Op, O_Item_Breakable);
            iff.InitIFParseSyntaxE(O_Break_With, V_E_Break, O_Item_Breakable, P_E_With, O_Item_BreakTool);
            iff.InitIFParseSyntaxE(O_Break_With, V_E_Break, V_E_Open, O_Item_Breakable, P_E_With, O_Item_BreakTool);
            iff.InitIFParseSyntaxE(O_Break_With, V_E_Break, V_E_Op, O_Item_Breakable, P_E_With, O_Item_BreakTool);
            iff.InitIFParseSyntaxE(O_Light_With, NV_E_Light, O_Item_Lightable, P_E_With, O_Item_Lighter);
            iff.InitIFParseSyntaxE(O_Light_With, V_E_Ignite, O_Item_Lightable, P_E_With, O_Item_Lighter);
            iff.InitIFParseSyntaxE(O_Light_With, V_E_Burn, O_Item_Lightable, P_E_With, O_Item_Lighter);
            iff.InitIFParseSyntaxE(O_Light_With, V_E_Illuminate, O_Item_Lightable, P_E_With, O_Item_Lighter);
            iff.InitIFParseSyntaxE(O_Light, NV_E_Light, O_Item_Lightable);
            iff.InitIFParseSyntaxE(O_Light, V_E_Ignite, O_Item_Lightable);
            iff.InitIFParseSyntaxE(O_Light, V_E_Burn, O_Item_Lightable);
            iff.InitIFParseSyntaxE(O_Extinguish_With, V_E_Extinguish, O_Item_Extinguishable, P_E_With, O_Item_Extinguisher);
            iff.InitIFParseSyntaxE(O_Extinguish, V_E_Extinguish, O_Item_Extinguishable);
            iff.InitIFParseSyntaxE(O_Shine_At, V_E_Shine, O_Item_Shineable, P_E_At, O_Item_ShineTarget);
            iff.InitIFParseSyntaxE(O_Shine_At, V_E_Shine, O_Item_Shineable, P_E_On, O_Item_ShineTarget);

            iff.InitIFParseSyntaxE(O_Shine, V_E_Shine, P_E_At, O_Item_ShineTarget);
            iff.InitIFParseSyntaxE(O_Shine, V_E_Shine, P_E_On, O_Item_ShineTarget);
            iff.InitIFParseSyntaxE(O_Shine, V_E_Shine, O_Item_ShineTarget);
            iff.InitIFParseSyntaxE(O_Shine, V_E_Illuminate, O_Item_ShineTarget);
            // iff.InitIFParseSyntaxE(O_Shine, O_Item_ShineTarget);

            iff.InitIFParseSyntaxE(O_Listen_To, V_E_Listen, P_E_To, O_Item_SoundEmitter );
            iff.InitIFParseSyntaxE(O_Listen_To, V_E_Listen, O_Item_SoundEmitter);
            iff.InitIFParseSyntaxE(O_Meditate_Solo, V_E_Meditate);
            iff.InitIFParseSyntaxE(O_Search, V_E_Search, O_Item_Searchable);
            iff.InitIFParseSyntaxE(O_Search, V_E_Search, P_E_Under, O_Item_Searchable);
            iff.InitIFParseSyntaxE(O_Search, V_E_Search, P_E_Behind, O_Item_Searchable);
            iff.InitIFParseSyntaxE(O_Search_With, V_E_Search, O_Item_Searchable, P_E_With, O_Item_SearchTool);
            iff.InitIFParseSyntaxE(O_Throw, false, V_E_Throw, O_Item_Throwable);
            iff.InitIFParseSyntaxE(O_Throw_At, false, V_E_Throw, O_Item_Throwable, P_E_At, O_Item_ThrowTarget);
            iff.InitIFParseSyntaxE(O_Throw_At, false, V_E_Throw, O_Item_Throwable, P_E_To, O_Item_ThrowTarget);
            iff.InitIFParseSyntaxE(O_Throw_At, false, V_E_Throw, O_Item_Throwable, P_E_Over, O_Item_ThrowTarget);
            iff.InitIFParseSyntaxE(O_Undo, V_E_Undo);

            iff.InitIFParseSyntaxE(O_Dig, V_E_Dig, O_Item_Digable);
            iff.InitIFParseSyntaxE(O_Dig, V_E_Dig, P_E_Under, O_Item_Digable);
            iff.InitIFParseSyntaxE(O_Dig, V_E_Dig, P_E_At, O_Item_Digable);
            iff.InitIFParseSyntaxE(O_Dig, V_E_Dig, P_E_Near, O_Item_Digable);
            iff.InitIFParseSyntaxECase(O_Dig, "AA", V_E_Dig, P_E_In, O_Item_Digable);
            iff.InitIFParseSyntaxE(O_Dig_Solo, V_E_Dig);
            iff.InitIFParseSyntaxE(O_Dig_With, V_E_Dig, O_Item_Digable, P_E_With, O_Item_DigTool);
            iff.InitIFParseSyntaxE(O_Dig_With, V_E_Dig, P_E_In, O_Item_Digable, P_E_With, O_Item_DigTool);
            iff.InitIFParseSyntaxE(O_Enter, V_E_Enter, O_Item_Enterable);
            iff.InitIFParseSyntaxE(O_Enter, V_E_Go, P_E_In, O_Item_Enterable);
            iff.InitIFParseSyntaxE(O_Enter, V_E_Go, P_E_Into, O_Item_Enterable);
            iff.InitIFParseSyntaxE(O_Enter, V_E_Get, P_E_In, O_Item_Enterable);
            iff.InitIFParseSyntaxE(O_Enter, V_E_Get, P_E_Into, O_Item_Enterable);
            iff.InitIFParseSyntaxE(O_Enter, VN_E_Board, O_Item_Enterable);
            iff.InitIFParseSyntaxE(O_Enter_Solo, V_E_Enter);
            iff.InitIFParseSyntaxE(O_Enter_Solo, P_E_In);
            iff.InitIFParseSyntaxE(O_Enter_Solo, V_E_Go, P_E_In);
            iff.InitIFParseSyntaxE(O_Fixate, V_E_Fixate, O_Item_Attachable);
            iff.InitIFParseSyntaxE(O_Fixate_With, V_E_Fixate, O_Item_Attachable, P_E_With, O_Item_AttachTool);
            // iff.InitIFParseSyntaxE(O_Attach, V_E_Attach, O_Item_Attachable);
            iff.InitIFParseSyntaxE(O_Bark, VN_E_Bark);
            iff.InitIFParseSyntaxE(O_Bark_At, VN_E_Bark, O_Item_Barkable );
            iff.InitIFParseSyntaxE(O_Bark_At, VN_E_Bark, P_E_At, O_Item_Barkable);
            iff.InitIFParseSyntaxE(O_Be, V_E_Be);
            iff.InitIFParseSyntaxE(O_Leave_Solo, V_E_Leave);
            iff.InitIFParseSyntaxE(O_Leave_Solo, VN_E_Exit);
            iff.InitIFParseSyntaxE(O_Leave_Solo, P_E_Out);
            iff.InitIFParseSyntaxE(O_Leave_Solo, V_E_Climb, P_E_Out);
            iff.InitIFParseSyntaxE(O_Listen, V_E_Listen);

            iff.InitIFParseSyntaxE(O_Words, V_E_Words);
            iff.InitIFParseSyntaxE(O_Credits, V_E_Credits);
            iff.InitIFParseSyntaxE(O_Get_Out_Solo, V_E_Get, P_E_Out );
            iff.InitIFParseSyntaxE(O_Jump_Solo, V_E_Jump);
            iff.InitIFParseSyntaxE(O_Jump, V_E_Jump, O_Item_Jumpable);
            iff.InitIFParseSyntaxE(O_Jump_With, V_E_Jump, P_E_With, O_Item_Jumpable);
            iff.InitIFParseSyntaxECase(O_Jump_In, "AA", V_E_Jump, P_E_In, O_Item_Jumpinable);
            iff.InitIFParseSyntaxECase(O_Jump_In, "AA", V_E_Jump, P_E_Into, O_Item_Jumpinable);
            iff.InitIFParseSyntaxECase(O_Jump_On, "AA", V_E_Jump, P_E_On, O_Item_Jumponable);
            iff.InitIFParseSyntaxECase(O_Jump_On, "AA", V_E_Jump, P_E_Onto, O_Item_Jumponable);
            iff.InitIFParseSyntaxECase(O_Jump_Out, "AA", V_E_Jump, P_E_Out, O_Item_Jumponable);
            iff.InitIFParseSyntaxECase(O_Jump_Out, "AA", V_E_Jump, P_E_Out, P_E_Of, O_Item_Jumponable);
            iff.InitIFParseSyntaxECase(O_Jump_At, "AA", V_E_Jump, P_E_At, O_Item_Jumpatable);
            iff.InitIFParseSyntaxECase(O_Jump_At, "AA", V_E_Jump, P_E_To, O_Item_Jumpatable);
            iff.InitIFParseSyntaxE(O_Jump_Through, V_E_Jump, P_E_Through, O_Item_Jumpthroughable);
            iff.InitIFParseSyntaxE(O_Knock, V_E_Knock, O_Item_Knockable);
            iff.InitIFParseSyntaxECase(O_Knock_On, "AA", V_E_Knock, P_E_On, O_Item_Knockable);

            iff.InitIFParseSyntaxE(O_Kick, V_E_Kick, O_Item_Kickable);
            iff.InitIFParseSyntaxE(O_Kick, V_E_Kick, P_E_At, O_Item_Kickable);
            iff.InitIFParseSyntaxE(O_Kick, V_E_Kick, O_Item_Kickable, P_E_In);
            iff.InitIFParseSyntaxE(O_Kick, V_E_Kick, V_E_Down, O_Item_Kickable );
            iff.InitIFParseSyntaxE(O_Kill, V_E_Kill, O_Item_Killable);
            iff.InitIFParseSyntaxE(O_Kill_With, V_E_Kill, O_Item_Killable, P_E_With, O_Item_Killtool);

            iff.InitIFParseSyntaxE(O_Use, V_E_Use, O_Item_Usable);
            iff.InitIFParseSyntaxE(O_UseW, V_E_Use, O_Item_Usable, P_E_With, O_Item_Usetarget);
            iff.InitIFParseSyntaxE(O_Think, V_E_Think);

            iff.InitIFParseSyntaxE(O_Beat, V_E_Beat, O_Item_Beatable);
            iff.InitIFParseSyntaxE(O_Beat_With, V_E_Beat, O_Item_Beatable, P_E_With, O_Item_BeatTool);
            iff.InitIFParseSyntaxE(O_Beat, V_E_Hit, O_Item_Beatable);
            iff.InitIFParseSyntaxE(O_Beat_With, V_E_Hit, O_Item_Beatable, P_E_With, O_Item_BeatTool);
            iff.InitIFParseSyntaxE(O_Breath_Solo, V_E_Breath);
            iff.InitIFParseSyntaxE(O_Brush, VN_E_Brush, O_Item_Brushable);
            iff.InitIFParseSyntaxE(O_Brush_With, VN_E_Brush, O_Item_Brushable, P_E_With, O_Item_BrushTool);
            iff.InitIFParseSyntaxE(O_Chop, V_E_Chop, O_Item_Chopable);
            iff.InitIFParseSyntaxE(O_Chop_With, V_E_Chop, O_Item_Chopable, P_E_With, O_Item_ChopTool);
            iff.InitIFParseSyntaxE(O_Clean, VA_E_clean, O_Item_Cleanable);
            iff.InitIFParseSyntaxE(O_Clean_With, VA_E_clean, O_Item_Cleanable, P_E_With, O_Item_CleanTool);
            iff.InitIFParseSyntaxE(O_Clean_With, VA_E_clean, O_Item_Cleanable, P_E_In, O_Item_CleanTool);
            iff.InitIFParseSyntaxE(O_Clean, V_E_Wash, O_Item_Cleanable);
            iff.InitIFParseSyntaxE(O_Clean_With, V_E_Wash, O_Item_Cleanable, P_E_With, O_Item_CleanTool);
            iff.InitIFParseSyntaxE(O_Clean_With, V_E_Wash, O_Item_Cleanable, P_E_In, O_Item_CleanTool);
            iff.InitIFParseSyntaxE(O_Compare, V_E_Compare, O_Item_Comparable);
            iff.InitIFParseSyntaxE(O_Compare_With, V_E_Compare, O_Item_Comparable, P_E_With, O_Item_CompareTarget);
            iff.InitIFParseSyntaxE(O_Count, V_E_Count, O_Item_Countable);
            iff.InitIFParseSyntaxECase(O_Count_Ground, "AD", V_E_Count, O_Item_Ground, P_E_On, O_Global_Item_Ground);
            iff.InitIFParseSyntaxECase(O_Count_Ground, "AD", V_E_Count, O_Item_Ground, P_E_From, O_Global_Item_Ground);
            iff.InitIFParseSyntaxECase(O_Count_Inv, "AD", V_E_Count, O_Item_Dropable, P_E_In, O_Global_Item_Inv);
            iff.InitIFParseSyntaxECase(O_Count_Inv, "AD", V_E_Count, O_Item_Dropable, P_E_From, O_Global_Item_Inv);
            iff.InitIFParseSyntaxECase(O_Count_In, "AD", V_E_Count, O_Item_In, P_E_In, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Count_On, "AD", V_E_Count, O_Item_On, P_E_On, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Count_At, "AD", V_E_Count, O_Item_At, P_E_At, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Count_Under, "AD", V_E_Count, O_Item_Under, P_E_Under, O_Item_Here);
            iff.InitIFParseSyntaxECase(O_Count_Behind, "AD", V_E_Count, O_Item_Behind, P_E_Behind, O_Item_Here);

            iff.InitIFParseSyntaxE(O_Note_Item, VN_E_Note, O_Item_Here);
            iff.InitIFParseSyntaxE(O_Note_Loc, VN_E_Note, P_E_Here);


            iff.InitIFParseSyntaxE(O_Catch, V_E_Catch, O_Item_Catchable);
            iff.InitIFParseSyntaxE(O_Catch_With, V_E_Catch, O_Item_Catchable, P_E_With, O_Item_CatchTool);

            iff.InitIFParseSyntaxE(O_Rake, VN_E_Rake, O_Item_Rakeable);
            iff.InitIFParseSyntaxE(O_Rake_With, VN_E_Rake, O_Item_Rakeable, P_E_With, O_Item_RakeTool);
            iff.InitIFParseSyntaxE(O_Rake, V_E_Gather, O_Item_Rakeable);
            iff.InitIFParseSyntaxE(O_Rake_With, V_E_Gather, O_Item_Rakeable, P_E_With, O_Item_RakeTool);

            iff.InitIFParseSyntaxE(O_Fill, false, V_E_Fill, O_Item_Fillable);

            iff.InitIFParseSyntaxE(O_Fill_In, V_E_Fill, O_Item_FillItem, P_E_In, O_Item_Fillable);
            iff.InitIFParseSyntaxE(O_Fill_In, V_E_Fill, O_Item_FillItem, P_E_Into, O_Item_Fillable);
            iff.InitIFParseSyntaxE(O_Fill_With, V_E_Fill, O_Item_Fillable, P_E_With, O_Item_FillItem);
            iff.InitIFParseSyntaxE(O_Fill_With, V_E_Fill, O_Item_Fillable, P_E_At, O_Item_FillItem);

            iff.InitIFParseSyntaxE(O_Pour, false, V_E_Pour, O_Item_Pourable);

            iff.InitIFParseSyntaxE(O_Pour_At, V_E_Pour, O_Item_Pourable, P_E_At, O_Item_PourTarget);
            iff.InitIFParseSyntaxE(O_Pour_At, V_E_Pour, O_Item_Pourable, P_E_Around, O_Item_PourTarget);
            iff.InitIFParseSyntaxE(O_Pour_At, V_E_Pour, O_Item_Pourable, P_E_On, O_Item_PourTarget);
            iff.InitIFParseSyntaxE(O_Pour_At, V_E_Pour, O_Item_Pourable, P_E_Onto, O_Item_PourTarget);
            iff.InitIFParseSyntaxE(O_Pour_At, V_E_Bail, O_Item_Pourable, P_E_At, O_Item_PourTarget);
            iff.InitIFParseSyntaxE(O_Pour_At, V_E_Bail, O_Item_Pourable, P_E_Around, O_Item_PourTarget);
            iff.InitIFParseSyntaxE(O_Pour_At, V_E_Bail, O_Item_Pourable, P_E_On, O_Item_PourTarget);
            iff.InitIFParseSyntaxE(O_Pour_At, V_E_Bail, O_Item_Pourable, P_E_Onto, O_Item_PourTarget);

            iff.InitIFParseSyntaxE(O_Pour_In, V_E_Pour, O_Item_Pourable, P_E_In, O_Item_PourTarget);
            iff.InitIFParseSyntaxE(O_Pour_In, V_E_Bail, O_Item_Pourable, P_E_In, O_Item_PourTarget);
            iff.InitIFParseSyntaxE(O_Pour_In, V_E_Pour, O_Item_Pourable, P_E_Into, O_Item_PourTarget);
            iff.InitIFParseSyntaxE(O_Pour_In, V_E_Bail, O_Item_Pourable, P_E_Into, O_Item_PourTarget);

            iff.InitIFParseSyntaxE(O_Empty_At, VA_E_empty, O_Item_Pourable, P_E_At, O_Item_PourTarget);
            GlobalSpecs.CurrentGame!.IFParseSyntaxE[GlobalSpecs.CurrentGame!.IFParseSyntaxE.Count - 1].IFParseElements[0].Probability = 2.0d;
            iff.InitIFParseSyntaxE(O_Empty_At, VA_E_empty, O_Item_Pourable, P_E_Around, O_Item_PourTarget);
            GlobalSpecs.CurrentGame!.IFParseSyntaxE[GlobalSpecs.CurrentGame!.IFParseSyntaxE.Count - 1].IFParseElements[0].Probability = 2.0d;

            iff.InitIFParseSyntaxE(O_Empty_In, VA_E_empty, O_Item_Pourable, P_E_In, O_Item_PourTarget);
            GlobalSpecs.CurrentGame!.IFParseSyntaxE[GlobalSpecs.CurrentGame!.IFParseSyntaxE.Count - 1].IFParseElements[0].Probability = 2.0d;
            iff.InitIFParseSyntaxE(O_Empty_In, VA_E_empty, O_Item_Pourable, P_E_Into, O_Item_PourTarget);
            GlobalSpecs.CurrentGame!.IFParseSyntaxE[GlobalSpecs.CurrentGame!.IFParseSyntaxE.Count - 1].IFParseElements[0].Probability = 2.0d;

            iff.InitIFParseSyntaxE(O_Empty_Solo, VA_E_empty, O_Item_Pourable);
            GlobalSpecs.CurrentGame!.IFParseSyntaxE[GlobalSpecs.CurrentGame!.IFParseSyntaxE.Count - 1].IFParseElements[0].Probability = 2.0d;
            iff.InitIFParseSyntaxE(O_Empty_Solo, V_E_Scatter, O_Item_Pourable);
            iff.InitIFParseSyntaxE(O_Empty_Solo, V_E_Pour, P_E_Out, O_Item_Pourable);

            iff.InitIFParseSyntaxE(O_Tip_At, V_E_Tip, O_Item_Tipable, P_E_At, O_Item_TipTarget);
            iff.InitIFParseSyntaxE(O_Tip_At, V_E_Tip, O_Item_Tipable, P_E_On, O_Item_TipTarget);
            iff.InitIFParseSyntaxE(O_Tip_At, V_E_Tip, O_Item_Tipable, P_E_Onto, O_Item_TipTarget);
            iff.InitIFParseSyntaxE(O_Tip_At, V_E_Tip, O_Item_Tipable, P_E_Around, O_Item_TipTarget);
            iff.InitIFParseSyntaxE(O_Tip_At, V_E_Tip, O_Item_Tipable, P_E_Under, O_Item_TipTarget);

            iff.InitIFParseSyntaxE(O_Tip_In, V_E_Tip, O_Item_Tipable, P_E_In, O_Item_TipTarget);
            iff.InitIFParseSyntaxE(O_Tip_In, V_E_Tip, O_Item_Tipable, P_E_Into, O_Item_TipTarget);

            iff.InitIFParseSyntaxE(O_Spread, false, V_E_Spread, O_Item_Spreadable);

            iff.InitIFParseSyntaxE(O_Spread_On, V_E_Spread, O_Item_Spreadable, P_E_At, O_Item_SpreadTarget);
            iff.InitIFParseSyntaxE(O_Spread_On, V_E_Spread, O_Item_Spreadable, P_E_On, O_Item_SpreadTarget);
            iff.InitIFParseSyntaxE(O_Spread_On, V_E_Spread, O_Item_Spreadable, P_E_Around, O_Item_SpreadTarget);
            iff.InitIFParseSyntaxE(O_Spread_On, V_E_Spread, O_Item_Spreadable, P_E_Onto, O_Item_SpreadTarget);

            iff.InitIFParseSyntaxE(O_Fire, false, VN_E_Fire, O_Item_Fireable);
            iff.InitIFParseSyntaxE(O_Fire, false, NV_E_Shoot, O_Item_Fireable );

            iff.InitIFParseSyntaxE(O_Sit, false, V_E_Sit, O_Item_Sitable);
            iff.InitIFParseSyntaxE(O_Sit, false, V_E_Sit, P_E_In, O_Item_Sitable);

            iff.InitIFParseSyntaxE(O_Activate, V_E_Activate, O_Item_Activateable);
            iff.InitIFParseSyntaxE(O_Activate, V_E_Operate, O_Item_Activateable);
            iff.InitIFParseSyntaxE(O_Deactivate, V_E_Deactivate, O_Item_Activateable);

            iff.InitIFParseSyntaxE(O_Start, V_E_Start, O_Item_Startable);
            iff.InitIFParseSyntaxE(O_Start, V_E_Launch, O_Item_Startable);

            iff.InitIFParseSyntaxE(O_Connect_With, V_E_Connect, O_Item_Connectable, P_E_With, O_Item_ConnectTarget);
            iff.InitIFParseSyntaxE(O_Connect_With, V_E_Connect, O_Item_Connectable, P_E_To, O_Item_ConnectTarget);

            iff.InitIFParseSyntaxE(O_Leave, V_E_Leave, O_Item_Leaveable);
            iff.InitIFParseSyntaxE(O_Leave, VN_E_Exit, O_Item_Leaveable);

            iff.InitIFParseSyntaxE(O_Climb_Out, V_E_Climb, P_E_Out, O_Item_Climboutable);
            iff.InitIFParseSyntaxE(O_Climb_Out, V_E_Climb, P_E_Out, P_E_Of, O_Item_Climboutable);

            iff.InitIFParseSyntaxE(O_Repair, V_E_Repair, O_Item_Repairable);
            iff.InitIFParseSyntaxE(O_Repair_With, V_E_Repair, O_Item_Repairable, P_E_With, O_Item_RepairTool);

            iff.InitIFParseSyntaxE(O_Switch_On, VN_E_Switch, O_Item_Switchonable, P_E_On);
            iff.InitIFParseSyntaxE(O_Switch_On, VN_E_Switch, P_E_On, O_Item_Switchonable);

            iff.InitIFParseSyntaxE(O_Switch_On, V_E_Turn, O_Item_Switchonable, P_E_On);
            iff.InitIFParseSyntaxE(O_Switch_On, V_E_Turn, P_E_On, O_Item_Switchonable);

            iff.InitIFParseSyntaxE(O_Switch_Off, VN_E_Switch, O_Item_Switchonable, P_E_Off);
            iff.InitIFParseSyntaxE(O_Switch_Off, VN_E_Switch, P_E_Off, O_Item_Switchonable);

            iff.InitIFParseSyntaxE(O_Switch_Off, V_E_Turn, O_Item_Switchonable, P_E_Off);
            iff.InitIFParseSyntaxE(O_Switch_Off, V_E_Turn, P_E_Off, O_Item_Switchonable);

            iff.InitIFParseSyntaxE(O_Stop, V_E_Stop, O_Item_Switchonable);

            iff.InitIFParseSyntaxE(O_Paddle_Solo, NV_E_Paddle);
            GlobalSpecs.CurrentGame!.IFParseSyntaxE[GlobalSpecs.CurrentGame!.IFParseSyntaxE.Count - 1].IFParseElements[0].Probability = 2.0d;
            iff.InitIFParseSyntaxE(O_Paddle, NV_E_Paddle, P_E_With, O_Item_Paddleable);
            iff.InitIFParseSyntaxE(O_Paddle, NV_E_Paddle, O_Item_Paddleable);
            iff.InitIFParseSyntaxE(O_Paddle_Solo, NV_E_Row);
            GlobalSpecs.CurrentGame!.IFParseSyntaxE[GlobalSpecs.CurrentGame!.IFParseSyntaxE.Count - 1].IFParseElements[0].Probability = 2.0d;
            iff.InitIFParseSyntaxE(O_Paddle, NV_E_Row, P_E_With, O_Item_Paddleable);
            iff.InitIFParseSyntaxE(O_Paddle, NV_E_Row, O_Item_Paddleable);
            iff.InitIFParseSyntaxE(O_Unmoor_Solo, V_E_Unmoor );
            iff.InitIFParseSyntaxE(O_Unmoor, V_E_Unmoor, O_Item );

            iff.InitIFParseSyntaxE(O_Stretch, V_E_Stretch, O_Item_Stretchable, P_E_Between, O_Item_StretchTarget);

            iff.InitIFParseSyntaxE(O_Pull_From, V_E_Pull, O_Item_Pullable, P_E_From, O_Item_Pullsource);
            iff.InitIFParseSyntaxE(O_Pull_From, V_E_Pull, O_Item_Pullable, P_E_Off, O_Item_Pullsource);
            iff.InitIFParseSyntaxE(O_Remove_From, V_E_Remove, O_Item_Removeable, P_E_From, O_Item_Removesource);
            iff.InitIFParseSyntaxE(O_Remove, V_E_Remove, O_Item_Removeable);
            iff.InitIFParseSyntaxE(O_Pull_Off, V_E_Pull, O_Item_Pullable, P_E_Off);
            iff.InitIFParseSyntaxE(O_Pull_Off, V_E_Pull, P_E_Off, O_Item_Pullable);

            iff.InitIFParseSyntaxE(O_Dip_In, V_E_Dip, O_Item_Dipable, P_E_In, O_Item_DipTarget);
            iff.InitIFParseSyntaxE(O_Dip_In, V_E_Dip, O_Item_Dipable, P_E_Into, O_Item_DipTarget);

            iff.InitIFParseSyntaxE(O_Wrap_In, VN_E_Wrap, O_Item_WrapTarget, P_E_In, O_Item_Wrapable );
            iff.InitIFParseSyntaxE(O_Wrap_In, VN_E_Wrap, O_Item_WrapTarget, P_E_Into, O_Item_Wrapable);
            iff.InitIFParseSyntaxE(O_Wrap_Around, VN_E_Wrap, O_Item_Wrapable, P_E_Around, O_Item_WrapTarget);
            iff.InitIFParseSyntaxE(O_Wrap, false, VN_E_Wrap, O_Item_WrapTarget);
            iff.InitIFParseSyntaxE(O_Wrap_Around, VN_E_Wind, O_Item_Wrapable, P_E_Around, O_Item_WrapTarget);

            iff.InitIFParseSyntaxE(O_Cover_With, V_E_Cover, O_Item_Coverable, P_E_With, O_Item_CoverTool);
            iff.InitIFParseSyntaxE(O_Cover_With, VN_E_Wrap, O_Item_Coverable, P_E_With, O_Item_CoverTool);

            iff.InitIFParseSyntaxE(O_Dive, V_E_Dive, O_Item_Diveable);
            iff.InitIFParseSyntaxE(O_Dive, V_E_Dive, P_E_In, O_Item_Diveable);
            iff.InitIFParseSyntaxE(O_Dive, V_E_Dive, P_E_Into, O_Item_Diveable);
            iff.InitIFParseSyntaxE(O_Dive_Solo, V_E_Dive);

            iff.InitIFParseSyntaxE(O_Turn, V_E_Turn, O_Item_Turnable);
            iff.InitIFParseSyntaxE(O_Turn, V_E_Spin, O_Item_Turnable);
            iff.InitIFParseSyntaxE(O_Turn, V_E_Turn, O_Item_Turnable, P_E_Backwards);
            iff.InitIFParseSyntaxE(O_Turn, V_E_Spin, O_Item_Turnable, P_E_Backwards);
            iff.InitIFParseSyntaxE(O_Turn, V_E_Turn, O_Item_Turnable, P_E_Back);
            iff.InitIFParseSyntaxE(O_Turn, V_E_Spin, O_Item_Turnable, P_E_Back);

            iff.InitIFParseSyntaxE(O_Twist, V_E_Twist, O_Item_Twistable);
            iff.InitIFParseSyntaxE(O_Twist, V_E_Braid, O_Item_Twistable);
            iff.InitIFParseSyntaxE(O_Twist, VN_E_Wind, O_Item_Twistable);
            iff.InitIFParseSyntaxE(O_Twist, V_E_Roll, O_Item_Twistable);
            iff.InitIFParseSyntaxE(O_Twist, V_E_Intertwine, O_Item_Twistable);
            iff.InitIFParseSyntaxE(O_Twist, V_E_Twine, O_Item_Twistable);

            iff.InitIFParseSyntaxE(O_Turn_Solo, V_E_Turn);
            iff.InitIFParseSyntaxE(O_Turn_Solo, V_E_Spin);
            iff.InitIFParseSyntaxE(O_Turn_Solo, V_E_Turn, P_E_Around );
            iff.InitIFParseSyntaxE(O_Turn_Solo, V_E_Spin, P_E_Around);

            iff.InitIFParseSyntaxE(O_Stomp_Solo, V_E_Stomp);

            iff.InitIFParseSyntaxE(O_Dance_With, V_E_Dance, P_E_With, O_Item_Danceable);
            iff.InitIFParseSyntaxE(O_Dance_With, V_E_Dance, O_Item_Danceable);

            iff.InitIFParseSyntaxE(O_Dance_Solo, V_E_Dance);

            iff.InitIFParseSyntaxE(O_Grease_With, V_E_Smear, O_Item_GreaseTarget, P_E_At, O_Item_Greaseable);
            iff.InitIFParseSyntaxE(O_Grease_With, V_E_Smear, O_Item_GreaseTarget, P_E_On, O_Item_Greaseable);
            iff.InitIFParseSyntaxE(O_Grease_With, V_E_Smear, O_Item_GreaseTarget, P_E_With, O_Item_Greaseable);
            iff.InitIFParseSyntaxE(O_Grease_With, V_E_Grease, O_Item_GreaseTarget, P_E_With, O_Item_Greaseable);
            iff.InitIFParseSyntaxE(O_Grease_With, V_E_Grease, O_Item_GreaseTarget, P_E_At, O_Item_Greaseable);
            iff.InitIFParseSyntaxE(O_Grease_With, V_E_Grease, O_Item_GreaseTarget, P_E_On, O_Item_Greaseable);

            iff.InitIFParseSyntaxE(O_Plug_With, V_E_Plug, O_Item_Plugable, P_E_With, O_Item_PlugItem);
            iff.InitIFParseSyntaxE(O_Plug_In, V_E_Plug, O_Item_PlugItem, P_E_In, O_Item_Plugable);
            iff.InitIFParseSyntaxE(O_Plug_In, V_E_Plug, O_Item_PlugItem, P_E_Into, O_Item_Plugable);

            iff.InitIFParseSyntaxE(O_Bow, VN_E_Bow);
            iff.InitIFParseSyntaxE(O_Clap, V_E_Clap);
            iff.InitIFParseSyntaxE(O_Clap, V_E_Applaude);

            iff.InitIFParseSyntaxE(O_Sit_On, V_E_Sit, P_E_On, O_Item_Sitable);
            iff.InitIFParseSyntaxE(O_Lie_On, V_E_Lie, P_E_On, O_Item_Lieonable);

            iff.InitIFParseSyntaxE(O_Stuff_In, VN_E_Stuff, O_Item_Stuffable, P_E_In, O_Item_StuffTarget);
            iff.InitIFParseSyntaxE(O_Stuff_In, VN_E_Stuff, O_Item_Stuffable, P_E_Into, O_Item_StuffTarget);

            iff.InitIFParseSyntaxE(O_Surface, VN_E_Surface );
            iff.InitIFParseSyntaxE(O_Surface, V_E_Emerge);
            iff.InitIFParseSyntaxE(O_Sleep_Solo, V_E_Sleep);
            iff.InitIFParseSyntaxE(O_Sleep, V_E_Sleep, O_Item_Sleepable);
            iff.InitIFParseSyntaxE(O_Sleep, V_E_Sleep, P_E_In, O_Item_Sleepable);
            iff.InitIFParseSyntaxE(O_Sleep, V_E_Sleep, P_E_On, O_Item_Sleepable);
            iff.InitIFParseSyntaxE(O_Scatter_At, V_E_Scatter, O_Item_Scatterable, P_E_On, O_Item_ScatterTarget);
            iff.InitIFParseSyntaxE(O_Scatter_At, V_E_Scatter, O_Item_Scatterable, P_E_At, O_Item_ScatterTarget);
            iff.InitIFParseSyntaxE(O_Charge_With, V_E_Load, O_Item_Loadable, P_E_With, O_Item_LoadTool);
            iff.InitIFParseSyntaxE(O_Charge_With, V_E_Charge, O_Item_Loadable, P_E_With, O_Item_LoadTool);
            iff.InitIFParseSyntaxE(O_Charge, V_E_Charge, O_Item_Loadable);
            iff.InitIFParseSyntaxE(O_Charge, V_E_Load, O_Item_Loadable);
            iff.InitIFParseSyntaxE(O_Get_Out, V_E_Get, P_E_Out, O_Item_Climboutable);
            iff.InitIFParseSyntaxE(O_Get_Out, V_E_Get, P_E_Out, P_E_Of, O_Item_Climboutable);
            iff.InitIFParseSyntaxE(O_Grease_At, V_E_Grease, O_Item_Greaseable, P_E_At, O_Item_GreaseTarget);
            iff.InitIFParseSyntaxE(O_Grease_At, V_E_Grease, O_Item_Greaseable, P_E_On, O_Item_GreaseTarget);
            iff.InitIFParseSyntaxE(O_Rub_At, V_E_Rub, O_Item_Rubable, P_E_On, O_Item_RubTarget);
            iff.InitIFParseSyntaxE(O_Rub_At, V_E_Rub, O_Item_Rubable, P_E_At, O_Item_RubTarget);
            iff.InitIFParseSyntaxE(O_Rub_With, V_E_Rub, O_Item_RubTarget, P_E_With, O_Item_Rubable);
            iff.InitIFParseSyntaxE(O_Stand_Up, V_E_Stand, V_E_Up);
            iff.InitIFParseSyntaxE(O_Stand_Up, V_E_Get, V_E_Up);

            iff.InitIFParseSyntaxE(O_Pluck, V_E_Pluck, O_Item_Pluckable);
            iff.InitIFParseSyntaxE(O_Smoke, V_E_Smoke, O_Item_Smokeable);
            iff.InitIFParseSyntaxE(O_Stroke, V_E_Stroke, O_Item_Strokeable);


            iff.InitIFParseSyntaxE(O_Shake, V_E_Shake, O_Item_Shakeable);
            iff.InitIFParseSyntaxE(O_Wipe_Off, V_E_Wipe, P_E_Off, O_Item_Wipeoffable);
            iff.InitIFParseSyntaxE(O_Wipe_Off, V_E_Wipe, O_Item_Wipeoffable, P_E_Off);
            iff.InitIFParseSyntaxE(O_Wipe_Off, V_E_Wipe, O_Item_Wipeoffable );

            iff.InitIFParseSyntaxE(O_Lever_With, V_E_Lever, O_Item_Leverable, P_E_With, O_Item_Leaveable);

            iff.InitIFParseSyntaxE(O_Lever, V_E_Lever, O_Item_Leverable);

            iff.InitIFParseSyntaxE(O_Bite, V_E_Bite, O_Item_Biteable);

            iff.InitIFParseSyntaxE(O_Dig_Up, V_E_Dig, V_E_Up, O_Item_Digupable );
            iff.InitIFParseSyntaxE(O_Dig_Up, V_E_Dig, O_Item_Digupable, V_E_Up);

            iff.InitIFParseSyntaxE(O_Blow, V_E_Blow, O_Item_Blowable);

            iff.InitIFParseSyntaxE(O_Play, V_E_Play, O_Item_Playable);

            iff.InitIFParseSyntaxE(O_Push_Under, V_E_Push, O_Item_Pushunderable, P_E_Under, O_Item_PushunderItem);

            iff.InitIFParseSyntaxE(O_Spear_With, V_E_Spear, O_Item_Spearable, P_E_With, O_Item_SpearTool);

            iff.InitIFParseSyntaxE(O_Spear, V_E_Spear, O_Item_Spearable);

            iff.InitIFParseSyntaxE(O_Pole, VN_E_Pole, O_Item_Poleable);
            iff.InitIFParseSyntaxE(O_Pole, VN_E_Pole, P_E_With, O_Item_Poleable);

            iff.InitIFParseSyntaxE(O_Soak_With, V_E_Soak, O_Item_Soakable, P_E_With, O_Item_SoakItem);

            iff.InitIFParseSyntaxE(O_Yoho, V_E_Yoho);

            iff.InitIFParseSyntaxE(O_Sing, V_E_Sing);

            iff.InitIFParseSyntaxE(O_Pray, V_E_Pray);

            iff.InitIFParseSyntaxE(O_Remember, V_E_Remember);

            iff.InitIFParseSyntaxE(O_Transcript, V_E_Transcript);
            iff.InitIFParseSyntaxE(O_Transcript, V_E_Replay);
            iff.InitIFParseSyntaxE(O_Transcript, V_E_Download, V_E_Transcript);
            iff.InitIFParseSyntaxE(O_Transcript, V_E_Download, V_E_Replay);
            iff.InitIFParseSyntaxE(O_Share_Transcript, V_E_Share, V_E_Transcript);
            iff.InitIFParseSyntaxE(O_Share_Transcript, V_E_Share, V_E_Replay);

            iff.InitIFParseSyntaxE(O_Map, VN_E_Map);
            GlobalSpecs.CurrentGame!.IFParseSyntaxE[GlobalSpecs.CurrentGame!.IFParseSyntaxE.Count - 1].IFParseElements[0].Probability = 10.0d;

        }
        catch (Exception ex)
        {
            GlobalSpecs.AddLog("Init_English_Parse_Syntaxes" + ex.Message, ProtMode.Crisp);
        }
    }
    public void Init_Spanish_Parse_Syntaxes(IF iff)
    {
        try
        {
            iff.InitIFParseSyntaxS(O_Take, false, V_S_Coge, O_Item_Takeable);
            PS_S_Take = iff.InitIFParseSyntaxS(O_Take, V_S_Toma, O_Item_Takeable);
            iff.InitIFParseSyntaxS(O_Take, false, V_S_Agarra, O_Item_Takeable);
            iff.InitIFParseSyntaxS(O_Take, false, V_S_Recoge, O_Item_Takeable);
            iff.InitIFParseSyntaxS(O_Take, false, V_S_Tomar, O_Item_Takeable);
            iff.InitIFParseSyntaxS(O_Take, false, V_S_Agarrar, O_Item_Takeable);
            iff.InitIFParseSyntaxS(O_Take, false, V_S_Recoger, O_Item_Takeable);
            iff.InitIFParseSyntaxS(O_Take, false, V_S_Coger, O_Item_Takeable);


            iff.InitIFParseSyntaxS(O_Take_MC, false, V_S_Coge);
            iff.InitIFParseSyntaxS(O_Take_MC, false, V_S_Toma);
            iff.InitIFParseSyntaxS(O_Take_MC, false, V_S_Agarra);
            iff.InitIFParseSyntaxS(O_Take_MC, false, V_S_Recoge);
            iff.InitIFParseSyntaxS(O_Take_MC, false, V_S_Coger);
            iff.InitIFParseSyntaxS(O_Take_MC, false, V_S_Tomar);
            iff.InitIFParseSyntaxS(O_Take_MC, false, V_S_Agarrar);
            iff.InitIFParseSyntaxS(O_Take_MC, false, V_S_Recoger);

            PS_S_Drop = iff.InitIFParseSyntaxS(O_Drop, V_S_Deja, O_Item_Dropable);
            iff.InitIFParseSyntaxS(O_Drop, V_S_Pon, O_Item_Dropable);
            iff.InitIFParseSyntaxS(O_Drop, V_S_Deja, O_Item_Dropable, P_S_Aqui);
            iff.InitIFParseSyntaxS(O_Drop, V_S_Pon, O_Item_Dropable, P_S_Aqui);
            iff.InitIFParseSyntaxS(O_Drop, V_S_Deja, V_S_Caer, O_Item_Dropable);
            iff.InitIFParseSyntaxS(O_Drop, V_S_Deja, V_S_Caer, O_Item_Dropable, P_S_Aqui);
            iff.InitIFParseSyntaxS(O_Drop, V_S_Suelta, O_Item_Dropable);
            iff.InitIFParseSyntaxS(O_Drop, V_S_Suelta, O_Item_Dropable, P_S_Aqui);

            iff.InitIFParseSyntaxS(O_Drop, V_S_Dejar, O_Item_Dropable);
            iff.InitIFParseSyntaxS(O_Drop, V_S_Poner, O_Item_Dropable);
            iff.InitIFParseSyntaxS(O_Drop, V_S_Dejar, O_Item_Dropable, P_S_Aqui);
            iff.InitIFParseSyntaxS(O_Drop, V_S_Poner, O_Item_Dropable, P_S_Aqui);
            iff.InitIFParseSyntaxS(O_Drop, V_S_Dejar, V_S_Caer, O_Item_Dropable);
            iff.InitIFParseSyntaxS(O_Drop, V_S_Dejar, V_S_Caer, O_Item_Dropable, P_S_Aqui);
            iff.InitIFParseSyntaxS(O_Drop, V_S_Soltar, O_Item_Dropable);
            iff.InitIFParseSyntaxS(O_Drop, V_S_Soltar, O_Item_Dropable, P_S_Aqui);

            iff.InitIFParseSyntaxSCase(O_Drop, "AA", V_S_Deja, O_Item_Dropable, P_S_De, O_Global_Item_Inv);
            iff.InitIFParseSyntaxSCase(O_Drop, "AA", V_S_Deja, O_Item_Dropable, P_S_En, O_Global_Item_Inv);
            iff.InitIFParseSyntaxSCase(O_Drop, "AA", V_S_Suelta, O_Item_Dropable, P_S_De, O_Global_Item_Inv);
            iff.InitIFParseSyntaxSCase(O_Drop, "AA", V_S_Suelta, O_Item_Dropable, P_S_En, O_Global_Item_Inv);
            iff.InitIFParseSyntaxSCase(O_Drop, "AA", V_S_Dejar, O_Item_Dropable, P_S_De, O_Global_Item_Inv);
            iff.InitIFParseSyntaxSCase(O_Drop, "AA", V_S_Dejar, O_Item_Dropable, P_S_En, O_Global_Item_Inv);
            iff.InitIFParseSyntaxSCase(O_Drop, "AA", V_S_Soltar, O_Item_Dropable, P_S_De, O_Global_Item_Inv);
            iff.InitIFParseSyntaxSCase(O_Drop, "AA", V_S_Soltar, O_Item_Dropable, P_S_En, O_Global_Item_Inv);


            iff.InitIFParseSyntaxS(O_Help, V_S_Pista );
            iff.InitIFParseSyntaxS(O_Help, V_S_Pistas );
            iff.InitIFParseSyntaxS(O_Help, V_S_Ayuda );

            iff.InitIFParseSyntaxS(O_Drop_MC, V_S_Deja);
            iff.InitIFParseSyntaxS(O_Drop_MC, V_S_Pon);
            iff.InitIFParseSyntaxS(O_Drop_MC, V_S_Suelta);
            iff.InitIFParseSyntaxS(O_Drop_MC, V_S_Deja, P_S_Aqui );
            iff.InitIFParseSyntaxS(O_Drop_MC, V_S_Pon, P_S_Aqui);
            iff.InitIFParseSyntaxS(O_Drop_MC, V_S_Suelta, P_S_Aqui);
            iff.InitIFParseSyntaxS(O_Drop_MC, V_S_Dejar);
            iff.InitIFParseSyntaxS(O_Drop_MC, V_S_Poner);
            iff.InitIFParseSyntaxS(O_Drop_MC, V_S_Soltar);
            iff.InitIFParseSyntaxS(O_Drop_MC, V_S_Dejar, P_S_Aqui);
            iff.InitIFParseSyntaxS(O_Drop_MC, V_S_Poner, P_S_Aqui);
            iff.InitIFParseSyntaxS(O_Drop_MC, V_S_Soltar, P_S_Aqui);

            iff.InitIFParseSyntaxS(O_Examine, V_S_Examina, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Examine, V_S_Exam, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Examine, V_S_Mira, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Examine, V_S_Mira, P_S_En, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Examine, V_S_Observa, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Examine, V_S_L, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Examine, V_S_X, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Examine, V_S_Examinar, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Examine, V_S_Mirar, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Examine, V_S_Mirar, P_S_En, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Examine, V_S_Observar, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Examine_Item_Ground, "AD", V_S_Examina, O_Item_Ground, P_S_En, O_Global_Item_Ground);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Ground, "AD", V_S_Exam, O_Item_Ground, P_S_En, O_Global_Item_Ground);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Ground, "AD", V_S_Observa, O_Item_Ground, P_S_En, O_Global_Item_Ground);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Ground, "AD", V_S_L, O_Item_Takeable, P_S_En, O_Global_Item_Ground);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Ground, "AD", V_S_X, O_Item_Takeable, P_S_En, O_Global_Item_Ground);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Ground, "AD", V_S_Mira, O_Item_Ground, P_S_En, O_Global_Item_Ground);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Inv, "AD", V_S_Examina, O_Item_Dropable, P_S_De, O_Global_Item_Inv);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Inv, "AD", V_S_Examina, O_Item_Dropable, P_S_Del, O_Global_Item_Inv);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Inv, "AD", V_S_Exam, O_Item_Dropable, P_S_De, O_Global_Item_Inv);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Inv, "AD", V_S_Exam, O_Item_Dropable, P_S_Del, O_Global_Item_Inv);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Inv, "AD", V_S_Observa, O_Item_Dropable, P_S_De, O_Global_Item_Inv);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Inv, "AD", V_S_Observa, O_Item_Dropable, P_S_Del, O_Global_Item_Inv);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Inv, "AD", V_S_L, O_Item_Dropable, P_S_De, O_Global_Item_Inv);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Inv, "AD", V_S_L, O_Item_Dropable, P_S_Del, O_Global_Item_Inv);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Inv, "AD", V_S_X, O_Item_Dropable, P_S_De, O_Global_Item_Inv);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Inv, "AD", V_S_X, O_Item_Dropable, P_S_Del, O_Global_Item_Inv);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Inv, "AD", V_S_Mira, O_Item_Dropable, P_S_De, O_Global_Item_Inv);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Inv, "AD", V_S_Mira, O_Item_Dropable, P_S_Del, O_Global_Item_Inv);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Ground, "AD", V_S_Examinar, O_Item_Ground, P_S_En, O_Global_Item_Ground);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Ground, "AD", V_S_Observar, O_Item_Ground, P_S_En, O_Global_Item_Ground);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Ground, "AD", V_S_Mirar, O_Item_Ground, P_S_En, O_Global_Item_Ground);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Inv, "AD", V_S_Examinar, O_Item_Dropable, P_S_De, O_Global_Item_Inv);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Inv, "AD", V_S_Examinar, O_Item_Dropable, P_S_Del, O_Global_Item_Inv);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Inv, "AD", V_S_Observar, O_Item_Dropable, P_S_De, O_Global_Item_Inv);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Inv, "AD", V_S_Observar, O_Item_Dropable, P_S_Del, O_Global_Item_Inv);
            /*
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Inv, "AD", V_S_Mirar, O_Item_Dropable, P_S_De, O_Global_Item_Inv);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Inv, "AD", V_S_Mirar, O_Item_Dropable, P_S_Del, O_Global_Item_Inv);
            */

            iff.InitIFParseSyntaxSCase(O_Examine_Item_In, "AD", V_S_Examina, O_Item_In, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_In, "AD", V_S_Examina, O_Item_In, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_In, "AD", V_S_Exam, O_Item_In, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_In, "AD", V_S_Exam, O_Item_In, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_In, "AD", V_S_Observa, O_Item_In, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_In, "AD", V_S_Observa, O_Item_In, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_In, "AD", V_S_L, O_Item_In, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_In, "AD", V_S_L, O_Item_In, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_In, "AD", V_S_X, O_Item_In, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_In, "AD", V_S_X, O_Item_In, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_In, "AD", V_S_Mira, O_Item_In, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_In, "AD", V_S_Mirar, O_Item_In, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_In, "AD", V_S_Examinar, O_Item_In, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_In, "AD", V_S_Examinar, O_Item_In, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_In, "AD", V_S_Observar, O_Item_In, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_In, "AD", V_S_Observar, O_Item_In, P_S_Del, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Examine_Item_On, "AD", V_S_Examina, O_Item_On, P_S_Encima, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_On, "AD", V_S_Exam, O_Item_On, P_S_Encima, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_On, "AD", V_S_Observa, O_Item_On, P_S_Encima, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_On, "AD", V_S_L, O_Item_On, P_S_Encima, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_On, "AD", V_S_X, O_Item_On, P_S_Encima, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_On, "AD", V_S_Mira, O_Item_On, P_S_Encima, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_On, "AD", V_S_Examina, O_Item_On, P_S_Sobre, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_On, "AD", V_S_Exam, O_Item_On, P_S_Sobre, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_On, "AD", V_S_Observa, O_Item_On, P_S_Sobre, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_On, "AD", V_S_L, O_Item_On, P_S_Sobre, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_On, "AD", V_S_X, O_Item_On, P_S_Sobre, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_On, "AD", V_S_Mira, O_Item_On, P_S_Sobre, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_On, "AD", V_S_Examinar, O_Item_On, P_S_Encima, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_On, "AD", V_S_Observar, O_Item_On, P_S_Encima, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_On, "AD", V_S_Mirar, O_Item_On, P_S_Encima, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_On, "AD", V_S_Examinar, O_Item_On, P_S_Sobre, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_On, "AD", V_S_Observar, O_Item_On, P_S_Sobre, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_On, "AD", V_S_Mirar, O_Item_On, P_S_Sobre, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Examina, O_Item_On, P_S_En, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Exam, O_Item_On, P_S_En, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Observa, O_Item_On, P_S_En, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_L, O_Item_On, P_S_En, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_X, O_Item_On, P_S_En, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Mira, O_Item_At, P_S_En, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Examinar, O_Item_On, P_S_En, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Observar, O_Item_On, P_S_En, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Mirar, O_Item_At, P_S_En, P_S_A, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Examina, O_Item_At, P_S_Pegado, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Exam, O_Item_At, P_S_Pegado, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Observa, O_Item_At, P_S_Pegado, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_L, O_Item_At, P_S_Pegado, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_X, O_Item_At, P_S_Pegado, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Mira, O_Item_At, P_S_Pegado, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Examinar, O_Item_At, P_S_Pegado, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Observar, O_Item_At, P_S_Pegado, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Mirar, O_Item_At, P_S_Pegado, P_S_A, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Examina, O_Item_At, P_S_Pegada, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Exam, O_Item_At, P_S_Pegada, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Observa, O_Item_At, P_S_Pegada, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_L, O_Item_At, P_S_Pegada, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_X, O_Item_At, P_S_Pegada, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Mira, O_Item_At, P_S_Pegada, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Examinar, O_Item_At, P_S_Pegada, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Observar, O_Item_At, P_S_Pegada, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Mirar, O_Item_At, P_S_Pegada, P_S_A, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Examina, O_Item_At, P_S_Pegados, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Exam, O_Item_At, P_S_Pegados, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Observa, O_Item_At, P_S_Pegados, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_L, O_Item_At, P_S_Pegados, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_X, O_Item_At, P_S_Pegados, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Mira, O_Item_At, P_S_Pegados, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Examinar, O_Item_At, P_S_Pegados, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Observar, O_Item_At, P_S_Pegados, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Mirar, O_Item_At, P_S_Pegados, P_S_A, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Examina, O_Item_At, P_S_Pegadas, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Exam, O_Item_At, P_S_Pegadas, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Observa, O_Item_At, P_S_Pegadas, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_L, O_Item_At, P_S_Pegadas, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_X, O_Item_At, P_S_Pegadas, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Mira, O_Item_At, P_S_Pegadas, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Examinar, O_Item_At, P_S_Pegadas, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Observar, O_Item_At, P_S_Pegadas, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Mirar, O_Item_At, P_S_Pegadas, P_S_A, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Examina, O_Item_At, P_S_Adherido, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Exam, O_Item_At, P_S_Adherido, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Observa, O_Item_At, P_S_Adherido, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_L, O_Item_At, P_S_Adherido, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_X, O_Item_At, P_S_Adherido, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Examinar, O_Item_At, P_S_Adherido, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Observar, O_Item_At, P_S_Adherido, P_S_A, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Examina, O_Item_At, P_S_Adherida, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Exam, O_Item_At, P_S_Adherida, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Observa, O_Item_At, P_S_Adherida, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_L, O_Item_At, P_S_Adherida, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_X, O_Item_At, P_S_Adherida, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Examinar, O_Item_At, P_S_Adherida, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Observar, O_Item_At, P_S_Adherida, P_S_A, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Examina, O_Item_At, P_S_Adheridos, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Exam, O_Item_At, P_S_Adheridos, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Observa, O_Item_At, P_S_Adheridos, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_L, O_Item_At, P_S_Adheridos, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_X, O_Item_At, P_S_Adheridos, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Examinar, O_Item_At, P_S_Adheridos, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Observar, O_Item_At, P_S_Adheridos, P_S_A, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Examina, O_Item_At, P_S_Adheridas, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Exam, O_Item_At, P_S_Adheridas, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Observa, O_Item_At, P_S_Adheridas, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_L, O_Item_At, P_S_Adheridas, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_X, O_Item_At, P_S_Adheridas, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Examinar, O_Item_At, P_S_Adheridas, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_At, "AD", V_S_Observar, O_Item_At, P_S_Adheridas, P_S_A, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Examine_Item_Under, "AD", V_S_Examina, O_Item_Under, P_S_Debajo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Under, "AD", V_S_Exam, O_Item_Under, P_S_Debajo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Under, "AD", V_S_Observa, O_Item_Under, P_S_Debajo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Under, "AD", V_S_L, O_Item_Under, P_S_Debajo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Under, "AD", V_S_X, O_Item_Under, P_S_Debajo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Under, "AD", V_S_Mira, O_Item_Under, P_S_Debajo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Under, "AD", V_S_Examinar, O_Item_Under, P_S_Debajo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Under, "AD", V_S_Observar, O_Item_Under, P_S_Debajo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Under, "AD", V_S_Mirar, O_Item_Under, P_S_Debajo, P_S_De, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Examine_Item_Under, "AD", V_S_Examina, O_Item_Under, P_S_Debajo, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Under, "AD", V_S_Exam, O_Item_Under, P_S_Debajo, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Under, "AD", V_S_Observa, O_Item_Under, P_S_Debajo, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Under, "AD", V_S_L, O_Item_Under, P_S_Debajo, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Under, "AD", V_S_X, O_Item_Under, P_S_Debajo, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Under, "AD", V_S_Mira, O_Item_Under, P_S_Debajo, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Under, "AD", V_S_Examinar, O_Item_Under, P_S_Debajo, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Under, "AD", V_S_Observar, O_Item_Under, P_S_Debajo, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Under, "AD", V_S_Mirar, O_Item_Under, P_S_Debajo, P_S_Del, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Examine_Item_Behind, "AD", V_S_Examina, O_Item_Behind, P_S_Detras, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Behind, "AD", V_S_Exam, O_Item_Behind, P_S_Detras, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Behind, "AD", V_S_Observa, O_Item_Behind, P_S_Detras, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Behind, "AD", V_S_L, O_Item_Behind, P_S_Detras, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Behind, "AD", V_S_X, O_Item_Behind, P_S_Detras, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Behind, "AD", V_S_Mira, O_Item_Behind, P_S_Detras, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Behind, "AD", V_S_Examinar, O_Item_Behind, P_S_Detras, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Behind, "AD", V_S_Observar, O_Item_Behind, P_S_Detras, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Behind, "AD", V_S_Mirar, O_Item_Behind, P_S_Detras, P_S_De, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Examine_Item_Behind, "AD", V_S_Examina, O_Item_Behind, P_S_Detras, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Behind, "AD", V_S_Exam, O_Item_Behind, P_S_Detras, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Behind, "AD", V_S_Observa, O_Item_Behind, P_S_Detras, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Behind, "AD", V_S_L, O_Item_Behind, P_S_Detras, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Behind, "AD", V_S_X, O_Item_Behind, P_S_Detras, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Behind, "AD", V_S_Mira, O_Item_Behind, P_S_Detras, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Behind, "AD", V_S_Examinar, O_Item_Behind, P_S_Detras, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Behind, "AD", V_S_Observar, O_Item_Behind, P_S_Detras, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Item_Behind, "AD", V_S_Mirar, O_Item_Behind, P_S_Detras, P_S_Del, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Examine_Under, "AD", V_S_Examina, P_S_Debajo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Under, "AD", V_S_Exam, P_S_Debajo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Under, "AD", V_S_Observa, P_S_Debajo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Under, "AD", V_S_L, P_S_Debajo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Under, "AD", V_S_X, P_S_Debajo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Under, "AD", V_S_Mira, P_S_Debajo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Under, "AD", V_S_Examinar, P_S_Debajo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Under, "AD", V_S_Observar, P_S_Debajo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Under, "AD", V_S_Mirar, P_S_Debajo, P_S_De, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Examine_Under, "AD", V_S_Examina, P_S_Debajo, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Under, "AD", V_S_Exam, P_S_Debajo, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Under, "AD", V_S_Observa, P_S_Debajo, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Under, "AD", V_S_L, P_S_Debajo, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Under, "AD", V_S_X, P_S_Debajo, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Under, "AD", V_S_Mira, P_S_Debajo, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Under, "AD", V_S_Examinar, P_S_Debajo, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Under, "AD", V_S_Observar, P_S_Debajo, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Under, "AD", V_S_Mirar, P_S_Debajo, P_S_Del, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Examine_In, "AD", V_S_Examina, P_S_Dentro, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_In, "AD", V_S_Exam, P_S_Dentro, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_In, "AD", V_S_Observa, P_S_Dentro, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_In, "AD", V_S_L, P_S_Dentro, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_In, "AD", V_S_X, P_S_Dentro, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_In, "AD", V_S_Mira, P_S_Dentro, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_In, "AD", V_S_Examinar, P_S_Dentro, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_In, "AD", V_S_Observar, P_S_Dentro, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_In, "AD", V_S_Mirar, P_S_Dentro, P_S_De, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Examine_In, "AD", V_S_Examina, P_S_Dentro, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_In, "AD", V_S_Exam, P_S_Dentro, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_In, "AD", V_S_Observa, P_S_Dentro, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_In, "AD", V_S_L, P_S_Dentro, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_In, "AD", V_S_X, P_S_Dentro, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_In, "AD", V_S_Mira, P_S_Dentro, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_In, "AD", V_S_Examinar, P_S_Dentro, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_In, "AD", V_S_Observar, P_S_Dentro, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_In, "AD", V_S_Mirar, P_S_Dentro, P_S_Del, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Examine_On, "AD", V_S_Examina, P_S_Encima, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_On, "AD", V_S_Exam, P_S_Encima, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_On, "AD", V_S_Observa, P_S_Encima, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_On, "AD", V_S_L, P_S_Encima, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_On, "AD", V_S_X, P_S_Encima, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_On, "AD", V_S_Mira, P_S_Encima, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_On, "AD", V_S_Examinar, P_S_Encima, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_On, "AD", V_S_Observar, P_S_Encima, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_On, "AD", V_S_Mirar, P_S_Encima, P_S_De, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Examine_On, "AD", V_S_Examina, P_S_Encima, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_On, "AD", V_S_Exam, P_S_Encima, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_On, "AD", V_S_Observa, P_S_Encima, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_On, "AD", V_S_L, P_S_Encima, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_On, "AD", V_S_X, P_S_Encima, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_On, "AD", V_S_Mirar, P_S_Encima, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_On, "AD", V_S_Examinar, P_S_Encima, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_On, "AD", V_S_Observar, P_S_Encima, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_On, "AD", V_S_Mirar, P_S_Encima, P_S_Del, O_Item_Here);


            iff.InitIFParseSyntaxSCase(O_Examine_At, "AD", V_S_Examina, P_S_Lo, P_S_Que, P_S_Colgo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_At, "AD", V_S_Exam, P_S_Lo, P_S_Que, P_S_Colgo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_At, "AD", V_S_Observa, P_S_Lo, P_S_Que, P_S_Colgo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_At, "AD", V_S_L, P_S_Lo, P_S_Que, P_S_Colgo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_At, "AD", V_S_X, P_S_Lo, P_S_Que, P_S_Colgo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_At, "AD", V_S_Mira, P_S_Lo, P_S_Que, P_S_Colgo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_At, "AD", V_S_Examinar, P_S_Lo, P_S_Que, P_S_Colgo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_At, "AD", V_S_Observar, P_S_Lo, P_S_Que, P_S_Colgo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_At, "AD", V_S_Mirar, P_S_Lo, P_S_Que, P_S_Colgo, P_S_De, O_Item_Here);


            iff.InitIFParseSyntaxSCase(O_Examine_At, "AD", V_S_Examina, P_S_Lo, P_S_Que, P_S_Colgo, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_At, "AD", V_S_Exam, P_S_Lo, P_S_Que, P_S_Colgo, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_At, "AD", V_S_Observa, P_S_Lo, P_S_Que, P_S_Colgo, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_At, "AD", V_S_L, P_S_Lo, P_S_Que, P_S_Colgo, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_At, "AD", V_S_X, P_S_Lo, P_S_Que, P_S_Colgo, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_At, "AD", V_S_Mira, P_S_Lo, P_S_Que, P_S_Colgo, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_At, "AD", V_S_Examinar, P_S_Lo, P_S_Que, P_S_Colgo, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_At, "AD", V_S_Observar, P_S_Lo, P_S_Que, P_S_Colgo, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_At, "AD", V_S_Mirar, P_S_Lo, P_S_Que, P_S_Colgo, P_S_Del, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Examine_Behind, "AD", V_S_Examina, P_S_Detras, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Behind, "AD", V_S_Exam, P_S_Detras, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Behind, "AD", V_S_Observa, P_S_Detras, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Behind, "AD", V_S_L, P_S_Detras, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Behind, "AD", V_S_X, P_S_Detras, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Behind, "AD", V_S_Mira, P_S_Detras, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Behind, "AD", V_S_Examinar, P_S_Detras, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Behind, "AD", V_S_Observar, P_S_Detras, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Behind, "AD", V_S_Mirar, P_S_Detras, P_S_De, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Examine_Behind, "AD", V_S_Examina, P_S_Detras, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Behind, "AD", V_S_Exam, P_S_Detras, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Behind, "AD", V_S_Observa, P_S_Detras, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Behind, "AD", V_S_L, P_S_Detras, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Behind, "AD", V_S_X, P_S_Detras, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Behind, "AD", V_S_Mira, P_S_Detras, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Behind, "AD", V_S_Examinar, P_S_Detras, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Behind, "AD", V_S_Observar, P_S_Detras, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Behind, "AD", V_S_Mirar, P_S_Detras, P_S_Del, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Examine_Through, "AD", V_S_Examina, P_S_Por, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Through, "AD", V_S_Observa, P_S_Por, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Through, "AD", V_S_Mira, P_S_Por, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Through, "AD", V_S_Exam, P_S_Por, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Through, "AD", V_S_X, P_S_Por, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Through, "AD", V_S_L, P_S_Por, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Examine_Through, "AD", V_S_Examinar, P_S_Por, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Through, "AD", V_S_Observar, P_S_Por, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Examine_Through, "AD", V_S_Mirar, P_S_Por, O_Item_Here);

            iff.InitIFParseSyntaxS(O_North, V_S_Norte);
            iff.InitIFParseSyntaxS(O_North, V_S_Ve, V_S_Norte);
            iff.InitIFParseSyntaxS(O_North, V_S_Ve, P_S_Al, V_S_Norte);
            iff.InitIFParseSyntaxS(O_North, V_S_Ve, P_S_A, V_S_Norte);
            iff.InitIFParseSyntaxS(O_North, V_S_Ir, V_S_Norte);
            iff.InitIFParseSyntaxS(O_North, V_S_Ir, P_S_Al, V_S_Norte);
            iff.InitIFParseSyntaxS(O_North, V_S_Ir, P_S_A, V_S_Norte);
            iff.InitIFParseSyntaxS(O_North, V_S_N);
            iff.InitIFParseSyntaxS(O_North, V_S_Ve, V_S_N);
            iff.InitIFParseSyntaxS(O_North, V_S_Ve, P_S_Al, V_S_N);
            iff.InitIFParseSyntaxS(O_North, V_S_Ve, P_S_A, V_S_N);
            iff.InitIFParseSyntaxS(O_North, V_S_Ir, V_S_N);
            iff.InitIFParseSyntaxS(O_North, V_S_Ir, P_S_Al, V_S_N);
            iff.InitIFParseSyntaxS(O_North, V_S_Ir, P_S_A, V_S_N);

            iff.InitIFParseSyntaxS(O_Northeast, V_S_Noreste);
            iff.InitIFParseSyntaxS(O_Northeast, V_S_Ve, V_S_Noreste);
            iff.InitIFParseSyntaxS(O_Northeast, V_S_Ve, P_S_Al, V_S_Noreste);
            iff.InitIFParseSyntaxS(O_Northeast, V_S_Ve, P_S_A, V_S_Noreste);
            iff.InitIFParseSyntaxS(O_Northeast, V_S_Ir, V_S_Noreste);
            iff.InitIFParseSyntaxS(O_Northeast, V_S_Ir, P_S_Al, V_S_Noreste);
            iff.InitIFParseSyntaxS(O_Northeast, V_S_Ir, P_S_A, V_S_Noreste);
            iff.InitIFParseSyntaxS(O_Northeast, V_S_NE);
            iff.InitIFParseSyntaxS(O_Northeast, V_S_Ve, V_S_NE);
            iff.InitIFParseSyntaxS(O_Northeast, V_S_Ve, P_S_Al, V_S_NE);
            iff.InitIFParseSyntaxS(O_Northeast, V_S_Ve, P_S_A, V_S_NE);
            iff.InitIFParseSyntaxS(O_Northeast, V_S_Ir, V_S_NE);
            iff.InitIFParseSyntaxS(O_Northeast, V_S_Ir, P_S_Al, V_S_NE);
            iff.InitIFParseSyntaxS(O_Northeast, V_S_Ir, P_S_A, V_S_NE);

            iff.InitIFParseSyntaxS(O_East, V_S_Este);
            iff.InitIFParseSyntaxS(O_East, V_S_Ve, V_S_Este);
            iff.InitIFParseSyntaxS(O_East, V_S_Ve, P_S_Al, V_S_Este);
            iff.InitIFParseSyntaxS(O_East, V_S_Ve, P_S_A, V_S_Este);
            iff.InitIFParseSyntaxS(O_East, V_S_Ir, V_S_Este);
            iff.InitIFParseSyntaxS(O_East, V_S_Ir, P_S_Al, V_S_Este);
            iff.InitIFParseSyntaxS(O_East, V_S_Ir, P_S_A, V_S_Este);
            iff.InitIFParseSyntaxS(O_East, V_S_E);
            iff.InitIFParseSyntaxS(O_East, V_S_Ve, V_S_E);
            iff.InitIFParseSyntaxS(O_East, V_S_Ve, P_S_Al, V_S_E);
            iff.InitIFParseSyntaxS(O_East, V_S_Ve, P_S_A, V_S_E);
            iff.InitIFParseSyntaxS(O_East, V_S_Ir, V_S_E);
            iff.InitIFParseSyntaxS(O_East, V_S_Ir, P_S_Al, V_S_E);
            iff.InitIFParseSyntaxS(O_East, V_S_Ir, P_S_A, V_S_E);


            iff.InitIFParseSyntaxS(O_Southeast, V_S_Sureste);
            iff.InitIFParseSyntaxS(O_Southeast, V_S_Ve, V_S_Sureste);
            iff.InitIFParseSyntaxS(O_Southeast, V_S_Ve, P_S_Al, V_S_Sureste);
            iff.InitIFParseSyntaxS(O_Southeast, V_S_Ve, P_S_A, V_S_Sureste);
            iff.InitIFParseSyntaxS(O_Southeast, V_S_Ir, V_S_Sureste);
            iff.InitIFParseSyntaxS(O_Southeast, V_S_Ir, P_S_Al, V_S_Sureste);
            iff.InitIFParseSyntaxS(O_Southeast, V_S_Ir, P_S_A, V_S_Sureste);
            iff.InitIFParseSyntaxS(O_Southeast, V_S_SE);
            iff.InitIFParseSyntaxS(O_Southeast, V_S_Ve, V_S_SE);
            iff.InitIFParseSyntaxS(O_Southeast, V_S_Ve, P_S_Al, V_S_SE);
            iff.InitIFParseSyntaxS(O_Southeast, V_S_Ve, P_S_A, V_S_SE);
            iff.InitIFParseSyntaxS(O_Southeast, V_S_Ir, V_S_SE);
            iff.InitIFParseSyntaxS(O_Southeast, V_S_Ir, P_S_Al, V_S_SE);
            iff.InitIFParseSyntaxS(O_Southeast, V_S_Ir, P_S_A, V_S_SE);

            iff.InitIFParseSyntaxS(O_South, V_S_Sur);
            iff.InitIFParseSyntaxS(O_South, V_S_Ve, V_S_Sur);
            iff.InitIFParseSyntaxS(O_South, V_S_Ve, P_S_Al, V_S_Sur);
            iff.InitIFParseSyntaxS(O_South, V_S_Ve, P_S_A, V_S_Sur);
            iff.InitIFParseSyntaxS(O_South, V_S_Ir, V_S_Sur);
            iff.InitIFParseSyntaxS(O_South, V_S_Ir, P_S_Al, V_S_Sur);
            iff.InitIFParseSyntaxS(O_South, V_S_Ir, P_S_A, V_S_Sur);
            iff.InitIFParseSyntaxS(O_South, V_S_S);
            iff.InitIFParseSyntaxS(O_South, V_S_Ve, V_S_S);
            iff.InitIFParseSyntaxS(O_South, V_S_Ve, P_S_Al, V_S_S);
            iff.InitIFParseSyntaxS(O_South, V_S_Ve, P_S_A, V_S_S);
            iff.InitIFParseSyntaxS(O_South, V_S_Ir, V_S_S);
            iff.InitIFParseSyntaxS(O_South, V_S_Ir, P_S_Al, V_S_S);
            iff.InitIFParseSyntaxS(O_South, V_S_Ir, P_S_A, V_S_S);

            iff.InitIFParseSyntaxS(O_Southwest, V_S_Suroeste);
            iff.InitIFParseSyntaxS(O_Southwest, V_S_Ve, V_S_Suroeste);
            iff.InitIFParseSyntaxS(O_Southwest, V_S_Ve, P_S_Al, V_S_Suroeste);
            iff.InitIFParseSyntaxS(O_Southwest, V_S_Ve, P_S_A, V_S_Suroeste);
            iff.InitIFParseSyntaxS(O_Southwest, V_S_Ir, V_S_Suroeste);
            iff.InitIFParseSyntaxS(O_Southwest, V_S_Ir, P_S_Al, V_S_Suroeste);
            iff.InitIFParseSyntaxS(O_Southwest, V_S_Ir, P_S_A, V_S_Suroeste);
            iff.InitIFParseSyntaxS(O_Southwest, V_S_SO);
            iff.InitIFParseSyntaxS(O_Southwest, V_S_Ve, V_S_SO);
            iff.InitIFParseSyntaxS(O_Southwest, V_S_Ve, P_S_Al, V_S_SO);
            iff.InitIFParseSyntaxS(O_Southwest, V_S_Ve, P_S_A, V_S_SO);
            iff.InitIFParseSyntaxS(O_Southwest, V_S_Ir, V_S_SO);
            iff.InitIFParseSyntaxS(O_Southwest, V_S_Ir, P_S_Al, V_S_SO);
            iff.InitIFParseSyntaxS(O_Southwest, V_S_Ir, P_S_A, V_S_SO);

            iff.InitIFParseSyntaxS(O_West, V_S_Oeste);
            iff.InitIFParseSyntaxS(O_West, V_S_Ve, V_S_Oeste);
            iff.InitIFParseSyntaxS(O_West, V_S_Ve, P_S_Al, V_S_Oeste);
            iff.InitIFParseSyntaxS(O_West, V_S_Ve, P_S_A, V_S_Oeste);
            iff.InitIFParseSyntaxS(O_West, V_S_Ir, V_S_Oeste);
            iff.InitIFParseSyntaxS(O_West, V_S_Ir, P_S_Al, V_S_Oeste);
            iff.InitIFParseSyntaxS(O_West, V_S_Ir, P_S_A, V_S_Oeste);
            iff.InitIFParseSyntaxS(O_West, V_S_O);
            iff.InitIFParseSyntaxS(O_West, V_S_Ve, V_S_O);
            iff.InitIFParseSyntaxS(O_West, V_S_Ve, P_S_Al, V_S_O);
            iff.InitIFParseSyntaxS(O_West, V_S_Ve, P_S_A, V_S_O);
            iff.InitIFParseSyntaxS(O_West, V_S_Ir, V_S_O);
            iff.InitIFParseSyntaxS(O_West, V_S_Ir, P_S_Al, V_S_O);
            iff.InitIFParseSyntaxS(O_West, V_S_Ir, P_S_A, V_S_O);

            iff.InitIFParseSyntaxS(O_Northwest, V_S_Noroeste);
            iff.InitIFParseSyntaxS(O_Northwest, V_S_Ve, V_S_Noroeste);
            iff.InitIFParseSyntaxS(O_Northwest, V_S_Ve, P_S_Al, V_S_Noroeste);
            iff.InitIFParseSyntaxS(O_Northwest, V_S_Ve, P_S_A, V_S_Noroeste);
            iff.InitIFParseSyntaxS(O_Northwest, V_S_Ir, V_S_Noroeste);
            iff.InitIFParseSyntaxS(O_Northwest, V_S_Ir, P_S_Al, V_S_Noroeste);
            iff.InitIFParseSyntaxS(O_Northwest, V_S_Ir, P_S_A, V_S_Noroeste);
            iff.InitIFParseSyntaxS(O_Northwest, V_S_NO);
            iff.InitIFParseSyntaxS(O_Northwest, V_S_Ve, V_S_NO);
            iff.InitIFParseSyntaxS(O_Northwest, V_S_Ve, P_S_Al, V_S_NO);
            iff.InitIFParseSyntaxS(O_Northwest, V_S_Ve, P_S_A, V_S_NO);
            iff.InitIFParseSyntaxS(O_Northwest, V_S_Ir, V_S_NO);
            iff.InitIFParseSyntaxS(O_Northwest, V_S_Ir, P_S_Al, V_S_NO);
            iff.InitIFParseSyntaxS(O_Northwest, V_S_Ir, P_S_A, V_S_NO);

            iff.InitIFParseSyntaxS(O_Up, V_S_Arriba);
            iff.InitIFParseSyntaxS(O_Up, V_S_Ve, V_S_Arriba);
            iff.InitIFParseSyntaxS(O_Up, V_S_Ir, V_S_Arriba );
            iff.InitIFParseSyntaxS(O_Up, V_S_Sube );
            iff.InitIFParseSyntaxS(O_Up, V_S_Subir );
            iff.InitIFParseSyntaxS(O_Up, V_S_U);
            iff.InitIFParseSyntaxS(O_Up, V_S_Up);

            iff.InitIFParseSyntaxS(O_Down, VP_S_Abajo);
            iff.InitIFParseSyntaxS(O_Down, V_S_Ve, VP_S_Abajo);
            iff.InitIFParseSyntaxS(O_Down, V_S_Ir, VP_S_Abajo);
            iff.InitIFParseSyntaxS(O_Down, VA_S_baja);
            iff.InitIFParseSyntaxS(O_Down, V_S_Bajar );
            iff.InitIFParseSyntaxS(O_Down, V_S_D);
            iff.InitIFParseSyntaxS(O_Down, V_S_Down);

            iff.InitIFParseSyntaxS(O_Open, V_S_Abre, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Open, V_S_Abrir, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Open_With, V_S_Abre, O_Item_Here, P_S_Con, O_Item_OpenTool);
            iff.InitIFParseSyntaxS(O_Open_With, V_S_Abrir, O_Item_Here, P_S_Con, O_Item_OpenTool);

            iff.InitIFParseSyntaxS(O_Close, V_S_Cierra, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Close, V_S_Cerrar, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Close, VN_S_Tapa, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Close, V_S_Tapar, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Plant_In, "AA", VN_S_Planta, O_Item_Plantable, P_S_En, O_Item_Plantcontainer);
            iff.InitIFParseSyntaxSCase(O_Plant_In, "AA", V_S_Plantar, O_Item_Plantable, P_S_En, O_Item_Plantcontainer);

            iff.InitIFParseSyntaxS(O_Loc, V_S_Mirar);
            iff.InitIFParseSyntaxS(O_Loc, V_S_Mira);
            iff.InitIFParseSyntaxS(O_Loc, V_S_Mirar, VP_S_Alrededor);
            iff.InitIFParseSyntaxS(O_Loc, V_S_Mira, VP_S_Alrededor);
            iff.InitIFParseSyntaxS(O_Loc, V_S_Examina);
            iff.InitIFParseSyntaxS(O_Loc, V_S_Examinar);
            iff.InitIFParseSyntaxS(O_Loc, V_S_Observar);
            iff.InitIFParseSyntaxS(O_Loc, V_S_Observa);
            iff.InitIFParseSyntaxS(O_Loc, V_S_L);
            iff.InitIFParseSyntaxS(O_Loc, V_S_X);
            iff.InitIFParseSyntaxS(O_Loc, V_S_Loc);
            iff.InitIFParseSyntaxS(O_Loc, V_S_M);
            iff.InitIFParseSyntaxS(O_Loc, VN_S_Mi);
            iff.InitIFParseSyntaxS(O_Loc, V_S_V);
            iff.InitIFParseSyntaxS(O_Loc, VN_S_Lugar);

            iff.InitIFParseSyntaxS(O_Inv, V_S_Inv);
            iff.InitIFParseSyntaxS(O_Inv, V_S_Inventario);
            iff.InitIFParseSyntaxS(O_Inv, V_S_I);
            iff.InitIFParseSyntaxS(O_Inv, P_S_Que, V_S_Llevo);
            iff.InitIFParseSyntaxS(O_Inv, P_S_Que, V_S_Tengo);
            iff.InitIFParseSyntaxS(O_Inv, P_S_Que, V_S_Tuvo);

            iff.InitIFParseSyntaxS(O_Options, V_S_Opciones);
            iff.InitIFParseSyntaxS(O_Options, V_S_Opcion);
            iff.InitIFParseSyntaxS(O_Options, V_S_Configuracion);
            iff.InitIFParseSyntaxS(O_Options, V_S_Ajustes);
            iff.InitIFParseSyntaxS(O_Options, V_S_Preferencias);

            iff.InitIFParseSyntaxS(O_Info, V_S_Informacion);
            iff.InitIFParseSyntaxS(O_Info, V_S_Info);
            iff.InitIFParseSyntaxS(O_Info, V_S_Acerca, P_S_De);
            iff.InitIFParseSyntaxS(O_Info, V_S_Acerca, P_S_Del, N_S_Juego);

            iff.InitIFParseSyntaxS(O_Score, V_S_Puntuacion);
            iff.InitIFParseSyntaxS(O_Score, V_S_Puntos);
            iff.InitIFParseSyntaxS(O_Score, V_S_Puntuacion, A_S_actual);
            iff.InitIFParseSyntaxS(O_Score, V_S_Puntos, A_S_actual);

            iff.InitIFParseSyntaxS(O_Wait, V_S_Espera);
            iff.InitIFParseSyntaxS(O_Wait, V_S_Esperar);
            iff.InitIFParseSyntaxS(O_Wait, V_S_Z);

            iff.InitIFParseSyntaxS(O_Go, V_S_Ve);
            iff.InitIFParseSyntaxS(O_Go, V_S_Ir);

            iff.InitIFParseSyntaxS(O_Go_To, V_S_Ve, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Go_To, V_S_Ve, P_S_Al, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Go_To, V_S_Ve, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Go_To, V_S_Ir, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Go_To, V_S_Ir, P_S_Al, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Go_To, V_S_Ir, O_Item_Here);

            iff.InitIFParseSyntaxS(O_Go_Through, V_S_Ve, P_S_Por, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Go_Through, V_S_Ir, P_S_Por, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Go_Through, V_S_Pasa, P_S_Por, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Go_Through, V_S_Pasar, P_S_Por, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Go_Through, V_S_Atravesa, P_S_Por, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Go_Through, V_S_Atravesar, P_S_Por, O_Item_Here);

            iff.InitIFParseSyntaxS(O_Go_Behind, V_S_Ve, P_S_Detras, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Go_Behind, V_S_Ir, P_S_Detras, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Go_Behind, V_S_Pasa, P_S_Detras, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Go_Behind, V_S_Pasar, P_S_Detras, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Go_Behind, V_S_Atravesa, P_S_Detras, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Go_Behind, V_S_Atravesar, P_S_Detras, O_Item_Here);

            iff.InitIFParseSyntaxS(O_Follow, V_S_Sigue, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Follow, V_S_Seguir, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Follow, V_S_Sigue, P_S_Al, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Follow, V_S_Seguir, P_S_Al, O_Item_Here);

            iff.InitIFParseSyntaxS(O_Take_With, V_S_Coge, O_Item_Takeable, P_S_Con, O_Item_TakeTool);
            iff.InitIFParseSyntaxS(O_Take_With, V_S_Toma, O_Item_Takeable, P_S_Con, O_Item_TakeTool);
            iff.InitIFParseSyntaxS(O_Take_With, V_S_Agarra, O_Item_Takeable, P_S_Con, O_Item_TakeTool);
            iff.InitIFParseSyntaxS(O_Take_With, V_S_Recoge, O_Item_Takeable, P_S_Con, O_Item_TakeTool);
            iff.InitIFParseSyntaxS(O_Take_With, V_S_Tomar, O_Item_Takeable, P_S_Con, O_Item_TakeTool);
            iff.InitIFParseSyntaxS(O_Take_With, V_S_Agarrar, O_Item_Takeable, P_S_Con, O_Item_TakeTool);
            iff.InitIFParseSyntaxS(O_Take_With, V_S_Recoger, O_Item_Takeable, P_S_Con, O_Item_TakeTool);
            iff.InitIFParseSyntaxS(O_Take_With, V_S_Coger, O_Item_Takeable, P_S_Con, O_Item_TakeTool);

            iff.InitIFParseSyntaxS(O_Pull_With, V_S_Tira, P_S_De, O_Item_Here, P_S_Con, O_Item_PullTool);
            // iff.InitIFParseSyntaxS(O_Pull_With, V_S_Tira, O_Item_Here, P_S_Con, O_Item_PullTool);
            iff.InitIFParseSyntaxS(O_Pull_With, V_S_Tirar, P_S_De, O_Item_Here, P_S_Con, O_Item_PullTool);
            // iff.InitIFParseSyntaxS(O_Pull_With, V_S_Tirar, O_Item_Here, P_S_Con, O_Item_PullTool);
            iff.InitIFParseSyntaxS(O_Pull_With, V_S_Arrastra, P_S_De, O_Item_Here, P_S_Con, O_Item_PullTool);
            iff.InitIFParseSyntaxS(O_Pull_With, V_S_Arrastrar, P_S_De, O_Item_Here, P_S_Con, O_Item_PullTool);

            // iff.InitIFParseSyntaxS(O_Pull, V_S_Tira, O_Item_Pullable);
            // iff.InitIFParseSyntaxS(O_Pull, V_S_Tirar, O_Item_Pullable);
            iff.InitIFParseSyntaxS(O_Pull, V_S_Tira, P_S_De, O_Item_Pullable);
            iff.InitIFParseSyntaxS(O_Pull, V_S_Tirar, P_S_De, O_Item_Pullable);
            iff.InitIFParseSyntaxS(O_Pull, V_S_Tira, P_S_De, O_Item_Pullable, P_S_Hacia, VP_S_Abajo);
            iff.InitIFParseSyntaxS(O_Pull, V_S_Tirar, P_S_De, O_Item_Pullable, P_S_Hacia, VP_S_Abajo);
            iff.InitIFParseSyntaxS(O_Pull, V_S_Arrastra, P_S_De, O_Item_Pullable);
            iff.InitIFParseSyntaxS(O_Pull, V_S_Arrastrar, P_S_De, O_Item_Pullable);
            iff.InitIFParseSyntaxS(O_Pull, V_S_Arrastra, P_S_De, O_Item_Pullable, P_S_Hacia, VP_S_Abajo);
            iff.InitIFParseSyntaxS(O_Pull, V_S_Arrastra, P_S_De, O_Item_Pullable, P_S_Hacia, VP_S_Abajo);

            iff.InitIFParseSyntaxS(O_Lift, V_S_Levanta, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Lift, V_S_Levantar, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Lift_With, V_S_Levanta, O_Item_Here, P_S_Con, O_Item_LiftTool);
            iff.InitIFParseSyntaxS(O_Lift_With, V_S_Levantar, O_Item_Here, P_S_Con, O_Item_LiftTool);

            /*
            iff.InitIFParseSyntaxS(O_Pry, V_S_Fuerza, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Pry, V_S_Forzar, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Pry_With, V_S_Fuerza, O_Item_Here, P_S_Con, O_Item_LiftTool);
            iff.InitIFParseSyntaxS(O_Pry_With, V_S_Forzar, O_Item_Here, P_S_Con, O_Item_LiftTool);
            */
            iff.InitIFParseSyntaxS(O_Move, V_S_Mueve, O_Item_Moveable);
            iff.InitIFParseSyntaxS(O_Move, V_S_Mover, O_Item_Moveable);
            iff.InitIFParseSyntaxS(O_Move_With, V_S_Mueve, O_Item_Here, P_S_Con, O_Item_MoveTool);
            iff.InitIFParseSyntaxS(O_Move_With, V_S_Mover, O_Item_Here, P_S_Con, O_Item_MoveTool);

            iff.InitIFParseSyntaxS(O_Hold_Out, V_S_Tender, O_Item_Here, P_S_A, O_Item_HoldoutTarget);
            iff.InitIFParseSyntaxS(O_Hold_Out, V_S_Tiende, O_Item_Here, P_S_A, O_Item_HoldoutTarget);
            iff.InitIFParseSyntaxS(O_Hold_Out, V_S_Tender, O_Item_Here, P_S_Al, O_Item_HoldoutTarget);
            iff.InitIFParseSyntaxS(O_Hold_Out, V_S_Tiende, O_Item_Here, P_S_Al, O_Item_HoldoutTarget);
            iff.InitIFParseSyntaxS(O_Hold_Out, V_S_Extender, O_Item_Here, P_S_Hacia, O_Item_HoldoutTarget);
            iff.InitIFParseSyntaxS(O_Hold_Out, V_S_Extiende, O_Item_Here, P_S_Hacia, O_Item_HoldoutTarget);
            iff.InitIFParseSyntaxS(O_Hold_Out, V_S_Extender, O_Item_Here, P_S_Hacia, O_Item_HoldoutTarget);
            iff.InitIFParseSyntaxS(O_Hold_Out, V_S_Extiende, O_Item_Here, P_S_Hacia, O_Item_HoldoutTarget);

            iff.InitIFParseSyntaxS(O_Swim, V_S_Nada, P_S_En, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Swim, V_S_Nada, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Swim, V_S_Nadar, P_S_En, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Swim, V_S_Nadar, O_Item_Here);

            iff.InitIFParseSyntaxS(O_Swim_Solo, V_S_Nada);
            iff.InitIFParseSyntaxS(O_Swim_Solo, V_S_Nadar);

            iff.InitIFParseSyntaxS(O_German, V_S_Deutsch);
            iff.InitIFParseSyntaxS(O_German, V_S_Aleman);
            iff.InitIFParseSyntaxS(O_German, V_S_German);

            iff.InitIFParseSyntaxS(O_English, V_S_Englisch);
            iff.InitIFParseSyntaxS(O_English, V_S_Ingles);
            iff.InitIFParseSyntaxS(O_English, V_S_English);

            iff.InitIFParseSyntaxS(O_Spanish, V_S_Spanisch);
            iff.InitIFParseSyntaxS(O_Spanish, V_S_Spanish);
            iff.InitIFParseSyntaxS(O_Spanish, V_S_Espanol);

            iff.InitIFParseSyntaxSCase(O_Put_In, "AD", V_S_Pon, O_Item_Dropable, P_S_En, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_In, "AD", V_S_Poner, O_Item_Dropable, P_S_En, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_In, "AD", V_S_Mete, O_Item_Dropable, P_S_En, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_In, "AD", V_S_Meter, O_Item_Dropable, P_S_En, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_In, "AD", V_S_Introduce, O_Item_Dropable, P_S_En, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_In, "AD", V_S_Introducir, O_Item_Dropable, P_S_En, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_In, "AD", V_S_Embute, O_Item_Dropable, P_S_En, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_In, "AD", V_S_Embutir, O_Item_Dropable, P_S_En, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_In, "AD", V_S_Coloca, O_Item_Dropable, P_S_En, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_In, "AD", V_S_Colocar, O_Item_Dropable, P_S_En, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Put_On, "AD", V_S_Pon, O_Item_Dropable, P_S_Sobre, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_On, "AD", V_S_Poner, O_Item_Dropable, P_S_Sobre, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_On, "AD", V_S_Mete, O_Item_Dropable, P_S_Sobre, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_On, "AD", V_S_Meter, O_Item_Dropable, P_S_Sobre, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_On, "AD", V_S_Introduce, O_Item_Dropable, P_S_Sobre, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_On, "AD", V_S_Introducir, O_Item_Dropable, P_S_Sobre, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_On, "AD", V_S_Embute, O_Item_Dropable, P_S_Sobre, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_On, "AD", V_S_Embutir, O_Item_Dropable, P_S_Sobre, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_On, "AD", V_S_Coloca, O_Item_Dropable, P_S_Sobre, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_On, "AD", V_S_Colocar, O_Item_Dropable, P_S_Sobre, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Put_At, "AD", V_S_Cuelga, O_Item_Dropable, P_S_En, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_At, "AD", V_S_Colgar, O_Item_Dropable, P_S_En, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_At, "AD", V_S_Coloca, O_Item_Dropable, P_S_En, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_At, "AD", V_S_Colocar, O_Item_Dropable, P_S_En, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Put_Behind, "AD", V_S_Pon, O_Item_Dropable, P_S_Detras, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Behind, "AD", V_S_Poner, O_Item_Dropable, P_S_Detras, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Behind, "AD", V_S_Mete, O_Item_Dropable, P_S_Detras, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Behind, "AD", V_S_Meter, O_Item_Dropable, P_S_Detras, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Behind, "AD", V_S_Introduce, O_Item_Dropable, P_S_Detras, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Behind, "AD", V_S_Introducir, O_Item_Dropable, P_S_Detras, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Behind, "AD", V_S_Embute, O_Item_Dropable, P_S_Detras, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Behind, "AD", V_S_Embutir, O_Item_Dropable, P_S_Detras, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Behind, "AD", V_S_Pon, O_Item_Dropable, P_S_Detras, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Behind, "AD", V_S_Poner, O_Item_Dropable, P_S_Detras, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Behind, "AD", V_S_Mete, O_Item_Dropable, P_S_Detras, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Behind, "AD", V_S_Meter, O_Item_Dropable, P_S_Detras, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Behind, "AD", V_S_Introduce, O_Item_Dropable, P_S_Detras, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Behind, "AD", V_S_Introducir, O_Item_Dropable, P_S_Detras, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Behind, "AD", V_S_Embute, O_Item_Dropable, P_S_Detras, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Behind, "AD", V_S_Embutir, O_Item_Dropable, P_S_Detras, P_S_De,    O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Behind, "AD", V_S_Coloca, O_Item_Dropable, P_S_Detras, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Behind, "AD", V_S_Colocar, O_Item_Dropable, P_S_Detras, P_S_De, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Put_Under, "AD", V_S_Pon, O_Item_Dropable, P_S_Debajo, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Under, "AD", V_S_Poner, O_Item_Dropable, P_S_Debajo, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Under, "AD", V_S_Mete, O_Item_Dropable, P_S_Debajo, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Under, "AD", V_S_Meter, O_Item_Dropable, P_S_Debajo, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Under, "AD", V_S_Introduce, O_Item_Dropable, P_S_Debajo, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Under, "AD", V_S_Introducir, O_Item_Dropable, P_S_Debajo, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Under, "AD", V_S_Embute, O_Item_Dropable, P_S_Debajo, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Under, "AD", V_S_Embutir, O_Item_Dropable, P_S_Debajo, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Under, "AD", V_S_Pon, O_Item_Dropable, P_S_Debajo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Under, "AD", V_S_Poner, O_Item_Dropable, P_S_Debajo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Under, "AD", V_S_Mete, O_Item_Dropable, P_S_Debajo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Under, "AD", V_S_Meter, O_Item_Dropable, P_S_Debajo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Under, "AD", V_S_Introduce, O_Item_Dropable, P_S_Debajo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Under, "AD", V_S_Introducir, O_Item_Dropable, P_S_Debajo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Under, "AD", V_S_Embute, O_Item_Dropable, P_S_Debajo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Under, "AD", V_S_Embutir, O_Item_Dropable, P_S_Debajo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Under, "AD", V_S_Coloca, O_Item_Dropable, P_S_Debajo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Under, "AD", V_S_Colocar, O_Item_Dropable, P_S_Debajo, P_S_De, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Put_Beside, "AD", V_S_Pon, O_Item_Dropable, P_S_A, P_S_Lado, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Beside, "AD", V_S_Poner, O_Item_Dropable, P_S_A, P_S_Lado, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Beside, "AD", V_S_Mete, O_Item_Dropable, P_S_A, P_S_Lado, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Beside, "AD", V_S_Meter, O_Item_Dropable, P_S_A, P_S_Lado, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Beside, "AD", V_S_Introduce, O_Item_Dropable, P_S_A, P_S_Lado, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Beside, "AD", V_S_Introducir, O_Item_Dropable, P_S_A, P_S_Lado, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Beside, "AD", V_S_Embute, O_Item_Dropable, P_S_A, P_S_Lado, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Beside, "AD", V_S_Embutir, O_Item_Dropable, P_S_A, P_S_Lado, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Beside, "AD", V_S_Pon, O_Item_Dropable, P_S_Junto, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Beside, "AD", V_S_Poner, O_Item_Dropable, P_S_Junto, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Beside, "AD", V_S_Mete, O_Item_Dropable, P_S_Junto, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Beside, "AD", V_S_Meter, O_Item_Dropable, P_S_Junto, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Beside, "AD", V_S_Introduce, O_Item_Dropable, P_S_Junto, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Beside, "AD", V_S_Introducir, O_Item_Dropable, P_S_Junto, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Beside, "AD", V_S_Embute, O_Item_Dropable, P_S_Junto, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Beside, "AD", V_S_Embutir, O_Item_Dropable, P_S_Junto, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Beside, "AD", V_S_Coloca, O_Item_Dropable, P_S_Junto, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Put_Beside, "AD", V_S_Colocar, O_Item_Dropable, P_S_Junto, P_S_A, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Put_Beside, "AD", V_S_Colocar, O_Item_Dropable, P_S_Junto, P_S_A, O_Item_Here);

            iff.InitIFParseSyntaxS(O_Test, V_S_Test);

            iff.InitIFParseSyntaxS(O_Press, V_S_Pulsa, O_Item_Pressable);
            iff.InitIFParseSyntaxS(O_Press, V_S_Pulsar, O_Item_Pressable);
            iff.InitIFParseSyntaxS(O_Press, V_S_Presiona, O_Item_Pressable);
            iff.InitIFParseSyntaxS(O_Press, V_S_Presionar, O_Item_Pressable);
            iff.InitIFParseSyntaxS(O_Press, V_S_Apreta, O_Item_Pressable);
            iff.InitIFParseSyntaxS(O_Press, V_S_Apretar, O_Item_Pressable);
            iff.InitIFParseSyntaxS(O_Press, V_S_Pulsa, P_S_Contra, O_Item_Pressable);
            iff.InitIFParseSyntaxS(O_Press, V_S_Pulsar, P_S_Contra, O_Item_Pressable);
            iff.InitIFParseSyntaxS(O_Press, V_S_Presiona, P_S_Contra, O_Item_Pressable);
            iff.InitIFParseSyntaxS(O_Press, V_S_Presionar, P_S_Contra, O_Item_Pressable);
            iff.InitIFParseSyntaxS(O_Press, V_S_Apreta, P_S_Contra, O_Item_Pressable);
            iff.InitIFParseSyntaxS(O_Press, V_S_Apretar, P_S_Contra, O_Item_Pressable);

            iff.InitIFParseSyntaxS(O_Touch, V_S_Toca, O_Item_Touchable);
            iff.InitIFParseSyntaxS(O_Touch, V_S_Tocar, O_Item_Touchable);
            iff.InitIFParseSyntaxS(O_Touch_With, V_S_Toca, O_Item_Touchable, P_S_Con, O_Item_TouchTool);
            iff.InitIFParseSyntaxS(O_Touch_With, V_S_Tocar, O_Item_Touchable, P_S_Con, O_Item_TouchTool);

            iff.InitIFParseSyntaxS(O_Push, V_S_Empuja, O_Item_Pushable);
            iff.InitIFParseSyntaxS(O_Push, V_S_Empujar, O_Item_Pushable);
            iff.InitIFParseSyntaxS(O_Push, V_S_Aparta, O_Item_Pushable);
            iff.InitIFParseSyntaxS(O_Push, V_S_Apartar, O_Item_Pushable);
            iff.InitIFParseSyntaxS(O_Push_Up, V_S_Empuja, O_Item_Pushable, P_S_Hacia, V_S_Arriba);
            iff.InitIFParseSyntaxS(O_Push_Up, V_S_Empujar, O_Item_Pushable, P_S_Hacia, V_S_Arriba);
            iff.InitIFParseSyntaxS(O_Push_To, V_S_Empuja, O_Item_Pushable, P_S_Hacia, O_Item_Pushtarget);
            iff.InitIFParseSyntaxS(O_Push_To, V_S_Empujar, O_Item_Pushable, P_S_Hacia, O_Item_Pushtarget);

            iff.InitIFParseSyntaxS(O_Push_With, V_S_Empuja, O_Item_Pushable, P_S_Con, O_Item_Pushtarget);
            iff.InitIFParseSyntaxS(O_Push_With, V_S_Empujar, O_Item_Pushable, P_S_Con, O_Item_Pushtarget);

            iff.InitIFParseSyntaxS(O_Push_Aside, V_S_Aparta, O_Item_Pushable, P_S_Con, O_Item_Pushtarget);
            iff.InitIFParseSyntaxS(O_Push_Aside, V_S_Apartar, O_Item_Pushable, P_S_Con, O_Item_Pushtarget);
            iff.InitIFParseSyntaxS(O_Push_Aside, V_S_Empuja, O_Item_Pushable, P_S_A, P_S_Lado, P_S_Con, O_Item_Pushtarget);
            iff.InitIFParseSyntaxS(O_Push_Aside, V_S_Empujar, O_Item_Pushable, P_S_A, P_S_Lado, P_S_Con, O_Item_Pushtarget);
            iff.InitIFParseSyntaxS(O_Push_Aside, V_S_Empuja, O_Item_Pushable, P_S_Con, O_Item_Pushtarget, P_S_A, Art_S_Un, P_S_Lado);
            iff.InitIFParseSyntaxS(O_Push_Aside, V_S_Empujar, O_Item_Pushable, P_S_Con, O_Item_Pushtarget, P_S_A, Art_S_Un, P_S_Lado);


            iff.InitIFParseSyntaxS(O_Read, V_S_Lee, O_Item_Readable);
            iff.InitIFParseSyntaxS(O_Read, V_S_Leer, O_Item_Readable);
            iff.InitIFParseSyntaxS(O_Read_With, V_S_Lee, O_Item_Readable, P_S_Con, O_Item_Readtool);
            iff.InitIFParseSyntaxS(O_Read_With, V_S_Leer, O_Item_Readable, P_S_Con, O_Item_Readtool);

            iff.InitIFParseSyntaxS(O_Pull_Out, V_S_Saca, O_Item_Pullable);
            iff.InitIFParseSyntaxS(O_Pull_Out, V_S_Sacar, O_Item_Pullable);
            iff.InitIFParseSyntaxS(O_Pull_Out_Of, V_S_Saca, O_Item_Pullable, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Pull_Out_Of, V_S_Sacar, O_Item_Pullable, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Pull_Out, V_S_Arranca, O_Item_Pullable);
            iff.InitIFParseSyntaxS(O_Pull_Out, V_S_Arrancar, O_Item_Pullable);
            iff.InitIFParseSyntaxS(O_Pull_Out_Of, V_S_Arranca, O_Item_Pullable, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Pull_Out_Of, V_S_Arrancar, O_Item_Pullable, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Pull_Out, V_S_Extrae, O_Item_Pullable);
            iff.InitIFParseSyntaxS(O_Pull_Out, V_S_Extraer, O_Item_Pullable);

            iff.InitIFParseSyntaxS(O_Dress, V_S_Ponerse, O_Item_Dressable);
            iff.InitIFParseSyntaxS(O_Dress, V_S_Ponerme, O_Item_Dressable);
            iff.InitIFParseSyntaxS(O_Dress, V_S_Ponte, O_Item_Dressable);

            iff.InitIFParseSyntaxS(O_Undress, V_S_Quitarse, O_Item_Dressed);
            iff.InitIFParseSyntaxS(O_Undress, V_S_Quitarme, O_Item_Dressed);
            iff.InitIFParseSyntaxS(O_Undress, V_S_Quitate, O_Item_Dressed);

            iff.InitIFParseSyntaxS(O_Disable, V_S_Desactiva, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Disable, V_S_Desactivar, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Pull_To, V_S_Empuja, O_Item_Pullable, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Pull_To, V_S_Empujar, O_Item_Pullable, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Seal_With, V_S_Sella, O_Item_Here, P_S_Con, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Seal_With, V_S_Sellar, O_Item_Here, P_S_Con, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Unwind, V_S_Desenrolla, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Unwind, V_S_Desenrollar, O_Item_Here);

            iff.InitIFParseSyntaxS(O_Item_MC, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Item_MC_Ground, "AD", O_Item_Takeable, P_S_Del, O_Global_Item_Ground);
            iff.InitIFParseSyntaxSCase(O_Item_MC_Ground, "AD", O_Item_Takeable, P_S_De, O_Global_Item_Ground);

            iff.InitIFParseSyntaxSCase(O_Item_MC_Inv, "AD", O_Item_Dropable, P_S_Del, O_Global_Item_Inv);
            iff.InitIFParseSyntaxSCase(O_Item_MC_Inv, "AD", O_Item_Dropable, P_S_De, O_Global_Item_Inv);

            iff.InitIFParseSyntaxSCase(O_Item_MC_Off, "AD", O_Item_On, P_S_Sobre, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Item_MC_Off, "AD", O_Item_On, P_S_Sobre, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Item_MC_Off, "AD", O_Item_On, P_S_Sobre, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Item_MC_Off, "AD", O_Item_On, P_S_Encima, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Item_MC_Off, "AD", O_Item_On, P_S_Encima, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Item_MC_Off, "AD", O_Item_On, P_S_Encima, P_S_Del, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Item_MC_From, "AD", O_Item_At, P_S_Pegada, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Item_MC_From, "AD", O_Item_At, P_S_Pegada, P_S_A, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Item_MC_Out, "AD", O_Item_In, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Item_MC_Out, "AD", O_Item_In, P_S_Del, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Item_MC_Behind, "AD", O_Item_Behind, P_S_Detras, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Item_MC_Behind, "AD", O_Item_Behind, P_S_Detras, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Item_MC_Behind, "AD", O_Item_Behind, P_S_Detras, P_S_Del, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Item_MC_Under, "AD", O_Item_Under, P_S_Debajo, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Item_MC_Under, "AD", O_Item_Under, P_S_Debajo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Item_MC_Under, "AD", O_Item_Under, P_S_Debajo, P_S_Del, O_Item_Here);

            iff.InitIFParseSyntaxS(O_Turn_To_Number, V_S_Gira, O_Item_Here, P_S_Hasta, O_Number);
            iff.InitIFParseSyntaxS(O_Turn_To_Number, V_S_Girar, O_Item_Here, P_S_Hasta, O_Number);

            iff.InitIFParseSyntaxSCase(O_Take_Ground, "AD", V_S_Toma, O_Item_Takeable, P_S_Del, O_Global_Item_Ground);
            iff.InitIFParseSyntaxSCase(O_Take_Ground, "AD", V_S_Toma, O_Item_Takeable, P_S_De, O_Global_Item_Ground);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Toma, O_Item_On, P_S_Sobre, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Toma, O_Item_On, P_S_Sobre, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Toma, O_Item_On, P_S_Sobre, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Toma, O_Item_On, P_S_Encima, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Toma, O_Item_On, P_S_Encima, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Toma, O_Item_On, P_S_Encima, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_From, "AD", V_S_Toma, O_Item_At, P_S_Pegada, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_From, "AD", V_S_Toma, O_Item_At, P_S_Pegada, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Out, "AD", V_S_Toma, O_Item_In, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Out, "AD", V_S_Toma, O_Item_In, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Behind, "AD", V_S_Toma, O_Item_Behind, P_S_Detras, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Behind, "AD", V_S_Toma, O_Item_Behind, P_S_Detras, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Behind, "AD", V_S_Toma, O_Item_Behind, P_S_Detras, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Under, "AD", V_S_Toma, O_Item_Under, P_S_Debajo, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Under, "AD", V_S_Toma, O_Item_Under, P_S_Debajo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Under, "AD", V_S_Toma, O_Item_Under, P_S_Debajo, P_S_Del, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Take_Ground, "AD", V_S_Tomar, O_Item_Takeable, P_S_Del, O_Global_Item_Ground);
            iff.InitIFParseSyntaxSCase(O_Take_Ground, "AD", V_S_Tomar, O_Item_Takeable, P_S_De, O_Global_Item_Ground);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Tomar, O_Item_On, P_S_Sobre, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Tomar, O_Item_On, P_S_Sobre, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Tomar, O_Item_On, P_S_Sobre, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Tomar, O_Item_On, P_S_Encima, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Tomar, O_Item_On, P_S_Encima, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Tomar, O_Item_On, P_S_Encima, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_From, "AD", V_S_Tomar, O_Item_At, P_S_Pegada, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_From, "AD", V_S_Tomar, O_Item_At, P_S_Pegada, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Out, "AD", V_S_Tomar, O_Item_In, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Out, "AD", V_S_Tomar, O_Item_In, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Behind, "AD", V_S_Tomar, O_Item_Behind, P_S_Detras, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Behind, "AD", V_S_Tomar, O_Item_Behind, P_S_Detras, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Behind, "AD", V_S_Tomar, O_Item_Behind, P_S_Detras, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Under, "AD", V_S_Tomar, O_Item_Under, P_S_Debajo, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Under, "AD", V_S_Tomar, O_Item_Under, P_S_Debajo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Under, "AD", V_S_Tomar, O_Item_Under, P_S_Debajo, P_S_Del, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Take_Ground, "AD", V_S_Agarra, O_Item_Takeable, P_S_Del, O_Global_Item_Ground);
            iff.InitIFParseSyntaxSCase(O_Take_Ground, "AD", V_S_Agarra, O_Item_Takeable, P_S_De, O_Global_Item_Ground);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Agarra, O_Item_On, P_S_Sobre, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Agarra, O_Item_On, P_S_Sobre, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Agarra, O_Item_On, P_S_Sobre, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Agarra, O_Item_On, P_S_Encima, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Agarra, O_Item_On, P_S_Encima, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Agarra, O_Item_On, P_S_Encima, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_From, "AD", V_S_Agarra, O_Item_At, P_S_Pegada, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_From, "AD", V_S_Agarra, O_Item_At, P_S_Pegada, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Out, "AD", V_S_Agarra, O_Item_In, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Out, "AD", V_S_Agarra, O_Item_In, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Behind, "AD", V_S_Agarra, O_Item_Behind, P_S_Detras, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Behind, "AD", V_S_Agarra, O_Item_Behind, P_S_Detras, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Behind, "AD", V_S_Agarra, O_Item_Behind, P_S_Detras, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Under, "AD", V_S_Agarra, O_Item_Under, P_S_Debajo, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Under, "AD", V_S_Agarra, O_Item_Under, P_S_Debajo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Under, "AD", V_S_Agarra, O_Item_Under, P_S_Debajo, P_S_Del, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Take_Ground, "AD", V_S_Agarrar, O_Item_Takeable, P_S_Del, O_Global_Item_Ground);
            iff.InitIFParseSyntaxSCase(O_Take_Ground, "AD", V_S_Agarrar, O_Item_Takeable, P_S_De, O_Global_Item_Ground);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Agarrar, O_Item_On, P_S_Sobre, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Agarrar, O_Item_On, P_S_Sobre, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Agarrar, O_Item_On, P_S_Sobre, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Agarrar, O_Item_On, P_S_Encima, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Agarrar, O_Item_On, P_S_Encima, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Agarrar, O_Item_On, P_S_Encima, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_From, "AD", V_S_Agarrar, O_Item_At, P_S_Pegada, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_From, "AD", V_S_Agarrar, O_Item_At, P_S_Pegada, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Out, "AD", V_S_Agarrar, O_Item_In, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Out, "AD", V_S_Agarrar, O_Item_In, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Behind, "AD", V_S_Agarrar, O_Item_Behind, P_S_Detras, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Behind, "AD", V_S_Agarrar, O_Item_Behind, P_S_Detras, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Behind, "AD", V_S_Agarrar, O_Item_Behind, P_S_Detras, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Under, "AD", V_S_Agarrar, O_Item_Under, P_S_Debajo, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Under, "AD", V_S_Agarrar, O_Item_Under, P_S_Debajo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Under, "AD", V_S_Agarrar, O_Item_Under, P_S_Debajo, P_S_Del, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Take_Ground, "AD", V_S_Recoge, O_Item_Takeable, P_S_Del, O_Global_Item_Ground);
            iff.InitIFParseSyntaxSCase(O_Take_Ground, "AD", V_S_Recoge, O_Item_Takeable, P_S_De, O_Global_Item_Ground);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Recoge, O_Item_On, P_S_Sobre, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Recoge, O_Item_On, P_S_Sobre, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Recoge, O_Item_On, P_S_Sobre, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Recoge, O_Item_On, P_S_Encima, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Recoge, O_Item_On, P_S_Encima, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Recoge, O_Item_On, P_S_Encima, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_From, "AD", V_S_Recoge, O_Item_At, P_S_Pegada, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_From, "AD", V_S_Recoge, O_Item_At, P_S_Pegada, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Out, "AD", V_S_Recoge, O_Item_In, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Out, "AD", V_S_Recoge, O_Item_In, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Behind, "AD", V_S_Recoge, O_Item_Behind, P_S_Detras, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Behind, "AD", V_S_Recoge, O_Item_Behind, P_S_Detras, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Behind, "AD", V_S_Recoge, O_Item_Behind, P_S_Detras, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Under, "AD", V_S_Recoge, O_Item_Under, P_S_Debajo, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Under, "AD", V_S_Recoge, O_Item_Under, P_S_Debajo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Under, "AD", V_S_Recoge, O_Item_Under, P_S_Debajo, P_S_Del, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Take_Ground, "AD", V_S_Recoger, O_Item_Takeable, P_S_Del, O_Global_Item_Ground);
            iff.InitIFParseSyntaxSCase(O_Take_Ground, "AD", V_S_Recoger, O_Item_Takeable, P_S_De, O_Global_Item_Ground);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Recoger, O_Item_On, P_S_Sobre, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Recoger, O_Item_On, P_S_Sobre, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Recoger, O_Item_On, P_S_Sobre, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Recoger, O_Item_On, P_S_Encima, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Recoger, O_Item_On, P_S_Encima, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Recoger, O_Item_On, P_S_Encima, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_From, "AD", V_S_Recoger, O_Item_At, P_S_Pegada, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_From, "AD", V_S_Recoger, O_Item_At, P_S_Pegada, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Out, "AD", V_S_Recoger, O_Item_In, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Out, "AD", V_S_Recoger, O_Item_In, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Behind, "AD", V_S_Recoger, O_Item_Behind, P_S_Detras, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Behind, "AD", V_S_Recoger, O_Item_Behind, P_S_Detras, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Behind, "AD", V_S_Recoger, O_Item_Behind, P_S_Detras, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Under, "AD", V_S_Recoger, O_Item_Under, P_S_Debajo, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Under, "AD", V_S_Recoger, O_Item_Under, P_S_Debajo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Under, "AD", V_S_Recoger, O_Item_Under, P_S_Debajo, P_S_Del, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Take_Ground, "AD", V_S_Coge, O_Item_Takeable, P_S_Del, O_Global_Item_Ground);
            iff.InitIFParseSyntaxSCase(O_Take_Ground, "AD", V_S_Coge, O_Item_Takeable, P_S_De, O_Global_Item_Ground);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Coge, O_Item_On, P_S_Sobre, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Coge, O_Item_On, P_S_Sobre, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Coge, O_Item_On, P_S_Sobre, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Coge, O_Item_On, P_S_Encima, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Coge, O_Item_On, P_S_Encima, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Coge, O_Item_On, P_S_Encima, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_From, "AD", V_S_Coge, O_Item_At, P_S_Pegada, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_From, "AD", V_S_Coge, O_Item_At, P_S_Pegada, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Out, "AD", V_S_Coge, O_Item_In, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Out, "AD", V_S_Coge, O_Item_In, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Behind, "AD", V_S_Coge, O_Item_Behind, P_S_Detras, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Behind, "AD", V_S_Coge, O_Item_Behind, P_S_Detras, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Behind, "AD", V_S_Coge, O_Item_Behind, P_S_Detras, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Under, "AD", V_S_Coge, O_Item_Under, P_S_Debajo, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Under, "AD", V_S_Coge, O_Item_Under, P_S_Debajo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Under, "AD", V_S_Coge, O_Item_Under, P_S_Debajo, P_S_Del, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Take_Ground, "AD", V_S_Coger, O_Item_Takeable, P_S_Del, O_Global_Item_Ground);
            iff.InitIFParseSyntaxSCase(O_Take_Ground, "AD", V_S_Coger, O_Item_Takeable, P_S_De, O_Global_Item_Ground);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Coger, O_Item_On, P_S_Sobre, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Coger, O_Item_On, P_S_Sobre, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Coger, O_Item_On, P_S_Sobre, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Coger, O_Item_On, P_S_Encima, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Coger, O_Item_On, P_S_Encima, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Off, "AD", V_S_Coger, O_Item_On, P_S_Encima, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_From, "AD", V_S_Coger, O_Item_At, P_S_Pegada, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_From, "AD", V_S_Coger, O_Item_At, P_S_Pegada, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Out, "AD", V_S_Coger, O_Item_In, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Out, "AD", V_S_Coger, O_Item_In, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Behind, "AD", V_S_Coger, O_Item_Behind, P_S_Detras, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Behind, "AD", V_S_Coger, O_Item_Behind, P_S_Detras, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Behind, "AD", V_S_Coger, O_Item_Behind, P_S_Detras, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Under, "AD", V_S_Coger, O_Item_Under, P_S_Debajo, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Under, "AD", V_S_Coger, O_Item_Under, P_S_Debajo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Take_Under, "AD", V_S_Coger, O_Item_Under, P_S_Debajo, P_S_Del, O_Item_Here);

            iff.InitIFParseSyntaxS(O_Eat, V_S_Come, O_Item_Eatable);
            iff.InitIFParseSyntaxS(O_Eat, V_S_Comer, O_Item_Eatable);

            iff.InitIFParseSyntaxS(O_Drink, V_S_Bebe, O_Item_Drinkable);
            iff.InitIFParseSyntaxS(O_Drink, V_S_Beber, O_Item_Drinkable);

            iff.InitIFParseSyntaxS(O_Unlock_With, V_S_Abre, O_Item_Lock, P_S_Con, O_Item_Key);
            iff.InitIFParseSyntaxS(O_Unlock_With, V_S_Abrir, O_Item_Lock, P_S_Con, O_Item_Key);
            iff.InitIFParseSyntaxS(O_Unlock_With, V_S_Desbloquea, O_Item_Lock, P_S_Con, O_Item_Key);
            iff.InitIFParseSyntaxS(O_Unlock_With, V_S_Desbloquear, O_Item_Lock, P_S_Con, O_Item_Key);

            iff.InitIFParseSyntaxS(O_Lock_With, V_S_Cierra, O_Item_Lock, P_S_Con, O_Item_Key);
            iff.InitIFParseSyntaxS(O_Lock_With, V_S_Cerrar, O_Item_Lock, P_S_Con, O_Item_Key);
            iff.InitIFParseSyntaxS(O_Lock_With, V_S_Bloquea, O_Item_Lock, P_S_Con, O_Item_Key);
            iff.InitIFParseSyntaxS(O_Lock_With, V_S_Bloquear, O_Item_Lock, P_S_Con, O_Item_Key);
            iff.InitIFParseSyntaxS(O_Lock_With2, P_S_Con, O_Item_Key, V_S_Cierra, O_Item_Lock);
            iff.InitIFParseSyntaxS(O_Lock_With2, P_S_Con, O_Item_Key, V_S_Cerrar, O_Item_Lock);

            iff.InitIFParseSyntaxS(O_Restart, V_S_Reinicia);
            iff.InitIFParseSyntaxS(O_Restart, V_S_Reiniciar);
            iff.InitIFParseSyntaxS(O_Restart_NoAsk, V_S_Reinicia, P_E_Instant);
            iff.InitIFParseSyntaxS(O_Restart_NoAsk, V_S_Reiniciar, P_E_Instant);
            iff.InitIFParseSyntaxS(O_Restart_NoAskGerman, V_S_Reinicia, V_S_German);
            iff.InitIFParseSyntaxS(O_Restart_NoAskGerman, V_S_Reiniciar, V_S_German);

            iff.InitIFParseSyntaxS(O_Restart_NoAskEnglish, V_S_Reinicia, V_S_English);
            iff.InitIFParseSyntaxS(O_Restart_NoAskEnglish, V_S_Reiniciar, V_S_English);

            iff.InitIFParseSyntaxS(O_Restart_NoAskSpanish, V_S_Reinicia, V_S_Spanish);
            iff.InitIFParseSyntaxS(O_Restart_NoAskSpanish, V_S_Reiniciar, V_S_Spanish);

            iff.InitIFParseSyntaxS(O_Save, V_S_Guarda);
            iff.InitIFParseSyntaxS(O_Save, V_S_Guardar);
            iff.InitIFParseSyntaxS(O_Save, V_S_Guarda, N_S_Partida);
            iff.InitIFParseSyntaxS(O_Save, V_S_Guardar, N_S_Partida);
            iff.InitIFParseSyntaxS(O_Save, V_S_Save);

            iff.InitIFParseSyntaxS(O_Load, VN_S_Carga);
            iff.InitIFParseSyntaxS(O_Load, V_S_Cargar);
            iff.InitIFParseSyntaxS(O_Load, VN_S_Carga, N_S_Partida);
            iff.InitIFParseSyntaxS(O_Load, V_S_Cargar, N_S_Partida);
            iff.InitIFParseSyntaxS(O_Load, V_S_Load);
            iff.InitIFParseSyntaxS(O_Manual, V_S_Manual);

            iff.InitIFParseSyntaxS(O_Climb, V_S_Sube, O_Item_Climbable);
            iff.InitIFParseSyntaxS(O_Climb, V_S_Subir, O_Item_Climbable);
            iff.InitIFParseSyntaxS(O_Climb, V_S_Sube, P_S_A, O_Item_Climbable);
            iff.InitIFParseSyntaxS(O_Climb, V_S_Subir, P_S_A, O_Item_Climbable);
            iff.InitIFParseSyntaxS(O_Climb, V_S_Sube, P_S_Al, O_Item_Climbable);
            iff.InitIFParseSyntaxS(O_Climb, V_S_Subir, P_S_Al, O_Item_Climbable);
            iff.InitIFParseSyntaxS(O_Climb, V_S_Trepa, O_Item_Climbupable);
            iff.InitIFParseSyntaxS(O_Climb, V_S_Trepar, O_Item_Climbupable);
            iff.InitIFParseSyntaxS(O_Climb, V_S_Trepa, P_S_Por, P_S_Encima, P_S_De, O_Item_Climbupable);
            iff.InitIFParseSyntaxS(O_Climb, V_S_Trepar, P_S_Por, P_S_Encima, P_S_De, O_Item_Climbupable);

            iff.InitIFParseSyntaxS(O_Climb_Up, V_S_Sube, P_S_Por, O_Item_Climbupable);
            iff.InitIFParseSyntaxS(O_Climb_Up, V_S_Subir, P_S_Por, O_Item_Climbupable);
            iff.InitIFParseSyntaxS(O_Climb_Up, V_S_Trepa, P_S_A, O_Item_Climbupable);
            iff.InitIFParseSyntaxS(O_Climb_Up, V_S_Trepar, P_S_A, O_Item_Climbupable);
            iff.InitIFParseSyntaxS(O_Climb_Up, V_S_Trepa, P_S_Al, O_Item_Climbupable);
            iff.InitIFParseSyntaxS(O_Climb_Up, V_S_Trepar, P_S_Al, O_Item_Climbupable);
            iff.InitIFParseSyntaxS(O_Climb_Through, V_S_Trepa, P_S_Por, O_Item_Climbupable);
            iff.InitIFParseSyntaxS(O_Climb_Through, V_S_Trepar, P_S_Por, O_Item_Climbupable);

            iff.InitIFParseSyntaxS(O_Climb_Down, VA_S_baja, P_S_De, O_Item_Climbdownable);
            iff.InitIFParseSyntaxS(O_Climb_Down, V_S_Bajar, P_S_De, O_Item_Climbdownable);
            iff.InitIFParseSyntaxS(O_Climb_Down, VA_S_baja, P_S_Del, O_Item_Climbdownable);
            iff.InitIFParseSyntaxS(O_Climb_Down, V_S_Bajar, P_S_Del, O_Item_Climbdownable);
            iff.InitIFParseSyntaxS(O_Climb_Down, VA_S_baja, P_S_Por, O_Item_Climbdownable);
            iff.InitIFParseSyntaxS(O_Climb_Down, V_S_Bajar, P_S_Por, O_Item_Climbdownable);
            iff.InitIFParseSyntaxS(O_Climb_Down, V_S_Desciende, P_S_De, O_Item_Climbdownable);
            iff.InitIFParseSyntaxS(O_Climb_Down, V_S_Descender, P_S_De, O_Item_Climbdownable);
            iff.InitIFParseSyntaxS(O_Climb_Down, V_S_Desciende, P_S_Del, O_Item_Climbdownable);
            iff.InitIFParseSyntaxS(O_Climb_Down, V_S_Descender, P_S_Del, O_Item_Climbdownable);
            iff.InitIFParseSyntaxS(O_Climb_Down, V_S_Desciende, P_S_Por, O_Item_Climbdownable);
            iff.InitIFParseSyntaxS(O_Climb_Down, V_S_Descender, P_S_Por, O_Item_Climbdownable);

            iff.InitIFParseSyntaxSCase(O_Climb_In, "AA", V_S_Metete, P_S_En, O_Item_Climbinable);
            iff.InitIFParseSyntaxSCase(O_Climb_In, "AA", V_S_Meterse, P_S_En, O_Item_Climbinable);
            iff.InitIFParseSyntaxSCase(O_Climb_In, "AA", V_S_Meterme, P_S_En, O_Item_Climbinable);
            iff.InitIFParseSyntaxSCase(O_Climb_In, "AA", V_S_Trepa, P_S_A, O_Item_Climbinable);
            iff.InitIFParseSyntaxSCase(O_Climb_In, "AA", V_S_Trepar, P_S_A, O_Item_Climbinable);
            iff.InitIFParseSyntaxSCase(O_Climb_In, "AA", V_S_Trepa, P_S_Al, O_Item_Climbinable);
            iff.InitIFParseSyntaxSCase(O_Climb_In, "AA", V_S_Trepar, P_S_Al, O_Item_Climbinable);
            iff.InitIFParseSyntaxSCase(O_Climb, "AA", V_S_Trepa, P_S_Por, O_Item_Climbinable);
            iff.InitIFParseSyntaxSCase(O_Climb, "AA", V_S_Trepar, P_S_Por, O_Item_Climbinable);

            iff.InitIFParseSyntaxSCase(O_Climb_On, "AA", V_S_Subete, P_S_A, O_Item_Climbonable);
            iff.InitIFParseSyntaxSCase(O_Climb_On, "AA", V_S_Subirse, P_S_A, O_Item_Climbonable);
            iff.InitIFParseSyntaxSCase(O_Climb_On, "AA", V_S_Subirme, P_S_A, O_Item_Climbonable);
            iff.InitIFParseSyntaxSCase(O_Climb_On, "AA", V_S_Subete, P_S_Al, O_Item_Climbonable);
            iff.InitIFParseSyntaxSCase(O_Climb_On, "AA", V_S_Subirse, P_S_Al, O_Item_Climbonable);
            iff.InitIFParseSyntaxSCase(O_Climb_On, "AA", V_S_Subirme, P_S_Al, O_Item_Climbonable);

            iff.InitIFParseSyntaxS(O_Climb_Through, V_S_Metete, P_S_Por, O_Item_Climbthroughable);
            iff.InitIFParseSyntaxS(O_Climb_Through, V_S_Meterse, P_S_Por, O_Item_Climbthroughable);
            iff.InitIFParseSyntaxS(O_Climb_Through, V_S_Meterme, P_S_Por, O_Item_Climbthroughable);

            iff.InitIFParseSyntaxS(O_Talk, V_S_Habla, P_S_Con, O_Item_Talkable);
            iff.InitIFParseSyntaxS(O_Talk, V_S_Hablar, P_S_Con, O_Item_Talkable);
            iff.InitIFParseSyntaxS(O_Talk, V_S_Habla, O_Item_Talkable);
            iff.InitIFParseSyntaxS(O_Talk, V_S_Hablar, O_Item_Talkable);
            iff.InitIFParseSyntaxS(O_Talk, V_S_Di, P_S_Con, O_Item_Talkable);
            iff.InitIFParseSyntaxS(O_Talk, V_S_Decir, P_S_Con, O_Item_Talkable);
            iff.InitIFParseSyntaxS(O_Talk, V_S_Di, O_Item_Talkable);
            iff.InitIFParseSyntaxS(O_Talk, V_S_Decir, O_Item_Talkable);

            iff.InitIFParseSyntaxS(O_Untie, V_S_Desata, O_Item_Untieable);
            iff.InitIFParseSyntaxS(O_Untie, V_S_Desatar, O_Item_Untieable);
            iff.InitIFParseSyntaxS(O_Untie, V_S_Desata, O_Item_Untieable, P_S_De, O_Item_TieTarget );
            iff.InitIFParseSyntaxS(O_Untie, V_S_Desatar, O_Item_Untieable, P_S_De, O_Item_TieTarget);

            iff.InitIFParseSyntaxS(O_Tie, V_S_Ata, O_Item_Tieable);
            iff.InitIFParseSyntaxS(O_Tie, V_S_Atar, O_Item_Tieable);
            iff.InitIFParseSyntaxS(O_Tie, V_S_Anuda, O_Item_Tieable);
            iff.InitIFParseSyntaxS(O_Tie, V_S_Anudar, O_Item_Tieable);

            iff.InitIFParseSyntaxS(O_Tie_With, V_S_Ata, O_Item_Tieable, P_S_Con, O_Item_TieTarget);
            iff.InitIFParseSyntaxS(O_Tie_With, V_S_Atar, O_Item_Tieable, P_S_Con, O_Item_TieTarget);
            iff.InitIFParseSyntaxS(O_Tie_With, V_S_Anuda, O_Item_Tieable, P_S_Con, O_Item_TieTarget);
            iff.InitIFParseSyntaxS(O_Tie_With, V_S_Anudar, O_Item_Tieable, P_S_Con, O_Item_TieTarget);
            iff.InitIFParseSyntaxS(O_Tie_With, V_S_Ata, O_Item_Tieable, P_S_A, O_Item_TieTarget);
            iff.InitIFParseSyntaxS(O_Tie_With, V_S_Atar, O_Item_Tieable, P_S_A, O_Item_TieTarget);
            iff.InitIFParseSyntaxS(O_Tie_With, V_S_Anuda, O_Item_Tieable, P_S_A, O_Item_TieTarget);
            iff.InitIFParseSyntaxS(O_Tie_With, V_S_Anudar, O_Item_Tieable, P_S_A, O_Item_TieTarget);

            iff.InitIFParseSyntaxS(O_Shoot_With_At, V_S_Dispara, O_Item_Shootable, P_S_A, O_Item_ShootTarget);
            iff.InitIFParseSyntaxS(O_Shoot_With_At, V_S_Disparar, O_Item_Shootable, P_S_A, O_Item_ShootTarget);
            iff.InitIFParseSyntaxS(O_Shoot_With_At, V_S_Dispara, O_Item_Shootable, P_S_Al, O_Item_ShootTarget);
            iff.InitIFParseSyntaxS(O_Shoot_With_At, V_S_Disparar, O_Item_Shootable, P_S_Al, O_Item_ShootTarget);

            iff.InitIFParseSyntaxS(O_Shoot_At, V_S_Dispara, P_S_A, O_Item_ShootTarget);
            iff.InitIFParseSyntaxS(O_Shoot_At, V_S_Disparar, P_S_A, O_Item_ShootTarget);
            iff.InitIFParseSyntaxS(O_Shoot_At, V_S_Dispara, P_S_Al, O_Item_ShootTarget);
            iff.InitIFParseSyntaxS(O_Shoot_At, V_S_Disparar, P_S_Al, O_Item_ShootTarget);

            iff.InitIFParseSyntaxS(O_Give_To, V_S_Da, O_Item_Here, P_S_A, O_Item_Talkable);
            iff.InitIFParseSyntaxS(O_Give_To, V_S_Da, O_Item_Here, P_S_Al, O_Item_Talkable);
            iff.InitIFParseSyntaxS(O_Give_To, V_S_Dar, O_Item_Here, P_S_A, O_Item_Talkable);
            iff.InitIFParseSyntaxS(O_Give_To, V_S_Dar, O_Item_Here, P_S_Al, O_Item_Talkable);

            iff.InitIFParseSyntaxS(O_Show_To, V_S_Ensenale, O_Item_Here, P_S_A, O_Item_Talkable);
            iff.InitIFParseSyntaxS(O_Show_To, V_S_Ensenale, O_Item_Here, P_S_Al, O_Item_Talkable);
            iff.InitIFParseSyntaxS(O_Show_To, V_S_Ensenar, O_Item_Here, P_S_A, O_Item_Talkable);
            iff.InitIFParseSyntaxS(O_Show_To, V_S_Ensenar, O_Item_Here, P_S_Al, O_Item_Talkable);
            iff.InitIFParseSyntaxS(O_Show_To, V_S_Mostra, O_Item_Here, P_S_A, O_Item_Talkable);
            iff.InitIFParseSyntaxS(O_Show_To, V_S_Mostrar, O_Item_Here, P_S_A, O_Item_Talkable);
            iff.InitIFParseSyntaxS(O_Show_To, V_S_Mostra, O_Item_Here, P_S_Al, O_Item_Talkable);
            iff.InitIFParseSyntaxS(O_Show_To, V_S_Mostrar, O_Item_Here, P_S_Al, O_Item_Talkable);

            iff.InitIFParseSyntaxS(O_Cut, V_S_Corta, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Cut, V_S_Cortar, O_Item_Here);

            iff.InitIFParseSyntaxS(O_Cut_With, V_S_Corta, O_Item_Cuttable, P_S_Con, O_Item_Cuttool);
            iff.InitIFParseSyntaxS(O_Cut_With, V_S_Cortar, O_Item_Cuttable, P_S_Con, O_Item_Cuttool);

            iff.InitIFParseSyntaxS(O_Drink_From, V_S_Bebe, P_S_De, O_Item_Drinkable);
            iff.InitIFParseSyntaxS(O_Drink_From, V_S_Bebe, P_S_Del, O_Item_Drinkable);
            iff.InitIFParseSyntaxS(O_Drink_From, V_S_Beber, P_S_De, O_Item_Drinkable);
            iff.InitIFParseSyntaxS(O_Drink_From, V_S_Beber, P_S_Del, O_Item_Drinkable);

            iff.InitIFParseSyntaxS(O_Exits, VN_S_Salidas);

            iff.InitIFParseSyntaxS(O_Smell, V_S_Huele, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Smell, V_S_Oler, O_Item_Here);

            iff.InitIFParseSyntaxS(O_Kiss, V_S_Besa, O_Item_Talkable);
            iff.InitIFParseSyntaxS(O_Kiss, V_S_Besar, O_Item_Talkable);
            iff.InitIFParseSyntaxS(O_Kiss, V_S_Besa, P_S_A, O_Item_Talkable);
            iff.InitIFParseSyntaxS(O_Kiss, V_S_Besar, P_S_A, O_Item_Talkable);
            iff.InitIFParseSyntaxS(O_Kiss, V_S_Besa, P_S_Al, O_Item_Talkable);
            iff.InitIFParseSyntaxS(O_Kiss, V_S_Besar, P_S_Al, O_Item_Talkable);

            /*
            iff.InitIFParseSyntaxS(O_Unlock, V_S_Abre, O_Item_Lock);
            iff.InitIFParseSyntaxS(O_Unlock, V_S_Abrir, O_Item_Lock);
            */
            iff.InitIFParseSyntaxS(O_Unlock, V_S_Desbloquea, O_Item_Lock);
            iff.InitIFParseSyntaxS(O_Unlock, V_S_Desbloquear, O_Item_Lock);

            // iff.InitIFParseSyntaxS(O_Lock, V_S_Cierra, O_Item_Lock);
            // iff.InitIFParseSyntaxS(O_Lock, V_S_Cerrar, O_Item_Lock);
            iff.InitIFParseSyntaxS(O_Lock, V_S_Bloquea, O_Item_Lock);
            iff.InitIFParseSyntaxS(O_Lock, V_S_Bloquear, O_Item_Lock);

            iff.InitIFParseSyntaxS(O_Attack, V_S_Ataca, O_Item_Talkable);
            iff.InitIFParseSyntaxS(O_Attack, V_S_Atacar, O_Item_Talkable);
            iff.InitIFParseSyntaxS(O_Attack_With, V_S_Ataca, O_Item_Talkable, P_S_Con, O_Item_Weapon);
            iff.InitIFParseSyntaxS(O_Attack_With, V_S_Atacar, O_Item_Talkable, P_S_Con, O_Item_Weapon);

            iff.InitIFParseSyntaxS(O_Attach_To, V_S_Une, O_Item_Attachable, P_S_A, O_Item_AttachTarget);
            iff.InitIFParseSyntaxS(O_Attach_To, V_S_Une, O_Item_Attachable, P_S_Al, O_Item_AttachTarget);
            iff.InitIFParseSyntaxS(O_Attach_To, V_S_Unir, O_Item_Attachable, P_S_A, O_Item_AttachTarget);
            iff.InitIFParseSyntaxS(O_Attach_To, V_S_Unir, O_Item_Attachable, P_S_Al, O_Item_AttachTarget);
            iff.InitIFParseSyntaxS(O_Attach_To, V_S_Sujeta, O_Item_Attachable, P_S_A, O_Item_AttachTarget);
            iff.InitIFParseSyntaxS(O_Attach_To, V_S_Sujeta, O_Item_Attachable, P_S_Al, O_Item_AttachTarget);
            iff.InitIFParseSyntaxS(O_Attach_To, V_S_Sujetar, O_Item_Attachable, P_S_A, O_Item_AttachTarget);
            iff.InitIFParseSyntaxS(O_Attach_To, V_S_Sujetar, O_Item_Attachable, P_S_Al, O_Item_AttachTarget);

            iff.InitIFParseSyntaxS(O_Attach_To_With, V_S_Une, O_Item_Attachable, P_S_A, O_Item_AttachTarget, P_S_Con, O_Item_AttachTool);
            iff.InitIFParseSyntaxS(O_Attach_To_With, V_S_Une, O_Item_Attachable, P_S_Al, O_Item_AttachTarget, P_S_Con, O_Item_AttachTool);
            iff.InitIFParseSyntaxS(O_Attach_To_With, V_S_Unir, O_Item_Attachable, P_S_A, O_Item_AttachTarget, P_S_Con, O_Item_AttachTool);
            iff.InitIFParseSyntaxS(O_Attach_To_With, V_S_Unir, O_Item_Attachable, P_S_Al, O_Item_AttachTarget, P_S_Con, O_Item_AttachTool);
            iff.InitIFParseSyntaxS(O_Attach_To_With, V_S_Sujeta, O_Item_Attachable, P_S_A, O_Item_AttachTarget, P_S_Con, O_Item_AttachTool);
            iff.InitIFParseSyntaxS(O_Attach_To_With, V_S_Sujeta, O_Item_Attachable, P_S_Al, O_Item_AttachTarget, P_S_Con, O_Item_AttachTool);
            iff.InitIFParseSyntaxS(O_Attach_To_With, V_S_Sujetar, O_Item_Attachable, P_S_A, O_Item_AttachTarget, P_S_Con, O_Item_AttachTool);
            iff.InitIFParseSyntaxS(O_Attach_To_With, V_S_Sujetar, O_Item_Attachable, P_S_Al, O_Item_AttachTarget, P_S_Con, O_Item_AttachTool);

            iff.InitIFParseSyntaxS(O_Attach_With_To, V_S_Une, O_Item_Attachable, P_S_Con, O_Item_AttachTool, P_S_A, O_Item_AttachTarget);
            iff.InitIFParseSyntaxS(O_Attach_With_To, V_S_Une, O_Item_Attachable, P_S_Con, O_Item_AttachTool, P_S_Al, O_Item_AttachTarget);
            iff.InitIFParseSyntaxS(O_Attach_With_To, V_S_Unir, O_Item_Attachable, P_S_Con, O_Item_AttachTool, P_S_A, O_Item_AttachTarget);
            iff.InitIFParseSyntaxS(O_Attach_With_To, V_S_Unir, O_Item_Attachable, P_S_Con, O_Item_AttachTool, P_S_Al, O_Item_AttachTarget);
            iff.InitIFParseSyntaxS(O_Attach_With_To, V_S_Sujeta, O_Item_Attachable, P_S_Con, O_Item_AttachTool, P_S_A, O_Item_AttachTarget);
            iff.InitIFParseSyntaxS(O_Attach_With_To, V_S_Sujeta, O_Item_Attachable, P_S_Con, O_Item_AttachTool, P_S_Al, O_Item_AttachTarget);
            iff.InitIFParseSyntaxS(O_Attach_With_To, V_S_Sujetar, O_Item_Attachable, P_S_Con, O_Item_AttachTool, P_S_A, O_Item_AttachTarget);
            iff.InitIFParseSyntaxS(O_Attach_With_To, V_S_Sujetar, O_Item_Attachable, P_S_Con, O_Item_AttachTool, P_S_Al, O_Item_AttachTarget);

            iff.InitIFParseSyntaxS(O_Break, V_S_Rompe, O_Item_Breakable);
            iff.InitIFParseSyntaxS(O_Break, V_S_Romper, O_Item_Breakable);
            iff.InitIFParseSyntaxS(O_Break, V_S_Fuerza, O_Item_Breakable);
            iff.InitIFParseSyntaxS(O_Break, V_S_Forzar, O_Item_Breakable);

            iff.InitIFParseSyntaxS(O_Break_With, V_S_Rompe, O_Item_Breakable, P_S_Con, O_Item_BreakTool);
            iff.InitIFParseSyntaxS(O_Break_With, V_S_Romper, O_Item_Breakable, P_S_Con, O_Item_BreakTool);
            iff.InitIFParseSyntaxS(O_Break_With, V_S_Fuerza, O_Item_Breakable, P_S_Con, O_Item_BreakTool);
            iff.InitIFParseSyntaxS(O_Break_With, V_S_Forzar, O_Item_Breakable, P_S_Con, O_Item_BreakTool);

            iff.InitIFParseSyntaxS(O_Light, V_S_Enciende, O_Item_Lightable);
            iff.InitIFParseSyntaxS(O_Light, V_S_Encender, O_Item_Lightable );
            iff.InitIFParseSyntaxS(O_Light, V_S_Prende, O_Item_Lightable);
            iff.InitIFParseSyntaxS(O_Light, V_S_Prender, O_Item_Lightable);
            iff.InitIFParseSyntaxS(O_Light_With, V_S_Enciende, O_Item_Lightable, P_S_Con, O_Item_Lighter);
            iff.InitIFParseSyntaxS(O_Light_With, V_S_Encender, O_Item_Lightable, P_S_Con, O_Item_Lighter);
            iff.InitIFParseSyntaxS(O_Light_With, V_S_Prende, O_Item_Lightable, P_S_Con, O_Item_Lighter);
            iff.InitIFParseSyntaxS(O_Light_With, V_S_Prender, O_Item_Lightable, P_S_Con, O_Item_Lighter);

            iff.InitIFParseSyntaxS(O_Extinguish, V_S_Apaga, O_Item_Extinguishable);
            iff.InitIFParseSyntaxS(O_Extinguish, V_S_Apagar, O_Item_Extinguishable);
            iff.InitIFParseSyntaxS(O_Extinguish_With, V_S_Apaga, O_Item_Extinguishable, P_S_Con, O_Item_Extinguisher);
            iff.InitIFParseSyntaxS(O_Extinguish_With, V_S_Apagar, O_Item_Extinguishable, P_S_Con, O_Item_Extinguisher);

            iff.InitIFParseSyntaxS(O_Shine_At, V_S_Alumbra, O_Item_Shineable, P_S_Hacia, O_Item_ShineTarget );
            iff.InitIFParseSyntaxS(O_Shine_At, V_S_Alumbrar, O_Item_Shineable, P_S_Hacia, O_Item_ShineTarget);
            iff.InitIFParseSyntaxS(O_Shine_At, V_S_Ilumina, O_Item_Shineable, P_S_Hacia, O_Item_ShineTarget);
            iff.InitIFParseSyntaxS(O_Shine_At, V_S_Iluminar, O_Item_Shineable, P_S_Hacia, O_Item_ShineTarget);
            iff.InitIFParseSyntaxS(O_Shine_At, V_S_Alumbra, O_Item_Shineable, P_S_Sobre, O_Item_ShineTarget);
            iff.InitIFParseSyntaxS(O_Shine_At, V_S_Alumbrar, O_Item_Shineable, P_S_Sobre, O_Item_ShineTarget);
            iff.InitIFParseSyntaxS(O_Shine_At, V_S_Ilumina, O_Item_Shineable, P_S_Sobre, O_Item_ShineTarget);
            iff.InitIFParseSyntaxS(O_Shine_At, V_S_Iluminar, O_Item_Shineable, P_S_Sobre, O_Item_ShineTarget);

            iff.InitIFParseSyntaxS(O_Shine_At, V_S_Alumbra, P_S_A, O_Item_Shineable, P_S_Hacia, O_Item_ShineTarget);
            iff.InitIFParseSyntaxS(O_Shine_At, V_S_Alumbrar, P_S_A, O_Item_Shineable, P_S_Hacia, O_Item_ShineTarget);
            iff.InitIFParseSyntaxS(O_Shine_At, V_S_Ilumina, P_S_A, O_Item_Shineable, P_S_Hacia, O_Item_ShineTarget);
            iff.InitIFParseSyntaxS(O_Shine_At, V_S_Iluminar, P_S_A, O_Item_Shineable, P_S_Hacia, O_Item_ShineTarget);
            iff.InitIFParseSyntaxS(O_Shine_At, V_S_Alumbra, P_S_A, O_Item_Shineable, P_S_Sobre, O_Item_ShineTarget);
            iff.InitIFParseSyntaxS(O_Shine_At, V_S_Alumbrar, P_S_A, O_Item_Shineable, P_S_Sobre, O_Item_ShineTarget);
            iff.InitIFParseSyntaxS(O_Shine_At, V_S_Ilumina, P_S_A, O_Item_Shineable, P_S_Sobre, O_Item_ShineTarget);
            iff.InitIFParseSyntaxS(O_Shine_At, V_S_Iluminar, P_S_A, O_Item_Shineable, P_S_Sobre, O_Item_ShineTarget);

            iff.InitIFParseSyntaxS(O_Shine_At, V_S_Alumbra, P_S_Con, O_Item_Shineable, O_Item_ShineTarget);
            iff.InitIFParseSyntaxS(O_Shine_At, V_S_Alumbrar, P_S_Con, O_Item_Shineable, O_Item_ShineTarget);
            iff.InitIFParseSyntaxS(O_Shine_At, V_S_Ilumina, P_S_Con, O_Item_Shineable, O_Item_ShineTarget);
            iff.InitIFParseSyntaxS(O_Shine_At, V_S_Iluminar, P_S_Con, O_Item_Shineable, O_Item_ShineTarget);

            iff.InitIFParseSyntaxS(O_Shine_At, V_S_Alumbra, P_S_Con, O_Item_Shineable, P_S_A, O_Item_ShineTarget);
            iff.InitIFParseSyntaxS(O_Shine_At, V_S_Alumbrar, P_S_Con, O_Item_Shineable, P_S_A, O_Item_ShineTarget);
            iff.InitIFParseSyntaxS(O_Shine_At, V_S_Ilumina, P_S_Con, O_Item_Shineable, P_S_A, O_Item_ShineTarget);
            iff.InitIFParseSyntaxS(O_Shine_At, V_S_Iluminar, P_S_Con, O_Item_Shineable, P_S_A, O_Item_ShineTarget);

            iff.InitIFParseSyntaxS(O_Shine_At2, V_S_Alumbra, O_Item_ShineTarget, P_S_Con, O_Item_Shineable);
            iff.InitIFParseSyntaxS(O_Shine_At2, V_S_Alumbrar, O_Item_ShineTarget, P_S_Con, O_Item_Shineable);
            iff.InitIFParseSyntaxS(O_Shine_At2, V_S_Ilumina, O_Item_ShineTarget, P_S_Con, O_Item_Shineable);
            iff.InitIFParseSyntaxS(O_Shine_At2, V_S_Iluminar, O_Item_ShineTarget, P_S_Con, O_Item_Shineable);

            iff.InitIFParseSyntaxS(O_Shine_At2, V_S_Alumbra, P_S_A, O_Item_ShineTarget, P_S_Con, O_Item_Shineable);
            iff.InitIFParseSyntaxS(O_Shine_At2, V_S_Alumbrar, P_S_A, O_Item_ShineTarget, P_S_Con, O_Item_Shineable);
            iff.InitIFParseSyntaxS(O_Shine_At2, V_S_Ilumina, P_S_A, O_Item_ShineTarget, P_S_Con, O_Item_Shineable);
            iff.InitIFParseSyntaxS(O_Shine_At2, V_S_Iluminar, P_S_A, O_Item_ShineTarget, P_S_Con, O_Item_Shineable);

            iff.InitIFParseSyntaxS(O_Shine, V_S_Alumbra, O_Item_ShineTarget);
            iff.InitIFParseSyntaxS(O_Shine, V_S_Alumbrar, O_Item_ShineTarget);
            iff.InitIFParseSyntaxS(O_Shine, V_S_Ilumina, O_Item_ShineTarget);
            iff.InitIFParseSyntaxS(O_Shine, V_S_Iluminar, O_Item_ShineTarget);

            iff.InitIFParseSyntaxS(O_Listen_To, V_S_Escucha, O_Item_SoundEmitter);
            iff.InitIFParseSyntaxS(O_Listen_To, V_S_Escuchar, O_Item_SoundEmitter);
            iff.InitIFParseSyntaxS(O_Listen_To, V_S_Escucha, P_S_A, O_Item_SoundEmitter);
            iff.InitIFParseSyntaxS(O_Listen_To, V_S_Escuchar, P_S_A, O_Item_SoundEmitter);
            iff.InitIFParseSyntaxS(O_Listen_To, V_S_Escucha, P_S_Al, O_Item_SoundEmitter);
            iff.InitIFParseSyntaxS(O_Listen_To, V_S_Escuchar, P_S_Al, O_Item_SoundEmitter);

            iff.InitIFParseSyntaxS(O_Listen, V_S_Escucha);
            iff.InitIFParseSyntaxS(O_Listen, V_S_Escuchar);

            iff.InitIFParseSyntaxS(O_Meditate_Solo, V_S_Medita);
            iff.InitIFParseSyntaxS(O_Meditate_Solo, V_S_Meditar);

            iff.InitIFParseSyntaxS(O_Search, V_S_Registra, O_Item_Searchable);
            iff.InitIFParseSyntaxS(O_Search, V_S_Registrar, O_Item_Searchable);
            iff.InitIFParseSyntaxS(O_Search, V_S_Busca, P_S_En, O_Item_Searchable);
            iff.InitIFParseSyntaxS(O_Search, V_S_Buscar, P_S_En, O_Item_Searchable);
            iff.InitIFParseSyntaxS(O_Search, V_S_Busca, O_Item_Searchable);
            iff.InitIFParseSyntaxS(O_Search, V_S_Buscar, O_Item_Searchable);
            iff.InitIFParseSyntaxS(O_Search, V_S_Busca, P_S_Detras, O_Item_Searchable);
            iff.InitIFParseSyntaxS(O_Search, V_S_Buscar, P_S_Detras, O_Item_Searchable);
            iff.InitIFParseSyntaxS(O_Search, V_S_Busca, P_S_Debajo, O_Item_Searchable);
            iff.InitIFParseSyntaxS(O_Search, V_S_Buscar, P_S_Debajo, O_Item_Searchable);
            iff.InitIFParseSyntaxS(O_Search, V_S_Registra, P_S_Detras, O_Item_Searchable);
            iff.InitIFParseSyntaxS(O_Search, V_S_Registrar, P_S_Detras, O_Item_Searchable);
            iff.InitIFParseSyntaxS(O_Search, V_S_Registra, P_S_Debajo, O_Item_Searchable);
            iff.InitIFParseSyntaxS(O_Search, V_S_Registrar, P_S_Debajo, O_Item_Searchable);

            iff.InitIFParseSyntaxS(O_Throw, V_S_Arroja, O_Item_Throwable);
            iff.InitIFParseSyntaxS(O_Throw, V_S_Arrojar, O_Item_Throwable);
            iff.InitIFParseSyntaxS(O_Throw, V_S_Tira, O_Item_Throwable);
            iff.InitIFParseSyntaxS(O_Throw, V_S_Tirar, O_Item_Throwable);
            iff.InitIFParseSyntaxS(O_Throw_At, V_S_Lanza, O_Item_Throwable, P_S_A, O_Item_ThrowTarget);
            iff.InitIFParseSyntaxS(O_Throw_At, V_S_Lanzar, O_Item_Throwable, P_S_A, O_Item_ThrowTarget);
            iff.InitIFParseSyntaxS(O_Throw_At, V_S_Lanza, O_Item_Throwable, P_S_Por, P_S_Encima, P_S_De, O_Item_ThrowTarget);
            iff.InitIFParseSyntaxS(O_Throw_At, V_S_Lanzar, O_Item_Throwable, P_S_Por, P_S_Encima, P_S_De, O_Item_ThrowTarget);
            iff.InitIFParseSyntaxS(O_Throw_At, V_S_Lanza, O_Item_Throwable, P_S_Al, O_Item_ThrowTarget);
            iff.InitIFParseSyntaxS(O_Throw_At, V_S_Lanzar, O_Item_Throwable, P_S_Al, O_Item_ThrowTarget);
            iff.InitIFParseSyntaxS(O_Throw_At, V_S_Arroja, O_Item_Throwable, P_S_A, O_Item_ThrowTarget);
            iff.InitIFParseSyntaxS(O_Throw_At, V_S_Arrojar, O_Item_Throwable, P_S_A, O_Item_ThrowTarget);
            iff.InitIFParseSyntaxS(O_Throw_At, V_S_Arroja, O_Item_Throwable, P_S_Al, O_Item_ThrowTarget);
            iff.InitIFParseSyntaxS(O_Throw_At, V_S_Arrojar, O_Item_Throwable, P_S_Al, O_Item_ThrowTarget);
            iff.InitIFParseSyntaxS(O_Throw_At, V_S_Arroja, O_Item_Throwable, P_S_Por, P_S_Encima, P_S_De, O_Item_ThrowTarget);
            iff.InitIFParseSyntaxS(O_Throw_At, V_S_Arrojar, O_Item_Throwable, P_S_Por, P_S_Encima, P_S_De, O_Item_ThrowTarget);
            iff.InitIFParseSyntaxS(O_Throw_At, V_S_Tira, O_Item_Pullable, P_S_A, O_Item_ThrowTarget);
            iff.InitIFParseSyntaxS(O_Throw_At, V_S_Tirar, O_Item_Pullable, P_S_A, O_Item_ThrowTarget);
            iff.InitIFParseSyntaxS(O_Throw_At, V_S_Tira, O_Item_Pullable, P_S_Contra, O_Item_ThrowTarget);
            iff.InitIFParseSyntaxS(O_Throw_At, V_S_Tirar, O_Item_Pullable, P_S_Contra, O_Item_ThrowTarget);
            iff.InitIFParseSyntaxS(O_Throw_At, V_S_Tira, O_Item_Pullable, P_S_Hacia, O_Item_ThrowTarget);
            iff.InitIFParseSyntaxS(O_Throw_At, V_S_Tirar, O_Item_Pullable, P_S_Hacia, O_Item_ThrowTarget);

            iff.InitIFParseSyntaxS(O_Throw_At, V_S_Tira, O_Item_Pullable, P_S_A, VP_S_Abajo);
            iff.InitIFParseSyntaxS(O_Throw_At, V_S_Tirar, O_Item_Pullable, P_S_A, VP_S_Abajo);
            iff.InitIFParseSyntaxS(O_Throw_At, V_S_Tira, O_Item_Pullable, P_S_Contra, VP_S_Abajo);
            iff.InitIFParseSyntaxS(O_Throw_At, V_S_Tirar, O_Item_Pullable, P_S_Contra, VP_S_Abajo);

            iff.InitIFParseSyntaxS(O_Undo, V_S_Deshace);
            iff.InitIFParseSyntaxS(O_Undo, V_S_Deshacer);

            iff.InitIFParseSyntaxS(O_Dig, V_S_Cava, O_Item_Digable);
            iff.InitIFParseSyntaxS(O_Dig, V_S_Cavar, O_Item_Digable);
            iff.InitIFParseSyntaxS(O_Dig, V_S_Cava, P_S_En, O_Item_Digable);
            iff.InitIFParseSyntaxS(O_Dig, V_S_Cavar, P_S_En, O_Item_Digable);
            iff.InitIFParseSyntaxS(O_Dig, V_S_Cava, P_S_Cerca, O_Item_Digable);
            iff.InitIFParseSyntaxS(O_Dig, V_S_Cavar, P_S_Cerca, O_Item_Digable);
            iff.InitIFParseSyntaxS(O_Dig, V_S_Cava, P_S_Cerca, P_S_De, O_Item_Digable);
            iff.InitIFParseSyntaxS(O_Dig, V_S_Cavar, P_S_Cerca, P_S_De, O_Item_Digable);
            iff.InitIFParseSyntaxS(O_Dig_Solo, V_S_Cava);
            iff.InitIFParseSyntaxS(O_Dig_Solo, V_S_Cavar);
            iff.InitIFParseSyntaxS(O_Dig_With, V_S_Cava, O_Item_Digable, P_S_Con, O_Item_DigTool);
            iff.InitIFParseSyntaxS(O_Dig_With, V_S_Cavar, O_Item_Digable, P_S_Con, O_Item_DigTool);
            iff.InitIFParseSyntaxS(O_Dig_With, V_S_Cava, P_S_En, O_Item_Digable, P_S_Con, O_Item_DigTool);
            iff.InitIFParseSyntaxS(O_Dig_With, V_S_Cavar, P_S_En, O_Item_Digable, P_S_Con, O_Item_DigTool);

            iff.InitIFParseSyntaxS(O_Enter, V_S_Entra, O_Item_Enterable);
            iff.InitIFParseSyntaxS(O_Enter, V_S_Entrar, O_Item_Enterable);
            iff.InitIFParseSyntaxS(O_Enter, V_S_Entra, P_S_En, O_Item_Enterable);
            iff.InitIFParseSyntaxS(O_Enter, V_S_Entrar, P_S_En, O_Item_Enterable);
            iff.InitIFParseSyntaxS(O_Enter, V_S_Entra, P_S_Entre, O_Item_Enterable);
            iff.InitIFParseSyntaxS(O_Enter, V_S_Entrar, P_S_Entre, O_Item_Enterable);
            iff.InitIFParseSyntaxS(O_Enter, V_S_Entra, P_S_A, O_Item_Enterable);
            iff.InitIFParseSyntaxS(O_Enter, V_S_Entrar, P_S_A, O_Item_Enterable);
            iff.InitIFParseSyntaxS(O_Enter, V_S_Entra, P_S_Al, O_Item_Enterable);
            iff.InitIFParseSyntaxS(O_Enter, V_S_Entrar, P_S_Al, O_Item_Enterable);

            iff.InitIFParseSyntaxS(O_Enter_Solo, V_S_Entra);
            iff.InitIFParseSyntaxS(O_Enter_Solo, V_S_Entrar);

            iff.InitIFParseSyntaxS(O_Fixate, V_S_Fija, O_Item_Attachable);
            iff.InitIFParseSyntaxS(O_Fixate, V_S_Fijar, O_Item_Attachable);

            iff.InitIFParseSyntaxS(O_Fixate_With, V_S_Fija, O_Item_Attachable, P_S_Con, O_Item_AttachTool);
            iff.InitIFParseSyntaxS(O_Fixate_With, V_S_Fijar, O_Item_Attachable, P_S_Con, O_Item_AttachTool);

            iff.InitIFParseSyntaxS(O_Bark, V_S_Ladra);
            iff.InitIFParseSyntaxS(O_Bark, V_S_Ladrar);
            iff.InitIFParseSyntaxS(O_Bark_At, V_S_Ladra, P_S_A, O_Item_Barkable );
            iff.InitIFParseSyntaxS(O_Bark_At, V_S_Ladrar, P_S_A, O_Item_Barkable);
            iff.InitIFParseSyntaxS(O_Bark_At, V_S_Ladra, P_S_Al, O_Item_Barkable);
            iff.InitIFParseSyntaxS(O_Bark_At, V_S_Ladrar, P_S_Al, O_Item_Barkable);

            iff.InitIFParseSyntaxS(O_Be, V_S_Se);
            iff.InitIFParseSyntaxS(O_Be, V_S_Ser);
            iff.InitIFParseSyntaxS(O_Be, V_S_Esta);
            iff.InitIFParseSyntaxS(O_Be, V_S_Estar);

            iff.InitIFParseSyntaxS(O_Leave_Solo, V_S_Salir);
            iff.InitIFParseSyntaxS(O_Leave_Solo, V_S_Sal);
            iff.InitIFParseSyntaxS(O_Leave_Solo, V_S_Irse);
            iff.InitIFParseSyntaxS(O_Leave_Solo, V_S_Vete);

            iff.InitIFParseSyntaxS(O_Words, V_S_Palabras);
            iff.InitIFParseSyntaxS(O_Credits, V_S_Creditos);

            iff.InitIFParseSyntaxS(O_Jump_Solo, V_S_Salta);
            iff.InitIFParseSyntaxS(O_Jump_Solo, V_S_Saltar);

            iff.InitIFParseSyntaxS(O_Jump, V_S_Salta, O_Item_Jumpable);
            iff.InitIFParseSyntaxS(O_Jump, V_S_Saltar, O_Item_Jumpable);

            iff.InitIFParseSyntaxS(O_Jump_With, V_S_Salta, P_S_Con, O_Item_Jumpwithable);
            iff.InitIFParseSyntaxS(O_Jump_With, V_S_Saltar, P_S_Con, O_Item_Jumpwithable);

            iff.InitIFParseSyntaxSCase(O_Jump_In, "AA", V_S_Salta, P_S_Dentro, P_S_De, O_Item_Jumpinable);
            iff.InitIFParseSyntaxSCase(O_Jump_In, "AA", V_S_Saltar, P_S_Dentro, P_S_De, O_Item_Jumpinable);
            iff.InitIFParseSyntaxSCase(O_Jump_In, "AA", V_S_Salta, P_S_Dentro, P_S_Del, O_Item_Jumpinable);
            iff.InitIFParseSyntaxSCase(O_Jump_In, "AA", V_S_Saltar, P_S_Dentro, P_S_Del, O_Item_Jumpinable);
            iff.InitIFParseSyntaxSCase(O_Jump_In, "AA", V_S_Salta, P_S_En, O_Item_Jumpinable);
            iff.InitIFParseSyntaxSCase(O_Jump_In, "AA", V_S_Saltar, P_S_En, O_Item_Jumpinable);
            iff.InitIFParseSyntaxSCase(O_Jump_In, "AA", V_S_Salta, P_S_A, O_Item_Jumpinable);
            iff.InitIFParseSyntaxSCase(O_Jump_In, "AA", V_S_Saltar, P_S_A, O_Item_Jumpinable);

            iff.InitIFParseSyntaxSCase(O_Jump_On, "AA", V_S_Salta, P_S_Sobre, O_Item_Jumpinable);
            iff.InitIFParseSyntaxSCase(O_Jump_On, "AA", V_S_Saltar, P_S_Sobre, O_Item_Jumpinable);

            iff.InitIFParseSyntaxSCase(O_Jump_Out, "AA", V_S_Salta, P_S_De, O_Item_Jumpinable);
            iff.InitIFParseSyntaxSCase(O_Jump_Out, "AA", V_S_Saltar, P_S_De, O_Item_Jumpinable);
            iff.InitIFParseSyntaxSCase(O_Jump_Out, "AA", V_S_Salta, P_S_Del, O_Item_Jumpinable);
            iff.InitIFParseSyntaxSCase(O_Jump_Out, "AA", V_S_Saltar, P_S_Del, O_Item_Jumpinable);

            iff.InitIFParseSyntaxSCase(O_Jump_At, "AA", V_S_Salta, P_S_Hacia, O_Item_Jumpinable);
            iff.InitIFParseSyntaxSCase(O_Jump_At, "AA", V_S_Saltar, P_S_Hacia, O_Item_Jumpinable);

            iff.InitIFParseSyntaxS(O_Jump_Through, V_S_Salta, P_S_Por, O_Item_Jumpthroughable);
            iff.InitIFParseSyntaxS(O_Jump_Through, V_S_Saltar, P_S_Por, O_Item_Jumpthroughable);

            iff.InitIFParseSyntaxSCase(O_Knock_On, "AA", V_S_Llama, P_S_A, O_Item_Knockable);
            iff.InitIFParseSyntaxSCase(O_Knock_On, "AA", V_S_Llamar, P_S_A, O_Item_Knockable);
            iff.InitIFParseSyntaxSCase(O_Knock_On, "AA", V_S_Llama, P_S_Al, O_Item_Knockable);
            iff.InitIFParseSyntaxSCase(O_Knock_On, "AA", V_S_Llamar, P_S_Al, O_Item_Knockable);
            iff.InitIFParseSyntaxSCase(O_Knock_On, "AA", V_S_Golpea, P_S_Al, O_Item_Knockable);
            iff.InitIFParseSyntaxSCase(O_Knock_On, "AA", V_S_Golpear, P_S_Al, O_Item_Knockable);
            iff.InitIFParseSyntaxSCase(O_Knock_On, "AA", V_S_Golpea, P_S_A, O_Item_Knockable);
            iff.InitIFParseSyntaxSCase(O_Knock_On, "AA", V_S_Golpear, P_S_A, O_Item_Knockable);

            iff.InitIFParseSyntaxS(O_Kick, V_S_Patea, O_Item_Kickable);
            iff.InitIFParseSyntaxS(O_Kick, V_S_Patear, O_Item_Kickable);
            iff.InitIFParseSyntaxS(O_Kick, V_S_Da, Art_S_Una, N_S_Patada, P_S_A, O_Item_Kickable);
            iff.InitIFParseSyntaxS(O_Kick, V_S_Dar, Art_S_Una, N_S_Patada, P_S_A, O_Item_Kickable);
            iff.InitIFParseSyntaxS(O_Kick, V_S_Da, Art_S_Una, N_S_Patada, P_S_Al, O_Item_Kickable);
            iff.InitIFParseSyntaxS(O_Kick, V_S_Dar, Art_S_Una, N_S_Patada, P_S_Al, O_Item_Kickable);

            iff.InitIFParseSyntaxS(O_Kill, V_S_Mata, O_Item_Killable);
            iff.InitIFParseSyntaxS(O_Kill, V_S_Matar, O_Item_Killable);
            iff.InitIFParseSyntaxS(O_Kill_With, V_S_Mata, O_Item_Killable, P_S_Con, O_Item_Killtool);
            iff.InitIFParseSyntaxS(O_Kill_With, V_S_Matar, O_Item_Killable, P_S_Con, O_Item_Killtool);

            iff.InitIFParseSyntaxS(O_Use, V_S_Usa, O_Item_Usable);
            iff.InitIFParseSyntaxS(O_Use, V_S_Usar, O_Item_Usable);
            iff.InitIFParseSyntaxS(O_UseW, V_S_Usa, O_Item_Usable, P_S_Con, O_Item_Usetarget);
            iff.InitIFParseSyntaxS(O_UseW, V_S_Usar, O_Item_Usable, P_S_Con, O_Item_Usetarget);
            iff.InitIFParseSyntaxS(O_UseW, V_S_Usa, O_Item_Usable, P_S_En, O_Item_Usetarget);
            iff.InitIFParseSyntaxS(O_UseW, V_S_Usar, O_Item_Usable, P_S_En, O_Item_Usetarget);

            iff.InitIFParseSyntaxS(O_Think, V_S_Piensa);
            iff.InitIFParseSyntaxS(O_Think, V_S_Pensar);

            iff.InitIFParseSyntaxS(O_Beat, V_S_Golpea, O_Item_Beatable);
            iff.InitIFParseSyntaxS(O_Beat, V_S_Golpear, O_Item_Beatable);
            iff.InitIFParseSyntaxS(O_Beat_With, V_S_Golpea, O_Item_Beatable, P_S_Con, O_Item_BeatTool);
            iff.InitIFParseSyntaxS(O_Beat_With, V_S_Golpear, O_Item_Beatable, P_S_Con, O_Item_BeatTool);

            iff.InitIFParseSyntaxS(O_Breath_Solo, V_S_Respira);
            iff.InitIFParseSyntaxS(O_Breath_Solo, V_S_Respirar);

            iff.InitIFParseSyntaxS(O_Brush, V_S_Cepilla, O_Item_Brushable);
            iff.InitIFParseSyntaxS(O_Brush, V_S_Cepillar, O_Item_Brushable);
            iff.InitIFParseSyntaxS(O_Brush, V_S_Cepilla, P_S_A, O_Item_Brushable);
            iff.InitIFParseSyntaxS(O_Brush, V_S_Cepillar, P_S_A, O_Item_Brushable);
            iff.InitIFParseSyntaxS(O_Brush, V_S_Cepilla, P_S_Al, O_Item_Brushable);
            iff.InitIFParseSyntaxS(O_Brush, V_S_Cepillar, P_S_Al, O_Item_Brushable);

            iff.InitIFParseSyntaxS(O_Brush_With, V_S_Cepilla, O_Item_Brushable, P_S_Con, O_Item_BrushTool);
            iff.InitIFParseSyntaxS(O_Brush_With, V_S_Cepillar, O_Item_Brushable, P_S_Con, O_Item_BrushTool);
            iff.InitIFParseSyntaxS(O_Brush_With, V_S_Cepilla, P_S_A, O_Item_Brushable, P_S_Con, O_Item_BrushTool);
            iff.InitIFParseSyntaxS(O_Brush_With, V_S_Cepillar, P_S_A, O_Item_Brushable, P_S_Con, O_Item_BrushTool);
            iff.InitIFParseSyntaxS(O_Brush_With, V_S_Cepilla, P_S_Al, O_Item_Brushable, P_S_Con, O_Item_BrushTool);
            iff.InitIFParseSyntaxS(O_Brush_With, V_S_Cepillar, P_S_Al, O_Item_Brushable, P_S_Con, O_Item_BrushTool);

            iff.InitIFParseSyntaxS(O_Chop, V_S_Trocea, O_Item_Chopable);
            iff.InitIFParseSyntaxS(O_Chop, V_S_Trocear, O_Item_Chopable);
            iff.InitIFParseSyntaxS(O_Chop_With, V_S_Trocea, O_Item_Chopable, P_S_Con, O_Item_ChopTool);
            iff.InitIFParseSyntaxS(O_Chop_With, V_S_Trocear, O_Item_Chopable, P_S_Con, O_Item_ChopTool);

            iff.InitIFParseSyntaxS(O_Clean, VA_S_limpia, O_Item_Cleanable);
            iff.InitIFParseSyntaxS(O_Clean, V_S_Limpiar, O_Item_Cleanable);
            iff.InitIFParseSyntaxS(O_Clean, V_S_Lava, O_Item_Cleanable);
            iff.InitIFParseSyntaxS(O_Clean, V_S_Lavar, O_Item_Cleanable);

            iff.InitIFParseSyntaxS(O_Clean_With, VA_S_limpia, O_Item_Cleanable, P_S_Con, O_Item_CleanTool);
            iff.InitIFParseSyntaxS(O_Clean_With, V_S_Limpiar, O_Item_Cleanable, P_S_Con, O_Item_CleanTool);
            iff.InitIFParseSyntaxS(O_Clean_With, V_S_Lava, O_Item_Cleanable, P_S_Con, O_Item_CleanTool);
            iff.InitIFParseSyntaxS(O_Clean_With, V_S_Lavar, O_Item_Cleanable, P_S_Con, O_Item_CleanTool);

            iff.InitIFParseSyntaxS(O_Clean_With, VA_S_limpia, O_Item_Cleanable, P_S_En, O_Item_CleanTool);
            iff.InitIFParseSyntaxS(O_Clean_With, V_S_Limpiar, O_Item_Cleanable, P_S_En, O_Item_CleanTool);
            iff.InitIFParseSyntaxS(O_Clean_With, V_S_Lava, O_Item_Cleanable, P_S_En, O_Item_CleanTool);
            iff.InitIFParseSyntaxS(O_Clean_With, V_S_Lavar, O_Item_Cleanable, P_S_En, O_Item_CleanTool);

            iff.InitIFParseSyntaxS(O_Compare, V_S_Compara, O_Item_Comparable);
            iff.InitIFParseSyntaxS(O_Compare, V_S_Comparar, O_Item_Comparable);
            iff.InitIFParseSyntaxS(O_Compare_With, V_S_Compara, O_Item_Comparable, P_S_Con, O_Item_CompareTarget);
            iff.InitIFParseSyntaxS(O_Compare_With, V_S_Comparar, O_Item_Comparable, P_S_Con, O_Item_CompareTarget);

            iff.InitIFParseSyntaxS(O_Count, V_S_Cuenta, O_Item_Countable);
            iff.InitIFParseSyntaxS(O_Count, V_S_Contar, O_Item_Countable);

            iff.InitIFParseSyntaxSCase(O_Count_Ground, "AD", V_S_Cuenta, O_Item_Ground, P_S_En, O_Global_Item_Ground);
            iff.InitIFParseSyntaxSCase(O_Count_Ground, "AD", V_S_Contar, O_Item_Ground, P_S_En, O_Global_Item_Ground);

            iff.InitIFParseSyntaxSCase(O_Count_Inv, "AD", V_S_Cuenta, O_Item_Dropable, P_S_En, O_Global_Item_Inv);
            iff.InitIFParseSyntaxSCase(O_Count_Inv, "AD", V_S_Contar, O_Item_Dropable, P_S_En, O_Global_Item_Inv);

            iff.InitIFParseSyntaxSCase(O_Count_In, "AD", V_S_Cuenta, O_Item_In, P_S_En, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Count_In, "AD", V_S_Contar, O_Item_In, P_S_En, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Count_In, "AD", V_S_Cuenta, O_Item_In, P_S_Dentro, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Count_In, "AD", V_S_Contar, O_Item_In, P_S_Dentro, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Count_In, "AD", V_S_Cuenta, O_Item_In, P_S_Dentro, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Count_In, "AD", V_S_Contar, O_Item_In, P_S_Dentro, P_S_Del, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Count_On, "AD", V_S_Cuenta, O_Item_On, P_S_Sobre, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Count_On, "AD", V_S_Contar, O_Item_On, P_S_Sobre, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Count_At, "AD", V_S_Cuenta, O_Item_At, P_S_Junto, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Count_At, "AD", V_S_Contar, O_Item_At, P_S_Junto, P_S_A, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Count_At, "AD", V_S_Cuenta, O_Item_At, P_S_Junto, P_S_Al, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Count_At, "AD", V_S_Contar, O_Item_At, P_S_Junto, P_S_Al, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Count_Under, "AD", V_S_Cuenta, O_Item_Under, P_S_Debajo, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Count_Under, "AD", V_S_Contar, O_Item_Under, P_S_Debajo, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Count_Under, "AD", V_S_Cuenta, O_Item_Under, P_S_Debajo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Count_Under, "AD", V_S_Contar, O_Item_Under, P_S_Debajo, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Count_Under, "AD", V_S_Cuenta, O_Item_Under, P_S_Debajo, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Count_Under, "AD", V_S_Contar, O_Item_Under, P_S_Debajo, P_S_Del, O_Item_Here);

            iff.InitIFParseSyntaxSCase(O_Count_Behind, "AD", V_S_Cuenta, O_Item_Behind, P_S_Detras, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Count_Behind, "AD", V_S_Contar, O_Item_Behind, P_S_Detras, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Count_Behind, "AD", V_S_Cuenta, O_Item_Behind, P_S_Detras, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Count_Behind, "AD", V_S_Contar, O_Item_Behind, P_S_Detras, P_S_De, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Count_Behind, "AD", V_S_Cuenta, O_Item_Behind, P_S_Detras, P_S_Del, O_Item_Here);
            iff.InitIFParseSyntaxSCase(O_Count_Behind, "AD", V_S_Contar, O_Item_Behind, P_S_Detras, P_S_Del, O_Item_Here);

            iff.InitIFParseSyntaxS(O_Note_Item, V_S_Anota, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Note_Item, V_S_Anotar, O_Item_Here);

            iff.InitIFParseSyntaxS(O_Note_Loc, V_S_Anota, P_S_Aqui);
            iff.InitIFParseSyntaxS(O_Note_Loc, V_S_Anotar, P_S_Aqui);

            iff.InitIFParseSyntaxS(O_Catch, V_S_Atrapa, O_Item_Catchable);
            iff.InitIFParseSyntaxS(O_Catch, V_S_Atrapar, O_Item_Catchable);
            iff.InitIFParseSyntaxS(O_Catch, V_S_Atrapa, O_Item_Catchable, P_S_Con, O_Item_CatchTool);
            iff.InitIFParseSyntaxS(O_Catch, V_S_Atrapar, O_Item_Catchable, P_S_Con, O_Item_CatchTool);

            iff.InitIFParseSyntaxS(O_Rake, V_S_Rastrilla, O_Item_Rakeable);
            iff.InitIFParseSyntaxS(O_Rake, V_S_Rastrillar, O_Item_Rakeable);
            iff.InitIFParseSyntaxS(O_Rake_With, V_S_Rastrilla, O_Item_Rakeable, P_S_Con, O_Item_RakeTool);
            iff.InitIFParseSyntaxS(O_Rake_With, V_S_Rastrillar, O_Item_Rakeable, P_S_Con, O_Item_RakeTool);

            iff.InitIFParseSyntaxS(O_Fill, VA_S_Llena, O_Item_Fillable);
            iff.InitIFParseSyntaxS(O_Fill, V_S_Llenar, O_Item_Fillable);

            iff.InitIFParseSyntaxS(O_Fill_In, VA_S_Llena, O_Item_FillItem, P_S_En, O_Item_Fillable);
            iff.InitIFParseSyntaxS(O_Fill_In, V_S_Llenar, O_Item_FillItem, P_S_En, O_Item_Fillable);
            iff.InitIFParseSyntaxS(O_Fill_In, V_S_Echar, O_Item_FillItem, P_S_En, O_Item_Fillable);
            iff.InitIFParseSyntaxS(O_Fill_In, V_S_Echa, O_Item_FillItem, P_S_En, O_Item_Fillable);

            iff.InitIFParseSyntaxS(O_Fill_With, VA_S_Llena, O_Item_Fillable, P_S_Con, O_Item_FillItem);
            iff.InitIFParseSyntaxS(O_Fill_With, V_S_Llenar, O_Item_Fillable, P_S_Con, O_Item_FillItem);

            iff.InitIFParseSyntaxS(O_Pour_At, VA_S_Llena, O_Item_Pourable, P_S_Hacia, O_Item_PourTarget);
            iff.InitIFParseSyntaxS(O_Pour_At, V_S_Llenar, O_Item_Pourable, P_S_Hacia, O_Item_PourTarget);

            iff.InitIFParseSyntaxS(O_Pour_At, VA_S_Llena, O_Item_Pourable, P_S_Hacia, O_Item_PourTarget);
            iff.InitIFParseSyntaxS(O_Pour_At, V_S_Llenar, O_Item_Pourable, P_S_Hacia, O_Item_PourTarget);
            iff.InitIFParseSyntaxS(O_Pour_At, VA_S_Llena, O_Item_Pourable, P_S_Sobre, O_Item_PourTarget);
            iff.InitIFParseSyntaxS(O_Pour_At, V_S_Llenar, O_Item_Pourable, P_S_Sobre, O_Item_PourTarget);
            iff.InitIFParseSyntaxS(O_Pour_At, VA_S_Llena, O_Item_Pourable, VP_S_Alrededor, P_S_De, O_Item_PourTarget);
            iff.InitIFParseSyntaxS(O_Pour_At, V_S_Llenar, O_Item_Pourable, VP_S_Alrededor, P_S_De, O_Item_PourTarget);
            iff.InitIFParseSyntaxS(O_Pour_At, VA_S_Llena, O_Item_Pourable, VP_S_Alrededor, P_S_Del, O_Item_PourTarget);
            iff.InitIFParseSyntaxS(O_Pour_At, V_S_Llenar, O_Item_Pourable, VP_S_Alrededor, P_S_Del, O_Item_PourTarget);

            iff.InitIFParseSyntaxS(O_Pour_In, VA_S_Llena, O_Item_Pourable, P_S_Dentro, P_S_De, O_Item_PourTarget);
            iff.InitIFParseSyntaxS(O_Pour_In, V_S_Llenar, O_Item_Pourable, P_S_Dentro, P_S_De, O_Item_PourTarget);
            iff.InitIFParseSyntaxS(O_Pour_In, VA_S_Llena, O_Item_Pourable, P_S_Dentro, P_S_Del, O_Item_PourTarget);
            iff.InitIFParseSyntaxS(O_Pour_In, V_S_Llenar, O_Item_Pourable, P_S_Dentro, P_S_Del, O_Item_PourTarget);

            iff.InitIFParseSyntaxS(O_Tip_At, V_S_Vierte, O_Item_Tipable, P_S_Sobre, O_Item_TipTarget);
            iff.InitIFParseSyntaxS(O_Tip_At, V_S_Verter, O_Item_Tipable, P_S_Sobre, O_Item_TipTarget);
            iff.InitIFParseSyntaxS(O_Tip_At, V_S_Vierte, O_Item_Tipable, P_S_En, O_Item_TipTarget);
            iff.InitIFParseSyntaxS(O_Tip_At, V_S_Verter, O_Item_Tipable, P_S_En, O_Item_TipTarget);
            iff.InitIFParseSyntaxS(O_Tip_At, V_S_Vierte, O_Item_Tipable, VP_S_Alrededor, P_S_De, O_Item_TipTarget);
            iff.InitIFParseSyntaxS(O_Tip_At, V_S_Verter, O_Item_Tipable, VP_S_Alrededor, P_S_De, O_Item_TipTarget);
            iff.InitIFParseSyntaxS(O_Tip_At, V_S_Vierte, O_Item_Tipable, VP_S_Alrededor, P_S_Del, O_Item_TipTarget);
            iff.InitIFParseSyntaxS(O_Tip_At, V_S_Verter, O_Item_Tipable, VP_S_Alrededor, P_S_Del, O_Item_TipTarget);
            iff.InitIFParseSyntaxS(O_Tip_At, V_S_Vierte, O_Item_Tipable, P_S_Debajo, P_S_De, O_Item_TipTarget);
            iff.InitIFParseSyntaxS(O_Tip_At, V_S_Verter, O_Item_Tipable, P_S_Debajo, P_S_De, O_Item_TipTarget);
            iff.InitIFParseSyntaxS(O_Tip_At, V_S_Vierte, O_Item_Tipable, P_S_Debajo, P_S_Del, O_Item_TipTarget);
            iff.InitIFParseSyntaxS(O_Tip_At, V_S_Verter, O_Item_Tipable, P_S_Debajo, P_S_Del, O_Item_TipTarget);

            iff.InitIFParseSyntaxS(O_Tip_In, V_S_Vierte, O_Item_Tipable, P_S_Dentro, P_S_De, O_Item_TipTarget);
            iff.InitIFParseSyntaxS(O_Tip_In, V_S_Verter, O_Item_Tipable, P_S_Dentro, P_S_De, O_Item_TipTarget);
            iff.InitIFParseSyntaxS(O_Tip_In, V_S_Vierte, O_Item_Tipable, P_S_Dentro, P_S_Del, O_Item_TipTarget);
            iff.InitIFParseSyntaxS(O_Tip_In, V_S_Verter, O_Item_Tipable, P_S_Dentro, P_S_Del, O_Item_TipTarget);

            iff.InitIFParseSyntaxS(O_Tip_At, V_S_Echa, O_Item_Tipable, P_S_Sobre, O_Item_TipTarget);
            iff.InitIFParseSyntaxS(O_Tip_At, V_S_Echar, O_Item_Tipable, P_S_Sobre, O_Item_TipTarget);
            iff.InitIFParseSyntaxS(O_Tip_At, V_S_Echa, O_Item_Tipable, VP_S_Alrededor, P_S_De, O_Item_TipTarget);
            iff.InitIFParseSyntaxS(O_Tip_At, V_S_Echar, O_Item_Tipable, VP_S_Alrededor, P_S_De, O_Item_TipTarget);
            iff.InitIFParseSyntaxS(O_Tip_At, V_S_Echa, O_Item_Tipable, VP_S_Alrededor, P_S_Del, O_Item_TipTarget);
            iff.InitIFParseSyntaxS(O_Tip_At, V_S_Echar, O_Item_Tipable, VP_S_Alrededor, P_S_Del, O_Item_TipTarget);
            iff.InitIFParseSyntaxS(O_Tip_At, V_S_Echa, O_Item_Tipable, P_S_Debajo, P_S_De, O_Item_TipTarget);
            iff.InitIFParseSyntaxS(O_Tip_At, V_S_Echar, O_Item_Tipable, P_S_Debajo, P_S_De, O_Item_TipTarget);
            iff.InitIFParseSyntaxS(O_Tip_At, V_S_Echa, O_Item_Tipable, P_S_Debajo, P_S_Del, O_Item_TipTarget);
            iff.InitIFParseSyntaxS(O_Tip_At, V_S_Echar, O_Item_Tipable, P_S_Debajo, P_S_Del, O_Item_TipTarget);

            iff.InitIFParseSyntaxS(O_Tip_In, V_S_Echa, O_Item_Tipable, P_S_Dentro, P_S_De, O_Item_TipTarget);
            iff.InitIFParseSyntaxS(O_Tip_In, V_S_Echar, O_Item_Tipable, P_S_Dentro, P_S_De, O_Item_TipTarget);
            iff.InitIFParseSyntaxS(O_Tip_In, V_S_Echa, O_Item_Tipable, P_S_Dentro, P_S_Del, O_Item_TipTarget);
            iff.InitIFParseSyntaxS(O_Tip_In, V_S_Echar, O_Item_Tipable, P_S_Dentro, P_S_Del, O_Item_TipTarget);

            iff.InitIFParseSyntaxS(O_Tip_At, V_S_Vuelca, O_Item_Tipable, P_S_Sobre, O_Item_TipTarget);
            iff.InitIFParseSyntaxS(O_Tip_At, V_S_Volcar, O_Item_Tipable, P_S_Sobre, O_Item_TipTarget);
            iff.InitIFParseSyntaxS(O_Tip_At, V_S_Vuelca, O_Item_Tipable, P_S_A, O_Item_TipTarget);
            iff.InitIFParseSyntaxS(O_Tip_At, V_S_Volcar, O_Item_Tipable, P_S_A, O_Item_TipTarget);
            iff.InitIFParseSyntaxS(O_Tip_At, V_S_Vuelca, O_Item_Tipable, VP_S_Alrededor, P_S_De, O_Item_TipTarget);
            iff.InitIFParseSyntaxS(O_Tip_At, V_S_Volcar, O_Item_Tipable, VP_S_Alrededor, P_S_De, O_Item_TipTarget);
            iff.InitIFParseSyntaxS(O_Tip_At, V_S_Vuelca, O_Item_Tipable, VP_S_Alrededor, P_S_Del, O_Item_TipTarget);
            iff.InitIFParseSyntaxS(O_Tip_At, V_S_Volcar, O_Item_Tipable, VP_S_Alrededor, P_S_Del, O_Item_TipTarget);
            iff.InitIFParseSyntaxS(O_Tip_At, V_S_Vuelca, O_Item_Tipable, P_S_Debajo, P_S_De, O_Item_TipTarget);
            iff.InitIFParseSyntaxS(O_Tip_At, V_S_Volcar, O_Item_Tipable, P_S_Debajo, P_S_De, O_Item_TipTarget);
            iff.InitIFParseSyntaxS(O_Tip_At, V_S_Vuelca, O_Item_Tipable, P_S_Debajo, P_S_Del, O_Item_TipTarget);
            iff.InitIFParseSyntaxS(O_Tip_At, V_S_Volcar, O_Item_Tipable, P_S_Debajo, P_S_Del, O_Item_TipTarget);

            iff.InitIFParseSyntaxS(O_Tip_In, V_S_Vuelca, O_Item_Tipable, P_S_Dentro, P_S_De, O_Item_TipTarget);
            iff.InitIFParseSyntaxS(O_Tip_In, V_S_Volcar, O_Item_Tipable, P_S_Dentro, P_S_De, O_Item_TipTarget);

            iff.InitIFParseSyntaxS(O_Tip_In, V_S_Vuelca, O_Item_Tipable, P_S_En, O_Item_TipTarget);
            iff.InitIFParseSyntaxS(O_Tip_In, V_S_Volcar, O_Item_Tipable, P_S_En, O_Item_TipTarget);

            iff.InitIFParseSyntaxS(O_Spread_On, V_S_Esparce, O_Item_Spreadable, P_S_Junto, O_Item_SpreadTarget);
            iff.InitIFParseSyntaxS(O_Spread_On, V_S_Esparcir, O_Item_Spreadable, P_S_Junto, O_Item_SpreadTarget);
            iff.InitIFParseSyntaxS(O_Spread_On, V_S_Esparce, O_Item_Spreadable, P_S_Junto, P_S_A, O_Item_SpreadTarget);
            iff.InitIFParseSyntaxS(O_Spread_On, V_S_Esparcir, O_Item_Spreadable, P_S_Junto, P_S_A, O_Item_SpreadTarget);
            iff.InitIFParseSyntaxS(O_Spread_On, V_S_Esparce, O_Item_Spreadable, P_S_Junto, P_S_Al, O_Item_SpreadTarget);
            iff.InitIFParseSyntaxS(O_Spread_On, V_S_Esparcir, O_Item_Spreadable, P_S_Junto, P_S_Al, O_Item_SpreadTarget);
            iff.InitIFParseSyntaxS(O_Spread_On, V_S_Esparce, O_Item_Spreadable, P_S_Por, O_Item_SpreadTarget);
            iff.InitIFParseSyntaxS(O_Spread_On, V_S_Esparcir, O_Item_Spreadable, P_S_Por, O_Item_SpreadTarget);
            iff.InitIFParseSyntaxS(O_Spread_On, V_S_Esparce, O_Item_Spreadable, VP_S_Alrededor, O_Item_SpreadTarget);
            iff.InitIFParseSyntaxS(O_Spread_On, V_S_Esparcir, O_Item_Spreadable, VP_S_Alrededor, O_Item_SpreadTarget);
            iff.InitIFParseSyntaxS(O_Spread_On, V_S_Esparce, O_Item_Spreadable, VP_S_Alrededor, P_S_De, O_Item_SpreadTarget);
            iff.InitIFParseSyntaxS(O_Spread_On, V_S_Esparcir, O_Item_Spreadable, VP_S_Alrededor, P_S_De, O_Item_SpreadTarget);
            iff.InitIFParseSyntaxS(O_Spread_On, V_S_Esparce, O_Item_Spreadable, VP_S_Alrededor, P_S_Del, O_Item_SpreadTarget);
            iff.InitIFParseSyntaxS(O_Spread_On, V_S_Esparcir, O_Item_Spreadable, VP_S_Alrededor, P_S_Del, O_Item_SpreadTarget);

            iff.InitIFParseSyntaxS(O_Spread_On, V_S_Extiende, O_Item_Spreadable, P_S_Junto, O_Item_SpreadTarget);
            iff.InitIFParseSyntaxS(O_Spread_On, V_S_Extender, O_Item_Spreadable, P_S_Junto, O_Item_SpreadTarget);
            iff.InitIFParseSyntaxS(O_Spread_On, V_S_Extiende, O_Item_Spreadable, P_S_Junto, P_S_A, O_Item_SpreadTarget);
            iff.InitIFParseSyntaxS(O_Spread_On, V_S_Extender, O_Item_Spreadable, P_S_Junto, P_S_A, O_Item_SpreadTarget);
            iff.InitIFParseSyntaxS(O_Spread_On, V_S_Extiende, O_Item_Spreadable, P_S_Junto, P_S_Al, O_Item_SpreadTarget);
            iff.InitIFParseSyntaxS(O_Spread_On, V_S_Extender, O_Item_Spreadable, P_S_Junto, P_S_Al, O_Item_SpreadTarget);
            iff.InitIFParseSyntaxS(O_Spread_On, V_S_Extiende, O_Item_Spreadable, P_S_Por, O_Item_SpreadTarget);
            iff.InitIFParseSyntaxS(O_Spread_On, V_S_Extender, O_Item_Spreadable, P_S_Por, O_Item_SpreadTarget);
            iff.InitIFParseSyntaxS(O_Spread_On, V_S_Extiende, O_Item_Spreadable, VP_S_Alrededor, O_Item_SpreadTarget);
            iff.InitIFParseSyntaxS(O_Spread_On, V_S_Extender, O_Item_Spreadable, VP_S_Alrededor, O_Item_SpreadTarget);
            iff.InitIFParseSyntaxS(O_Spread_On, V_S_Extiende, O_Item_Spreadable, VP_S_Alrededor, P_S_De, O_Item_SpreadTarget);
            iff.InitIFParseSyntaxS(O_Spread_On, V_S_Extender, O_Item_Spreadable, VP_S_Alrededor, P_S_De, O_Item_SpreadTarget);
            iff.InitIFParseSyntaxS(O_Spread_On, V_S_Extiende, O_Item_Spreadable, VP_S_Alrededor, P_S_Del, O_Item_SpreadTarget);
            iff.InitIFParseSyntaxS(O_Spread_On, V_S_Extender, O_Item_Spreadable, VP_S_Alrededor, P_S_Del, O_Item_SpreadTarget);

            iff.InitIFParseSyntaxS(O_Fire, V_S_Dispara, O_Item_Fireable);
            iff.InitIFParseSyntaxS(O_Fire, V_S_Disparar, O_Item_Fireable);

            iff.InitIFParseSyntaxS(O_Sit, V_S_Sientate, O_Item_Sitable);
            iff.InitIFParseSyntaxS(O_Sit, V_S_Sentarse, O_Item_Sitable);
            iff.InitIFParseSyntaxS(O_Sit, V_S_Sentarme, O_Item_Sitable);
            iff.InitIFParseSyntaxS(O_Sit, V_S_Sientate, P_S_Dentro, O_Item_Sitable);
            iff.InitIFParseSyntaxS(O_Sit, V_S_Sentarse, P_S_Dentro, O_Item_Sitable);
            iff.InitIFParseSyntaxS(O_Sit, V_S_Sentarme, P_S_Dentro, O_Item_Sitable);
            iff.InitIFParseSyntaxS(O_Sit, V_S_Sientate, P_S_Dentro, P_S_De, O_Item_Sitable);
            iff.InitIFParseSyntaxS(O_Sit, V_S_Sentarse, P_S_Dentro, P_S_De, O_Item_Sitable);
            iff.InitIFParseSyntaxS(O_Sit, V_S_Sentarme, P_S_Dentro, P_S_De, O_Item_Sitable);
            iff.InitIFParseSyntaxS(O_Sit, V_S_Sientate, P_S_Dentro, P_S_Del, O_Item_Sitable);
            iff.InitIFParseSyntaxS(O_Sit, V_S_Sentarse, P_S_Dentro, P_S_Del, O_Item_Sitable);
            iff.InitIFParseSyntaxS(O_Sit, V_S_Sentarme, P_S_Dentro, P_S_Del, O_Item_Sitable);

            iff.InitIFParseSyntaxS(O_Sit_On, V_S_Sientate, P_S_En, O_Item_Sitable);
            iff.InitIFParseSyntaxS(O_Sit_On, V_S_Sentarse, P_S_En, O_Item_Sitable);
            iff.InitIFParseSyntaxS(O_Sit_On, V_S_Sentarme, P_S_En, O_Item_Sitable);

            iff.InitIFParseSyntaxS(O_Activate, V_S_Activa, O_Item_Activateable);
            iff.InitIFParseSyntaxS(O_Activate, V_S_Activar, O_Item_Activateable);
            iff.InitIFParseSyntaxS(O_Activate, V_S_Acciona, O_Item_Activateable);
            iff.InitIFParseSyntaxS(O_Activate, V_S_Accionar, O_Item_Activateable);
            iff.InitIFParseSyntaxS(O_Deactivate, V_S_Desactiva, O_Item_Activateable);
            iff.InitIFParseSyntaxS(O_Deactivate, V_S_Desactivar, O_Item_Activateable);

            iff.InitIFParseSyntaxS(O_Start, V_S_Inicia, O_Item_Startable);
            iff.InitIFParseSyntaxS(O_Start, V_S_Iniciar, O_Item_Startable);
            iff.InitIFParseSyntaxS(O_Start, V_S_Lanza, O_Item_Startable);
            iff.InitIFParseSyntaxS(O_Start, V_S_Lanzar, O_Item_Startable);

            iff.InitIFParseSyntaxS(O_Start, V_S_Reproduce, O_Item_Startable);
            iff.InitIFParseSyntaxS(O_Start, V_S_Reproducir, O_Item_Startable);
            iff.InitIFParseSyntaxS(O_Start, V_S_Reproduce, O_Item_Startable);
            iff.InitIFParseSyntaxS(O_Start, V_S_Reproducir, O_Item_Startable);

            iff.InitIFParseSyntaxS(O_Connect_With, V_S_Conecta, O_Item_Connectable, P_S_Con, O_Item_ConnectTarget);
            iff.InitIFParseSyntaxS(O_Connect_With, V_S_Conectar, O_Item_Connectable, P_S_Con, O_Item_ConnectTarget);
            iff.InitIFParseSyntaxS(O_Connect_With, V_S_Conecta, O_Item_Connectable, P_S_A, O_Item_ConnectTarget);
            iff.InitIFParseSyntaxS(O_Connect_With, V_S_Conectar, O_Item_Connectable, P_S_A, O_Item_ConnectTarget);
            iff.InitIFParseSyntaxS(O_Connect_With, V_S_Conecta, O_Item_Connectable, P_S_Al, O_Item_ConnectTarget);
            iff.InitIFParseSyntaxS(O_Connect_With, V_S_Conectar, O_Item_Connectable, P_S_Al, O_Item_ConnectTarget);

            iff.InitIFParseSyntaxS(O_Leave, V_S_Sal, O_Item_Leaveable);
            iff.InitIFParseSyntaxS(O_Leave, V_S_Salir, O_Item_Leaveable);

            iff.InitIFParseSyntaxS(O_Climb_Out, V_S_Sal, P_S_De, O_Item_Leaveable);
            iff.InitIFParseSyntaxS(O_Climb_Out, V_S_Salir, P_S_De, O_Item_Leaveable);
            iff.InitIFParseSyntaxS(O_Climb_Out, V_S_Sal, P_S_Del, O_Item_Leaveable);
            iff.InitIFParseSyntaxS(O_Climb_Out, V_S_Salir, P_S_Del, O_Item_Leaveable);

            iff.InitIFParseSyntaxS(O_Repair, V_S_Repara, O_Item_Leaveable);
            iff.InitIFParseSyntaxS(O_Repair, V_S_Reparar, O_Item_Leaveable);
            iff.InitIFParseSyntaxS(O_Repair_With, V_S_Repara, O_Item_Repairable, P_S_Con, O_Item_RepairTool);
            iff.InitIFParseSyntaxS(O_Repair_With, V_S_Reparar, O_Item_Repairable, P_S_Con, O_Item_RepairTool);

            // Im Spanischen gibts kein O_Switch_On, stattdessen wird O_Light abgefragt
            /*
            iff.InitIFParseSyntaxS(O_Switch_On, V_S_Enciende, O_Item_Switchonable );
            iff.InitIFParseSyntaxS(O_Switch_On, V_S_Encender, O_Item_Switchonable);
            */

            iff.InitIFParseSyntaxS(O_Switch_Off, V_S_Apaga, O_Item_Switchonable);
            iff.InitIFParseSyntaxS(O_Switch_Off, V_S_Apagar, O_Item_Switchonable);

            iff.InitIFParseSyntaxS(O_Stop, V_S_Deten, O_Item_Switchonable);
            iff.InitIFParseSyntaxS(O_Stop, V_S_Detener, O_Item_Switchonable );

            iff.InitIFParseSyntaxS(O_Paddle_Solo, V_S_Rema );
            iff.InitIFParseSyntaxS(O_Paddle_Solo, V_S_Remar );

            iff.InitIFParseSyntaxS(O_Paddle, V_S_Rema, O_Item_Paddleable);
            iff.InitIFParseSyntaxS(O_Paddle, V_S_Remar, O_Item_Paddleable);
            iff.InitIFParseSyntaxS(O_Paddle, V_S_Rema, P_S_Con, O_Item_Paddleable);
            iff.InitIFParseSyntaxS(O_Paddle, V_S_Remar, P_S_Con, O_Item_Paddleable);

            iff.InitIFParseSyntaxS(O_Stretch, V_S_Estira, O_Item_Stretchable, P_S_Entre, O_Item_StretchTarget);
            iff.InitIFParseSyntaxS(O_Stretch, V_S_Estirar, O_Item_Stretchable, P_S_Entre, O_Item_StretchTarget);

            iff.InitIFParseSyntaxS(O_Grease_With, V_S_Unta, O_Item_GreaseTarget, P_S_En, O_Item_Greaseable);
            iff.InitIFParseSyntaxS(O_Grease_With, V_S_Untar, O_Item_GreaseTarget, P_S_En, O_Item_Greaseable);
            iff.InitIFParseSyntaxS(O_Grease_With, V_S_Unta, O_Item_GreaseTarget, P_S_Sobre, O_Item_Greaseable);
            iff.InitIFParseSyntaxS(O_Grease_With, V_S_Untar, O_Item_GreaseTarget, P_S_Sobre, O_Item_Greaseable);

            iff.InitIFParseSyntaxS(O_Bow, V_S_Inclinate);
            iff.InitIFParseSyntaxS(O_Bow, V_S_Inclinarse);

            iff.InitIFParseSyntaxS(O_Clap, V_S_Aplaude);
            iff.InitIFParseSyntaxS(O_Clap, V_S_Aplaudir);
            iff.InitIFParseSyntaxS(O_Clap, V_S_Dar, V_S_Palmadas);
            iff.InitIFParseSyntaxS(O_Clap, V_S_Da, V_S_Palmadas);

            iff.InitIFParseSyntaxS(O_Turn_Solo, V_S_Gira);
            iff.InitIFParseSyntaxS(O_Turn_Solo, V_S_Girar);
            iff.InitIFParseSyntaxS(O_Turn_Solo, V_S_Hacer, V_S_Girar);
            iff.InitIFParseSyntaxS(O_Turn_Solo, V_S_Haz, V_S_Girar);
            iff.InitIFParseSyntaxS(O_Turn_Solo, V_S_Da, V_S_Vueltas);
            iff.InitIFParseSyntaxS(O_Turn_Solo, V_S_Dar, V_S_Vueltas);
            iff.InitIFParseSyntaxS(O_Turn_Solo, V_S_Da, V_S_Vuelta);
            iff.InitIFParseSyntaxS(O_Turn_Solo, V_S_Dar, V_S_Vuelta);

            iff.InitIFParseSyntaxS(O_Stomp_Solo, V_S_Pisotea);
            iff.InitIFParseSyntaxS(O_Stomp_Solo, V_S_Pisotear);
            iff.InitIFParseSyntaxS(O_Stomp_Solo, V_S_Zapatea);
            iff.InitIFParseSyntaxS(O_Stomp_Solo, V_S_Zapatear);

            iff.InitIFParseSyntaxS(O_Turn, V_S_Gira, O_Item_Turnable);
            iff.InitIFParseSyntaxS(O_Turn, V_S_Girar, O_Item_Turnable);
            iff.InitIFParseSyntaxS(O_Turn, V_S_Gira, O_Item_Turnable, P_S_En, N_S_Sentido, A_S_contraria);
            iff.InitIFParseSyntaxS(O_Turn, V_S_Girar, O_Item_Turnable, P_S_En, N_S_Sentido, A_S_contraria);

            iff.InitIFParseSyntaxS(O_Twist, V_S_Retorcer, O_Item_Turnable);
            iff.InitIFParseSyntaxS(O_Twist, V_S_Retuerce, O_Item_Turnable);
            iff.InitIFParseSyntaxS(O_Twist, V_S_Torcer, O_Item_Turnable);
            iff.InitIFParseSyntaxS(O_Twist, V_S_Tuerce, O_Item_Turnable);
            iff.InitIFParseSyntaxS(O_Twist, V_S_Enrollar, O_Item_Turnable);
            iff.InitIFParseSyntaxS(O_Twist, V_S_Enrolla, O_Item_Turnable);
            iff.InitIFParseSyntaxS(O_Twist, V_S_Trenzar, O_Item_Turnable);
            iff.InitIFParseSyntaxS(O_Twist, V_S_Trenza, O_Item_Turnable);
            iff.InitIFParseSyntaxS(O_Twist, V_S_Entrelazar, O_Item_Turnable);
            iff.InitIFParseSyntaxS(O_Twist, V_S_Entrelaza, O_Item_Turnable);


            iff.InitIFParseSyntaxS(O_Pull_From, V_S_Tira, P_S_De, O_Item_Pullable, P_S_Para, P_S_Sacarlo, P_S_De, O_Item_Pullsource);
            iff.InitIFParseSyntaxS(O_Pull_From, V_S_Tirar, P_S_De, O_Item_Pullable, P_S_Para, P_S_Sacarlo, P_S_De, O_Item_Pullsource);
            iff.InitIFParseSyntaxS(O_Pull_From, V_S_Tira, P_S_Del, O_Item_Pullable, P_S_Para, P_S_Sacarlo, P_S_De, O_Item_Pullsource);
            iff.InitIFParseSyntaxS(O_Pull_From, V_S_Tirar, P_S_Del, O_Item_Pullable, P_S_Para, P_S_Sacarlo, P_S_De, O_Item_Pullsource);
            iff.InitIFParseSyntaxS(O_Pull_From, V_S_Tira, P_S_De, O_Item_Pullable, P_S_Para, P_S_Sacarlo, P_S_Del, O_Item_Pullsource);
            iff.InitIFParseSyntaxS(O_Pull_From, V_S_Tirar, P_S_De, O_Item_Pullable, P_S_Para, P_S_Sacarlo, P_S_Del, O_Item_Pullsource);
            iff.InitIFParseSyntaxS(O_Pull_From, V_S_Tira, P_S_Del, O_Item_Pullable, P_S_Para, P_S_Sacarlo, P_S_Del, O_Item_Pullsource);
            iff.InitIFParseSyntaxS(O_Pull_From, V_S_Tirar, P_S_Del, O_Item_Pullable, P_S_Para, P_S_Sacarlo, P_S_Del, O_Item_Pullsource);
            iff.InitIFParseSyntaxS(O_Pull_From, V_S_Extrae, O_Item_Pullable, P_S_De, O_Item_Pullsource);
            iff.InitIFParseSyntaxS(O_Pull_From, V_S_Extraer, O_Item_Pullable, P_S_De, O_Item_Pullsource);

            iff.InitIFParseSyntaxS(O_Remove_From, V_S_Quita, O_Item_Removeable, P_S_De, O_Item_Removesource);
            iff.InitIFParseSyntaxS(O_Remove_From, V_S_Quitar, O_Item_Removeable, P_S_De, O_Item_Removesource);

            iff.InitIFParseSyntaxS(O_Remove, V_S_Quita, O_Item_Removeable);
            iff.InitIFParseSyntaxS(O_Remove, V_S_Quitar, O_Item_Removeable);

            iff.InitIFParseSyntaxS(O_Pull_Off, V_S_Arranca, O_Item_Removeable);
            iff.InitIFParseSyntaxS(O_Pull_Off, V_S_Arrancar, O_Item_Removeable);

            iff.InitIFParseSyntaxS(O_Dip_In, V_S_Sumerge, O_Item_Dipable, P_S_En, O_Item_DipTarget);
            iff.InitIFParseSyntaxS(O_Dip_In, V_S_Sumergir, O_Item_Dipable, P_S_En, O_Item_DipTarget);

            iff.InitIFParseSyntaxS(O_Wrap_In, V_S_Envuelve, O_Item_WrapTarget, P_S_En, O_Item_Wrapable);
            iff.InitIFParseSyntaxS(O_Wrap_In, V_S_Envolver, O_Item_WrapTarget, P_S_En, O_Item_Wrapable);

            iff.InitIFParseSyntaxS(O_Wrap_Around, V_S_Envuelve, O_Item_Wrapable, VP_S_Alrededor, P_S_De, O_Item_WrapTarget);
            iff.InitIFParseSyntaxS(O_Wrap_Around, V_S_Envolver, O_Item_Wrapable, VP_S_Alrededor, P_S_De, O_Item_WrapTarget);
            iff.InitIFParseSyntaxS(O_Wrap_Around, V_S_Envuelve, O_Item_Wrapable, VP_S_Alrededor, P_S_Del, O_Item_WrapTarget);
            iff.InitIFParseSyntaxS(O_Wrap_Around, V_S_Envolver, O_Item_Wrapable, VP_S_Alrededor, P_S_Del, O_Item_WrapTarget);

            iff.InitIFParseSyntaxS(O_Wrap, V_S_Envuelve, O_Item_WrapTarget);
            iff.InitIFParseSyntaxS(O_Wrap, V_S_Envolver, O_Item_WrapTarget);

            iff.InitIFParseSyntaxS(O_Cover_With, V_S_Cubre, O_Item_Coverable, P_S_Con, O_Item_CoverTool);
            iff.InitIFParseSyntaxS(O_Cover_With, V_S_Cubrir, O_Item_Coverable, P_S_Con, O_Item_CoverTool);

            iff.InitIFParseSyntaxS(O_Dance_With, V_S_Baila, P_S_Con, O_Item_Danceable);
            iff.InitIFParseSyntaxS(O_Dance_With, V_S_Bailar, P_S_Con, O_Item_Danceable);
            iff.InitIFParseSyntaxS(O_Dance_With, V_S_Baila, O_Item_Danceable);
            iff.InitIFParseSyntaxS(O_Dance_With, V_S_Bailar, O_Item_Danceable);

            iff.InitIFParseSyntaxS(O_Dance_Solo, V_S_Baila );
            iff.InitIFParseSyntaxS(O_Dance_Solo, V_S_Bailar );

            iff.InitIFParseSyntaxS(O_Dive, V_S_Zambullete, P_S_En, O_Item_Diveable);
            iff.InitIFParseSyntaxS(O_Dive, V_S_Zambullirse, P_S_En, O_Item_Diveable);
            iff.InitIFParseSyntaxS(O_Dive, V_S_Zambullirme, P_S_En, O_Item_Diveable);
            iff.InitIFParseSyntaxS(O_Dive, V_S_Zambullete, O_Item_Diveable);
            iff.InitIFParseSyntaxS(O_Dive, V_S_Zambullirse, O_Item_Diveable);
            iff.InitIFParseSyntaxS(O_Dive, V_S_Zambullirme, O_Item_Diveable);
            iff.InitIFParseSyntaxS(O_Dive_Solo, V_S_Zambullete );
            iff.InitIFParseSyntaxS(O_Dive_Solo, V_S_Zambullirse );
            iff.InitIFParseSyntaxS(O_Dive_Solo, V_S_Zambullirme);

            iff.InitIFParseSyntaxS(O_Dive, V_S_Bucea, P_S_En, O_Item_Diveable);
            iff.InitIFParseSyntaxS(O_Dive, V_S_Bucear, P_S_En, O_Item_Diveable);
            iff.InitIFParseSyntaxS(O_Dive, V_S_Bucea, O_Item_Diveable);
            iff.InitIFParseSyntaxS(O_Dive, V_S_Bucear, O_Item_Diveable);
            iff.InitIFParseSyntaxS(O_Dive_Solo, V_S_Bucea);
            iff.InitIFParseSyntaxS(O_Dive_Solo, V_S_Bucear);

            iff.InitIFParseSyntaxS(O_Dive, V_S_Sumergete, P_S_En, O_Item_Diveable);
            iff.InitIFParseSyntaxS(O_Dive, V_S_Sumergirse, P_S_En, O_Item_Diveable);
            iff.InitIFParseSyntaxS(O_Dive, V_S_Sumergirme, P_S_En, O_Item_Diveable);
            iff.InitIFParseSyntaxS(O_Dive, V_S_Sumergete, O_Item_Diveable);
            iff.InitIFParseSyntaxS(O_Dive, V_S_Sumergirse, O_Item_Diveable);
            iff.InitIFParseSyntaxS(O_Dive, V_S_Sumergirme, O_Item_Diveable);
            iff.InitIFParseSyntaxS(O_Dive_Solo, V_S_Sumergete);
            iff.InitIFParseSyntaxS(O_Dive_Solo, V_S_Sumergirse);
            iff.InitIFParseSyntaxS(O_Dive_Solo, V_S_Sumergirme);

            iff.InitIFParseSyntaxS(O_Pour, V_S_Vierte, O_Item_Pourable);
            iff.InitIFParseSyntaxS(O_Pour, V_S_Verter, O_Item_Pourable);

            iff.InitIFParseSyntaxS(O_Give, V_S_Da, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Give, V_S_Dar, O_Item_Here);

            iff.InitIFParseSyntaxS(O_Show, V_S_Ensenale, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Show, V_S_Ensenar, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Show, V_S_Mostra, O_Item_Here);
            iff.InitIFParseSyntaxS(O_Show, V_S_Mostrar, O_Item_Here);

            iff.InitIFParseSyntaxS(O_Spread, V_S_Esparce, O_Item_Spreadable);
            iff.InitIFParseSyntaxS(O_Spread, V_S_Esparcir, O_Item_Spreadable);

            iff.InitIFParseSyntaxS(O_Plug_With, V_S_Tapona, O_Item_Plugable, P_S_Con, O_Item_PlugItem);
            iff.InitIFParseSyntaxS(O_Plug_With, V_S_Taponar, O_Item_Plugable, P_S_Con, O_Item_PlugItem);

            iff.InitIFParseSyntaxS(O_Plug_In, V_S_Enchufa, O_Item_PlugItem, P_S_A, O_Item_Plugable);
            iff.InitIFParseSyntaxS(O_Plug_In, V_S_Enchufar, O_Item_PlugItem, P_S_A, O_Item_Plugable);
            iff.InitIFParseSyntaxS(O_Plug_In, V_S_Enchufa, O_Item_PlugItem, P_S_Al, O_Item_Plugable);
            iff.InitIFParseSyntaxS(O_Plug_In, V_S_Enchufar, O_Item_PlugItem, P_S_Al, O_Item_Plugable);

            iff.InitIFParseSyntaxS(O_Lie_On, V_S_Tumbate, P_S_En, O_Item_Lieonable);
            iff.InitIFParseSyntaxS(O_Lie_On, V_S_Tumbarse, P_S_En, O_Item_Lieonable);
            iff.InitIFParseSyntaxS(O_Lie_On, V_S_Tumbarme, P_S_En, O_Item_Lieonable);

            iff.InitIFParseSyntaxS(O_Surface, V_S_Emerge);
            iff.InitIFParseSyntaxS(O_Surface, V_S_Emerger);

            iff.InitIFParseSyntaxS(O_Sleep_Solo, V_S_Duerme);
            iff.InitIFParseSyntaxS(O_Sleep_Solo, V_S_Dormir);

            iff.InitIFParseSyntaxS(O_Sleep, V_S_Duerme, O_Item_Sleepable);
            iff.InitIFParseSyntaxS(O_Sleep, V_S_Dormir, O_Item_Sleepable);
            iff.InitIFParseSyntaxS(O_Sleep, V_S_Duerme, P_S_En, O_Item_Sleepable);
            iff.InitIFParseSyntaxS(O_Sleep, V_S_Dormir, P_S_En, O_Item_Sleepable);
            iff.InitIFParseSyntaxS(O_Sleep, V_S_Duerme, P_S_Sobre, O_Item_Sleepable);
            iff.InitIFParseSyntaxS(O_Sleep, V_S_Dormir, P_S_Sobre, O_Item_Sleepable);

            iff.InitIFParseSyntaxS(O_Scatter_At, V_S_Distribue, O_Item_Scatterable, P_S_Sobre, O_Item_ScatterTarget);
            iff.InitIFParseSyntaxS(O_Scatter_At, V_S_Distribuir, O_Item_Scatterable, P_S_Sobre, O_Item_ScatterTarget);
            iff.InitIFParseSyntaxS(O_Scatter_At, V_S_Distribue, O_Item_Scatterable, P_S_En, O_Item_ScatterTarget);
            iff.InitIFParseSyntaxS(O_Scatter_At, V_S_Distribuir, O_Item_Scatterable, P_S_En, O_Item_ScatterTarget);

            iff.InitIFParseSyntaxS(O_Charge, VN_S_Carga, O_Item_Loadable);
            iff.InitIFParseSyntaxS(O_Charge, V_S_Cargar, O_Item_Loadable);

            iff.InitIFParseSyntaxS(O_Charge_With, VN_S_Carga, O_Item_Loadable, P_S_Con, O_Item_LoadTool);
            iff.InitIFParseSyntaxS(O_Charge_With, V_S_Cargar, O_Item_Loadable, P_S_Con, O_Item_LoadTool);

            iff.InitIFParseSyntaxS(O_Get_Out, V_S_Escapa, P_S_De, O_Item_Climboutable);
            iff.InitIFParseSyntaxS(O_Get_Out, V_S_Escapar, P_S_De, O_Item_Climboutable);
            iff.InitIFParseSyntaxS(O_Get_Out, V_S_Escapa, P_S_Del, O_Item_Climboutable);
            iff.InitIFParseSyntaxS(O_Get_Out, V_S_Escapar, P_S_Del, O_Item_Climboutable);
            iff.InitIFParseSyntaxS(O_Get_Out, V_S_Abandona, P_S_De, O_Item_Climboutable);
            iff.InitIFParseSyntaxS(O_Get_Out, V_S_Abandonar, P_S_De, O_Item_Climboutable);
            iff.InitIFParseSyntaxS(O_Get_Out, V_S_Abandona, P_S_Del, O_Item_Climboutable);
            iff.InitIFParseSyntaxS(O_Get_Out, V_S_Abandonar, P_S_Del, O_Item_Climboutable);

            iff.InitIFParseSyntaxS(O_Grease_At, V_S_Engresa, O_Item_Greaseable, P_S_Sobre, O_Item_GreaseTarget);
            iff.InitIFParseSyntaxS(O_Grease_At, V_S_Engresar, O_Item_Greaseable, P_S_Sobre, O_Item_GreaseTarget);
            iff.InitIFParseSyntaxS(O_Grease_At, V_S_Engresa, O_Item_Greaseable, P_S_En, O_Item_GreaseTarget);
            iff.InitIFParseSyntaxS(O_Grease_At, V_S_Engresar, O_Item_Greaseable, P_S_En, O_Item_GreaseTarget);
            iff.InitIFParseSyntaxS(O_Grease_At, V_S_Unta, O_Item_Greaseable, P_S_Sobre, O_Item_GreaseTarget);
            iff.InitIFParseSyntaxS(O_Grease_At, V_S_Untar, O_Item_Greaseable, P_S_Sobre, O_Item_GreaseTarget);
            iff.InitIFParseSyntaxS(O_Grease_At, V_S_Unta, O_Item_Greaseable, P_S_En, O_Item_GreaseTarget);
            iff.InitIFParseSyntaxS(O_Grease_At, V_S_Untar, O_Item_Greaseable, P_S_En, O_Item_GreaseTarget);
            iff.InitIFParseSyntaxS(O_Grease_At, V_S_Embadurna, O_Item_Greaseable, P_S_Sobre, O_Item_GreaseTarget);
            iff.InitIFParseSyntaxS(O_Grease_At, V_S_Embadurnar, O_Item_Greaseable, P_S_Sobre, O_Item_GreaseTarget);
            iff.InitIFParseSyntaxS(O_Grease_At, V_S_Embadurna, O_Item_Greaseable, P_S_En, O_Item_GreaseTarget);
            iff.InitIFParseSyntaxS(O_Grease_At, V_S_Embadurnar, O_Item_Greaseable, P_S_En, O_Item_GreaseTarget);

            iff.InitIFParseSyntaxS(O_Rub_At, V_S_Frota, O_Item_Rubable, P_S_Contra, O_Item_RubTarget);
            iff.InitIFParseSyntaxS(O_Rub_At, V_S_Frotar, O_Item_Rubable, P_S_Contra, O_Item_RubTarget);
            iff.InitIFParseSyntaxS(O_Rub_At, V_S_Frota, O_Item_Rubable, P_S_Sobre, O_Item_RubTarget);
            iff.InitIFParseSyntaxS(O_Rub_At, V_S_Frotar, O_Item_Rubable, P_S_Sobre, O_Item_RubTarget);

            iff.InitIFParseSyntaxS(O_Rub_With, V_S_Frota, O_Item_RubTarget, P_S_Con, O_Item_Rubable);
            iff.InitIFParseSyntaxS(O_Rub_With, V_S_Frotar, O_Item_RubTarget, P_S_Con, O_Item_Rubable);

            iff.InitIFParseSyntaxS(O_Stand_Up, V_S_Levantate );
            iff.InitIFParseSyntaxS(O_Stand_Up, V_S_Levantarse );
            iff.InitIFParseSyntaxS(O_Stand_Up, V_S_Ponte, P_S_De, N_S_Pie );
            iff.InitIFParseSyntaxS(O_Stand_Up, V_S_Ponerse, P_S_De, N_S_Pie);
            iff.InitIFParseSyntaxS(O_Stand_Up, V_S_Ponerme, P_S_De, N_S_Pie);

            iff.InitIFParseSyntaxS(O_Pluck, V_S_Desprende, O_Item_Pluckable);
            iff.InitIFParseSyntaxS(O_Pluck, V_S_Desprender, O_Item_Pluckable);

            iff.InitIFParseSyntaxS(O_Smoke, V_S_Fuma, O_Item_Smokeable);
            iff.InitIFParseSyntaxS(O_Smoke, V_S_Fumar, O_Item_Smokeable);

            iff.InitIFParseSyntaxS(O_Stroke, V_S_Acaricia, O_Item_Strokeable);
            iff.InitIFParseSyntaxS(O_Stroke, V_S_Acariciar, O_Item_Strokeable);

            iff.InitIFParseSyntaxS(O_Shake, V_S_Agita, O_Item_Shakeable);
            iff.InitIFParseSyntaxS(O_Shake, V_S_Agitar, O_Item_Shakeable);
            iff.InitIFParseSyntaxS(O_Shake, V_S_Sacude, O_Item_Shakeable);
            iff.InitIFParseSyntaxS(O_Shake, V_S_Sacudir, O_Item_Shakeable);

            iff.InitIFParseSyntaxS(O_Wipe_Off, V_S_Borra, O_Item_Wipeoffable);
            iff.InitIFParseSyntaxS(O_Wipe_Off, V_S_Borrar, O_Item_Wipeoffable);
            iff.InitIFParseSyntaxS(O_Wipe_Off, V_S_Enjuga, O_Item_Wipeoffable);
            iff.InitIFParseSyntaxS(O_Wipe_Off, V_S_Enjugar, O_Item_Wipeoffable);

            iff.InitIFParseSyntaxS(O_Lever_With, V_S_Apalanca, O_Item_Leverable, P_S_Con, O_Item_Leaveable);
            iff.InitIFParseSyntaxS(O_Lever_With, V_S_Apalancar, O_Item_Leverable, P_S_Con, O_Item_Leaveable);

            iff.InitIFParseSyntaxS(O_Lever, V_S_Apalanca, O_Item_Leverable);
            iff.InitIFParseSyntaxS(O_Lever, V_S_Apalancar, O_Item_Leverable);

            iff.InitIFParseSyntaxS(O_Bite, V_S_Morde, O_Item_Biteable);
            iff.InitIFParseSyntaxS(O_Bite, V_S_Morder, O_Item_Biteable);
            iff.InitIFParseSyntaxS(O_Bite, V_S_Morde, P_S_A, O_Item_Biteable);
            iff.InitIFParseSyntaxS(O_Bite, V_S_Morder, P_S_A, O_Item_Biteable);
            iff.InitIFParseSyntaxS(O_Bite, V_S_Morde, P_S_Al, O_Item_Biteable);
            iff.InitIFParseSyntaxS(O_Bite, V_S_Morder, P_S_Al, O_Item_Biteable);

            iff.InitIFParseSyntaxS(O_Dig_Up, V_S_Desenterra, O_Item_Digupable);
            iff.InitIFParseSyntaxS(O_Dig_Up, V_S_Desenterrar, O_Item_Digupable);
            iff.InitIFParseSyntaxS(O_Dig_Up, V_S_Excava, O_Item_Digupable);
            iff.InitIFParseSyntaxS(O_Dig_Up, V_S_Excavar, O_Item_Digupable);

            iff.InitIFParseSyntaxS(O_Blow, V_S_Sopla, O_Item_Blowable);
            iff.InitIFParseSyntaxS(O_Blow, V_S_Soplar, O_Item_Blowable);
            iff.InitIFParseSyntaxS(O_Blow, V_S_Sopla, P_S_Sobre, O_Item_Blowable);
            iff.InitIFParseSyntaxS(O_Blow, V_S_Soplar, P_S_Sobre, O_Item_Blowable);

            iff.InitIFParseSyntaxS(O_Spear_With, V_S_Empala, O_Item_Spearable, P_S_Con, O_Item_SpearTool);
            iff.InitIFParseSyntaxS(O_Spear_With, V_S_Empalar, O_Item_Spearable, P_S_Con, O_Item_SpearTool);

            iff.InitIFParseSyntaxS(O_Spear, V_S_Empala, O_Item_Spearable);
            iff.InitIFParseSyntaxS(O_Spear, V_S_Empalar, O_Item_Spearable);

            iff.InitIFParseSyntaxS(O_Pole, V_S_Impulsa, O_Item_Poleable);
            iff.InitIFParseSyntaxS(O_Pole, V_S_Impulsar, O_Item_Poleable);
            iff.InitIFParseSyntaxS(O_Pole, V_S_Propulsa, O_Item_Poleable);
            iff.InitIFParseSyntaxS(O_Pole, V_S_Propulsar, O_Item_Poleable);
            iff.InitIFParseSyntaxS(O_Pole, V_S_Impulsa, P_S_Con, O_Item_Poleable);
            iff.InitIFParseSyntaxS(O_Pole, V_S_Impulsar, P_S_Con, O_Item_Poleable);
            iff.InitIFParseSyntaxS(O_Pole, V_S_Propulsa, P_S_Con, O_Item_Poleable);
            iff.InitIFParseSyntaxS(O_Pole, V_S_Propulsar, P_S_Con, O_Item_Poleable);

            iff.InitIFParseSyntaxS(O_Soak_With, V_S_Empapa, O_Item_Soakable, P_S_Con, O_Item_SoakItem);
            iff.InitIFParseSyntaxS(O_Soak_With, V_S_Empapar, O_Item_Soakable, P_S_Con, O_Item_SoakItem);

            iff.InitIFParseSyntaxS(O_Yoho, V_S_Yoho);

            iff.InitIFParseSyntaxS(O_Sing, V_S_Canta);
            iff.InitIFParseSyntaxS(O_Sing, V_S_Cantar);

            iff.InitIFParseSyntaxS(O_Pray, V_S_Reza);
            iff.InitIFParseSyntaxS(O_Pray, V_S_Rezar);

            iff.InitIFParseSyntaxS(O_Remember, V_S_Recuerda);
            iff.InitIFParseSyntaxS(O_Remember, V_S_Recordar);

            iff.InitIFParseSyntaxS(O_Transcript, V_S_Transcripcion);
            iff.InitIFParseSyntaxS(O_Transcript, V_S_Registro);
            iff.InitIFParseSyntaxS(O_Transcript, V_S_Historial);
            iff.InitIFParseSyntaxS(O_Transcript, V_S_Descargar, V_S_Transcripcion);
            iff.InitIFParseSyntaxS(O_Transcript, V_S_Descargar, V_S_Registro);
            iff.InitIFParseSyntaxS(O_Transcript, V_S_Descargar, V_S_Historial);

            iff.InitIFParseSyntaxS(O_Share_Transcript, V_S_Compartir, V_S_Transcripcion);
            iff.InitIFParseSyntaxS(O_Share_Transcript, V_S_Compartir, V_S_Registro);
            iff.InitIFParseSyntaxS(O_Share_Transcript, V_S_Compartir, V_S_Historial);

            iff.InitIFParseSyntaxS(O_Empty_At, V_S_Vacia, O_Item_Here, P_S_En, O_Item_PourTarget );
            iff.InitIFParseSyntaxS(O_Empty_At, V_S_Vaciar, O_Item_Here, P_S_En, O_Item_PourTarget);

            iff.InitIFParseSyntaxS(O_Empty_In, V_S_Vacia, O_Item_Here, P_S_Dentro, P_S_De, O_Item_PourTarget);
            iff.InitIFParseSyntaxS(O_Empty_In, V_S_Vaciar, O_Item_Here, P_S_Dentro, P_S_De, O_Item_PourTarget);
            iff.InitIFParseSyntaxS(O_Empty_In, V_S_Vacia, O_Item_Here, P_S_Dentro, O_Item_PourTarget);
            iff.InitIFParseSyntaxS(O_Empty_In, V_S_Vaciar, O_Item_Here, P_S_Dentro, O_Item_PourTarget);


            iff.InitIFParseSyntaxS(O_Empty_Solo, V_S_Vacia, O_Item_Pourable);
            iff.InitIFParseSyntaxS(O_Empty_Solo, V_S_Vaciar, O_Item_Pourable);


            iff.InitIFParseSyntaxS(O_Map, VN_S_Mapa);
            GlobalSpecs.CurrentGame!.IFParseSyntaxS[GlobalSpecs.CurrentGame!.IFParseSyntaxS.Count - 1].IFParseElements[0].Probability = 10.0d;

            /*

                              // iff.InitIFParseSyntaxE(O_Pick, V_E_Pick, O_Item_Pickable);
                              // iff.InitIFParseSyntaxE(O_Get_Out_Solo, V_E_Get, P_E_Out );
                              // iff.InitIFParseSyntaxE(O_Knock, V_E_Knock, O_Item_Knockable);
                              // iff.InitIFParseSyntaxE(O_Stuff_In, VN_E_Stuff, O_Item_Stuffable, P_E_In, O_Item_StuffTarget);
                        // iff.InitIFParseSyntaxE(O_Play, V_E_Play, O_Item_Playable);
                        // iff.InitIFParseSyntaxE(O_Push_Under, V_E_Push, O_Item_Pushunderable, P_E_Under, O_Item_PushunderItem);

                                                                                                                                                                                                                                                        
                                                                                                                                         */
        }
        catch ( Exception ex)
        {

        }
     }

    public void Init_Globals( IF iff )
    {
        // Mandatory for the framework (parser, savegames): indoor parent location, ground, possessions
        iff.L_Indoor = new IFObject(true);

        iff.I_Ground = new IFObject(LocRef.In, iff.L_Indoor, Handle_Indoor_Ground );
        iff.I_Ground.AddNamesG(Sex.male, Article.yes, N_G_Boden);
        iff.I_Ground.AddNamesE(Sex.male, Article.yes, N_E_Ground);
        iff.I_Ground.AddNamesS(Sex.male, Article.yes, N_S_Suelo);

        iff.I_Possessions = new IFObject(LocRef.In, iff.CurrentChar);
        iff.I_Possessions.AddNamesG(Sex.male, Article.yes, N_G_Bestand);
        iff.I_Possessions.AddNamesE(Sex.male, Article.yes, N_E_Possessions);
        iff.I_Possessions.AddNamesS(Sex.male, Article.yes, N_S_Pertenencias);

        iff.L_Outdoor = new IFObject(true);
    }


    public IFWord? NV_E_Plant;
    public IFWord? N_E_Me;
    public IFWord? VN_E_I;
    public IFWord? N_E_Hammer;
    public IFWord? VN_E_Exit;
    public IFWord? VN_E_Board;
    public IFWord? N_E_Ground;
    public IFWord? N_E_Possessions;
    public IFWord? VN_E_Brush;

    public IFWord? VN_E_Surface;

    public IFWord? VN_E_Note;
    public IFWord? VN_E_Lock;
    public IFWord? VN_E_Bow;
    public IFWord?  N_E_Stake;

    public IFWord? VN_E_Dr;


    public IFWord? VN_E_Stuff;
    public IFWord? VN_E_Rake;
    public IFWord? V_E_Gather;
    public IFWord? VN_E_Pole;

    public IFWord? VN_E_Switch;
    public IFWord? NV_E_Paddle;
    public IFWord? NV_E_Row;
    public IFWord? N_E_Rows;
    public IFWord? N_E_Paddles;
    public IFWord? VN_E_Map;
    public IFWord? NV_E_Light;
    public IFWord? V_E_Burn;
    public IFWord? V_E_Illuminate;

    public IFWord? VN_E_Wind;

    public IFWord? Art_E_A;
    public IFWord? Art_E_The;
    public IFWord? VA_E_clean;
    public IFWord? VA_E_empty;

    public IFWord? NV_E_plant;
    public IFWord? V_E_Open;
    public IFWord? V_E_Op;
    public IFWord? V_E_Take;
    public IFWord? V_E_Ta;
    public IFWord? V_E_Help;
    public IFWord? V_E_Hint;
    public IFWord? V_E_Clue;
    public IFWord? V_E_Drop;
    public IFWord? V_E_Examine;
    public IFWord? V_E_Look;
    public IFWord? V_E_L;
    public IFWord? V_E_X;
    public IFWord? V_E_Close;
    public IFWord? V_E_Cl;
    public IFWord? V_E_Eat;
    public IFWord? V_E_Drink;
    public IFWord? V_E_English;
    public IFWord? V_E_Manual;
    public IFWord? V_E_Load;
    public IFWord? V_E_Restore;
    public IFWord? V_E_Charge;
    public IFWord? V_E_Save;
    public IFWord? V_E_Store;
    public IFWord? V_E_Loc;
    public IFWord? V_E_Inv;
    public IFWord? V_E_Inventory;
    public IFWord? V_E_Follow;
    public IFWord? V_E_Go;
    public IFWord? V_E_Swim;
    public IFWord? V_E_North;
    public IFWord? V_E_South;
    public IFWord? V_E_Northeast;
    public IFWord? V_E_East;
    public IFWord? V_E_Southeast;
    public IFWord? V_E_Southwest;
    public IFWord? V_E_West;
    public IFWord? V_E_Northwest;
    public IFWord? V_E_Up;
    public IFWord? V_E_Down;
    public IFWord? V_E_N;
    public IFWord? V_E_NE;
    public IFWord? V_E_E;
    public IFWord? V_E_SE;
    public IFWord? V_E_S;
    public IFWord? V_E_SW;
    public IFWord? V_E_W;
    public IFWord? V_E_NW;
    public IFWord? V_E_U;
    public IFWord? V_E_D;
    public IFWord? V_E_Put;
    public IFWord? V_E_Place;
    public IFWord? V_E_Lay;
    public IFWord? V_E_Options;
    public IFWord? V_E_Info;
    public IFWord? V_E_About;
    public IFWord? V_E_Score;
    public IFWord? V_E_Wait;
    public IFWord? V_E_Undo;
    public IFWord? V_E_Dig;
    public IFWord? V_E_Enter;
    public IFWord? V_E_Fixate;
    public IFWord? VN_E_Bark;
    public IFWord? V_E_Leave;
    public IFWord? V_E_Be;
    public IFWord? V_E_Spin;
    public IFWord? V_E_Words;
    public IFWord? V_E_Credits;
    public IFWord? V_E_Get;
    public IFWord? V_E_Jump;
    public IFWord? V_E_Knock;
    public IFWord? V_E_Kick;
    public IFWord? V_E_Kill;
    public IFWord? V_E_Use;
    public IFWord? V_E_Think;
    public IFWord? V_E_Beat;
    public IFWord? V_E_Hit;
    public IFWord? V_E_Breath;
    public IFWord? V_E_Chop;
    public IFWord? V_E_Compare;
    public IFWord? V_E_Count;
    public IFWord? V_E_Catch;
    public IFWord? V_E_Fill;
    public IFWord? V_E_Pour;
    public IFWord? V_E_Spread;
    public IFWord? V_E_Tip;
    public IFWord? V_E_Activate;
    public IFWord? V_E_Operate;
    public IFWord? V_E_Deactivate;
    public IFWord? VN_E_Fire;
    public IFWord? V_E_Sit;
    public IFWord? V_E_Start;
    public IFWord? V_E_Connect;
    public IFWord? V_E_Repair;
    public IFWord? V_E_Emerge;
    public IFWord? V_E_Rub;
    public IFWord? V_E_Sleep;
    public IFWord? V_E_Scatter;
    public IFWord? V_E_Stand;
    public IFWord? V_E_Z;

    public IFWord? V_E_Deutsch;
    public IFWord? V_E_German;
    public IFWord? V_E_Aleman;
    public IFWord? V_E_Spanisch;
    public IFWord? V_E_Spanish;
    public IFWord? V_E_Espanol;
    public IFWord? V_E_Englisch;
    public IFWord? V_E_Ingles;

    public IFWord? V_E_Test;
    public IFWord? V_E_Push;
    public IFWord? V_E_Poke;
    public IFWord? V_E_Press;
    public IFWord? V_E_Touch;
    public IFWord? V_E_Pull;
    public IFWord? V_E_Disable;
    public IFWord? V_E_Seal;
    public IFWord? V_E_Unwind;
    public IFWord? V_E_Unmoor;
    public IFWord? V_E_Stretch;
    public IFWord? V_E_Lift;
    public IFWord? V_E_Dress;
    public IFWord? V_E_Wear;
    public IFWord? V_E_Undress;
    public IFWord? V_E_Turn;
    public IFWord? V_E_Twist;
    public IFWord? V_E_Roll;
    public IFWord? V_E_Intertwine;
    public IFWord? V_E_Twine;
    public IFWord? V_E_Braid;
   public IFWord? V_E_Stop;
    public IFWord? V_E_Restart;
    public IFWord? V_E_Unlock;
    public IFWord? V_E_Read;
    public IFWord? V_E_R;
    public IFWord? V_E_Climb;
    public IFWord? V_E_Talk;
    public IFWord? V_E_Speak;
    public IFWord? V_E_Untie;
    public IFWord? V_E_Tie;
    public IFWord? NV_E_Shoot;
    public IFWord? V_E_Dance;
    public IFWord? V_E_Stomp;
    public IFWord? V_E_Smear;
    public IFWord? V_E_Grease;
    public IFWord? V_E_Pick;

    public IFWord? V_E_Cut;
    public IFWord? V_E_Cu;
    public IFWord? VN_E_Exits;
    public IFWord? V_E_Give;
    public IFWord? V_E_Kiss;
    public IFWord? V_E_Move;
    public IFWord? V_E_Hold;
    public IFWord? V_E_Show;
    public IFWord? V_E_Smell;
    public IFWord? V_E_Attach;
    public IFWord? V_E_Attack;
    public IFWord? V_E_Break;
    public IFWord? V_E_Ignite;
    public IFWord? V_E_Shine;
    public IFWord? V_E_Extinguish;
    public IFWord? V_E_Listen;
    public IFWord? V_E_Meditate;
    public IFWord? V_E_Search;
    public IFWord? V_E_Throw;

    public IFWord? VN_E_Wrap;
    public IFWord? V_E_Remove;
    public IFWord? V_E_Dive;
    public IFWord? V_E_Dip;
    public IFWord? V_E_Cover;
    public IFWord? V_E_Clap;
    public IFWord? V_E_Applaude;
    public IFWord? V_E_Plug;
    public IFWord? V_E_Pluck;
    public IFWord? V_E_Smoke;
    public IFWord? V_E_Stroke;
    public IFWord? V_E_Wash;

    public IFWord? V_E_Bite;
    public IFWord? V_E_Blow;
    public IFWord? V_E_Lever;
    public IFWord? V_E_Play;
    public IFWord? V_E_Reemmber;
    public IFWord? V_E_Shake;
    public IFWord? V_E_Sing;
    public IFWord? V_E_Soak;
    public IFWord? V_E_Spear;
    public IFWord? V_E_Yoho;
    public IFWord? V_E_Pray;
    public IFWord? V_E_Remember;
    public IFWord? V_E_Transcript;
    public IFWord? V_E_Replay;
    public IFWord? V_E_Download;
    public IFWord? V_E_Share;

    public IFWord? V_E_Launch;
    public IFWord? V_E_Lie;
    public IFWord? V_E_Wipe;
    public IFWord? V_E_Bail;
    public IFWord? V_E_Pry;


    public IFWord? P_E_With;
    public IFWord? P_E_Here;
    public IFWord? P_E_Into;
    public IFWord? P_E_To;
    public IFWord? P_E_Next;
    public IFWord? P_E_By;
    public IFWord? P_E_Beside;
    public IFWord? P_E_Over;
    public IFWord? P_E_Against;
    public IFWord? P_E_Near;
    public IFWord? P_E_Between;
    public IFWord? P_E_Of;
    public IFWord? P_E_Instant;
    public IFWord? P_E_Through;
    public IFWord? P_E_Onto;
    public IFWord? P_E_Around;
    public IFWord? P_E_Aside;
    public IFWord? P_E_Away;
    public IFWord? P_E_Together;
    public IFWord? P_E_Backwards;
    public IFWord? P_E_Back;


    public IFWord? V_S_Agarra;
    public IFWord? V_S_Agarrar;
    public IFWord? V_S_Ayuda;
    public IFWord? V_S_Caer;
    public IFWord? V_S_Coge;
    public IFWord? V_S_Coger;
    public IFWord? V_S_Deja;
    public IFWord? V_S_Dejar;
    public IFWord? V_S_Exam;
    public IFWord? V_S_Examina;
    public IFWord? V_S_Examinar;
    public IFWord? V_S_L;
    public IFWord? V_S_X;
    public IFWord? V_S_Mira;
    public IFWord? V_S_Mirar;
    public IFWord? V_S_Observa;
    public IFWord? V_S_Observar;
    public IFWord? V_S_Pista;
    public IFWord? V_S_Pistas;
    public IFWord? V_S_Pon;
    public IFWord? V_S_Poner;
    public IFWord? V_S_Recoge;
    public IFWord? V_S_Recoger;
    public IFWord? V_S_Suelta;
    public IFWord? V_S_Soltar;
    public IFWord? V_S_Toma;
    public IFWord? V_S_Tomar;
    public IFWord? V_S_Ve;
    public IFWord? V_S_Ir;
    public IFWord? V_S_N;
    public IFWord? V_S_NE;
    public IFWord? V_S_E;
    public IFWord? V_S_Noreste;
    public IFWord? V_S_Norte;
    public IFWord? V_S_Este;

    public IFWord? VP_S_Abajo;
    public IFWord? V_S_Abre;
    public IFWord? V_S_Abrir;
    public IFWord? V_S_Acerca;
    public IFWord? V_S_Ajustes;
    public IFWord? VP_S_Alrededor;
    public IFWord? V_S_Arriba;
    public IFWord? V_S_Atravesa;
    public IFWord? VA_S_baja;
    public IFWord? V_S_Bajar;
    public IFWord? V_S_Atravesar;
    public IFWord? V_S_Cerrar;
    public IFWord? V_S_Cierra;
    public IFWord? VN_S_Tapa;
    public IFWord? V_S_Tapar;
    public IFWord? V_S_Configuracion;
    public IFWord? V_S_Espera;
    public IFWord? V_S_Esperar;
    public IFWord? V_S_I;
    public IFWord? V_S_Info;
    public IFWord? V_S_Informacion;
    public IFWord? V_S_Inv;
    public IFWord? V_S_Inventario;
    public IFWord? V_S_Llevo;
    public IFWord? V_S_Loc;
    public IFWord? V_S_M;
    public IFWord? VN_S_Mi;
    public IFWord? V_S_NO;
    public IFWord? V_S_Noroeste;
    public IFWord? V_S_O;
    public IFWord? V_S_Oeste;
    public IFWord? V_S_Opcion;
    public IFWord? V_S_Opciones;
    public IFWord? V_S_Pasa;
    public IFWord? V_S_Pasar;
    public IFWord? VN_S_Planta;
    public IFWord? V_S_Plantar;
    public IFWord? V_S_Preferencias;
    public IFWord? V_S_Puntos;
    public IFWord? V_S_Puntuacion;
    public IFWord? V_S_S;
    public IFWord? V_S_SE;
    public IFWord? V_S_Seguir;
    public IFWord? V_S_Sigue;
    public IFWord? V_S_SO;
    public IFWord? V_S_Sube;
    public IFWord? V_S_Subir;
    public IFWord? V_S_Sur;
    public IFWord? V_S_U;
    public IFWord? V_S_Up;
    public IFWord? V_S_D;
    public IFWord? V_S_Down;
    public IFWord? V_S_Sureste;
    public IFWord? V_S_Suroeste;
    public IFWord? V_S_Tengo;
    public IFWord? V_S_Tuvo;
    public IFWord? V_S_V;
    public IFWord? V_S_Z;
    public IFWord? V_S_Aleman;
    public IFWord? V_S_Deutsch;
    public IFWord? V_S_Englisch;
    public IFWord? V_S_English;
    public IFWord? V_S_Extender;
    public IFWord? V_S_Extiende;
    public IFWord? V_S_Forzar;
    public IFWord? V_S_Fuerza;
    public IFWord? V_S_German;
    public IFWord? V_S_Ingles;
    public IFWord? V_S_Levanta;
    public IFWord? V_S_Levantar;
    public IFWord? V_S_Mover;
    public IFWord? V_S_Mueve;
    public IFWord? V_S_Nada;
    public IFWord? V_S_Nadar;
    public IFWord? V_S_Tender;
    public IFWord? V_S_Tiende;
    public IFWord? V_S_Tira;
    public IFWord? V_S_Tirar;
    public IFWord? V_S_Apreta;
    public IFWord? V_S_Apretar;
    public IFWord? V_S_Colgar;
    public IFWord? V_S_Cuelga;
    public IFWord? V_S_Coloca;
    public IFWord? V_S_Colocar;
    public IFWord? V_S_Embute;
    public IFWord? V_S_Embutir;
    public IFWord? V_S_Introduce;
    public IFWord? V_S_Introducir;
    public IFWord? V_S_Mete;
    public IFWord? V_S_Meter;
    public IFWord? V_S_Presiona;
    public IFWord? V_S_Presionar;
    public IFWord? V_S_Pulsa;
    public IFWord? V_S_Pulsar;
    public IFWord? V_S_Test;
    public IFWord? V_S_Aparta;
    public IFWord? V_S_Apartar;
    public IFWord? V_S_Bebe;
    public IFWord? V_S_Beber;
    public IFWord? V_S_Bloquea;
    public IFWord? V_S_Bloquear;
    public IFWord? V_S_Come;
    public IFWord? V_S_Comer;
    public IFWord? V_S_Desbloquea;
    public IFWord? V_S_Desbloquear;
    public IFWord? V_S_Empuja;
    public IFWord? V_S_Empujar;
    public IFWord? V_S_Gira;
    public IFWord? V_S_Girar;
    public IFWord? V_S_Haz;
    public IFWord? V_S_Hacer;
    public IFWord? V_S_Arrastrar;
    public IFWord? V_S_Arrastra;

    public IFWord? V_S_Desenrolla;
    public IFWord? V_S_Desenrollar;
    public IFWord? V_S_Sella;
    public IFWord? V_S_Sellar;
    public IFWord? V_S_Trenzar;
    public IFWord? V_S_Trenza;
    public IFWord? V_S_Torcer;
    public IFWord? V_S_Tuerce;
    public IFWord? V_S_Retorcer;
    public IFWord? V_S_Retuerce;
    public IFWord? V_S_Entrelazar;
    public IFWord? V_S_Entrelaza;
    public IFWord? V_S_Enrollar;
    public IFWord? V_S_Enrolla;
    public IFWord? V_S_Lee;
    public IFWord? V_S_Leer;
    public IFWord? V_S_Ponerse;
    public IFWord? V_S_Ponerme;
    public IFWord? V_S_Ponte;
    public IFWord? V_S_Quitarse;
    public IFWord? V_S_Quitarme;
    public IFWord? V_S_Quitate;
    public IFWord? V_S_Saca;
    public IFWord? V_S_Sacar;
    public IFWord? V_S_Toca;
    public IFWord? V_S_Tocar;

    public IFWord? V_S_Ata;
    public IFWord? V_S_Ataca;
    public IFWord? V_S_Atacar;
    public IFWord? V_S_Atar;
    public IFWord? V_S_Anudar;
    public IFWord? V_S_Anuda;
    public IFWord? V_S_Besa;
    public IFWord? V_S_Besar;
    public IFWord? VN_S_Carga;
    public IFWord? V_S_Cargar;
    public IFWord? V_S_Corta;
    public IFWord? V_S_Cortar;
    public IFWord? V_S_Da;
    public IFWord? V_S_Dar;
    public IFWord? V_S_Desata;
    public IFWord? V_S_Desatar;
    public IFWord? V_S_Descender;
    public IFWord? V_S_Desciende;
    public IFWord? V_S_Dispara;
    public IFWord? V_S_Disparar;
    public IFWord? V_S_Ensenale;
    public IFWord? V_S_Ensenar;
    public IFWord? V_S_Guarda;
    public IFWord? V_S_Guardar;
    public IFWord? V_S_Load;
    public IFWord? V_S_Save;
    public IFWord? V_S_Habla;
    public IFWord? V_S_Hablar;
    public IFWord? V_S_Di;
    public IFWord? V_S_Decir;
    public IFWord? V_S_Huele;
    public IFWord? V_S_Manual;
    public IFWord? V_S_Meterse;
    public IFWord? V_S_Meterme;
    public IFWord? V_S_Metete;
    public IFWord? V_S_Mostra;
    public IFWord? V_S_Mostrar;
    public IFWord? V_S_Oler;
    public IFWord? V_S_Reinicia;
    public IFWord? V_S_Reiniciar;
    public IFWord? VN_S_Salidas;
    public IFWord? V_S_Spanish;
    public IFWord? V_S_Spanisch;
    public IFWord? V_S_Espanol;
    public IFWord? V_S_Une;
    public IFWord? V_S_Unir;
    public IFWord? V_S_Suber;
    public IFWord? V_S_Subete;
    public IFWord? V_S_Subirse;
    public IFWord? V_S_Sujeta;
    public IFWord? V_S_Sujetar;
    public IFWord? V_S_Trepa;
    public IFWord? V_S_Trepar;
    public IFWord? V_S_Alumbra;
    public IFWord? V_S_Alumbrar;
    public IFWord? V_S_Apaga;
    public IFWord? V_S_Apagar;
    public IFWord? V_S_Deten;
    public IFWord? V_S_Detener;
    public IFWord? V_S_Busca;
    public IFWord? V_S_Buscar;
    public IFWord? V_S_Cava;
    public IFWord? V_S_Cavar;
    public IFWord? V_S_Deshace;
    public IFWord? V_S_Deshacer;
    public IFWord? V_S_Entra;
    public IFWord? V_S_Entrar;
    public IFWord? V_S_Ascender;
    public IFWord? V_S_Asciende;
    public IFWord? V_S_Escucha;
    public IFWord? V_S_Escuchar;
    public IFWord? V_S_Fija;
    public IFWord? V_S_Fijar;
    public IFWord? V_S_Ilumina;
    public IFWord? V_S_Iluminar;
    public IFWord? V_S_Ladra;
    public IFWord? V_S_Ladrar;
    public IFWord? V_S_Lanza;
    public IFWord? V_S_Lanzar;
    public IFWord? V_S_Medita;
    public IFWord? V_S_Meditar;
    public IFWord? V_S_Registra;
    public IFWord? V_S_Registrar;
    public IFWord? V_S_Rompe;
    public IFWord? V_S_Romper;

    public IFWord? V_S_Cepilla;
    public IFWord? V_S_Cepillar;
    public IFWord? V_S_Compara;
    public IFWord? V_S_Comparar;
    public IFWord? V_S_Creditos;
    public IFWord? V_S_Esta;
    public IFWord? V_S_Estar;
    public IFWord? V_S_Golpea;
    public IFWord? V_S_Golpear;
    public IFWord? V_S_Irse;
    public IFWord? V_S_Lava;
    public IFWord? V_S_Lavar;
    public IFWord? VA_S_limpia;
    public IFWord? V_S_Limpiar;
    public IFWord? V_S_Llama;
    public IFWord? V_S_Llamar;
    public IFWord? V_S_Mata;
    public IFWord? V_S_Matar;
    public IFWord? V_S_Palabras;
    public IFWord? V_S_Patea;
    public IFWord? V_S_Patear;
    public IFWord? V_S_Pensar;
    public IFWord? V_S_Piensa;
    public IFWord? V_S_Respira;
    public IFWord? V_S_Respirar;
    public IFWord? V_S_Sal;
    public IFWord? V_S_Salir;
    public IFWord? V_S_Salta;
    public IFWord? V_S_Saltar;
    public IFWord? V_S_Se;
    public IFWord? V_S_Ser;
    public IFWord? V_S_Trocea;
    public IFWord? V_S_Trocear;
    public IFWord? V_S_Usa;
    public IFWord? V_S_Usar;
    public IFWord? V_S_Vete;
    public IFWord? V_S_Anota;
    public IFWord? V_S_Anotar;
    public IFWord? V_S_Atrapa;
    public IFWord? V_S_Atrapar;
    public IFWord? V_S_Contar;
    public IFWord? V_S_Cuenta;
    public IFWord? VA_S_Llena;
    public IFWord? V_S_Llenar;
    public IFWord? V_S_Echar;
    public IFWord? V_S_Echa;
    public IFWord? V_S_Rastrilla;
    public IFWord? V_S_Rastrillar;
    public IFWord? V_S_Baila;
    public IFWord? V_S_Bailar;
    public IFWord? V_S_Activa;
    public IFWord? V_S_Activar;
    public IFWord? V_S_Acciona;
    public IFWord? V_S_Accionar;
   public IFWord? V_S_Desactiva;
    public IFWord? V_S_Desactivar;
    public IFWord? V_S_Aplaude;
    public IFWord? V_S_Aplaudir;
    public IFWord? V_S_Palmadas;
    public IFWord? V_S_Arranca;
    public IFWord? V_S_Arrancar;
    public IFWord? V_S_Arroja;
    public IFWord? V_S_Arrojar;
    public IFWord? V_S_Conecta;
    public IFWord? V_S_Conectar;
    public IFWord? V_S_Cubre;
    public IFWord? V_S_Cubrir;
    public IFWord? V_S_Encender;
    public IFWord? V_S_Enciende;
    public IFWord? V_S_Prender;
    public IFWord? V_S_Prende;
    public IFWord? V_S_Envuelve;
    public IFWord? V_S_Envolver;
    public IFWord? V_S_Esparce;
    public IFWord? V_S_Esparcir;
    public IFWord? V_S_Estira;
    public IFWord? V_S_Estirar;
    public IFWord? V_S_Extrae;
    public IFWord? V_S_Extraer;
    public IFWord? V_S_Inclinarse;
    public IFWord? V_S_Inclinate;
    public IFWord? V_S_Inicia;
    public IFWord? V_S_Iniciar;
    public IFWord? V_S_Reproduce;
    public IFWord? V_S_Reproducir;
    public IFWord? V_S_Pisotea;
    public IFWord? V_S_Pisotear;
    public IFWord? V_S_Zapatear;
    public IFWord? V_S_Zapatea;
    public IFWord? V_S_Quita;
    public IFWord? V_S_Quitar;
    public IFWord? V_S_Rema;
    public IFWord? V_S_Remar;
    public IFWord? V_S_Repara;
    public IFWord? V_S_Reparar;
    public IFWord? V_S_Sentarse;
    public IFWord? V_S_Sentarme;
    public IFWord? V_S_Sientate;
    public IFWord? V_S_Sumerge;
    public IFWord? V_S_Sumergir;
    public IFWord? V_S_Unta;
    public IFWord? V_S_Untar;
    public IFWord? V_S_Verter;
    public IFWord? V_S_Vierte;
    public IFWord? V_S_Volcar;
    public IFWord? V_S_Vuelca;
    public IFWord? V_S_Zambullete;
    public IFWord? V_S_Zambullirse;
    public IFWord? V_S_Zambullirme;
    public IFWord? V_S_Sumergirse;
    public IFWord? V_S_Sumergirme;
    public IFWord? V_S_Sumergete;
    public IFWord? V_S_Subirme;
    public IFWord? V_S_Bucea;
    public IFWord? V_S_Bucear;
   public IFWord? V_S_Abandona;
    public IFWord? V_S_Abandonar;
    public IFWord? V_S_Acaricia;
    public IFWord? V_S_Acariciar;
    public IFWord? V_S_Agita;
    public IFWord? V_S_Agitar;
    public IFWord? V_S_Sacudir;
    public IFWord? V_S_Sacude;
    public IFWord? V_S_Apalanca;
    public IFWord? V_S_Apalancar;
    public IFWord? V_S_Borra;
    public IFWord? V_S_Borrar;
    public IFWord? V_S_Canta;
    public IFWord? V_S_Cantar;
    public IFWord? V_S_Desenterra;
    public IFWord? V_S_Desenterrar;
    public IFWord? V_S_Desprende;
    public IFWord? V_S_Desprender;
    public IFWord? V_S_Distribue;
    public IFWord? V_S_Distribuir;
    public IFWord? V_S_Dormir;
    public IFWord? V_S_Duerme;
    public IFWord? V_S_Embadurna;
    public IFWord? V_S_Embadurnar;
    public IFWord? V_S_Emerge;
    public IFWord? V_S_Emerger;
    public IFWord? V_S_Empala;
    public IFWord? V_S_Empalar;
    public IFWord? V_S_Empapa;
    public IFWord? V_S_Empapar;
    public IFWord? V_S_Enchufa;
    public IFWord? V_S_Enchufar;
    public IFWord? V_S_Engresa;
    public IFWord? V_S_Engresar;
    public IFWord? V_S_Enjuga;
    public IFWord? V_S_Enjugar;
    public IFWord? V_S_Escapa;
    public IFWord? V_S_Escapar;
    public IFWord? V_S_Excava;
    public IFWord? V_S_Excavar;
    public IFWord? V_S_Frota;

    public IFWord? V_S_Frotar;
    public IFWord? V_S_Fuma;
    public IFWord? V_S_Fumar;
    public IFWord? V_S_Historial;
    public IFWord? V_S_Impulsa;
    public IFWord? V_S_Impulsar;
    public IFWord? V_S_Levantarse;
    public IFWord? V_S_Levantate;
    public IFWord? V_S_Morde;
    public IFWord? V_S_Morder;
    public IFWord? V_S_Propulsa;
    public IFWord? V_S_Propulsar;
    public IFWord? V_S_Recordar;
    public IFWord? V_S_Recuerda;
    public IFWord? V_S_Registro;
    public IFWord? V_S_Reza;
    public IFWord? V_S_Rezar;
    public IFWord? V_S_Sopla;
    public IFWord? V_S_Soplar;
    public IFWord? V_S_Tapona;
    public IFWord? V_S_Taponar;
    public IFWord? V_S_Transcripcion;
    public IFWord? V_S_Descargar;
    public IFWord? V_S_Compartir;

    public IFWord? V_S_Tumbarse;
    public IFWord? V_S_Tumbarme;
    public IFWord? V_S_Tumbate;
    public IFWord? V_S_Vacia;
    public IFWord? V_S_Vaciar;
    public IFWord? V_S_Yoho;


    public IFWord? A_S_actual;
    public IFWord? A_S_contraria;

    public IFWord? N_S_Juego;
    public IFWord? N_S_Pertenencias;
    public IFWord? N_S_Suelo;
    public IFWord? VN_S_Lugar;
    public IFWord? N_S_Partida;
    public IFWord? N_S_Patada;
    public IFWord? VN_S_Mapa;
    public IFWord? N_S_Pie;
    public IFWord? N_S_Sentido;
    public IFWord? V_S_Vuelta;
    public IFWord? V_S_Vueltas;
    public IFWord? N_S_Yo;
    public IFWord? N_S_Martillo;


    public IFWord? P_S_De;
    public IFWord? P_S_Algo;
    public IFWord? P_S_Del;
    public IFWord? P_S_A;
    public IFWord? P_S_Adherida;
    public IFWord? P_S_Adherido;
    public IFWord? P_S_Adheridas;
    public IFWord? P_S_Adheridos;
    public IFWord? P_S_Aqui;
    public IFWord? P_S_En;
    public IFWord? P_S_Cerca;
    public IFWord? P_S_Encima;
    public IFWord? P_S_Pegada;
    public IFWord? P_S_Pegadas;
    public IFWord? P_S_Pegado;
    public IFWord? P_S_Pegados;
    public IFWord? P_S_Sobre;

    public IFWord? P_S_Debajo;
    public IFWord? P_S_Dentro;
    public IFWord? P_S_Detras;

    public IFWord? P_S_Colgo;
    public IFWord? P_S_Lo;
    public IFWord? P_S_Que;
    public IFWord? P_S_Al;
    public IFWord? P_S_Por;
    public IFWord? P_S_Con;
    public IFWord? P_S_Hacia;
    public IFWord? P_S_Lado;
    public IFWord? P_S_Contra;
    public IFWord? P_S_Junto;
    public IFWord? P_S_Hasta;
    public IFWord? P_S_Entre;
    public IFWord? P_S_Para;
    public IFWord? P_S_Sacarlo;
    public IFWord? P_S_Y;


    public void Init_Spanish_Dictionary(IF iff)
    {
        try
        {
            V_S_Agarra = iff.InitIFWordSpanish("agarra", WordType.verb);
            V_S_Agarrar = iff.InitIFWordSpanish("agarrar", WordType.verb, Predicted.yes);
            V_S_Ayuda = iff.InitIFWordSpanish("ayuda", WordType.verb);
            V_S_Caer = iff.InitIFWordSpanish("caer", WordType.verb, Predicted.yes);
            V_S_Coge = iff.InitIFWordSpanish("coge", WordType.verb);
            V_S_Coger = iff.InitIFWordSpanish("coger", WordType.verb, Predicted.yes);
            V_S_Deja = iff.InitIFWordSpanish("deja", WordType.verb);
            V_S_Dejar = iff.InitIFWordSpanish("dejar", WordType.verb, Predicted.yes);
            V_S_Exam = iff.InitIFWordSpanish("exam", WordType.verb);
            V_S_Examina = iff.InitIFWordSpanish("examina", WordType.verb);
            V_S_Examinar = iff.InitIFWordSpanish("examinar", WordType.verb, Predicted.yes);
            V_S_L = iff.InitIFWordSpanish("l", WordType.verb);
            V_S_X = iff.InitIFWordSpanish("x", WordType.verb);
            V_S_Mira = iff.InitIFWordSpanish("mira", WordType.verb);
            V_S_Mirar = iff.InitIFWordSpanish("mirar", WordType.verb, Predicted.yes);
            V_S_Observa = iff.InitIFWordSpanish("observa", WordType.verb);
            V_S_Observar = iff.InitIFWordSpanish("observar", WordType.verb, Predicted.yes);
            V_S_Pista = iff.InitIFWordSpanish("pista", WordType.verb);
            V_S_Pistas = iff.InitIFWordSpanish("pistas", WordType.verb, Predicted.yes);
            V_S_Pon = iff.InitIFWordSpanish("pon", WordType.verb);
            V_S_Poner = iff.InitIFWordSpanish("poner", WordType.verb, Predicted.yes);
            V_S_Recoge = iff.InitIFWordSpanish("recoge", WordType.verb);
            V_S_Recoger = iff.InitIFWordSpanish("recoger", WordType.verb, Predicted.yes);
            V_S_Suelta = iff.InitIFWordSpanish("suelta", WordType.verb);
            V_S_Soltar = iff.InitIFWordSpanish("soltar", WordType.verb, Predicted.yes);
            V_S_Toma = iff.InitIFWordSpanish("toma", WordType.verb);
            V_S_Tomar = iff.InitIFWordSpanish("tomar", WordType.verb, Predicted.yes);
            V_S_Ve = iff.InitIFWordSpanish("ve", WordType.verb);
            V_S_Ir = iff.InitIFWordSpanish("ir", WordType.verb, Predicted.yes);
            V_S_N = iff.InitIFWordSpanish("n", WordType.verb);
            V_S_NE = iff.InitIFWordSpanish("ne", WordType.verb);
            V_S_E = iff.InitIFWordSpanish("e", WordType.verb);
            V_S_Noreste = iff.InitIFWordSpanish("noreste", WordType.verb, Predicted.yes);
            V_S_Norte = iff.InitIFWordSpanish("norte", WordType.verb, Predicted.yes);
            V_S_Este = iff.InitIFWordSpanish("este", WordType.verb, Predicted.yes);
            VP_S_Abajo = iff.InitIFWordSpanish("abajo", WordType.verb | WordType.prep, Predicted.yes);
            V_S_Abre = iff.InitIFWordSpanish("abre", WordType.verb);
            V_S_Abrir = iff.InitIFWordSpanish("abrir", WordType.verb, Predicted.yes);
            V_S_Acerca = iff.InitIFWordSpanish("acerca", WordType.verb, Predicted.yes);
            V_S_Ajustes = iff.InitIFWordSpanish("ajustes", WordType.verb, Predicted.yes);
            VP_S_Alrededor = iff.InitIFWordSpanish("alrededor", WordType.verb | WordType.prep, Predicted.yes);
            V_S_Arriba = iff.InitIFWordSpanish("arriba", WordType.verb, Predicted.yes);
            V_S_Atravesa = iff.InitIFWordSpanish("atraviesa", WordType.verb);
            V_S_Bajar = iff.InitIFWordSpanish("bajar", WordType.verb, Predicted.yes);
            V_S_Atravesar = iff.InitIFWordSpanish("atravesar", WordType.verb, Predicted.yes);
            V_S_Cerrar = iff.InitIFWordSpanish("cerrar", WordType.verb, Predicted.yes);
            V_S_Cierra = iff.InitIFWordSpanish("cierra", WordType.verb);
            V_S_Tapar = iff.InitIFWordSpanish("tapar", WordType.verb, Predicted.yes);
            VN_S_Tapa = iff.InitIFWordSpanish("tapa", WordType.verb | WordType.noun );
            V_S_Configuracion = iff.InitIFWordSpanish("configuración", WordType.verb, Predicted.yes);
            V_S_Espera = iff.InitIFWordSpanish("espera", WordType.verb);
            V_S_Esperar = iff.InitIFWordSpanish("esperar", WordType.verb, Predicted.yes);
            V_S_I = iff.InitIFWordSpanish("i", WordType.verb);
            V_S_Info = iff.InitIFWordSpanish("info", WordType.verb);
            V_S_Informacion = iff.InitIFWordSpanish("información", WordType.verb, Predicted.yes);
            V_S_Inv = iff.InitIFWordSpanish("inv", WordType.verb);
            V_S_Inventario = iff.InitIFWordSpanish("inventario", WordType.verb, Predicted.yes);
            V_S_Llevo = iff.InitIFWordSpanish("llevo", WordType.verb, Predicted.yes);
            V_S_Loc = iff.InitIFWordSpanish("loc", WordType.verb, Predicted.yes);
            V_S_M = iff.InitIFWordSpanish("m", WordType.verb);
            VN_S_Mi = iff.InitIFWordSpanish("mí", WordType.verb | WordType.noun, Sex.male);
            V_S_NO = iff.InitIFWordSpanish("no", WordType.verb);
            V_S_Noroeste = iff.InitIFWordSpanish("noroeste", WordType.verb, Predicted.yes);
            V_S_O = iff.InitIFWordSpanish("o", WordType.verb);
            V_S_Oeste = iff.InitIFWordSpanish("oeste", WordType.verb, Predicted.yes);
            V_S_Opcion = iff.InitIFWordSpanish("opción", WordType.verb);
            V_S_Opciones = iff.InitIFWordSpanish("opciones", WordType.verb);
            V_S_Pasa = iff.InitIFWordSpanish("pasa", WordType.verb);
            V_S_Pasar = iff.InitIFWordSpanish("pasar", WordType.verb, Predicted.yes);
            VN_S_Planta = iff.InitIFWordSpanish("planta", WordType.verb | WordType.noun, Sex.female);
            V_S_Plantar = iff.InitIFWordSpanish("plantar", WordType.verb, Predicted.yes);
            V_S_Preferencias = iff.InitIFWordSpanish("preferencias", WordType.verb);
            V_S_Puntos = iff.InitIFWordSpanish("puntos", WordType.verb);
            V_S_Puntuacion = iff.InitIFWordSpanish("puntuación", WordType.verb, Predicted.yes);
            V_S_S = iff.InitIFWordSpanish("s", WordType.verb);
            V_S_SE = iff.InitIFWordSpanish("se", WordType.verb);
            V_S_Seguir = iff.InitIFWordSpanish("seguir", WordType.verb, Predicted.yes);
            V_S_Sigue = iff.InitIFWordSpanish("sigue", WordType.verb);
            V_S_SO = iff.InitIFWordSpanish("so", WordType.verb);
            V_S_Sube = iff.InitIFWordSpanish("sube", WordType.verb);
            V_S_Subir = iff.InitIFWordSpanish("subir", WordType.verb, Predicted.yes);
            V_S_Sur = iff.InitIFWordSpanish("sur", WordType.verb);
            V_S_U = iff.InitIFWordSpanish("u", WordType.verb);
            V_S_Up = iff.InitIFWordSpanish("up", WordType.verb);
            V_S_D = iff.InitIFWordSpanish("d", WordType.verb);
            V_S_Down = iff.InitIFWordSpanish("down", WordType.verb);
            V_S_Sureste = iff.InitIFWordSpanish("sureste", WordType.verb, Predicted.yes);
            V_S_Suroeste = iff.InitIFWordSpanish("suroeste", WordType.verb, Predicted.yes);
            V_S_Tengo = iff.InitIFWordSpanish("tengo", WordType.verb);
            V_S_Tuvo = iff.InitIFWordSpanish("tuvo", WordType.verb);
            V_S_V = iff.InitIFWordSpanish("v", WordType.verb);
            V_S_Z = iff.InitIFWordSpanish("z", WordType.verb);
            V_S_Aleman = iff.InitIFWordSpanish("alemán", WordType.verb, Predicted.yes);
            V_S_Deutsch = iff.InitIFWordSpanish("deutsch", WordType.verb);
            V_S_Englisch = iff.InitIFWordSpanish("englisch", WordType.verb);
            V_S_English = iff.InitIFWordSpanish("english", WordType.verb);
            V_S_Extender = iff.InitIFWordSpanish("extender", WordType.verb, Predicted.yes);
            V_S_Extiende = iff.InitIFWordSpanish("extiende", WordType.verb);
            V_S_Forzar = iff.InitIFWordSpanish("forzar", WordType.verb, Predicted.yes);
            V_S_Fuerza = iff.InitIFWordSpanish("fuerza", WordType.verb);
            V_S_German = iff.InitIFWordSpanish("german", WordType.verb);
            V_S_Ingles = iff.InitIFWordSpanish("inglés", WordType.verb, Predicted.yes);
            V_S_Levanta = iff.InitIFWordSpanish("levanta", WordType.verb);
            V_S_Levantar = iff.InitIFWordSpanish("levantar", WordType.verb, Predicted.yes);
            V_S_Mover = iff.InitIFWordSpanish("mover", WordType.verb, Predicted.yes);
            V_S_Mueve = iff.InitIFWordSpanish("mueve", WordType.verb);
            V_S_Nada = iff.InitIFWordSpanish("nada", WordType.verb);
            V_S_Nadar = iff.InitIFWordSpanish("nadar", WordType.verb, Predicted.yes);
            V_S_Tender = iff.InitIFWordSpanish("tender", WordType.verb, Predicted.yes);
            V_S_Tiende = iff.InitIFWordSpanish("tiende", WordType.verb);
            V_S_Tira = iff.InitIFWordSpanish("tira", WordType.verb);
            V_S_Tirar = iff.InitIFWordSpanish("tirar", WordType.verb, Predicted.yes);
            V_S_Arrastrar = iff.InitIFWordSpanish("arrastrar", WordType.verb, Predicted.yes);
            V_S_Arrastra = iff.InitIFWordSpanish("arrastra", WordType.verb);
            V_S_Apreta = iff.InitIFWordSpanish("aprieta", WordType.verb);
            V_S_Apretar = iff.InitIFWordSpanish("apretar", WordType.verb, Predicted.yes);
            V_S_Colgar = iff.InitIFWordSpanish("colgar", WordType.verb, Predicted.yes);
            V_S_Cuelga = iff.InitIFWordSpanish("cuelga", WordType.verb);
            V_S_Coloca = iff.InitIFWordSpanish("coloca", WordType.verb);
            V_S_Colocar = iff.InitIFWordSpanish("colocar", WordType.verb, Predicted.yes);
            V_S_Embute = iff.InitIFWordSpanish("embute", WordType.verb);
            V_S_Embutir = iff.InitIFWordSpanish("embutir", WordType.verb, Predicted.yes);
            V_S_Introduce = iff.InitIFWordSpanish("introduce", WordType.verb);
            V_S_Introducir = iff.InitIFWordSpanish("introducir", WordType.verb, Predicted.yes);
            V_S_Mete = iff.InitIFWordSpanish("mete", WordType.verb);
            V_S_Meter = iff.InitIFWordSpanish("meter", WordType.verb, Predicted.yes);
            V_S_Presiona = iff.InitIFWordSpanish("presiona", WordType.verb);
            V_S_Presionar = iff.InitIFWordSpanish("presionar", WordType.verb, Predicted.yes);
            V_S_Pulsa = iff.InitIFWordSpanish("pulsa", WordType.verb);
            V_S_Pulsar = iff.InitIFWordSpanish("pulsar", WordType.verb, Predicted.yes);
            V_S_Test = iff.InitIFWordSpanish("test", WordType.verb);
            V_S_Aparta = iff.InitIFWordSpanish("aparta", WordType.verb);
            V_S_Apartar = iff.InitIFWordSpanish("apartar", WordType.verb, Predicted.yes);
            V_S_Bebe = iff.InitIFWordSpanish("bebe", WordType.verb);
            V_S_Beber = iff.InitIFWordSpanish("beber", WordType.verb, Predicted.yes);
            V_S_Bloquea = iff.InitIFWordSpanish("bloquea", WordType.verb);
            V_S_Bloquear = iff.InitIFWordSpanish("bloquear", WordType.verb, Predicted.yes);
            V_S_Come = iff.InitIFWordSpanish("come", WordType.verb);
            V_S_Comer = iff.InitIFWordSpanish("comer", WordType.verb, Predicted.yes);
            V_S_Desbloquea = iff.InitIFWordSpanish("desbloquea", WordType.verb);
            V_S_Desbloquear = iff.InitIFWordSpanish("desbloquear", WordType.verb, Predicted.yes);
            V_S_Empuja = iff.InitIFWordSpanish("empuja", WordType.verb);
            V_S_Empujar = iff.InitIFWordSpanish("empujar", WordType.verb, Predicted.yes);
            V_S_Gira = iff.InitIFWordSpanish("gira", WordType.verb);
            V_S_Girar = iff.InitIFWordSpanish("girar", WordType.verb, Predicted.yes);
            V_S_Hacer = iff.InitIFWordSpanish("hacer", WordType.verb, Predicted.yes);
            V_S_Haz = iff.InitIFWordSpanish("haz", WordType.verb);
            V_S_Desenrolla = iff.InitIFWordSpanish("desenrolla", WordType.verb);
            V_S_Desenrollar = iff.InitIFWordSpanish("desenrollar", WordType.verb, Predicted.yes);
            V_S_Sella = iff.InitIFWordSpanish("sella", WordType.verb);
            V_S_Sellar = iff.InitIFWordSpanish("sellar", WordType.verb, Predicted.yes);

            V_S_Trenzar = iff.InitIFWordSpanish("trenzar", WordType.verb, Predicted.yes);
            V_S_Trenza = iff.InitIFWordSpanish("trenza", WordType.verb);
            V_S_Torcer = iff.InitIFWordSpanish("torcer", WordType.verb, Predicted.yes);
            V_S_Tuerce = iff.InitIFWordSpanish("tuerce", WordType.verb);
            V_S_Retorcer = iff.InitIFWordSpanish("retorcer", WordType.verb, Predicted.yes);
            V_S_Retuerce = iff.InitIFWordSpanish("retuero", WordType.verb);
            V_S_Entrelazar = iff.InitIFWordSpanish("entrelazar", WordType.verb, Predicted.yes);
            V_S_Entrelaza = iff.InitIFWordSpanish("entrelaza", WordType.verb);
            V_S_Enrollar = iff.InitIFWordSpanish("enrollar", WordType.verb, Predicted.yes);
            V_S_Enrolla = iff.InitIFWordSpanish("enrolla", WordType.verb);

            V_S_Lee = iff.InitIFWordSpanish("lee", WordType.verb);
            V_S_Leer = iff.InitIFWordSpanish("leer", WordType.verb, Predicted.yes);
            V_S_Ponerse = iff.InitIFWordSpanish("ponerse", WordType.verb);
            V_S_Ponerme = iff.InitIFWordSpanish("ponerme", WordType.verb, Predicted.yes);
            V_S_Ponte = iff.InitIFWordSpanish("ponte", WordType.verb);
            V_S_Quitarse = iff.InitIFWordSpanish("quitarse", WordType.verb );
            V_S_Quitarme = iff.InitIFWordSpanish("quitarme", WordType.verb, Predicted.yes);
            V_S_Quitate = iff.InitIFWordSpanish("quítate", WordType.verb);
            V_S_Saca = iff.InitIFWordSpanish("saca", WordType.verb);
            V_S_Sacar = iff.InitIFWordSpanish("sacar", WordType.verb, Predicted.yes);
            V_S_Toca = iff.InitIFWordSpanish("toca", WordType.verb);
            V_S_Tocar = iff.InitIFWordSpanish("tocar", WordType.verb, Predicted.yes);
            V_S_Ata = iff.InitIFWordSpanish("ata", WordType.verb);
            V_S_Ataca = iff.InitIFWordSpanish("ataca", WordType.verb);
            V_S_Atacar = iff.InitIFWordSpanish("atacar", WordType.verb, Predicted.yes);
            V_S_Atar = iff.InitIFWordSpanish("atar", WordType.verb, Predicted.yes);
            V_S_Anudar = iff.InitIFWordSpanish("anudar", WordType.verb, Predicted.yes);
            V_S_Anuda = iff.InitIFWordSpanish("anuda", WordType.verb);
            V_S_Besa = iff.InitIFWordSpanish("besa", WordType.verb);
            V_S_Besar = iff.InitIFWordSpanish("besar", WordType.verb, Predicted.yes);
            VN_S_Carga = iff.InitIFWordSpanish("carga", WordType.verb | WordType.noun, Sex.female);
            V_S_Cargar = iff.InitIFWordSpanish("cargar", WordType.verb, Predicted.yes);
            V_S_Corta = iff.InitIFWordSpanish("corta", WordType.verb);
            V_S_Cortar = iff.InitIFWordSpanish("cortar", WordType.verb, Predicted.yes);
            V_S_Da = iff.InitIFWordSpanish("da", WordType.verb);
            V_S_Dar = iff.InitIFWordSpanish("dar", WordType.verb, Predicted.yes);
            V_S_Desata = iff.InitIFWordSpanish("desata", WordType.verb);
            V_S_Desatar = iff.InitIFWordSpanish("desatar", WordType.verb, Predicted.yes);
            V_S_Descender = iff.InitIFWordSpanish("descender", WordType.verb, Predicted.yes);
            V_S_Desciende = iff.InitIFWordSpanish("desciende", WordType.verb);
            V_S_Dispara = iff.InitIFWordSpanish("dispara", WordType.verb);
            V_S_Disparar = iff.InitIFWordSpanish("disparar", WordType.verb, Predicted.yes);
            V_S_Ensenale = iff.InitIFWordSpanish("enséñale", WordType.verb);
            V_S_Ensenar = iff.InitIFWordSpanish("enseñar", WordType.verb, Predicted.yes);
            V_S_Guarda = iff.InitIFWordSpanish("guarda", WordType.verb);
            V_S_Guardar = iff.InitIFWordSpanish("guardar", WordType.verb, Predicted.yes);
            V_S_Load = iff.InitIFWordSpanish("load", WordType.verb, Predicted.yes);
            V_S_Save = iff.InitIFWordSpanish("save", WordType.verb, Predicted.yes);
            V_S_Habla = iff.InitIFWordSpanish("habla", WordType.verb);
            V_S_Hablar = iff.InitIFWordSpanish("hablar", WordType.verb, Predicted.yes);
            V_S_Di = iff.InitIFWordSpanish("di", WordType.verb);
            V_S_Decir = iff.InitIFWordSpanish("decir", WordType.verb, Predicted.yes);
            V_S_Huele = iff.InitIFWordSpanish("huele", WordType.verb);
            V_S_Manual = iff.InitIFWordSpanish("manual", WordType.verb, Predicted.yes);
            V_S_Meterse = iff.InitIFWordSpanish("meterse", WordType.verb );
            V_S_Meterme = iff.InitIFWordSpanish("meterme", WordType.verb, Predicted.yes);
            V_S_Metete = iff.InitIFWordSpanish("métete", WordType.verb);
            V_S_Mostra = iff.InitIFWordSpanish("muestra", WordType.verb);
            V_S_Mostrar = iff.InitIFWordSpanish("mostrar", WordType.verb, Predicted.yes);
            V_S_Oler = iff.InitIFWordSpanish("oler", WordType.verb, Predicted.yes);
            V_S_Reinicia = iff.InitIFWordSpanish("reinicia", WordType.verb);
            V_S_Reiniciar = iff.InitIFWordSpanish("reiniciar", WordType.verb, Predicted.yes);
            VN_S_Salidas = iff.InitIFWordSpanish("salidas", WordType.verb | WordType.noun, Sex.female_pl, Predicted.yes);
            V_S_Spanisch = iff.InitIFWordSpanish("spanisch", WordType.verb);
            V_S_Spanish = iff.InitIFWordSpanish("spanish", WordType.verb);
            V_S_Espanol = iff.InitIFWordSpanish("español", WordType.verb);
            V_S_Une = iff.InitIFWordSpanish("une", WordType.verb);
            V_S_Unir = iff.InitIFWordSpanish("unir", WordType.verb, Predicted.yes);
            V_S_Subete = iff.InitIFWordSpanish("súbete", WordType.verb);
            V_S_Subirse = iff.InitIFWordSpanish("subirse", WordType.verb);
            V_S_Sujeta = iff.InitIFWordSpanish("sujeta", WordType.verb);
            V_S_Sujetar = iff.InitIFWordSpanish("sujetar", WordType.verb, Predicted.yes);
            V_S_Trepa = iff.InitIFWordSpanish("trepa", WordType.verb);
            V_S_Trepar = iff.InitIFWordSpanish("trepar", WordType.verb, Predicted.yes);
            V_S_Alumbra = iff.InitIFWordSpanish("alumbra", WordType.verb);
            V_S_Alumbrar = iff.InitIFWordSpanish("alumbrar", WordType.verb, Predicted.yes);
            V_S_Apaga = iff.InitIFWordSpanish("apaga", WordType.verb);
            V_S_Apagar = iff.InitIFWordSpanish("apagar", WordType.verb, Predicted.yes);
            V_S_Detener = iff.InitIFWordSpanish("detener", WordType.verb, Predicted.yes);
            V_S_Deten = iff.InitIFWordSpanish("detén", WordType.verb);
            V_S_Busca = iff.InitIFWordSpanish("busca", WordType.verb);
            V_S_Buscar = iff.InitIFWordSpanish("buscar", WordType.verb, Predicted.yes);
            V_S_Cava = iff.InitIFWordSpanish("cava", WordType.verb);
            V_S_Cavar = iff.InitIFWordSpanish("cavar", WordType.verb, Predicted.yes);
            V_S_Deshace = iff.InitIFWordSpanish("deshace", WordType.verb);
            V_S_Deshacer = iff.InitIFWordSpanish("deshacer", WordType.verb, Predicted.yes);
            V_S_Entra = iff.InitIFWordSpanish("entra", WordType.verb);
            V_S_Entrar = iff.InitIFWordSpanish("entrar", WordType.verb, Predicted.yes);
            V_S_Ascender = iff.InitIFWordSpanish("ascender", WordType.verb, Predicted.yes);
            V_S_Asciende = iff.InitIFWordSpanish("asciende", WordType.verb);
            V_S_Escucha = iff.InitIFWordSpanish("escucha", WordType.verb);
            V_S_Escuchar = iff.InitIFWordSpanish("escuchar", WordType.verb, Predicted.yes);
            V_S_Fija = iff.InitIFWordSpanish("fija", WordType.verb);
            V_S_Fijar = iff.InitIFWordSpanish("fijar", WordType.verb, Predicted.yes);
            V_S_Ilumina = iff.InitIFWordSpanish("ilumina", WordType.verb);
            V_S_Iluminar = iff.InitIFWordSpanish("iluminar", WordType.verb, Predicted.yes);
            V_S_Ladra = iff.InitIFWordSpanish("ladra", WordType.verb);
            V_S_Ladrar = iff.InitIFWordSpanish("ladrar", WordType.verb, Predicted.yes);
            V_S_Lanza = iff.InitIFWordSpanish("lanza", WordType.verb);
            V_S_Lanzar = iff.InitIFWordSpanish("lanzar", WordType.verb, Predicted.yes);
            V_S_Medita = iff.InitIFWordSpanish("medita", WordType.verb);
            V_S_Meditar = iff.InitIFWordSpanish("meditar", WordType.verb, Predicted.yes);
            V_S_Registra = iff.InitIFWordSpanish("registra", WordType.verb);
            V_S_Registrar = iff.InitIFWordSpanish("registrar", WordType.verb, Predicted.yes);
            V_S_Rompe = iff.InitIFWordSpanish("rompe", WordType.verb);
            V_S_Romper = iff.InitIFWordSpanish("romper", WordType.verb, Predicted.yes);
            V_S_Cepilla = iff.InitIFWordSpanish("cepilla", WordType.verb);
            V_S_Cepillar = iff.InitIFWordSpanish("cepillar", WordType.verb, Predicted.yes);
            V_S_Compara = iff.InitIFWordSpanish("compara", WordType.verb);
            V_S_Comparar = iff.InitIFWordSpanish("comparar", WordType.verb, Predicted.yes);
            V_S_Creditos = iff.InitIFWordSpanish("créditos", WordType.verb, Predicted.yes);
            V_S_Esta = iff.InitIFWordSpanish("está", WordType.verb);
            V_S_Estar = iff.InitIFWordSpanish("estar", WordType.verb, Predicted.yes);
            V_S_Golpea = iff.InitIFWordSpanish("golpea", WordType.verb);
            V_S_Golpear = iff.InitIFWordSpanish("golpear", WordType.verb, Predicted.yes);
            V_S_Irse = iff.InitIFWordSpanish("irse", WordType.verb, Predicted.yes);
            V_S_Lava = iff.InitIFWordSpanish("lava", WordType.verb);
            V_S_Lavar = iff.InitIFWordSpanish("lavar", WordType.verb, Predicted.yes);
            VA_S_limpia = iff.InitIFWordSpanish("limpia", WordType.verb | WordType.adjective);
            V_S_Limpiar = iff.InitIFWordSpanish("limpiar", WordType.verb, Predicted.yes);
            V_S_Llama = iff.InitIFWordSpanish("llama", WordType.verb);
            V_S_Llamar = iff.InitIFWordSpanish("llamar", WordType.verb, Predicted.yes);
            V_S_Mata = iff.InitIFWordSpanish("mata", WordType.verb);
            V_S_Matar = iff.InitIFWordSpanish("matar", WordType.verb, Predicted.yes);
            V_S_Palabras = iff.InitIFWordSpanish("palabras", WordType.verb);
            V_S_Patea = iff.InitIFWordSpanish("patea", WordType.verb);
            V_S_Patear = iff.InitIFWordSpanish("patear", WordType.verb, Predicted.yes);
            V_S_Pensar = iff.InitIFWordSpanish("pensar", WordType.verb, Predicted.yes);
            V_S_Piensa = iff.InitIFWordSpanish("piensa", WordType.verb);
            V_S_Respira = iff.InitIFWordSpanish("respira", WordType.verb);
            V_S_Respirar = iff.InitIFWordSpanish("respirar", WordType.verb, Predicted.yes);
            V_S_Sal = iff.InitIFWordSpanish("sal", WordType.verb);
            V_S_Salir = iff.InitIFWordSpanish("salir", WordType.verb, Predicted.yes);
            V_S_Salta = iff.InitIFWordSpanish("salta", WordType.verb);
            V_S_Saltar = iff.InitIFWordSpanish("saltar", WordType.verb, Predicted.yes);
            V_S_Ser = iff.InitIFWordSpanish("ser", WordType.verb, Predicted.yes);
            V_S_Trocea = iff.InitIFWordSpanish("trocea", WordType.verb);
            V_S_Trocear = iff.InitIFWordSpanish("trocear", WordType.verb, Predicted.yes);
            V_S_Usa = iff.InitIFWordSpanish("usa", WordType.verb);
            V_S_Usar = iff.InitIFWordSpanish("usar", WordType.verb, Predicted.yes);
            V_S_Vete = iff.InitIFWordSpanish("vete", WordType.verb);
            V_S_Anota = iff.InitIFWordSpanish("anota", WordType.verb);
            V_S_Anotar = iff.InitIFWordSpanish("anotar", WordType.verb, Predicted.yes);
            V_S_Atrapa = iff.InitIFWordSpanish("atrapa", WordType.verb);
            V_S_Atrapar = iff.InitIFWordSpanish("atrapar", WordType.verb, Predicted.yes);
            V_S_Contar = iff.InitIFWordSpanish("contar", WordType.verb, Predicted.yes);
            V_S_Cuenta = iff.InitIFWordSpanish("cuenta", WordType.verb);
            VA_S_Llena = iff.InitIFWordSpanish("llena", WordType.verb | WordType.adjective);
            V_S_Llenar = iff.InitIFWordSpanish("llenar", WordType.verb, Predicted.yes);
            V_S_Echa = iff.InitIFWordSpanish("echa", WordType.verb);
            V_S_Echar = iff.InitIFWordSpanish("echar", WordType.verb, Predicted.yes);
            V_S_Rastrilla = iff.InitIFWordSpanish("rastrilla", WordType.verb);
            V_S_Rastrillar = iff.InitIFWordSpanish("rastrillar", WordType.verb, Predicted.yes);
            V_S_Baila = iff.InitIFWordSpanish("baila", WordType.verb);
            V_S_Bailar = iff.InitIFWordSpanish("bailar", WordType.verb, Predicted.yes);
            V_S_Activa = iff.InitIFWordSpanish("activa", WordType.verb);
            V_S_Desactiva = iff.InitIFWordSpanish("desactiva", WordType.verb);
            V_S_Desactivar = iff.InitIFWordSpanish("desactivar", WordType.verb, Predicted.yes);
            V_S_Activar = iff.InitIFWordSpanish("activar", WordType.verb, Predicted.yes);
            V_S_Acciona = iff.InitIFWordSpanish("acciona", WordType.verb);
            V_S_Accionar = iff.InitIFWordSpanish("accionar", WordType.verb, Predicted.yes);
            V_S_Aplaude = iff.InitIFWordSpanish("aplaude", WordType.verb);
            V_S_Aplaudir = iff.InitIFWordSpanish("aplaudir", WordType.verb, Predicted.yes);
            V_S_Palmadas = iff.InitIFWordSpanish("palmadas", WordType.verb );
            V_S_Arranca = iff.InitIFWordSpanish("arranca", WordType.verb);
            V_S_Arrancar = iff.InitIFWordSpanish("arrancar", WordType.verb, Predicted.yes);
            V_S_Arroja = iff.InitIFWordSpanish("arroja", WordType.verb);
            V_S_Arrojar = iff.InitIFWordSpanish("arrojar", WordType.verb, Predicted.yes);
            V_S_Conecta = iff.InitIFWordSpanish("conecta", WordType.verb);
            V_S_Conectar = iff.InitIFWordSpanish("conectar", WordType.verb, Predicted.yes);
            V_S_Cubre = iff.InitIFWordSpanish("cubre", WordType.verb);
            V_S_Cubrir = iff.InitIFWordSpanish("cubrir", WordType.verb, Predicted.yes);
            V_S_Encender = iff.InitIFWordSpanish("encender", WordType.verb, Predicted.yes);
            V_S_Enciende = iff.InitIFWordSpanish("enciende", WordType.verb);
            V_S_Prende = iff.InitIFWordSpanish("prende", WordType.verb);
            V_S_Prender = iff.InitIFWordSpanish("prender", WordType.verb, Predicted.yes);
            V_S_Envuelve = iff.InitIFWordSpanish("envuelve", WordType.verb);
            V_S_Envolver = iff.InitIFWordSpanish("envolver", WordType.verb, Predicted.yes);
            V_S_Esparce = iff.InitIFWordSpanish("esparce", WordType.verb);
            V_S_Esparcir = iff.InitIFWordSpanish("esparcir", WordType.verb, Predicted.yes);
            V_S_Estira = iff.InitIFWordSpanish("estira", WordType.verb);
            V_S_Estirar = iff.InitIFWordSpanish("estirar", WordType.verb, Predicted.yes);
            V_S_Extrae = iff.InitIFWordSpanish("extrae", WordType.verb);
            V_S_Extraer = iff.InitIFWordSpanish("extraer", WordType.verb, Predicted.yes);
            V_S_Inclinarse = iff.InitIFWordSpanish("inclinarse", WordType.verb, Predicted.yes);
            V_S_Inclinate = iff.InitIFWordSpanish("inclínate", WordType.verb);
            V_S_Inicia = iff.InitIFWordSpanish("inicia", WordType.verb);
            V_S_Iniciar = iff.InitIFWordSpanish("iniciar", WordType.verb, Predicted.yes);
            V_S_Reproduce = iff.InitIFWordSpanish("reproduce", WordType.verb );
            V_S_Reproducir = iff.InitIFWordSpanish("reproducir", WordType.verb, Predicted.yes);
            V_S_Pisotea = iff.InitIFWordSpanish("pisotea", WordType.verb);
            V_S_Pisotear = iff.InitIFWordSpanish("pisotear", WordType.verb, Predicted.yes);
            V_S_Zapatear = iff.InitIFWordSpanish("zapatear", WordType.verb, Predicted.yes);
            V_S_Zapatea = iff.InitIFWordSpanish("zapatea", WordType.verb, Predicted.yes);
            V_S_Quita = iff.InitIFWordSpanish("quita", WordType.verb);
            V_S_Quitar = iff.InitIFWordSpanish("quitar", WordType.verb, Predicted.yes);
            V_S_Rema = iff.InitIFWordSpanish("rema", WordType.verb);
            V_S_Remar = iff.InitIFWordSpanish("remar", WordType.verb, Predicted.yes);
            V_S_Repara = iff.InitIFWordSpanish("repara", WordType.verb);
            V_S_Reparar = iff.InitIFWordSpanish("reparar", WordType.verb, Predicted.yes);
            V_S_Sentarse = iff.InitIFWordSpanish("sentarse", WordType.verb);
            V_S_Sentarme = iff.InitIFWordSpanish("sentarme", WordType.verb, Predicted.yes);
            V_S_Sientate = iff.InitIFWordSpanish("siéntate", WordType.verb);
            V_S_Sumerge = iff.InitIFWordSpanish("sumerge", WordType.verb);
            V_S_Sumergir = iff.InitIFWordSpanish("sumergir", WordType.verb, Predicted.yes);
            V_S_Unta = iff.InitIFWordSpanish("unta", WordType.verb);
            V_S_Untar = iff.InitIFWordSpanish("untar", WordType.verb, Predicted.yes);
            V_S_Verter = iff.InitIFWordSpanish("verter", WordType.verb, Predicted.yes);
            V_S_Vierte = iff.InitIFWordSpanish("vierte", WordType.verb);
            V_S_Vuelca = iff.InitIFWordSpanish("vuelca", WordType.verb);
            V_S_Volcar = iff.InitIFWordSpanish("volcar", WordType.verb, Predicted.yes);
            V_S_Zambullete = iff.InitIFWordSpanish("zambúllete", WordType.verb);
            V_S_Zambullirse = iff.InitIFWordSpanish("zambullirse", WordType.verb );
            V_S_Zambullirme = iff.InitIFWordSpanish("zambullirme", WordType.verb, Predicted.yes);
            V_S_Sumergirse = iff.InitIFWordSpanish("sumergirse", WordType.verb);
            V_S_Sumergirme = iff.InitIFWordSpanish("sumergirme", WordType.verb, Predicted.yes);
            V_S_Sumergete = iff.InitIFWordSpanish("sumergete", WordType.verb);
            V_S_Subirme = iff.InitIFWordSpanish("subirme", WordType.verb, Predicted.yes);
            V_S_Bucea = iff.InitIFWordSpanish("bucea", WordType.verb );
            V_S_Bucear = iff.InitIFWordSpanish("bucear", WordType.verb, Predicted.yes);

            V_S_Abandona = iff.InitIFWordSpanish("abandona", WordType.verb);
            V_S_Abandonar = iff.InitIFWordSpanish("abandonar", WordType.verb, Predicted.yes);
            V_S_Acaricia = iff.InitIFWordSpanish("acaricia", WordType.verb);
            V_S_Acariciar = iff.InitIFWordSpanish("acariciar", WordType.verb, Predicted.yes);
            V_S_Agita = iff.InitIFWordSpanish("agita", WordType.verb);
            V_S_Agitar = iff.InitIFWordSpanish("agitar", WordType.verb, Predicted.yes);
            V_S_Sacudir = iff.InitIFWordSpanish("sacudir", WordType.verb, Predicted.yes);
            V_S_Sacude = iff.InitIFWordSpanish("sacude", WordType.verb);
            V_S_Apalanca = iff.InitIFWordSpanish("apalanca", WordType.verb);
            V_S_Apalancar = iff.InitIFWordSpanish("apalancar", WordType.verb, Predicted.yes);
            V_S_Borra = iff.InitIFWordSpanish("borra", WordType.verb);
            V_S_Borrar = iff.InitIFWordSpanish("borrar", WordType.verb, Predicted.yes);
            V_S_Canta = iff.InitIFWordSpanish("canta", WordType.verb);
            V_S_Cantar = iff.InitIFWordSpanish("cantar", WordType.verb, Predicted.yes);
            V_S_Desenterra = iff.InitIFWordSpanish("desentierra", WordType.verb);
            V_S_Desenterrar = iff.InitIFWordSpanish("desenterrar", WordType.verb, Predicted.yes);
            V_S_Desprende = iff.InitIFWordSpanish("desprende", WordType.verb);
            V_S_Desprender = iff.InitIFWordSpanish("desprender", WordType.verb, Predicted.yes);
            V_S_Distribue = iff.InitIFWordSpanish("distribuye", WordType.verb);
            V_S_Distribuir = iff.InitIFWordSpanish("distribuir", WordType.verb, Predicted.yes);
            V_S_Dormir = iff.InitIFWordSpanish("dormir", WordType.verb, Predicted.yes);
            V_S_Duerme = iff.InitIFWordSpanish("duerme", WordType.verb);
            V_S_Embadurna = iff.InitIFWordSpanish("embadurna", WordType.verb);
            V_S_Embadurnar = iff.InitIFWordSpanish("embadurnar", WordType.verb, Predicted.yes);
            V_S_Emerge = iff.InitIFWordSpanish("emerge", WordType.verb);
            V_S_Emerger = iff.InitIFWordSpanish("emerger", WordType.verb, Predicted.yes);
            V_S_Empala = iff.InitIFWordSpanish("empala", WordType.verb);
            V_S_Empalar = iff.InitIFWordSpanish("empalar", WordType.verb, Predicted.yes);
            V_S_Empapa = iff.InitIFWordSpanish("empapa", WordType.verb);
            V_S_Empapar = iff.InitIFWordSpanish("empapar", WordType.verb, Predicted.yes);
            V_S_Enchufa = iff.InitIFWordSpanish("enchufa", WordType.verb);
            V_S_Enchufar = iff.InitIFWordSpanish("enchufar", WordType.verb, Predicted.yes);
            V_S_Engresa = iff.InitIFWordSpanish("engrasa", WordType.verb);
            V_S_Engresar = iff.InitIFWordSpanish("engrasar", WordType.verb, Predicted.yes);
            V_S_Enjuga = iff.InitIFWordSpanish("enjuga", WordType.verb);
            V_S_Enjugar = iff.InitIFWordSpanish("enjugar", WordType.verb, Predicted.yes);
            V_S_Escapa = iff.InitIFWordSpanish("escapa", WordType.verb);
            V_S_Escapar = iff.InitIFWordSpanish("escapar", WordType.verb, Predicted.yes);
            V_S_Excava = iff.InitIFWordSpanish("excava", WordType.verb);
            V_S_Excavar = iff.InitIFWordSpanish("excavar", WordType.verb, Predicted.yes);
            V_S_Frota = iff.InitIFWordSpanish("frota", WordType.verb );
            V_S_Frotar = iff.InitIFWordSpanish("frotar", WordType.verb, Predicted.yes);
            V_S_Fuma = iff.InitIFWordSpanish("fuma", WordType.verb);
            V_S_Fumar = iff.InitIFWordSpanish("fumar", WordType.verb, Predicted.yes);
            V_S_Historial = iff.InitIFWordSpanish("historial", WordType.verb, Predicted.yes);
            V_S_Impulsa = iff.InitIFWordSpanish("impulsa", WordType.verb);
            V_S_Impulsar = iff.InitIFWordSpanish("impulsar", WordType.verb, Predicted.yes);

            V_S_Levantarse = iff.InitIFWordSpanish("levantarse", WordType.verb, Predicted.yes);
            V_S_Levantate = iff.InitIFWordSpanish("levántate", WordType.verb);
            V_S_Morde = iff.InitIFWordSpanish("muerde", WordType.verb);
            V_S_Morder = iff.InitIFWordSpanish("morder", WordType.verb, Predicted.yes);
            V_S_Propulsa = iff.InitIFWordSpanish("propulsa", WordType.verb);
            V_S_Propulsar = iff.InitIFWordSpanish("propulsar", WordType.verb, Predicted.yes);
            V_S_Recordar = iff.InitIFWordSpanish("recordar", WordType.verb, Predicted.yes);
            V_S_Recuerda = iff.InitIFWordSpanish("recuerda", WordType.verb);
            V_S_Registro = iff.InitIFWordSpanish("registro", WordType.verb);
            V_S_Reza = iff.InitIFWordSpanish("reza", WordType.verb);
            V_S_Rezar = iff.InitIFWordSpanish("rezar", WordType.verb, Predicted.yes);
            V_S_Sopla = iff.InitIFWordSpanish("sopla", WordType.verb);
            V_S_Soplar = iff.InitIFWordSpanish("soplar", WordType.verb, Predicted.yes);
            V_S_Tapona = iff.InitIFWordSpanish("tapona", WordType.verb);
            V_S_Taponar = iff.InitIFWordSpanish("taponar", WordType.verb, Predicted.yes);
            V_S_Transcripcion = iff.InitIFWordSpanish("transcripción", WordType.verb, Predicted.yes);
            V_S_Descargar = iff.InitIFWordSpanish("descargar", WordType.verb, Predicted.yes);
            V_S_Compartir = iff.InitIFWordSpanish("compartir", WordType.verb, Predicted.yes);
            V_S_Tumbarse = iff.InitIFWordSpanish("tumbarse", WordType.verb );
            V_S_Tumbarme = iff.InitIFWordSpanish("tumbarme", WordType.verb, Predicted.yes);
            V_S_Tumbate = iff.InitIFWordSpanish("túmbate", WordType.verb);
            V_S_Vacia = iff.InitIFWordSpanish("vacía", WordType.verb);
            V_S_Vaciar = iff.InitIFWordSpanish("vaciar", WordType.verb, Predicted.yes);
            V_S_Yoho = iff.InitIFWordSpanish("yoho", WordType.verb, Predicted.yes);

            N_S_Juego = iff.InitIFWordSpanish("juego", WordType.noun, Sex.male);
            N_S_Pertenencias = iff.InitIFWordSpanish("pertenencias", WordType.noun, Sex.male);
            N_S_Suelo = iff.InitIFWordSpanish("suelo", WordType.noun, Sex.male);
            VN_S_Lugar = iff.InitIFWordSpanish("lugar", WordType.noun | WordType.verb, Sex.male);
            N_S_Partida = iff.InitIFWordSpanish("partida", WordType.noun, Sex.female);
            N_S_Patada = iff.InitIFWordSpanish("patada", WordType.noun, Sex.female);
            VN_S_Mapa = iff.InitIFWordSpanish("mapa", WordType.verb | WordType.noun, Sex.male, Predicted.yes);
            N_S_Pie = iff.InitIFWordSpanish("pie", WordType.noun, Sex.male);
            N_S_Sentido = iff.InitIFWordSpanish("sentido", WordType.noun, Sex.male);
            V_S_Vuelta = iff.InitIFWordSpanish("vuelta", WordType.verb);
            V_S_Vueltas = iff.InitIFWordSpanish("vueltas", WordType.verb);
            N_S_Yo = iff.InitIFWordSpanish("yo", WordType.noun, Sex.male);
            N_S_Martillo = iff.InitIFWordSpanish("martillo", WordType.noun, Sex.male);


            A_S_actual = iff.InitIFWordSpanish("actual", "actual", "actuales", "actuales", WordType.adjective);
            A_S_contraria = iff.InitIFWordSpanish("contraria", WordType.adjective);
            VA_S_baja = iff.InitIFWordSpanish("baja", WordType.verb | WordType.adjective, Predicted.yes);


            P_S_De = iff.InitIFWordSpanish("de", WordType.prep);
            P_S_Algo = iff.InitIFWordSpanish("algo", WordType.prep);
            P_S_Del = iff.InitIFWordSpanish("del", WordType.prep);
            P_S_En = iff.InitIFWordSpanish("en", WordType.prep);
            P_S_Cerca = iff.InitIFWordSpanish("cerca", WordType.prep);
            P_S_Encima = iff.InitIFWordSpanish("encima", WordType.prep);
            P_S_A = iff.InitIFWordSpanish("a", WordType.prep);
            P_S_Aqui = iff.InitIFWordSpanish("aquí", WordType.prep);
            P_S_Sobre = iff.InitIFWordSpanish("sobre", WordType.prep);
            P_S_Adherida = iff.InitIFWordSpanish("adherida", WordType.prep);
            P_S_Adherido = iff.InitIFWordSpanish("adherido", WordType.prep);
            P_S_Adheridas = iff.InitIFWordSpanish("adheridas", WordType.prep);
            P_S_Adheridos = iff.InitIFWordSpanish("adheridos", WordType.prep);
            P_S_Pegada = iff.InitIFWordSpanish("pegada", WordType.prep);
            P_S_Pegado = iff.InitIFWordSpanish("pegado", WordType.prep);
            P_S_Pegadas = iff.InitIFWordSpanish("pegadas", WordType.prep);
            P_S_Pegados = iff.InitIFWordSpanish("pegados", WordType.prep);
            P_S_Debajo = iff.InitIFWordSpanish("debajo", WordType.prep);
            P_S_Dentro = iff.InitIFWordSpanish("dentro", WordType.prep);
            P_S_Detras = iff.InitIFWordSpanish("detrás", WordType.prep);
            P_S_Colgo = iff.InitIFWordSpanish("colgó", WordType.prep);
            P_S_Lo = iff.InitIFWordSpanish("lo", WordType.prep);
            P_S_Que = iff.InitIFWordSpanish("que", WordType.prep);
            P_S_Al = iff.InitIFWordSpanish("al", WordType.prep);
            P_S_Por = iff.InitIFWordSpanish("por", WordType.prep);
            P_S_Con = iff.InitIFWordSpanish("con", WordType.prep);
            P_S_Contra = iff.InitIFWordSpanish("contra", WordType.prep);
            P_S_Junto = iff.InitIFWordSpanish("junto", WordType.prep);
            P_S_Lado = iff.InitIFWordSpanish("lado", WordType.prep);
            P_S_Hacia = iff.InitIFWordSpanish("hacia", WordType.prep);
            P_S_Hasta = iff.InitIFWordSpanish("hasta", WordType.prep);
            P_S_Entre = iff.InitIFWordSpanish("entre", WordType.prep);
            P_S_Para = iff.InitIFWordSpanish("para", WordType.prep);
            P_S_Sacarlo = iff.InitIFWordSpanish("sacarlo", WordType.prep);
            P_S_Y = iff.InitIFWordSpanish("y", WordType.prep);

            Art_S_Un = iff.InitIFWordSpanish("un", WordType.article);
            Art_S_Una = iff.InitIFWordSpanish("una", WordType.article);
            Art_S_Unos = iff.InitIFWordSpanish("unos", WordType.article);
            Art_S_Unas = iff.InitIFWordSpanish("unas", WordType.article);
            Art_S_La = iff.InitIFWordSpanish("la", WordType.article);
            Art_S_El = iff.InitIFWordSpanish("el", WordType.article);
            Art_S_Las = iff.InitIFWordSpanish("las", WordType.article);
            Art_S_Los = iff.InitIFWordSpanish("los", WordType.article);
        }
        catch (Exception ex)
        {
            GlobalSpecs.AddLog("Init_Spanish_Dictionary: " + ex.Message, ProtMode.Crisp);

        }
    }
    public void Init_English_Dictionary( IF iff)
    {
        try
        {
            Art_E_The = iff.InitIFWordEnglish("the", WordType.article);
            Art_E_A = iff.InitIFWordEnglish("a", WordType.article);

            VA_E_clean = iff.InitIFWordEnglish("clean", WordType.verb | WordType.adjective, Predicted.yes);
            VA_E_empty = iff.InitIFWordEnglish("empty", WordType.adjective | WordType.verb, Predicted.yes );

            iff.InitIFWordEnglish("he", WordType.pronoun, Sex.male);
            iff.InitIFWordEnglish("him", WordType.pronoun, Sex.male);
            iff.InitIFWordEnglish("her", WordType.pronoun, Sex.female);
            iff.InitIFWordEnglish("she", WordType.pronoun, Sex.female);
            iff.InitIFWordEnglish("it", WordType.pronoun, Sex.neuter);
            iff.InitIFWordEnglish("them", WordType.pronoun, Sex.male_pl);


            NV_E_Plant = iff.InitIFWordEnglish("plant", WordType.noun | WordType.verb, Predicted.yes);
            N_E_Me = iff.InitIFWordEnglish("me", WordType.noun);
            VN_E_I = iff.InitIFWordEnglish("I", WordType.noun | WordType.verb);
            N_E_Hammer = iff.InitIFWordEnglish("hammer", WordType.noun);
            VN_E_Exit = iff.InitIFWordEnglish("exit", WordType.noun | WordType.verb, Predicted.yes);
            VN_E_Board = iff.InitIFWordEnglish("board", WordType.verb | WordType.noun, Predicted.yes);
            N_E_Ground = iff.InitIFWordEnglish("ground", WordType.noun);
            N_E_Possessions = iff.InitIFWordEnglish("possessions", WordType.noun);
            VN_E_Brush = iff.InitIFWordEnglish("brush", WordType.verb | WordType.noun, Predicted.yes);
            VN_E_Surface = iff.InitIFWordEnglish("surface", WordType.noun | WordType.verb, Predicted.yes);


            VN_E_Note = iff.InitIFWordEnglish("note", WordType.noun | WordType.verb, Predicted.yes);
            VN_E_Lock = iff.InitIFWordEnglish("lock", WordType.noun);
            VN_E_Dr = iff.InitIFWordEnglish("Dr", WordType.verb | WordType.noun, Predicted.yes);
            VN_E_Bow = iff.InitIFWordEnglish("bow", WordType.verb | WordType.noun, Predicted.yes);
            N_E_Stake = iff.InitIFWordEnglish("stake", WordType.verb | WordType.noun, Predicted.yes);

            VN_E_Stuff = iff.InitIFWordEnglish("stuff", WordType.verb | WordType.noun, Predicted.yes);
            VN_E_Rake = iff.InitIFWordEnglish("rake", WordType.noun | WordType.verb, Predicted.yes);
            V_E_Gather = iff.InitIFWordEnglish("gather", WordType.noun | WordType.verb, Predicted.yes);

            VN_E_Switch = iff.InitIFWordEnglish("switch", WordType.verb | WordType.noun, Predicted.yes);
            NV_E_Paddle = iff.InitIFWordEnglish("paddle", WordType.verb | WordType.noun, Predicted.yes);
            NV_E_Row = iff.InitIFWordEnglish("row", WordType.verb | WordType.noun, Predicted.yes);
            N_E_Rows = iff.InitIFWordEnglish("rows", WordType.verb | WordType.noun);
            N_E_Paddles = iff.InitIFWordEnglish("paddles", WordType.verb | WordType.noun);
            VN_E_Map = iff.InitIFWordEnglish("map", WordType.noun | WordType.verb, Predicted.yes);
            NV_E_Light = iff.InitIFWordEnglish("light", WordType.noun | WordType.verb, Predicted.yes);
            V_E_Burn = iff.InitIFWordEnglish("burn", WordType.verb, Predicted.yes);
            V_E_Illuminate = iff.InitIFWordEnglish("illuminate", WordType.verb, Predicted.yes);

            VN_E_Wind = iff.InitIFWordEnglish("wind", WordType.verb | WordType.noun, Predicted.yes);

            V_E_Spin = iff.InitIFWordEnglish("spin", WordType.verb, Predicted.yes);
            V_E_Take = iff.InitIFWordEnglish("take", WordType.verb, Predicted.yes);
            V_E_Ta = iff.InitIFWordEnglish("ta", WordType.verb);
            V_E_Remember = iff.InitIFWordEnglish("remember", WordType.verb, Predicted.yes);
            V_E_Transcript = iff.InitIFWordEnglish("transcript", WordType.verb, Predicted.yes);
            V_E_Replay = iff.InitIFWordEnglish("replay", WordType.verb, Predicted.yes);
            V_E_Download = iff.InitIFWordEnglish("download", WordType.verb, Predicted.yes);
            V_E_Share = iff.InitIFWordEnglish("share", WordType.verb, Predicted.yes);
            V_E_Help = iff.InitIFWordEnglish("help", WordType.verb, Predicted.yes);
            V_E_Hint = iff.InitIFWordEnglish("hint", WordType.verb, Predicted.yes);
            V_E_Clue = iff.InitIFWordEnglish("clue", WordType.verb, Predicted.yes);
            V_E_Drop = iff.InitIFWordEnglish("drop", WordType.verb, Predicted.yes);
            V_E_Examine = iff.InitIFWordEnglish("examine", WordType.verb, Predicted.yes);
            V_E_Look = iff.InitIFWordEnglish("look", WordType.verb, Predicted.yes);
            V_E_L = iff.InitIFWordEnglish("l", WordType.verb);
            V_E_Loc = iff.InitIFWordEnglish("loc", WordType.verb, Predicted.yes);
            V_E_Inv = iff.InitIFWordEnglish("inv", WordType.verb);
            V_E_Inventory = iff.InitIFWordEnglish("inventory", WordType.verb, Predicted.yes);
            V_E_X = iff.InitIFWordEnglish("x", WordType.verb);
            V_E_Open = iff.InitIFWordEnglish("open", WordType.verb, Predicted.yes);
            V_E_Op = iff.InitIFWordEnglish("op", WordType.verb);
            V_E_Close = iff.InitIFWordEnglish("close", WordType.verb, Predicted.yes);
            V_E_Cl = iff.InitIFWordEnglish("cl", WordType.verb);
            V_E_Eat = iff.InitIFWordEnglish("eat", WordType.verb, Predicted.yes);
            V_E_Drink = iff.InitIFWordEnglish("drink", WordType.verb, Predicted.yes);
            V_E_Go = iff.InitIFWordEnglish("go", WordType.verb, Predicted.yes);
            V_E_Follow = iff.InitIFWordEnglish("follow", WordType.verb, Predicted.yes);
            V_E_Swim = iff.InitIFWordEnglish("swim", WordType.verb, Predicted.yes);
            V_E_North = iff.InitIFWordEnglish("north", WordType.verb, Predicted.yes);
            V_E_South = iff.InitIFWordEnglish("south", WordType.verb, Predicted.yes);
            V_E_Northeast = iff.InitIFWordEnglish("northeast", WordType.verb, Predicted.yes);
            V_E_East = iff.InitIFWordEnglish("east", WordType.verb, Predicted.yes);
            V_E_Southeast = iff.InitIFWordEnglish("southeast", WordType.verb, Predicted.yes);
            V_E_Southwest = iff.InitIFWordEnglish("southwest", WordType.verb, Predicted.yes);
            V_E_West = iff.InitIFWordEnglish("west", WordType.verb, Predicted.yes);
            V_E_Northwest = iff.InitIFWordEnglish("northwest", WordType.verb, Predicted.yes);
            V_E_Up = iff.InitIFWordEnglish("up", WordType.verb, Predicted.yes);
            V_E_Down = iff.InitIFWordEnglish("down", WordType.verb, Predicted.yes);
            V_E_N = iff.InitIFWordEnglish("n", WordType.verb);
            V_E_S = iff.InitIFWordEnglish("s", WordType.verb);
            V_E_NE = iff.InitIFWordEnglish("ne", WordType.verb, Predicted.yes);
            V_E_E = iff.InitIFWordEnglish("e", WordType.verb);
            V_E_SE = iff.InitIFWordEnglish("se", WordType.verb, Predicted.yes);
            V_E_SW = iff.InitIFWordEnglish("sw", WordType.verb, Predicted.yes);
            V_E_W = iff.InitIFWordEnglish("w", WordType.verb);
            V_E_NW = iff.InitIFWordEnglish("nw", WordType.verb, Predicted.yes);
            V_E_U = iff.InitIFWordEnglish("u", WordType.verb);
            V_E_D = iff.InitIFWordEnglish("d", WordType.verb);
            V_E_Put = iff.InitIFWordEnglish("put", WordType.verb, Predicted.yes);
            V_E_Place = iff.InitIFWordEnglish("place", WordType.verb, Predicted.yes);
            V_E_Lay = iff.InitIFWordEnglish("lay", WordType.verb, Predicted.yes);
            V_E_Unlock = iff.InitIFWordEnglish("unlock", WordType.verb, Predicted.yes);
            V_E_Options = iff.InitIFWordEnglish("options", WordType.verb);
            V_E_Info = iff.InitIFWordEnglish("info", WordType.verb, Predicted.yes);
            V_E_About = iff.InitIFWordEnglish("about", WordType.verb, Predicted.yes);
            V_E_Score = iff.InitIFWordEnglish("score", WordType.verb, Predicted.yes);
            V_E_Wait = iff.InitIFWordEnglish("wait", WordType.verb, Predicted.yes);
            V_E_Z = iff.InitIFWordEnglish("z", WordType.verb);

            V_E_German = iff.InitIFWordEnglish("german", WordType.verb, Predicted.yes);
            V_E_Deutsch = iff.InitIFWordEnglish("deutsch", WordType.verb);
            V_E_Aleman = iff.InitIFWordEnglish("aleman", WordType.verb);
            V_E_Restart = iff.InitIFWordEnglish("restart", WordType.verb, Predicted.yes);
            V_E_English = iff.InitIFWordEnglish("english", WordType.verb);
            V_E_Spanisch = iff.InitIFWordEnglish("spanisch", WordType.verb);
            V_E_Spanish = iff.InitIFWordEnglish("spanish", WordType.verb, Predicted.yes);
            V_E_Espanol = iff.InitIFWordEnglish("espanol", WordType.verb);
            V_E_Englisch = iff.InitIFWordEnglish("englisch", WordType.verb);
            V_E_Ingles = iff.InitIFWordEnglish("ingles", WordType.verb);
            V_E_Manual = iff.InitIFWordEnglish("manual", WordType.verb, Predicted.yes);
            V_E_Save = iff.InitIFWordEnglish("save", WordType.verb, Predicted.yes);
            V_E_Store = iff.InitIFWordEnglish("store", WordType.verb, Predicted.yes);
            V_E_Load = iff.InitIFWordEnglish("load", WordType.verb, Predicted.yes);
            V_E_Restore = iff.InitIFWordEnglish("restore", WordType.verb, Predicted.yes);
            V_E_Charge = iff.InitIFWordEnglish("charge", WordType.verb, Predicted.yes);

            V_E_Test = iff.InitIFWordEnglish("test", WordType.verb, Predicted.yes);
            V_E_Push = iff.InitIFWordEnglish("push", WordType.verb, Predicted.yes);
            V_E_Poke = iff.InitIFWordEnglish("poke", WordType.verb, Predicted.yes);
            V_E_Press = iff.InitIFWordEnglish("press", WordType.verb, Predicted.yes);
            V_E_Touch = iff.InitIFWordEnglish("touch", WordType.verb, Predicted.yes);
            V_E_Pull = iff.InitIFWordEnglish("pull", WordType.verb, Predicted.yes);
            V_E_Disable = iff.InitIFWordEnglish("disable", WordType.verb, Predicted.yes);
            V_E_Seal = iff.InitIFWordEnglish("seal", WordType.verb, Predicted.yes);
            V_E_Unwind = iff.InitIFWordEnglish("unwind", WordType.verb, Predicted.yes);
            V_E_Unmoor = iff.InitIFWordEnglish("unmoor", WordType.verb, Predicted.yes);
            V_E_Stretch = iff.InitIFWordEnglish("stretch", WordType.verb, Predicted.yes);
            V_E_Lift = iff.InitIFWordEnglish("lift", WordType.verb, Predicted.yes);
            V_E_Dress = iff.InitIFWordEnglish("dress", WordType.verb, Predicted.yes);
            V_E_Wear = iff.InitIFWordEnglish("wear", WordType.verb, Predicted.yes);
            V_E_Undress = iff.InitIFWordEnglish("undress", WordType.verb, Predicted.yes);
            V_E_Turn = iff.InitIFWordEnglish("turn", WordType.verb, Predicted.yes);
            V_E_Twist = iff.InitIFWordEnglish("twist", WordType.verb, Predicted.yes);
            V_E_Roll = iff.InitIFWordEnglish("roll", WordType.verb, Predicted.yes);
            V_E_Intertwine = iff.InitIFWordEnglish("intertwine", WordType.verb, Predicted.yes);
            V_E_Twine = iff.InitIFWordEnglish("twine", WordType.verb, Predicted.yes);
            V_E_Braid = iff.InitIFWordEnglish("braid", WordType.verb, Predicted.yes);
            V_E_Stop = iff.InitIFWordEnglish("stop", WordType.verb, Predicted.yes);
            V_E_Read = iff.InitIFWordEnglish("read", WordType.verb, Predicted.yes);
            V_E_R = iff.InitIFWordEnglish("r", WordType.verb);
            V_E_Climb = iff.InitIFWordEnglish("climb", WordType.verb, Predicted.yes);
            V_E_Talk = iff.InitIFWordEnglish("talk", WordType.verb, Predicted.yes);
            V_E_Speak = iff.InitIFWordEnglish("speak", WordType.verb, Predicted.yes);
            V_E_Untie = iff.InitIFWordEnglish("untie", WordType.verb, Predicted.yes);
            V_E_Tie = iff.InitIFWordEnglish("tie", WordType.verb, Predicted.yes);
            NV_E_Shoot = iff.InitIFWordEnglish("shoot", WordType.verb | WordType.noun, Predicted.yes);
            V_E_Stomp = iff.InitIFWordEnglish("stomp", WordType.verb, Predicted.yes);
            V_E_Smear = iff.InitIFWordEnglish("smear", WordType.verb, Predicted.yes);
            V_E_Grease = iff.InitIFWordEnglish("grease", WordType.verb, Predicted.yes);
            V_E_Dance = iff.InitIFWordEnglish("dance", WordType.verb, Predicted.yes);
            V_E_Pick = iff.InitIFWordEnglish("pick", WordType.verb, Predicted.yes);

            V_E_Cut = iff.InitIFWordEnglish("cut", WordType.verb, Predicted.yes);
            V_E_Cu = iff.InitIFWordEnglish("cu", WordType.verb);
            VN_E_Exits = iff.InitIFWordEnglish("exits", WordType.verb, Predicted.yes);
            V_E_Give = iff.InitIFWordEnglish("give", WordType.verb, Predicted.yes);
            V_E_Kiss = iff.InitIFWordEnglish("kiss", WordType.verb, Predicted.yes);
            V_E_Move = iff.InitIFWordEnglish("move", WordType.verb, Predicted.yes);
            V_E_Hold = iff.InitIFWordEnglish("hold", WordType.verb, Predicted.yes);
            V_E_Show = iff.InitIFWordEnglish("show", WordType.verb, Predicted.yes);
            V_E_Smell = iff.InitIFWordEnglish("smell", WordType.verb, Predicted.yes);
            V_E_Attach = iff.InitIFWordEnglish("attach", WordType.verb, Predicted.yes);
            V_E_Attack = iff.InitIFWordEnglish("attack", WordType.verb, Predicted.yes);
            V_E_Break = iff.InitIFWordEnglish("break", WordType.verb, Predicted.yes);
            V_E_Ignite = iff.InitIFWordEnglish("ignite", WordType.verb, Predicted.yes);
            V_E_Shine = iff.InitIFWordEnglish("shine", WordType.verb, Predicted.yes);
            V_E_Extinguish = iff.InitIFWordEnglish("extinguish", WordType.verb, Predicted.yes);
            V_E_Listen = iff.InitIFWordEnglish("listen", WordType.verb, Predicted.yes);
            V_E_Meditate = iff.InitIFWordEnglish("meditate", WordType.verb, Predicted.yes);
            V_E_Search = iff.InitIFWordEnglish("search", WordType.verb, Predicted.yes);
            V_E_Throw = iff.InitIFWordEnglish("throw", WordType.verb, Predicted.yes);
            V_E_Undo = iff.InitIFWordEnglish("undo", WordType.verb);
            V_E_Dig = iff.InitIFWordEnglish("dig", WordType.verb, Predicted.yes);
            V_E_Enter = iff.InitIFWordEnglish("enter", WordType.verb, Predicted.yes);
            V_E_Fixate = iff.InitIFWordEnglish("fixate", WordType.verb, Predicted.yes);
            VN_E_Bark = iff.InitIFWordEnglish("bark", WordType.verb | WordType.noun, Predicted.yes);
            V_E_Leave = iff.InitIFWordEnglish("leave", WordType.verb, Predicted.yes);
            V_E_Be = iff.InitIFWordEnglish("be", WordType.verb, Predicted.yes);

            V_E_Words = iff.InitIFWordEnglish("words", WordType.verb);
            V_E_Credits = iff.InitIFWordEnglish("credits", WordType.verb, Predicted.yes);
            V_E_Get = iff.InitIFWordEnglish("get", WordType.verb, Predicted.yes);
            V_E_Jump = iff.InitIFWordEnglish("jump", WordType.verb, Predicted.yes);
            V_E_Knock = iff.InitIFWordEnglish("knock", WordType.verb, Predicted.yes);
            V_E_Kick = iff.InitIFWordEnglish("kick", WordType.verb, Predicted.yes);
            V_E_Kill = iff.InitIFWordEnglish("kill", WordType.verb, Predicted.yes);
            V_E_Use = iff.InitIFWordEnglish("use", WordType.verb, Predicted.yes);
            V_E_Think = iff.InitIFWordEnglish("think", WordType.verb, Predicted.yes);
            V_E_Beat = iff.InitIFWordEnglish("beat", WordType.verb, Predicted.yes);
            V_E_Hit = iff.InitIFWordEnglish("hit", WordType.verb, Predicted.yes);
            V_E_Breath = iff.InitIFWordEnglish("breath", WordType.verb, Predicted.yes);
            V_E_Chop = iff.InitIFWordEnglish("chop", WordType.verb, Predicted.yes);
            V_E_Compare = iff.InitIFWordEnglish("compare", WordType.verb, Predicted.yes);
            V_E_Count = iff.InitIFWordEnglish("count", WordType.verb, Predicted.yes);
            V_E_Catch = iff.InitIFWordEnglish("catch", WordType.verb, Predicted.yes);
            V_E_Fill = iff.InitIFWordEnglish("fill", WordType.verb, Predicted.yes);

            V_E_Pour = iff.InitIFWordEnglish("pour", WordType.verb, Predicted.yes);
            V_E_Spread = iff.InitIFWordEnglish("spread", WordType.verb, Predicted.yes);
            V_E_Start = iff.InitIFWordEnglish("start", WordType.verb, Predicted.yes);
            V_E_Tip = iff.InitIFWordEnglish("tip", WordType.verb, Predicted.yes);
            VN_E_Fire = iff.InitIFWordEnglish("fire", WordType.verb | WordType.noun, Predicted.yes);
            V_E_Sit = iff.InitIFWordEnglish("sit", WordType.verb, Predicted.yes);
            V_E_Activate = iff.InitIFWordEnglish("activate", WordType.verb, Predicted.yes);
            V_E_Operate = iff.InitIFWordEnglish("operate", WordType.verb, Predicted.yes);
            V_E_Deactivate = iff.InitIFWordEnglish("deactivate", WordType.verb, Predicted.yes);
            V_E_Connect = iff.InitIFWordEnglish("connect", WordType.verb, Predicted.yes);
            V_E_Emerge = iff.InitIFWordEnglish("emerge", WordType.verb, Predicted.yes);
            V_E_Rub = iff.InitIFWordEnglish("rub", WordType.verb, Predicted.yes);
            V_E_Scatter = iff.InitIFWordEnglish("scatter", WordType.verb, Predicted.yes);
            V_E_Sleep = iff.InitIFWordEnglish("sleep", WordType.verb, Predicted.yes);
            V_E_Stand = iff.InitIFWordEnglish("stand", WordType.verb, Predicted.yes);

            V_E_Repair = iff.InitIFWordEnglish("repair", WordType.verb, Predicted.yes);
            VN_E_Wrap = iff.InitIFWordEnglish("wrap", WordType.verb | WordType.noun, Predicted.yes);
            V_E_Remove = iff.InitIFWordEnglish("remove", WordType.verb, Predicted.yes);
            V_E_Dive = iff.InitIFWordEnglish("dive", WordType.verb, Predicted.yes);
            V_E_Dip = iff.InitIFWordEnglish("dip", WordType.verb, Predicted.yes);
            V_E_Cover = iff.InitIFWordEnglish("cover", WordType.verb, Predicted.yes);
            V_E_Clap = iff.InitIFWordEnglish("clap", WordType.verb, Predicted.yes);
            V_E_Applaude = iff.InitIFWordEnglish("applaude", WordType.verb, Predicted.yes);
            V_E_Plug = iff.InitIFWordEnglish("plug", WordType.verb, Predicted.yes);

            V_E_Pluck = iff.InitIFWordEnglish("pluck", WordType.verb, Predicted.yes);
            V_E_Smoke = iff.InitIFWordEnglish("smoke", WordType.verb, Predicted.yes);
            V_E_Stroke = iff.InitIFWordEnglish("stroke", WordType.verb, Predicted.yes);
            V_E_Wash = iff.InitIFWordEnglish("wash", WordType.verb, Predicted.yes);

            V_E_Bite = iff.InitIFWordEnglish("bite", WordType.verb, Predicted.yes);
            V_E_Blow = iff.InitIFWordEnglish("blow", WordType.verb, Predicted.yes);
            V_E_Lever = iff.InitIFWordEnglish("lever", WordType.verb, Predicted.yes);
            V_E_Play = iff.InitIFWordEnglish("play", WordType.verb, Predicted.yes);
            VN_E_Pole = iff.InitIFWordEnglish("pole", WordType.verb | WordType.noun, Predicted.yes);
            V_E_Shake = iff.InitIFWordEnglish("shake", WordType.verb, Predicted.yes);
            V_E_Sing = iff.InitIFWordEnglish("sing", WordType.verb, Predicted.yes);
            V_E_Soak = iff.InitIFWordEnglish("soak", WordType.verb, Predicted.yes);
            V_E_Spear = iff.InitIFWordEnglish("spear", WordType.verb, Predicted.yes);
            V_E_Yoho = iff.InitIFWordEnglish("yoho", WordType.verb, Predicted.yes);
            V_E_Pray = iff.InitIFWordEnglish("pray", WordType.verb, Predicted.yes);

            V_E_Launch = iff.InitIFWordEnglish("lauch", WordType.verb, Predicted.yes);
            V_E_Lie = iff.InitIFWordEnglish("lie", WordType.verb, Predicted.yes);
            V_E_Wipe = iff.InitIFWordEnglish("wipe", WordType.verb, Predicted.yes);
            V_E_Bail = iff.InitIFWordEnglish("bail", WordType.verb, Predicted.yes);
            V_E_Pry = iff.InitIFWordEnglish("pry", WordType.verb, Predicted.yes);

            P_E_With = iff.InitIFWordEnglish("with", WordType.prep);
            P_E_Here = iff.InitIFWordEnglish("here", WordType.prep);
            P_E_In = iff.InitIFWordEnglish("in", WordType.prep | WordType.locator);
            P_E_Into = iff.InitIFWordEnglish("into", WordType.prep | WordType.locator);
            P_E_On = iff.InitIFWordEnglish("on", WordType.prep | WordType.locator);
            P_E_Over = iff.InitIFWordEnglish("over", WordType.prep );
            P_E_Against = iff.InitIFWordEnglish("against", WordType.prep );
            P_E_At = iff.InitIFWordEnglish("at", WordType.prep | WordType.locator);
            P_E_Near = iff.InitIFWordEnglish("near", WordType.prep );
            P_E_Behind = iff.InitIFWordEnglish("behind", WordType.prep | WordType.locator);
            P_E_Under = iff.InitIFWordEnglish("under", WordType.prep | WordType.locator);
            P_E_Next = iff.InitIFWordEnglish("next", WordType.prep );
            P_E_By = iff.InitIFWordEnglish("by", WordType.prep);
            P_E_Beside = iff.InitIFWordEnglish("beside", WordType.prep);
            P_E_To = iff.InitIFWordEnglish("to", WordType.prep);
            P_E_Off = iff.InitIFWordEnglish("off", WordType.prep | WordType.locator);
            P_E_From = iff.InitIFWordEnglish("from", WordType.prep | WordType.locator);
            P_E_Between = iff.InitIFWordEnglish("between", WordType.prep );
            P_E_Out = iff.InitIFWordEnglish("out", WordType.prep | WordType.locator);
            P_E_Of = iff.InitIFWordEnglish("of", WordType.prep | WordType.locator);
            P_E_Instant = iff.InitIFWordEnglish("instant", WordType.prep);
            P_E_Through = iff.InitIFWordEnglish("through", WordType.prep);
            P_E_Around = iff.InitIFWordEnglish("around", WordType.prep);
            P_E_Onto= iff.InitIFWordEnglish("onto", WordType.prep);
            P_E_Aside = iff.InitIFWordEnglish("aside", WordType.prep);
            P_E_Away = iff.InitIFWordEnglish("away", WordType.prep);
            P_E_Together = iff.InitIFWordEnglish("together", WordType.prep);
            P_E_Backwards = iff.InitIFWordEnglish("backwards", WordType.prep);
            P_E_Back = iff.InitIFWordEnglish("back", WordType.prep);
        }
        catch ( Exception ex)
        {
            GlobalSpecs.AddLog("Init_English_Dictionary: " + ex.Message, ProtMode.Crisp);

        }
    }
    public int VT_go = 1;
    public int VT_take = 2;
    public int VT_open = 3;
    public int VT_close = 4;
    public int VT_examine = 5;
    public int VT_can = 6;
    public int VT_cant = 7;
    public int VT_drop = 8;
    public int VT_let = 9;
    public int VT_have = 10;
    public int VT_be = 11;
    public int VT_put = 12;
    public int VT_fetch = 13;
    public int VT_push = 14;
    public int VT_look = 15;
    public int VT_lay = 16;
    public int VT_see = 17;
    public int VT_give = 18;
    public int VT_hang = 19;
    public int VT_say = 20;
    public int VT_stand = 21;
    public int VT_crouch = 22;
    public int VT_tug_at = 23;
    public int VT_pull = 24;
    public int VT_view = 25;
    public int VT_hold = 26;
    public int VT_look_around = 27;
    public int VT_wear = 28;
    public int VT_dont = 29;
    public int VT_want = 30;
    public int VT_ask = 31;
    public int VT_sit = 32;
    public int VT_think = 33;
    public int VT_find = 34;
    public int VT_stand_up = 35;
    public int VT_strangle = 36;
    public int VT_press = 37;
    public int VT_fall = 38;
    public int VT_bark = 39;
    public int VT_turn = 40;
    public int VT_bubble = 41;
    public int VT_growl = 42;
    public int VT_leave = 43;
    public int VT_drive = 44;
    public int VT_read = 45;
    public int VT_climb = 46;
    public int VT_taste = 47;
    public int VT_smell = 48;
    public int VT_wait = 49;
    public int VT_appear = 50;
    public int VT_untie = 51;
    public int VT_ascend = 52;
    public int VT_be2 = 53;
    public int VT_break = 54;
    public int VT_croak = 55;
    public int VT_grab = 56;
    public int VT_poke = 57;
    public int VT_try = 58;
    public int VT_eat = 59;
    public int VT_enter = 60;
    public int VT_cut = 61;
    public int VT_knot = 62;
    public int VT_shine = 63;
    public int VT_ignite = 64;
    public int VT_knot2 = 65;
    public int VT_delete = 66;
    public int VT_fish = 67;
    public int VT_like = 68;
    public int VT_speak = 69;
    public int VT_touch = 70;
    public int VT_unlock = 71;
    public int VT_lock = 72;
    public int VT_fit = 73; // passen
    public int VT_lead = 74; // führen
    public int VT_evade = 75; // ausweichen
    public int VT_lift = 76; // heben
    public int VT_knock = 77; // klopfen
    public int VT_show = 78;
    public int VT_yell = 79; // brüllen
    public int VT_hum = 80; // brummen
    public int VT_reply = 81; // entgegnen
    public int VT_mention = 82; // erwähnen
    public int VT_whisper = 83; // flüstern
    public int VT_grunt = 84; // grunzen
    public int VT_whoop = 85; // jauchzen
    public int VT_gasp = 86; // keuchen
    public int VT_screech = 87; // screech
    public int VT_laugh = 88; // lachen
    public int VT_purr = 89; // säuseln
    public int VT_scream = 90; // schreien
    public int VT_whisper2 = 91; // wispern
    public int VT_rage = 92; // wüten
    public int VT_honk = 93; // tröten
    public int VT_hiss = 94; // zischen
    public int VT_giggle = 95; // kichern
    public int VT_explain = 96; // erklären
    public int VT_plead = 97; // flehen
    public int VT_fabulate = 98; // fabulieren
    public int VT_lecture = 99; // dozieren
    public int VT_threaten = 100; // drohen
    public int VT_rejoice = 101; // frohlocken
    public int VT_grumble = 102; // grummeln
    public int VT_grumble2 = 103; // maulen
    public int VT_brag = 104; // prahlen
    public int VT_sigh = 105; // seufzen
    public int VT_moan = 106; // stöhnen
    public int VT_report = 107; // berichten
    public int VT_groan = 108; // ächzen
    public int VT_beg = 109; // betteln
    public int VT_swagger = 110; // schwadronieren
    public int VT_answer = 111; // antworten
    public int VT_mumble = 112; // murmeln
    public int VT_implore = 113; // beschwören
    public int VT_shout = 114; // rufen
    public int VT_urge = 115; // drängeln
    public int VT_appease = 116; // beschwichtigen
    public int VT_stutter = 117; // stottern
    public int VT_slurr = 118; // lallen
    public int VT_nothing = 119; // nothing
    public int VT_fume = 120; // schäumen
    public int VT_snort = 121; // schnauben
    public int VT_murmur = 122; // raunen
    public int VT_urge2 = 123; // drängen
    public int VT_ponder = 124; // grübeln
    public int VT_hoot = 125; // johlen
    public int VT_muse = 126; // sinnieren
    public int VT_tell = 127; // erzählen
    public int VT_wonder = 128; // staunen
    public int VT_claim = 129; // behaupten
    public int VT_whine = 130; // jammern
    public int VT_bicker = 131; // keifen
    public int VT_gush = 132; // schwärmen

    public int VT_announce = 133; // verkünden
    public int VT_puff = 134; // schnaufen
    public int VT_yawn = 135; // gähnen
    public int VT_rejoice2 = 136; // freuen
    public int VT_praise = 137; // loben
    public int VT_howl = 138; // heulen

    public int VT_growl2 = 139; // räuspern
    public int VT_rasp = 140; // röcheln
    public int VT_swallow = 141; // schlucken
    public int VT_whimper = 142; // winseln
    public int VT_look_at = 143; // betrachten
    public int VT_hum2 = 144; // summen
    public int VT_should = 145; // sollen
    public int VT_drink = 146; // trinken
    public int VT_move = 147; // trinken

    public int VT_meditate = 148; // meditieren
    public int VT_attach = 149; // befestigen
    public int VT_light = 150; // entzünden
    public int VT_listen = 151; // lauschen
    public int VT_search = 152; // durchsuchen
    public int VT_throw = 153; // werfen
    public int VT_exist = 154; // existieren
    public int VT_dig= 155; // graben
    public int VT_jump = 156; // springen
    public int VT_use = 157; // benutzen

    public int VT_breath = 158; // atmen
    public int VT_count = 159; // zählen
    public int VT_beat = 160; // schlagen
    public int VT_brush = 161; // bürsten
    public int VT_chop = 162; // hacken
    public int VT_compare = 163; // vergleichen
    public int VT_clean = 164; // reinigen
    public int VT_swim = 165; // schwimmen
    public int VT_follow = 166; // folgen
    public int VT_catch = 167; // fangen
    public int VT_tie = 168; // verknote
    public int VT_shoot = 169; // schießen
    public int VT_write = 170; // schreiben
    public int VT_rake = 171; // rechen
    public int VT_fill = 172; // fill
    public int VT_shouldnt = 173; // sollte nicht

    public int VT_activate = 174; // aktiviere
    public int VT_fire = 175; // feuere
    public int VT_tip = 176; // kippe
    public int VT_connect = 177; // verbinde
    public int VT_spread = 178; // streue
    public int VT_pour = 179; // schütte
    public int VT_start = 180; // starte 
    public int VT_repair = 181; // repair 
    public int VT_switch = 182; // switch

    public int VT_dive = 183; // tauchen
    public int VT_paddle = 184; // paddeln
    public int VT_wrap = 185; // wickeln
    public int VT_remove = 186; // entfernen
    public int VT_dip = 187; // tauchen
    public int VT_cover = 188; // abdecken
    public int VT_dance = 189; // tanzen
    public int VT_grease = 190; // einschmieren
    public int VT_stuff = 191; // stopfen

    public int VT_sleep = 192; // schlafen
    public int VT_get = 193; // erhalten
    public int VT_charge = 194; // laden
    public int VT_scatter = 195; // streuen
    public int VT_rub = 196; // einreiben
    public int VT_pick = 197; // pflücken
    public int VT_kick = 198; // treten
    public int VT_kill = 199; // töten
    public int VT_empty = 200; // leeren
    public int VT_extinguish = 201; // löschen
    public int VT_burn = 202; // brennen
    public int VT_shake = 203; // schütteln
    public int VT_lever = 204; // hebeln
    public int VT_bite = 205; // beißen
    public int VT_know = 206; // wissen
    public int VT_come = 207; // kommen
    public int VT_produce = 208; // ergeben
    public int VT_be_not = 209; // ist nicht
    public int VT_clap = 210; // klatschen
    public int VT_do = 211; // tun
    public int VT_happen = 212; // geschehen
    public int VT_feel = 213; // fühlen
    public int VT_manage = 214; // gelingen
    public int VT_wipe = 215; // wischen
    public int VT_canref = 216; // poderse

    public int VT_cantref = 217; // no poderse
    public int VT_nowant = 218; // no querer
    public int VT_nobe = 219; // no ser
    public int VT_nohave = 220; // no tener
    public int VT_moveref = 221; // moverse
    public int VT_nomoveref = 222; // no moverse
    public int VT_putref = 223; // ponerse
    public int VT_nohaveref = 224; // no tenerse
    public int VT_takeoff = 225; // quitarse
    public int VT_nowear = 226; // no ponerse
    public int VT_eatref = 227; // comerse
    public int VT_sitref = 228; // sentarse
    public int VT_trepar = 229; // trepar
    public int VT_noburn = 230; // quemar
    public int VT_feelref = 231; // sentirse
    public int VT_bajar = 232; // bajar
    public int VT_haber = 233; // haber

    public int VT_nohaber = 234; // no haber
    public int VT_servir = 235; // servir

    public int VT_noservir = 236; // no servir
    public int VT_llamar = 237; // llamar

    public int VT_squawk = 238; // krächzen


    public void Init_Verb_Tenses(IF iff)
    {
        VerbTenses vt = iff.VTL.AddVT(VT_go);
        vt.AddVerbTensesG("gehen", "gehe", "gehst", "geht", "gehen", "geht", "gehen", "ging", "gingst", "gingt", "gingen", "gingt", "gingen");
        vt.AddVerbTensesE("go", "go", "go", "goes", "go", "go", "go", "went", "went", "went", "went", "went", "went");
        vt.AddVerbTensesS("ir", "voy", "vas", "va", "vamos", "vais", "van", "fui", "fuiste", "fue", "fuimos", "fuisteis", "fueron", "iba", "ibas", "iba", "ibamos", "ibais", "iban");

        vt = iff.VTL.AddVT(VT_take);
        vt.AddVerbTensesG("nehmen", "nehme", "nimmst", "nimmt", "nehmen", "nehmt", "nehmen", "nahm", "nahmst", "nahm", "nahmen", "nahmt", "nahmen");
        vt.AddVerbTensesE("take", "take", "take", "takes", "take", "take", "take", "took", "took", "took", "took", "took", "took");
        vt.AddVerbTensesS("tomar", "tomo", "tomas", "tomas", "tomamos", "tomáis", "toman", "tomé", "tomaste", "tomó", "tomamos", "tomasteis", "tomaron", "tomaba", "tomabas", "tomaba", "tomábamos", "tomabais", "tomaban");

        vt = iff.VTL.AddVT(VT_open);
        vt.AddVerbTensesG("öffnen", "öffne", "öffnest", "öffnet", "öffnen", "öffnet", "öffnen", "öffnete", "öffnetest", "öffnete", "öffneten", "öffnetet", "öffnete");
        vt.AddVerbTensesE("open", "open", "open", "opens", "open", "open", "open", "opened", "opened", "opened", "opened", "opened", "opened");
        vt.AddVerbTensesS("abrir", "abro", "abres", "abre", "abrimos", "abris", "abren", "abrí", "abriste", "abrió", "abrimos", "abristeis", "abrieron", "abría", "abrías", "abría", "abríamos", "abríais", "abrían");

        vt = iff.VTL.AddVT(VT_close);
        vt.AddVerbTensesG("schließen", "schließe", "schließst", "schließt", "schließen", "schließt", "schließen", "schloss", "schlosst", "schloss", "schlossen", "schlosst", "schlossen");
        vt.AddVerbTensesE("close", "close", "close", "closes", "close", "open", "close", "closed", "closed", "closed", "closed", "closed", "closed");
        vt.AddVerbTensesS("cerrar", "cierro", "cierras", "cierra", "cerramos", "cerráis", "cierran", "cerré", "cerraste", "cerró", "cerramos", "cerrasteis", "cerraron", "cerraba", "cerrabas", "cerraba", "cerrábamos", "cerrabais", "cerraban");

        vt = iff.VTL.AddVT(VT_examine);
        vt.AddVerbTensesG("untersuchen", "untersuche", "untersuchst", "untersucht", "untersuchen", "untersucht", "untersuchen", "untersuchte", "untersuchtest", "untersuchte", "untersuchten", "untersuchtet", "untersuchten");
        vt.AddVerbTensesE("examine", "examine", "examine", "examines", "examine", "examine", "examine", "examined", "examined", "examined", "examined", "examined", "examined");
        vt.AddVerbTensesS("examinar", "examino", "examinas", "examina", "examinamos", "examináis", "examinan", "examiné", "examinaste", "examinó", "examinamos", "examinasteis", "examinaron", "examinaba", "examinabas", "examinaba", "examinábamos", "examinabais", "examinabais");

        vt = iff.VTL.AddVT(VT_can);
        vt.AddVerbTensesG("können", "kann", "kannst", "kann", "können", "könnt", "können", "konnte", "konntet", "konnte", "konnten", "konntet", "konnten");
        vt.AddVerbTensesE("can", "can", "can", "can", "can", "can", "can", "could", "could", "could", "could", "could", "could");
        vt.AddVerbTensesS("poder", "puedo", "puedes", "puede", "podemos", "podéis", "pueden", "pude", "pudiste", "pudo", "pudimos", "pudisteis", "pudieron", "podía", "podías", "podía", "podíamos", "podíais", "podían");

        vt = iff.VTL.AddVT(VT_cant);
        vt.AddVerbTensesG("können", "kann", "kannst", "kann", "können", "könnt", "können", "konnte", "konntet", "konnte", "konnten", "konntet", "konnten");
        vt.AddVerbTensesE("can't", "can't", "can't", "can't", "can't", "can't", "can't", "couldn't", "couldn't", "couldn't", "couldn't", "couldn't", "couldn't");
        vt.AddVerbTensesS("no poder", "no puedo", "no puedes", "no puede", "no podemos", "no podéis", "no pueden", "no pude", "no pudiste", "no pudo", "no pudimos", "no pudisteis", "no pudieron", "no podía", "no podías", "no podía", "no podíamos", "no podíais", "no podían");

        vt = iff.VTL.AddVT(VT_drop);
        vt.AddVerbTensesG("verlieren", "verliere", "verlierst", "verliert", "verlieren", "verliert", "verlieren", "verlor", "verlort", "verlor", "verloren", "verlort", "verloren");
        vt.AddVerbTensesE("drop", "drop", "drop", "drops", "drop", "drop", "drop", "dropped", "dropped", "dropped", "dropped", "dropped", "dropped");
        vt.AddVerbTensesS("dejar", "dejo", "dejas", "deja", "dejamos", "dejáis", "dejan", "dejé", "dejaste", "dejó", "dejamos", "dejasteis", "dejaron", "dejaba", "dejabas", "dejaba", "dejábamos", "dejabais", "dejaban");

        vt = iff.VTL.AddVT(VT_let);
        vt.AddVerbTensesG("lassen", "lasse", "lässt", "lässt", "lassen", "lasst", "lassen", "ließ", "ließest", "ließ", "ließen", "ließt", "ließen");
        vt.AddVerbTensesE("let", "let", "let", "lets", "let", "let", "let", "let", "let", "let", "let", "let", "let");
        vt.AddVerbTensesS("dejar", "dejo", "dejas", "deja", "dejamos", "dejáis", "dejan", "dejé", "dejaste", "dejó", "dejamos", "dejasteis", "dejaron", "dejaba", "dejabas", "dejaba", "dejábamos", "dejabais", "dejaban");

        vt = iff.VTL.AddVT(VT_have);
        vt.AddVerbTensesG("haben", "habe", "hast", "hat", "haben", "habt", "haben", "hatte", "hattest", "hatte", "hatten", "hattet", "hatten");
        vt.AddVerbTensesE("have", "have", "have", "has", "have", "have", "have", "had", "had", "had", "had", "had", "had");
        vt.AddVerbTensesS("tener", "tengo", "tienes", "tiene", "tenemos", "tenéis", "tienen", "tuve", "tuviste", "tuvo", "tuvimos", "tuvisteis", "tuvieron", "tenía", "tenías", "tenía", "teníamos", "teníais", "tenían");

        vt = iff.VTL.AddVT(VT_be);
        vt.AddVerbTensesG("sein", "bin", "bist", "ist", "sind", "seid", "sind", "war", "warst", "war", "waren", "wart", "waren");
        vt.AddVerbTensesE("be", "am", "are", "is", "are", "are", "are", "was", "were", "was", "were", "were", "were");
        vt.AddVerbTensesS("ser", "soy", "eres", "es", "somos", "sois", "son", "fuí", "fuiste", "fue", "fuimos", "fuisteis", "fueron", "era", "eras", "era", "éramos", "erais", "eran");

        vt = iff.VTL.AddVT(VT_put);
        vt.AddVerbTensesG("stellen", "stelle", "stellst", "stellt", "stellen", "stellt", "stellen", "stellte", "stelltest", "stellte", "stellten", "stelltet", "stellten");
        vt.AddVerbTensesE("put", "put", "put", "put", "put", "put", "put", "put", "put", "put", "put", "put", "put");
        vt.AddVerbTensesS("poner", "pongo", "pones", "pone", "ponemos", "ponéis", "ponen", "puse", "pusiste", "puso", "pusimos", "pusisteis", "pusieron", "ponía", "ponías", "ponía", "poníamos", "poníais", "ponían");

        vt = iff.VTL.AddVT(VT_fetch);
        vt.AddVerbTensesG("holen", "hole", "holst", "holt", "holen", "holt", "holen", "holte", "holtest", "holte", "holten", "holtet", "holten");
        vt.AddVerbTensesE("fetch", "fetch", "fetch", "fetches", "fetch", "fetch", "fetch", "fetched", "fetched", "fetched", "fetched", "fetched", "fetched");
        vt.AddVerbTensesS("traer", "traigo", "traes", "trae", "traemos", "traéis", "traen", "traje", "trajiste", "trajo", "trajimos", "trajisteis", "trajeron", "traía", "traías", "traía", "traíamos", "traíais", "traían");

        vt = iff.VTL.AddVT(VT_push);
        vt.AddVerbTensesG("schieben", "schiebe", "schiebst", "schiebt", "schieben", "schiebt", "schieben", "schob", "schobst", "schob", "schoben", "schobt", "schoben");
        vt.AddVerbTensesE("push", "push", "push", "pushes", "push", "push", "push", "pushed", "pushed", "pushed", "pushed", "pushed", "pushed");
        vt.AddVerbTensesS("empujar", "empujo", "empujas", "empuja", "empujamos", "empujáis", "empujan", "empujé", "empujaste", "empujó", "empujamos", "empujasteis", "empujaron", "empujaba", "empujabas", "empujaba", "empujábamos", "empujabais", "empujaban");

        vt = iff.VTL.AddVT(VT_look);
        vt.AddVerbTensesG("schauen", "schaue", "schaust", "schaut", "schauen", "schaut", "schauen", "schaute", "schautet", "schaute", "schauten", "schautet", "schauten");
        vt.AddVerbTensesE("look", "look", "look", "looks", "look", "look", "look", "looked", "looked", "looked", "looked", "looked", "looked");
        vt.AddVerbTensesS("mirar", "miro", "miras", "mira", "miramos", "miráis", "miran", "miré", "miraste", "miró", "miramos", "mirasteis", "miraron", "miraba", "mirabas", "miraba", "mirábamos", "mirabais", "miraban");

        vt = iff.VTL.AddVT(VT_lay);
        vt.AddVerbTensesG("legen", "lege", "legst", "legt", "legen", "legt", "legen", "legte", "legtest", "legte", "legten", "legtet", "legten");
        vt.AddVerbTensesE("lay", "lay", "lay", "lays", "lay", "lay", "lay", "laid", "laid", "laid", "laid", "laid", "laid");
        vt.AddVerbTensesS("dejar", "dejo", "dejas", "deja", "dejamos", "dejáis", "dejan", "dije", "dijiste", "dijo", "dijimos", "dijisteis", "djeren", "decia", "decías", "decía", "deciamos", "deciais", "decian");

        vt = iff.VTL.AddVT(VT_see);
        vt.AddVerbTensesG("sehen", "sehe", "siehst", "sieht", "sehen", "seht", "sehen", "sah", "sahst", "sah", "sahen", "saht", "sahen");
        vt.AddVerbTensesE("see", "see", "see", "sees", "see", "see", "see", "saw", "saw", "saw", "saw", "saw", "saw");
        vt.AddVerbTensesS("ver", "veo", "ves", "ve", "vemos", "veis", "ven", "vi", "viste", "vio", "vimos", "visteis", "vieron", "veía", "veías", "veía", "veíamos", "veíais", "veían");

        vt = iff.VTL.AddVT(VT_give);
        vt.AddVerbTensesG("geben", "gebe", "gibst", "gibt", "geben", "gebt", "geben", "gab", "gabst", "gab", "gaben", "gabt", "gaben");
        vt.AddVerbTensesE("give", "give", "give", "gives", "give", "give", "give", "gave", "gave", "gave", "gave", "gave", "gave");
        vt.AddVerbTensesS("dar", "doy", "das", "da", "damos", "dais", "dan", "di", "diste", "dio", "dimos", "disteis", "dieron", "daba", "dabas", "daba", "dábamos", "dabais", "daban");

        vt = iff.VTL.AddVT(VT_hang);
        vt.AddVerbTensesG("hängen", "hänge", "hängst", "hängt", "hängen", "hängt", "hängen", "hing", "hingst", "hing", "hingen", "hingt", "hingen");
        vt.AddVerbTensesE("hang", "hang", "hang", "hangs", "hang", "hang", "hang", "hung", "hung", "hung", "hung", "hung", "hung");
        vt.AddVerbTensesS("colgar", "cuelgo", "cuelgas", "cuelga", "colgamos", "colgáis", "cuelgan", "colgué", "colgaste", "colgó", "colgamos", "colgasteis", "colgaron", "colgaba", "colgabas", "colgaba", "colgábamos", "colgabais", "colgaban");

        vt = iff.VTL.AddVT(VT_say);
        vt.AddVerbTensesG("sagen", "sage", "sagst", "sagt", "sagen", "sagt", "sagen", "sagte", "sagtest", "sagte", "sagten", "sagtet", "sagten");
        vt.AddVerbTensesE("say", "say", "say", "says", "say", "say", "say", "said", "said", "said", "said", "said", "said");
        vt.AddVerbTensesS("decir", "digo", "digas", "diga", "decimos", "decis", "dicen", "dije", "dijiste", "dijo", "dijimos", "dijisteis", "dijeron", "decía", "decías", "decía", "decíamos", "decíais", "decían");

        vt = iff.VTL.AddVT(VT_stand);
        vt.AddVerbTensesG("stehen", "stehe", "stehst", "steht", "stehen", "steht", "stehen", "stand", "standest", "stand", "standen", "standet", "standen");
        vt.AddVerbTensesE("stand", "stand", "stand", "stands", "stand", "stand", "stand", "stood", "stood", "stood", "stood", "stood", "stood");
        vt.AddVerbTensesS("estar", "estoy", "estas", "esta", "estamos", "estáis", "están", "estuve", "estuviste", "estuvo", "estuvimos", "estuvisteis", "estuvieron", "estaba", "estabas", "estaba", "estabamos", "estabais", "estaban");

        vt = iff.VTL.AddVT(VT_crouch);
        vt.AddVerbTensesG("kauern", "kauere", "kauerst", "kauert", "kauern", "kauert", "kauern", "kauerte", "kauertest", "kauerte", "kauerten", "kauertet", "kauerten");
        vt.AddVerbTensesE("crouch", "crouch", "crouch", "crouches", "crouch", "crouch", "crouch", "crouched", "crouched", "crouched", "crouched", "crouched", "crouched");
        vt.AddVerbTensesS("agacharse", "agacho", "agachas", "agacha", "agachamos", "agacháis", "agachan", "agaché", "agachaste", "agachó", "agachamos", "agachasteis", "agacharon", "agachaba", "agachabas", "agachaba", "agachábamos", "agachabais", "agachaban");

        vt = iff.VTL.AddVT(VT_crouch);
        vt.AddVerbTensesG("kauern", "kauere", "kauerst", "kauert", "kauern", "kauert", "kauern", "kauerte", "kauertest", "kauerte", "kauerten", "kauertet", "kauerten");
        vt.AddVerbTensesE("crouch", "crouch", "crouch", "crouches", "crouch", "crouch", "crouch", "crouched", "crouched", "crouched", "crouched", "crouched", "crouched");
        vt.AddVerbTensesS("agacharse", "agacho", "agachas", "agacha", "agachamos", "agacháis", "agachan", "agaché", "agachaste", "agachó", "agachamos", "agachasteis", "agacharon", "agachaba", "agachabas", "agachaba", "agachábamos", "agachabais", "agachaban");

        vt = iff.VTL.AddVT(VT_tug_at);
        vt.AddVerbTensesG("herumzerren", "zerre herum", "zerrst herum", "zerrt herum", "zerren herum", "zerrt herum", "zerren herum", "zerrte herum", "zerrtest herum", "zerrte herum", "zerrten herum", "zerrtet herum", "zerrten herum");
        vt.AddVerbTensesE("tug at", "tug at", "tug at", "tugs at", "tug at", "tug at", "tug at", "tugged at", "tugged at", "tugged at", "tugged at", "tugged at", "tugged at");
        vt.AddVerbTensesS("tirar", "tiro", "tiras", "tira", "tiramos", "tiráis", "tiran", "tiré", "tiraste", "tiró", "tiramos", "tirasteis", "tiraron", "tiraba", "tirabas", "tiraba", "tirabamos", "tirabais", "tiraban");


        vt = iff.VTL.AddVT(VT_pull);
        vt.AddVerbTensesG("ziehen", "ziehe", "ziehst", "zieht", "ziehen", "zieht", "ziehen", "zog", "zogst", "zog", "zogen", "zogt", "zogen");
        vt.AddVerbTensesE("pull", "pull", "pull", "pulls", "pull", "pull", "pull", "pulled", "pulled", "pulled", "pulled", "pulled", "pulled");
        vt.AddVerbTensesS("tirar", "tiro", "tiras", "tira", "tiramos", "tiráis", "tiran", "tiré", "tiraste", "tiró", "tiramos", "tirasteis", "tiraron", "tiraba", "tirabas", "tiraba", "tirabamos", "tirabais", "tiraban");

        vt = iff.VTL.AddVT(VT_view);
        vt.AddVerbTensesG("betrachten", "betrachte", "betrachtest", "betrachtet", "betrachten", "betrachtet", "betrachten", "betrachtete", "betrachtetest", "betrachtete", "betrachteten", "betrachtetet", "betrachteten");
        vt.AddVerbTensesE("view", "view", "view", "views", "view", "view", "view", "viewed", "viewed", "viewed", "viewed", "viewed", "viewed");
        vt.AddVerbTensesS("mirar", "miro", "miras", "mira", "miramos", "miráis", "miran", "miré", "miraste", "miró", "miramos", "mirasteis", "miraron", "miraba", "mirabas", "miraba", "mirábamos", "mirabais", "miraban");

        vt = iff.VTL.AddVT(VT_hold);
        vt.AddVerbTensesG("halten", "halte", "hältst", "hält", "halten", "haltet", "halten", "hielt", "hieltest", "hielt", "hielten", "hieltet", "hielten");
        vt.AddVerbTensesE("hold", "hold", "hold", "holds", "hold", "hold", "hold", "held", "held", "held", "held", "held", "held");
        vt.AddVerbTensesS("sostener", "sostengo", "sostienes", "sostiene", "sostenemos", "sostenéis", "sostienen", "sostuve", "sostuviste", "sostuvo", "sostuvimos", "sostuvisteis", "sostuvieron", "sostenía", "sostenías", "sostenía", "sosteníamos", "sosteníais", "sostenían");

        vt = iff.VTL.AddVT(VT_look_around);
        vt.AddVerbTensesG("umschauen", "umschaue", "umschaust", "umschaut", "umschauen", "umschaut", "umschauen", "umschaute", "umschautest", "umschaute", "umschauten", "umschautet", "umschaute");
        vt.AddVerbTensesE("look around", "look around", "look around", "looks around", "look around", "look around", "look around", "looked around", "looked around", "looked around", "looked around", "looked around", "looked around");
        vt.AddVerbTensesS("mirar alrededor", "miro alrededor", "miras alrededor", "mira alrededor", "miramos alrededor", "miráis alrededor", "miran alrededor", "miré alrededor", "miraste alrededor", "miró alrededor", "miramos alrededor", "mirasteis alrededor", "miraron alrededor", "miraba alrededor", "mirabas alrededor", "miraba alrededor", "mirábamos alrededor", "mirabais alrededor", "miraban alrededor");

        vt = iff.VTL.AddVT(VT_wear);
        vt.AddVerbTensesG("tragen", "trage", "trägst", "trägt", "tragen", "tragt", "tragen", "trug", "trugst", "trug", "trugen", "trugt", "trugen");
        vt.AddVerbTensesE("wear", "wear", "wear", "wears", "wear", "wear", "wear", "wore", "wore", "wore", "wore", "wore", "wore");
        vt.AddVerbTensesS("llevar", "llevo", "llevas", "lleva", "llevamos", "lleváis", "llevan", "llevé", "llevaste", "llevó", "llevamos", "llevasteis", "llevaron", "llevaba", "llevabas", "llevaba", "llevabamos", "llevabais", "llevaban");

        vt = iff.VTL.AddVT(VT_dont);
        vt.AddVerbTensesG("nicht tun", "tue nicht", "tust nicht", "tut nicht", "tun nicht", "tut nicht", "tun nicht", "tat nicht", "tatest nicht", "tat nicht", "taten nicht", "tatet nicht", "taten nicht");
        vt.AddVerbTensesE("don't", "don't", "don't", "doesn't", "don't", "don't", "don't", "didn't", "didn't", "didn't", "didn't", "didn't", "didn't");
        vt.AddVerbTensesS("no hacer", "no hago", "no haces", "no hace", "no hacemos", "no hacéis", "no hacen", "no hice", "no hiciste", "no hizo", "no hicimos", "no hicisteis", "no hicieron", "no hacía", "no hacías", "no hacía", "no hacíamos", "no hacíais", "no hacían");

        vt = iff.VTL.AddVT(VT_want);
        vt.AddVerbTensesG("wollen", "will", "willst", "will", "wollen", "wollt", "wollen", "wollte", "wolltest", "wollte", "wollten", "wolltet", "wollten");
        vt.AddVerbTensesE("want", "want", "want", "wants", "want", "want", "want", "wanted", "wanted", "wanted", "wanted", "wanted", "wanted");
        vt.AddVerbTensesS("querer", "quiero", "quieres", "quiere", "queremos", "queréis", "quieren", "quise", "quisiste", "quiso", "quisimos", "quisisteis", "quisieron", "quería", "querías", "quería", "queríamos", "queríais", "querían");

        vt = iff.VTL.AddVT(VT_ask);
        vt.AddVerbTensesG("fragen", "frage", "fragst", "fragt", "fragen", "fragt", "fragen", "fragte", "fragtest", "fragte", "fragten", "fragtet", "fragten");
        vt.AddVerbTensesE("ask", "ask", "ask", "asks", "ask", "ask", "ask", "asked", "asked", "asked", "asked", "asked", "asked");
        vt.AddVerbTensesS("preguntar", "pregunto", "preguntas", "pregunta", "preguntamos", "preguntáis", "preguntan", "pregunté", "preguntaste", "preguntó", "preguntamos", "preguntasteis", "preguntaron", "preguntaba", "preguntabas", "preguntaba", "preguntábamos", "preguntabais", "preguntaban");

        vt = iff.VTL.AddVT(VT_sit);
        vt.AddVerbTensesG("sitzen", "sitze", "sitzst", "sitzt", "sitzen", "sitzt", "sitzen", "saß", "saßest", "saß", "saßen", "saßt", "saßen");
        vt.AddVerbTensesE("sit", "sit", "sit", "sits", "sit", "sit", "sit", "sat", "sat", "sat", "sat", "sat", "sat");
        vt.AddVerbTensesS("sentarse", "me siento", "te sientas", "se sienta", "nos sentamos", "os sentáis", "se sientan", "me senté", "tu sentaste", "se sentó", "nos sentamos", "os sentasteis", "se sentaron", "me sentaba", "tu sentabas", "se sentaba", "nos sentábamos", "os sentabais", "se sentaban");

        vt = iff.VTL.AddVT(VT_think);
        vt.AddVerbTensesG("denken", "denke", "denkst", "denkt", "denken", "denkt", "denken", "dachte", "dachtest", "dachte", "dachten", "dachtet", "dachten");
        vt.AddVerbTensesE("think", "think", "think", "thinks", "think", "think", "think", "thought", "thought", "thought", "thought", "thought", "thought");
        vt.AddVerbTensesS("pensar", "pienso", "piensas", "piensa", "pensamos", "pensáis", "piensan", "pensé", "pensaste", "pensó", "pensamos", "pensasteis", "pensaron", "pensaba", "pensabas", "pensaba", "pensábamos", "pensabais", "pensaban");

        vt = iff.VTL.AddVT(VT_find);
        vt.AddVerbTensesG("finden", "finde", "findest", "findet", "finden", "findet", "finden", "fand", "fandest", "fand", "fanden", "fandet", "fanden");
        vt.AddVerbTensesE("find", "find", "find", "finds", "find", "find", "find", "found", "found", "found", "found", "found", "found");
        vt.AddVerbTensesS("encontrar", "encuentro", "encuentras", "encuentra", "encontramos", "encontráis", "encuentran", "encontré", "encontraste", "encontró", "encontramos", "encontrasteis", "encontraron", "encontraba", "encontrabas", "encontraba", "encontrábamos", "encontrabais", "encontraban");

        vt = iff.VTL.AddVT(VT_stand_up);
        vt.AddVerbTensesG("aufstehen", "stehe auf", "stehst auf", "steht auf", "stehen auf", "steht auf", "stehen auf", "stand auf", "standest auf", "stand auf", "standen auf", "standet auf", "standen auf");
        vt.AddVerbTensesE("stand up", "stand up", "stand up", "stands up", "stand up", "stand up", "stand up", "stood up", "stood up", "stood up", "stood up", "stood up", "stood up");
        vt.AddVerbTensesS("levantarse", "me levanto", "tu levantas", "se levanta", "nos levantamos", "os levantáis", "se levantan", "me levanté", "tu levantaste", "se levantó", "nos levantamos", "os levantasteis", "se levantaron", "levantaba", "levantabas", "levantaba", "levantábamos", "levantabais", "levantaban");

        vt = iff.VTL.AddVT(VT_strangle);
        vt.AddVerbTensesG("strangulieren", "stranguliere", "strangulierst", "stranguliert", "strangulieren", "stranguliert", "strangulieren", "strangulierte", "stranguliertest", "strangulierte", "strangulierten", "stranguliertet", "strangulierten");
        vt.AddVerbTensesE("strangle", "strangle", "strangle", "strangles", "strangle", "strangle", "strangle", "strangled", "strangled", "strangled", "strangled", "strangled", "strangled");
        vt.AddVerbTensesS("estrangular", "estrangulo", "estrangulas", "estrangula", "estrangulamos", "estranguláis", "estrangulan", "estrangulé", "estrangulaste", "estranguló", "estrangulamos", "estrangulasteis", "estrangularon", "estrangulaba", "estrangulabas", "estrangulaba", "estrangulabamos", "estrangulabais", "estrangulaban");

        vt = iff.VTL.AddVT(VT_press);
        vt.AddVerbTensesG("drücken", "drücke", "drückst", "drückt", "drücken", "drückt", "drücken", "drückte", "drücktest", "drücktet", "drückten", "drücktet", "drückten");
        vt.AddVerbTensesE("press", "press", "press", "presses", "press", "press", "press", "pressed", "pressed", "pressed", "pressed", "pressed", "pressed");
        vt.AddVerbTensesS("pulsar", "pulso", "pulsas", "pulsa", "pulsamos", "pulsáis", "pulsan", "pulsé", "pulsaste", "pulsó", "pulsamos", "pulsasteis", "pulsaron", "pulsaba", "pulsabas", "pulsaba", "pulsábamos", "pulsabais", "pulsaban");

        vt = iff.VTL.AddVT(VT_fall);
        vt.AddVerbTensesG("fallen", "falle", "fällst", "fällt", "fallen", "fallt", "fallen", "fiel", "fielst", "fiel", "fielen", "fielt", "fielen");
        vt.AddVerbTensesE("fall", "fall", "fall", "falls", "fall", "fall", "fall", "fell", "fell", "fell", "fell", "fell", "fell");
        vt.AddVerbTensesS("caer", "caigo", "caes", "cae", "caemos", "caéis", "caen", "caí", "caiste", "cayó", "caímos", "caísteis", "cayeron", "caía", "caías", "caía", "caíamos", "caíais", "caían");

        vt = iff.VTL.AddVT(VT_bark);
        vt.AddVerbTensesG("bellen", "belle", "bellst", "bellt", "bellen", "bellt", "bellen", "bellte", "belltest", "bellte", "bellten", "belltet", "bellten");
        vt.AddVerbTensesE("bark", "bark", "bark", "barks", "bark", "bark", "bark", "barked", "barked", "barked", "barked", "barked", "barked");
        vt.AddVerbTensesS("ladrar", "ladro", "ladras", "ladra", "ladramos", "ladráis", "ladran", "ladré", "ladraste", "ladró", "ladramos", "ladrastéis", "ladran", "ladraba", "ladrabas", "ladraba", "ladrábamos", "ladrabais", "ladraban");

        vt = iff.VTL.AddVT(VT_turn);
        vt.AddVerbTensesG("drehen", "drehe", "drehst", "dreht", "drehen", "dreht", "drehen", "drehte", "drehtest", "drehte", "drehten", "drehtet", "drehten");
        vt.AddVerbTensesE("turn", "turn", "turn", "turns", "turn", "turn", "turn", "turned", "turned", "turned", "turned", "turned", "turned");
        vt.AddVerbTensesS("girar", "giro", "giras", "gira", "giramos", "giráis", "giran", "giré", "giraste", "giró", "giramos", "girastéis", "giraron", "giraba", "girabas", "giraba", "girábamos", "girabais", "giraban");

        vt = iff.VTL.AddVT(VT_bubble);
        vt.AddVerbTensesG("blubbern", "blubbere", "blubberst", "blubbert", "blubbern", "blubbert", "blubbern", "blubberte", "blubbertest", "blubberte", "blubberten", "blubbertet", "blubberten");
        vt.AddVerbTensesE("bubble", "bubble", "bubble", "bubbles", "bubble", "bubble", "bubble", "bubbled", "bubbled", "bubbled", "bubbled", "bubbled", "bubble");
        vt.AddVerbTensesS("burbujear", "burbujeo", "burbujeas", "burbujea", "burbujeamos", "burbujeáis", "burbujean", "burbujeé", "burbujeaste", "burbujeó", "burbujeamos", "burbujeastéis", "burbujearon", "burbujeaba", "burbujeabas", "burbujeaba", "burbujeábamos", "burbujeabais", "burbujeaban");

        vt = iff.VTL.AddVT(VT_growl);
        vt.AddVerbTensesG("knurren", "knurre", "knurrst", "knurrt", "knurren", "knurrt", "knurren", "knurrte", "knurrtest", "knurrte", "knurrten", "knurrtet", "knurrten");
        vt.AddVerbTensesE("growl", "growl", "growl", "growls", "growl", "growl", "growl", "growled", "growled", "growled", "growled", "growled", "growled");
        vt.AddVerbTensesS("gruñir", "gruño", "gruñes", "gruñes", "gruñimos", "gruñís", "gruñen", "gruñí", "gruñiste", "gruñó", "gruñimos", "gruñisteis", "gruñeron", "gruñía", "gruñías", "gruñía", "gruñíamos", "gruñíáis", "gruñían");

        vt = iff.VTL.AddVT(VT_leave);
        vt.AddVerbTensesG("verlassen", "verlasse", "verlässt", "verlässt", "verlassen", "verlasst", "verlassen", "verließ", "verließst", "verließ", "verließen", "verließt", "verließen");
        vt.AddVerbTensesE("leave", "leave", "leave", "leaves", "leave", "leave", "leave", "left", "left", "left", "left", "left", "left");
        vt.AddVerbTensesS("irse", "me voy", "te vas", "se va", "nos vamos", "os vais", "se van", "me fui", "te fuiste", "se fue", "nos fuimos", "os fuisteis", "se fueron", "iba", "ibas", "iba", "ibamos", "ibais", "iban");

        vt = iff.VTL.AddVT(VT_drive);
        vt.AddVerbTensesG("fahren", "fahre", "fährst", "fährt", "fahren", "fahrt", "fahren", "fuhr", "fuhrst", "fuhr", "fuhren", "fuhrt", "fuhren");
        vt.AddVerbTensesE("drive", "drive", "drive", "drives", "drive", "drive", "drive", "drove", "drove", "drove", "drove", "drove", "drove");
        vt.AddVerbTensesS("conducir", "conduzco", "conduce", "conduces", "conducimos", "conducis", "conducen", "conduje", "condujiste", "condujo", "condujimos", "condujisteis", "condujeron", "conducía", "conducías", "conducía", "conducíamos", "conducíais", "conducían");

        vt = iff.VTL.AddVT(VT_read);
        vt.AddVerbTensesG("lesen", "lese", "liest", "liest", "lesen", "lest", "lesen", "las", "lasest", "las", "lasen", "last", "lasen");
        vt.AddVerbTensesE("read", "read", "read", "reads", "read", "read", "read", "read", "read", "read", "read", "read", "read");
        vt.AddVerbTensesS("leer", "leo", "lees", "lee", "leemos", "leéis", "leen", "leí", "leíste", "leyó", "leímos", "leísteis", "leyeron", "leía", "leías", "leía", "leíamos", "leíais", "leían");

        vt = iff.VTL.AddVT(VT_climb);
        vt.AddVerbTensesG("klettern", "klettere", "kletterst", "klettert", "klettern", "klettert", "klettern", "kletterte", "klettertest", "kletterte", "kletterten", "klettertet", "kletterten");
        vt.AddVerbTensesE("climb", "climb", "climb", "climbs", "climb", "climb", "climb", "climbed", "climbed", "climbed", "climbed", "climbed", "climbed");
        vt.AddVerbTensesS("subir", "subo", "subes", "sube", "subimos", "subís", "suben", "subí", "subiste", "subió", "subimos", "subisteis", "subieron", "subía", "subías", "subía", "subíamos", "subíais", "subían");


        vt = iff.VTL.AddVT(VT_taste);
        vt.AddVerbTensesG("schmecken", "schmecke", "schmeckst", "schmeckt", "schmecken", "schmeckt", "schmecken", "schmeckte", "schmeckst", "schmeckte", "schmeckten", "schmecktet", "schmeckten");
        vt.AddVerbTensesE("taste", "taste", "taste", "tastes", "taste", "taste", "taste", "tasted", "tasted", "tasted", "tasted", "tasted", "tasted");
        vt.AddVerbTensesS("probar", "pruebo", "pruebas", "prueba", "pruebamos", "pruebáis", "prueban", "probé", "probaste", "probó", "probamos", "probasteis", "probaron", "probaba", "probabas", "probaba", "probábamos", "probabais", "probaban");

        vt = iff.VTL.AddVT(VT_smell);
        vt.AddVerbTensesG("riechen", "rieche", "riechst", "riecht", "riechen", "riecht", "riechen", "roch", "rochst", "roch", "rochen", "rocht", "rochen");
        vt.AddVerbTensesE("smell", "smell", "smell", "smells", "smell", "smell", "smell", "smelled", "smelled", "smelled", "smelled", "smelled", "smelled");
        vt.AddVerbTensesS( "oler", "huelo", "huelas", "huela", "olemos", "oléis", "huelen", "olí", "oliste", "olió", "olimos", "olisteis", "olieron", "olía", "olías", "olía", "olíamos", "olíais", "olían" );

        vt = iff.VTL.AddVT(VT_wait);
        vt.AddVerbTensesG("warten", "warte", "wartest", "wartet", "warten", "wartet", "warten", "wartete", "wartetest", "wartete", "warteten", "wartetet", "warteten");
        vt.AddVerbTensesE("wait", "wait", "wait", "waits", "wait", "wait", "wait", "waited", "waited", "waited", "waited", "waited", "waited");
        vt.AddVerbTensesS("esperar", "espero", "esperas", "espera", "esperamos", "esperáis", "esperan", "esperé", "esperaste", "esperó", "esperamos", "esperasteis", "esperaron", "esperaba", "esperabas", "esperaba", "esperábamos", "esperabais", "esperaban");

        vt = iff.VTL.AddVT(VT_appear);
        vt.AddVerbTensesG("erscheinen", "erscheine", "erscheinst", "erscheint", "erscheinen", "erscheint", "erscheinen", "erschien", "erschienst", "erschien", "erschienen", "erschient", "erschienen");
        vt.AddVerbTensesE("appear", "appear", "appear", "appears", "appear", "appear", "appear", "appeared", "appeared", "appeared", "appeared", "appeared", "appeared");
        vt.AddVerbTensesS("aparecer", "aparezco", "apareces", "aparece", "aparecemos", "aparecéis", "aparecen", "aparecí", "apareciste", "apareció", "aparecimos", "aparecisteis", "aparecieron", "aparecía", "aparecías", "aparecía", "aparecíamos", "aparecíais", "aparecían");

        vt = iff.VTL.AddVT(VT_untie);
        vt.AddVerbTensesG("lösen", "löse", "löst", "löst", "lösen", "löst", "lösen", "löste", "löstest", "löste", "lösten", "löstet", "lösten");
        vt.AddVerbTensesE("untie", "untie", "untie", "unties", "untie", "untie", "untie", "untied", "untied", "untied", "untied", "untied", "untied");
        vt.AddVerbTensesS("desatar", "desato", "desatas", "desata", "desatamos", "desatáis", "desatan", "desaté", "desataste", "desató", "desatamos", "desatasteis", "desataron", "desataba", "desatabas", "desataba", "desatábamos", "desatabais", "desataban");

        vt = iff.VTL.AddVT(VT_ascend);
        vt.AddVerbTensesG("steigen", "steige", "steigst", "steigt", "steigen", "steigt", "steigen", "stieg", "stiegst", "stieg", "stiegen", "stiegt", "stiegen");
        vt.AddVerbTensesE("ascend", "ascend", "ascend", "ascends", "ascend", "ascend", "ascend", "ascended", "ascended", "ascended", "ascended", "ascended", "ascended");
        vt.AddVerbTensesS("ascender", "asciendo", "asciendes", "asciende", "ascendemos", "ascendéis", "ascienden", "ascendí", "ascendiste", "ascendió", "ascendimos", "ascendisteis", "ascendieron", "ascendía", "ascendías", "ascendía", "ascendíamos", "ascendíais", "ascendían");

        vt = iff.VTL.AddVT(VT_be2);
        vt.AddVerbTensesG("befinden", "befinde", "befindest", "befinde", "befinden", "befindet", "befinden", "befand", "befandest", "befand", "befanden", "befandet", "befanden");
        vt.AddVerbTensesE("be", "am", "are", "is", "are", "are", "are", "was", "were", "was", "were", "were", "were");
        vt.AddVerbTensesS("estar", "estoy", "estas", "esta", "estamos", "estáis", "están", "estuve", "estuviste", "estuvo", "estuvimos", "estuvisteis", "estuvieron", "estaba", "estabas", "estaba", "estabamos", "estabais", "estaban");

        vt = iff.VTL.AddVT(VT_break);
        vt.AddVerbTensesG("brechen", "breche", "brichst", "bricht", "brechen", "brecht", "brechen", "brach", "brachst", "brach", "brachen", "bracht", "brachen");
        vt.AddVerbTensesE("break", "break", "break", "breaks", "break", "break", "break", "broke", "broke", "broke", "broke", "broke", "broke");
        vt.AddVerbTensesS("romper", "rompo", "rompes", "rompe", "rompemos", "rompéis", "rompen", "rompí", "rompiste", "rompió", "rompimos", "rompisteis", "rompieron", "rompía", "rompías", "rompía", "rompíamos", "rompíais", "rompían");

        vt = iff.VTL.AddVT(VT_croak);
        vt.AddVerbTensesG("krächzen", "krächze", "krächzst", "krächzt", "krächzen", "krächzt", "krächzen", "krächzte", "krächztet", "krächzte", "krächzten", "krächztet", "krächzten");
        vt.AddVerbTensesE("croak", "croak", "croak", "croaks", "croak", "croak", "croak", "croaked", "croaked", "croaked", "croaked", "croaked", "croaked");
        vt.AddVerbTensesS("graznar", "grazno", "graznas", "grazna", "graznamos", "graznáis", "graznan", "grazné", "graznaste", "graznó", "graznamos", "graznasteis", "graznaron", "graznaba", "graznabas", "graznaba", "graznábamos", "graznabais", "graznaban");

        vt = iff.VTL.AddVT(VT_grab);
        vt.AddVerbTensesG("greifen", "greife", "greifst", "greift", "greifen", "greift", "greifen", "griff", "griffst", "griff", "griffen", "grifft", "griffen");
        vt.AddVerbTensesE("grab", "grab", "grab", "grabs", "grab", "grab", "grab", "grabbed", "grabbed", "grabbed", "grabbed", "grabbed", "grabbed");
        vt.AddVerbTensesS("agarrar", "agarro", "agarras", "agarra", "agarramos", "agarráis", "agarran", "agarré", "agarraste", "agarró", "agarramos", "agarrasteis", "agarraron", "agarraba", "agarrabas", "agarraba", "agarrábamos", "agarrabais", "agarraban");

        vt = iff.VTL.AddVT(VT_poke);
        vt.AddVerbTensesG("stochern", "stochere", "stocherst", "stochert", "stochern", "stochert", "stochern", "stocherte", "stochertest", "stocherte", "stocherten", "stochertet", "stocherten");
        vt.AddVerbTensesE("poke", "poke", "poke", "pokes", "poke", "poke", "poke", "poked", "poked", "poked", "poked", "poked", "poked");
        vt.AddVerbTensesS("hurgar", "hurgo", "hurgas", "hurga", "hurgamos", "hurgáis", "hurgan", "hurgé", "hurgaste", "hurgó", "hurgamos", "hurgasteis", "hurgaron", "hurgaba", "hurgabas", "hurgaba", "hurgábamos", "hurgabais", "hurgaban");

        vt = iff.VTL.AddVT(VT_try);
        vt.AddVerbTensesG("versuchen", "versuche", "versuchst", "versucht", "versuchen", "versucht", "versuchen", "versuchte", "versuchtest", "versuchtet", "versuchten", "versuchtet", "versuchten");
        vt.AddVerbTensesE("try", "try", "try", "tries", "try", "try", "try", "tried", "tried", "tried", "tried", "tried", "tried");
        vt.AddVerbTensesS("intentar", "intento", "intentas", "intenta", "intentamos", "intentáis", "intentan", "intenté", "intentaste", "intentó", "intentamos", "intentasteis", "intentaron", "intentaba", "intentabas", "intentaba", "intentábamos", "intentabais", "intentaban");

        vt = iff.VTL.AddVT(VT_eat);
        vt.AddVerbTensesG("essen", "esse", "isst", "isst", "essen", "esst", "essen", "aß", "aßest", "aß", "aßen", "aßt", "aßen");
        vt.AddVerbTensesE("eat", "eat", "eat", "eats", "eat", "eat", "eat", "ate", "ate", "ate", "ate", "ate", "ate");
        vt.AddVerbTensesS("comer", "como", "comes", "come", "comemos", "coméis", "comen", "comí", "comiste", "comió", "comimos", "comisteis", "comieron", "comía", "comías", "comía", "comíamos", "comíais", "comían");

        vt = iff.VTL.AddVT(VT_enter);
        vt.AddVerbTensesG("betreten", "betrete", "betrittst", "betritt", "betreten", "betretet", "betrete", "betrat", "betratest", "betrat", "betraten", "betratet", "betraten");
        vt.AddVerbTensesE("enter", "enter", "enter", "enters", "enter", "enter", "enter", "entered", "entered", "entered", "entered", "entered", "entered");
        vt.AddVerbTensesS("entrar", "entro", "entras", "entra", "entramos", "entráis", "entran", "entré", "entraste", "entró", "entramos", "entrasteis", "entraron", "entraba", "entrabas", "entraba", "entrábamos", "entrabais", "entraban");

        vt = iff.VTL.AddVT(VT_cut);
        vt.AddVerbTensesG("schneiden", "schneide", "schneidest", "schneidet", "schneiden", "schneidet", "schneiden", "schnitt", "schnittest", "schnitt", "schnitten", "schnittet", "schnitten");
        vt.AddVerbTensesE("cut", "cut", "cut", "cuts", "cut", "cut", "cut", "cut", "cut", "cut", "cut", "cut", "cut");
        vt.AddVerbTensesS("cortar", "corto", "cortas", "corta", "cortamos", "cortáis", "cortan", "corté", "cortaste", "cortó", "cortamos", "cortasteis", "cortaron", "cortaba", "cortabas", "cortaba", "cortábamos", "cortabais", "cortaban");

        vt = iff.VTL.AddVT(VT_knot);
        vt.AddVerbTensesG("knoten", "knote", "knotest", "knotet", "knoten", "knotet", "knoten", "knotete", "knotetest", "knotete", "knoteten", "knotetet", "knoteten");
        vt.AddVerbTensesE("knot", "knot", "knot", "knots", "knot", "knot", "knot", "knotted", "knotted", "knotted", "knotted", "knotted", "knotted");
        vt.AddVerbTensesS("anudar", "anudo", "anudas", "anuda", "anudamos", "anudáis", "anudan", "anudé", "anudaste", "anudó", "anudamos", "anudasteis", "anudaron", "anudaba", "anudabas", "anudaba", "anudábamos", "anudabais", "anudaban");

        vt = iff.VTL.AddVT(VT_knot2);
        vt.AddVerbTensesG("verknoten", "verknote", "verknotest", "verknotet", "verknoten", "verknotet", "verknoten", "verknotete", "verknotetest", "verknotete", "verknoteten", "verknotetet", "verknoteten");
        vt.AddVerbTensesE("tie", "tie", "tie", "ties", "tie", "tie", "tie", "tied", "tied", "tied", "tied", "tied", "tied");
        vt.AddVerbTensesS("atar", "ato", "atas", "ata", "atamos", "atáis", "atan", "até", "ataste", "ató", "atamos", "atasteis", "ataron", "ataba", "atabas", "ataba", "atábamos", "atabais", "ataban");

        vt = iff.VTL.AddVT(VT_shine);
        vt.AddVerbTensesG("leuchten", "leuchte", "leuchtest", "leuchtet", "leuchten", "leuchtet", "leuchten", "leuchtete", "leuchtetest", "leuchtete", "leuchteten", "leuchtetet", "leuchteten");
        vt.AddVerbTensesE("shine", "shine", "shine", "shines", "shine", "shine", "shine", "shone", "shone", "shone", "shone", "shone", "shone");
        vt.AddVerbTensesS("iluminar", "ilumino", "iluminas", "ilumina", "iluminamos", "ilumináis", "iluminan", "iluminé", "iluminaste", "iluminó", "iluminamos", "iluminasteis", "iluminaron", "iluminaba", "iluminabas", "iluminaba", "iluminábamos", "iluminabais", "iluminaban");

        vt = iff.VTL.AddVT(VT_ignite);
        vt.AddVerbTensesG("entzünden", "entzünde", "entzündest", "entzündet", "entzünden", "entzündet", "entzünden", "entzündete", "entzündetest", "entzündete", "entzündeten", "entzündetet", "entzündeten");
        vt.AddVerbTensesE("ignite", "ignite", "ignite", "ignites", "ignite", "ignite", "ignite", "ignited", "ignited", "ignited", "ignited", "ignited", "ignited");
        vt.AddVerbTensesS("encender", "enciendo", "enciendes", "enciende", "encendemos", "encendéis", "encienden", "encendí", "encendiste", "encendió", "encendimos", "encendisteis", "encendieron", "encendía", "encendías", "encendía", "encendíamos", "encendíais", "encendían");

        vt = iff.VTL.AddVT(VT_delete);
        vt.AddVerbTensesG("löschen", "lösche", "löschst", "löscht", "löschen", "löscht", "löschen", "löschte", "löschst", "löschte", "löschten", "löschtet", "löschten");
        vt.AddVerbTensesE("delete", "delete", "delete", "deletes", "delete", "delete", "delete", "deleted", "deleted", "deleted", "deleted", "deleted", "deleted");
        vt.AddVerbTensesS("borrar", "borro", "borras", "borra", "borramos", "borráis", "borran", "borré", "borraste", "borró", "borramos", "borrasteis", "borraron", "borraba", "borrabas", "borraba", "borrábamos", "borrabais", "borraban");

        vt = iff.VTL.AddVT(VT_fish);
        vt.AddVerbTensesG("angeln", "angle", "angelst", "angelt", "angeln", "angelt", "angeln", "angelte", "angeltest", "angelte", "angelten", "angeltet", "angelten");
        vt.AddVerbTensesE("fish", "fish", "fish", "fishs", "fish", "fish", "fish", "fished", "fished", "fished", "fished", "fished", "fished");
        vt.AddVerbTensesS("pescar", "pesco", "pescas", "pesca", "pescamos", "pescáis", "pescan", "pesqué", "pescaste", "pescó", "pescamos", "pescasteis", "pescaron", "pescaba", "pescabas", "pescaba", "pescábamos", "pescabais", "pescaban");

        vt = iff.VTL.AddVT(VT_like);
        vt.AddVerbTensesG("mögen", "mag", "magst", "mag", "mögen", "mögt", "mögen", "mochte", "mochtest", "mochte", "mochten", "mochtet", "mochten");
        vt.AddVerbTensesE("like", "like", "like", "likes", "like", "like", "like", "liked", "liked", "liked", "liked", "liked", "fished");
        vt.AddVerbTensesS("gustar", "gusto", "gustas", "gusta", "gustamos", "gustáis", "gustan", "gusté", "gustaste", "gustó", "gustamos", "gustasteis", "gustaron", "gustaba", "gustabas", "gustaba", "gustábamos", "gustabais", "gustaban");

        vt = iff.VTL.AddVT(VT_speak);
        vt.AddVerbTensesG("sprechen", "spreche", "sprichst", "spricht", "sprechen", "sprecht", "sprechen", "sprach", "sprachst", "sprach", "sprachen", "spracht", "sprachen");
        vt.AddVerbTensesE("speak", "speak", "speak", "speaks", "speak", "speak", "speak", "spoke", "spoke", "spoke", "spoke", "spoke", "spoke");
        vt.AddVerbTensesS("hablar", "hablo", "hablas", "habla", "hablamos", "habláis", "hablan", "hablé", "hablaste", "habló", "hablamos", "hablasteis", "hablaron", "hablaba", "hablabas", "hablaba", "hablábamos", "hablabais", "hablaban");

        vt = iff.VTL.AddVT(VT_touch);
        vt.AddVerbTensesG("berühren", "berühre", "berührst", "berührt", "berühren", "berührt", "berühren", "berührte", "berührtest", "berührte", "berührten", "berührtet", "berührten");
        vt.AddVerbTensesE("touch", "touch", "touch", "touchs", "touch", "touch", "touch", "touched", "touched", "touched", "touched", "touched", "touched");
        vt.AddVerbTensesS("tocar", "toco", "tocas", "toca", "tocamos", "tocáis", "tocan", "toqué", "tocaste", "tocó", "tocamos", "tocasteis", "tocaron", "tocaba", "tocabas", "tocaba", "tocábamos", "tocabais", "tocaban");

        vt = iff.VTL.AddVT(VT_unlock);
        vt.AddVerbTensesG("schließen", "schließe", "schließst", "schließt", "schließen", "schließt", "schließen", "schloss", "schlosst", "schloss", "schlossen", "schlosst", "schlossen");
        vt.AddVerbTensesE("unlock", "unlock", "unlock", "unlocks", "unlock", "unlock", "unlock", "unlocked", "unlocked", "unlocked", "unlocked", "unlocked", "unlocked");
        vt.AddVerbTensesS("desbloquear", "desbloqueo", "desbloqueas", "desbloquea", "desbloqueamos", "desbloqueáis", "desbloquean", "desbloqueé", "desbloqueaste", "desbloqueó", "desbloqueamos", "desbloqueasteis", "desbloquearon", "desbloqueaba", "desbloqueabas", "desbloqueaba", "desbloqueábamos", "desbloqueabais", "desbloqueaban");

        vt = iff.VTL.AddVT(VT_lock);
        vt.AddVerbTensesG("schließen", "schließe", "schließst", "schließt", "schließen", "schließt", "schließen", "schloss", "schlosst", "schloss", "schlossen", "schlosst", "schlossen");
        vt.AddVerbTensesE("lock", "lock", "lock", "locks", "lock", "lock", "lock", "locked", "locked", "locked", "locked", "locked", "locked");
        vt.AddVerbTensesS("bloquear", "bloqueo", "bloqueas", "bloquea", "bloqueamos", "bloqueáis", "bloquean", "bloqueé", "bloqueaste", "bloqueó", "bloqueamos", "bloqueasteis", "bloquearon", "bloqueaba", "bloqueabas", "bloqueaba", "bloqueábamos", "bloqueabais", "bloqueaban");

        vt = iff.VTL.AddVT(VT_fit);
        vt.AddVerbTensesG("passen", "passe", "passt", "passt", "passen", "passt", "passen", "passte", "passtest", "passte", "passten", "passtet", "passten");
        vt.AddVerbTensesE("fit", "fit", "fit", "fits", "fit", "fit", "fit", "fit", "fit", "fit", "fit", "fit", "fit");
        vt.AddVerbTensesS("encajar", "encajo", "encajas", "encaja", "encajamos", "encajáis", "encajan", "encajé", "encajaste", "encajó", "encajamos", "encajasteis", "encajaron", "encajaba", "encajabas", "encajaba", "encajábamos", "encajabais", "encajaban");

        vt = iff.VTL.AddVT(VT_lead);
        vt.AddVerbTensesG("führen", "führe", "führst", "führt", "führen", "führt", "führen", "führte", "führtest", "führte", "führten", "führtet", "führten");
        vt.AddVerbTensesE("lead", "lead", "lead", "leads", "lead", "lead", "lead", "led", "led", "led", "led", "led", "led");
        vt.AddVerbTensesS("guiar", "guio", "guias", "guia", "guiamos", "guiáis", "guian", "guié", "guiaste", "guió", "guiamos", "guiasteis", "guiaron", "guiaba", "guiabas", "guiaba", "guiábamos", "guiabais", "guiaban");

        vt = iff.VTL.AddVT(VT_evade);
        vt.AddVerbTensesG("ausweichen", "weiche", "weichst", "weicht", "weichen", "weicht", "weichen", "wich", "wichst", "wich", "wichen", "wicht", "wichen");
        vt.AddVerbTensesE("evade", "evade", "evade", "evades", "evade", "evade", "evade", "evaded", "evaded", "evaded", "evaded", "evaded", "evaded");
        vt.AddVerbTensesS("esquivar", "esquivo", "esquivas", "esquiva", "esquivamos", "esquiváis", "esquivan", "esquivé", "esquivaste", "esquivó", "esquivamos", "esquivasteis", "esquivaron", "esquivaba", "esquivabas", "esquivaba", "esquivábamos", "esquivabais", "esquivaban");

        vt = iff.VTL.AddVT(VT_lift);
        vt.AddVerbTensesG("heben", "hebe", "hebst", "hebt", "heben", "hebt", "heben", "hob", "hobst", "hob", "hoben", "hobt", "hoben");
        vt.AddVerbTensesE("lift", "lift", "lift", "lifts", "lift", "lift", "lift", "lifted", "lifted", "lifted", "lifted", "lifted", "lifted");
        vt.AddVerbTensesS("levantar", "levanto", "levantas", "levanta", "levantamos", "levantáis", "levantan", "levanté", "levantaste", "levantó", "levantamos", "levantasteis", "levantaron", "levantaba", "levantabas", "levantaba", "levantábamos", "levantabais", "levantaban");

        vt = iff.VTL.AddVT(VT_knock);
        vt.AddVerbTensesG("klopfen", "klopfe", "klopfst", "klopft", "klopfen", "klopft", "klopfen", "klopfte", "klopftet", "klopfte", "klopften", "klopftet", "klopften");
        vt.AddVerbTensesE("knock", "knock", "knock", "knocks", "knock", "knock", "knock", "knocked", "knocked", "knocked", "knocked", "knocked", "knocked");
        vt.AddVerbTensesS("golpear", "golpeo", "golpeas", "golpea", "golpeamos", "golpeáis", "golpean", "golpeé", "golpeaste", "golpeó", "golpeamos", "golpeasteis", "golpearon", "golpeaba", "golpeabas", "golpeaba", "golpeábamos", "golpeabais", "golpeaban");

        vt = iff.VTL.AddVT(VT_show);
        vt.AddVerbTensesG("zeigen", "zeige", "zeigst", "zeigt", "zeigen", "zeigt", "zeigen", "zeigte", "zeigtest", "zeigte", "zeigten", "zeigtet", "zeigten");
        vt.AddVerbTensesE("show", "show", "show", "shows", "show", "show", "show", "showed", "showed", "showed", "showed", "showed", "showed");
        vt.AddVerbTensesS("mostrar", "muestro", "muestras", "muestra", "mostramos", "mostráis", "muestran", "mostré", "mostraste", "mostró", "mostramos", "mostrasteis", "mostraron", "mostraba", "mostrabas", "mostraba", "mostrábamos", "mostrabais", "mostraban");

        vt = iff.VTL.AddVT(VT_yell);
        vt.AddVerbTensesG("brüllen", "brülle", "brüllst", "brüllt", "brüllen", "brüllt", "brüllen", "brüllte", "brülltest", "brüllte", "brüllten", "brülltet", "brüllten");
        vt.AddVerbTensesE("yell", "yell", "yell", "yells", "yell", "yell", "yell", "yelled", "yelled", "yelled", "yelled", "yelled", "yelled");
        vt.AddVerbTensesS("gritar", "grito", "gritas", "grita", "gritamos", "gritáis", "gritan", "grité", "gritaste", "gritó", "gritamos", "gritasteis", "gritaron", "gritaba", "gritabas", "gritaba", "gritábamos", "gritabais", "gritaban");

        vt = iff.VTL.AddVT(VT_hum);
        vt.AddVerbTensesG("brummen", "brumme", "brummst", "brummt", "brummen", "brummt", "brummen", "brummte", "brummtest", "brummte", "brummten", "brummtet", "brummten");
        vt.AddVerbTensesE("hum", "hum", "hum", "hums", "hum", "hum", "hum", "hummed", "hummed", "hummed", "hummed", "hummed", "hummed");
        vt.AddVerbTensesS("tararear", "tarareo", "tarareas", "tararea", "tarareamos", "tarareáis", "tararean", "tarareé", "tarareaste", "tarareó", "tarareamos", "tarareasteis", "tararearon", "tarareaba", "tarareabas", "tarareaba", "tarareábamos", "tarareabais", "tarareaban");

        vt = iff.VTL.AddVT(VT_reply);
        vt.AddVerbTensesG("entgegnen", "entgegne", "entgegnest", "entgegnet", "entgegnen", "entgegnet", "entgegnen", "entgegnete", "entgegnetest", "entgegnete", "entgegneten", "entgegnetet", "entgegneten");
        vt.AddVerbTensesE("reply", "reply", "reply", "replys", "reply", "reply", "reply", "replied", "replied", "replied", "replied", "replied", "replied");
        vt.AddVerbTensesS("responder", "respondo", "respondes", "responde", "respondemos", "respondéis", "responden", "respondí", "respondiste", "respondió", "respondimos", "respondisteis", "respondieron", "respondía", "respondías", "respondía", "respondíamos", "respondíais", "respondían");

        vt = iff.VTL.AddVT(VT_mention);
        vt.AddVerbTensesG("erwähnen", "erwähne", "erwähnst", "erwähnt", "erwähnen", "erwähnt", "erwähnen", "erwähnte", "erwähntest", "erwähnte", "erwähnten", "erwähntet", "erwähnten");
        vt.AddVerbTensesE("mention", "mention", "mention", "mentions", "mention", "mention", "mention", "mentioned", "mentioned", "mentioned", "mentioned", "mentioned", "mentioned");
        vt.AddVerbTensesS("mencionar", "menciono", "mencionas", "menciona", "mencionamos", "mencionáis", "mencionan", "mencioné", "mencionaste", "mencionó", "mencionamos", "mencionasteis", "mencionaron", "mencionaba", "mencionabas", "mencionaba", "mencionábamos", "mencionabais", "mencionaban");

        vt = iff.VTL.AddVT(VT_whisper);
        vt.AddVerbTensesG("flüstern", "flüstere", "flüsterst", "flüstert", "flüstern", "flüstert", "flüstern", "flüsterte", "flüstertest", "flüsterte", "flüsterten", "flüstertet", "flüsterten");
        vt.AddVerbTensesE("whisper", "whisper", "whisper", "whispers", "whisper", "whisper", "whisper", "whispered", "whispered", "whispered", "whispered", "whispered", "whispered");
        vt.AddVerbTensesS("susurrar", "susurro", "susurras", "susurra", "susurramos", "susurráis", "susurran", "susurré", "susurraste", "susurró", "susurramos", "susurrasteis", "susurraron", "susurraba", "susurrabas", "susurraba", "susurrábamos", "susurrabais", "susurraban");

        vt = iff.VTL.AddVT(VT_grunt);
        vt.AddVerbTensesG("grunzen", "grunze", "grunzst", "grunzt", "grunzen", "grunzt", "grunzen", "grunzte", "grunztest", "grunzte", "grunzten", "grunztet", "grunzten");
        vt.AddVerbTensesE("grunt", "grunt", "grunt", "grunts", "grunt", "grunt", "grunt", "grunted", "grunted", "grunted", "grunted", "grunted", "grunted");
        vt.AddVerbTensesS("gruñir", "gruño", "gruñes", "gruñe", "gruñimos", "gruñís", "gruñen", "gruñí", "gruñiste", "gruñió", "gruñimos", "gruñisteis", "gruñieron", "gruñía", "gruñías", "gruñía", "gruñíamos", "gruñíais", "gruñían");

        vt = iff.VTL.AddVT(VT_whoop);
        vt.AddVerbTensesG("jauchzen", "jauchze", "jauchzt", "jauchzt", "jauchzen", "jauchzt", "jauchzen", "jauchzte", "jauchztest", "jauchzte", "jauchzten", "jauchztet", "jauchzten");
        vt.AddVerbTensesE("whoop", "whoop", "whoop", "whoops", "whoop", "whoop", "whoop", "whooped", "whooped", "whooped", "whooped", "whooped", "whooped");
        vt.AddVerbTensesS("vitorear", "vitoreo", "vitoreas", "vitorea", "vitoreamos", "vitoreáis", "vitorean", "vitoreé", "vitoreaste", "vitoreó", "vitoreamos", "vitoreasteis", "vitorearon", "vitoreaba", "vitoreabas", "vitoreaba", "vitoreábamos", "vitoreabais", "vitoreaban");

        vt = iff.VTL.AddVT(VT_gasp);
        vt.AddVerbTensesG("keuchen", "keuche", "keuchst", "keucht", "keuchen", "keucht", "keuchen", "keuchte", "keuchtest", "keuchte", "keuchten", "keuchtet", "keuchten");
        vt.AddVerbTensesE("gasp", "gasp", "gasp", "gasps", "gasp", "gasp", "gasp", "gasped", "gasped", "gasped", "gasped", "gasped", "gasped");
        vt.AddVerbTensesS("jadear", "jadeo", "jadeas", "jadea", "jadeamos", "jadeáis", "jadean", "jadeé", "jadeaste", "jadeó", "jadeamos", "jadeasteis", "jadearon", "jadeaba", "jadeabas", "jadeaba", "jadeábamos", "jadeabais", "jadeaban");

        vt = iff.VTL.AddVT(VT_screech);
        vt.AddVerbTensesG("kreischen", "kreische", "kreischst", "kreischt", "kreischen", "kreischt", "kreischen", "kreischte", "kreischtest", "kreischte", "kreischten", "kreischtet", "kreischten");
        vt.AddVerbTensesE("screech", "screech", "screech", "screechs", "screech", "screech", "screech", "screeched", "screeched", "screeched", "screeched", "screeched", "screeched");
        vt.AddVerbTensesS("chillar", "chillo", "chillas", "chilla", "chillamos", "chilláis", "chillan", "chillé", "chillaste", "chilló", "chillamos", "chillasteis", "chillaron", "chillaba", "chillabas", "chillaba", "chillábamos", "chillabais", "chillaban");

        vt = iff.VTL.AddVT(VT_laugh);
        vt.AddVerbTensesG("lachen", "lache", "lachst", "lacht", "lachen", "lacht", "lachen", "lachte", "lachtest", "lachte", "lachten", "lachtet", "lachten");
        vt.AddVerbTensesE("laugh", "laugh", "laugh", "laughs", "laugh", "laugh", "laugh", "laughed", "laughed", "laughed", "laughed", "laughed", "laughed");
        vt.AddVerbTensesS("reír", "río", "ríes", "ríe", "reímos", "reís", "ríen", "reí", "reíste", "rio", "reímos", "reísteis", "rieron", "reía", "reías", "reía", "reíamos", "reíais", "reían");

        vt = iff.VTL.AddVT(VT_purr);
        vt.AddVerbTensesG("säuseln", "säusle", "säuselst", "säuselt", "säuseln", "säuselt", "säuseln", "säuselte", "säuseltest", "säuselte", "säuselten", "säuseltet", "säuselten");
        vt.AddVerbTensesE("purr", "purr", "purr", "purrs", "purr", "purr", "purr", "purred", "purred", "purred", "purred", "purred", "purred");
        vt.AddVerbTensesS("ronronear", "ronroneo", "ronroneas", "ronronea", "ronroneamos", "ronroneáis", "ronronean", "ronroneé", "ronroneaste", "ronroneó", "ronroneamos", "ronroneasteis", "ronronearon", "ronroneaba", "ronroneabas", "ronroneaba", "ronroneábamos", "ronroneabais", "ronroneaban");

        vt = iff.VTL.AddVT(VT_scream);
        vt.AddVerbTensesG("schreien", "schreie", "schreist", "schreit", "schreien", "schreit", "schreien", "schrie", "schriest", "schrie", "schrien", "schriet", "schrien");
        vt.AddVerbTensesE("scream", "scream", "scream", "screams", "scream", "scream", "scream", "screamed", "screamed", "screamed", "screamed", "screamed", "screamed");
        vt.AddVerbTensesS("gritar", "grito", "gritas", "grita", "gritamos", "gritáis", "gritan", "grité", "gritaste", "gritó", "gritamos", "gritasteis", "gritaron", "gritaba", "gritabas", "gritaba", "gritábamos", "gritabais", "gritaban");

        vt = iff.VTL.AddVT(VT_whisper2);
        vt.AddVerbTensesG("wispern", "wispere", "wisperst", "wispert", "wispern", "wispert", "wispern", "wisperte", "wispertest", "wisperte", "wisperten", "wispertet", "wisperten");
        vt.AddVerbTensesE("whisper", "whisper", "whisper", "whispers", "whisper", "whisper", "whisper", "whispered", "whispered", "whispered", "whispered", "whispered", "whispered");
        vt.AddVerbTensesS("susurrar", "susurro", "susurras", "susurra", "susurramos", "susurráis", "susurran", "susurré", "susurraste", "susurró", "susurramos", "susurrasteis", "susurraron", "susurraba", "susurrabas", "susurraba", "susurrábamos", "susurrabais", "susurraban");

        vt = iff.VTL.AddVT(VT_rage);
        vt.AddVerbTensesG("wüten", "wüte", "wütest", "wütet", "wüten", "wütet", "wüten", "wütete", "wütetest", "wütete", "wüteten", "wütetet", "wüteten");
        vt.AddVerbTensesE("rage", "rage", "rage", "rages", "rage", "rage", "rage", "raged", "raged", "raged", "raged", "raged", "raged");
        vt.AddVerbTensesS("rabiar", "rabio", "rabias", "rabia", "rabiamos", "rabiáis", "rabian", "rabié", "rabiaste", "rabió", "rabiamos", "rabiasteis", "rabiaron", "rabiaba", "rabiabas", "rabiaba", "rabiábamos", "rabiabais", "rabiaban");

        vt = iff.VTL.AddVT(VT_honk);
        vt.AddVerbTensesG("tröten", "tröte", "trötest", "trötet", "tröten", "trötet", "tröten", "trötete", "trötetest", "trötete", "tröteten", "trötetet", "tröteten");
        vt.AddVerbTensesE("honk", "honk", "honk", "honks", "honk", "honk", "honk", "honked", "honked", "honked", "honked", "honked", "honked");
        vt.AddVerbTensesS("pitar", "pito", "pitas", "pita", "pitamos", "pitáis", "pitan", "pité", "pitaste", "pitó", "pitamos", "pitasteis", "pitaron", "pitaba", "pitabas", "pitaba", "pitábamos", "pitabais", "pitaban");

        vt = iff.VTL.AddVT(VT_hiss);
        vt.AddVerbTensesG("zischen", "zische", "zischst", "zischt", "zischen", "zischt", "zischen", "zischte", "zischtest", "zischte", "zischten", "zischtet", "zischte");
        vt.AddVerbTensesE("hiss", "hiss", "hiss", "hisses", "hiss", "hiss", "hiss", "hissed", "hissed", "hissed", "hissed", "hissed", "hissed");
        vt.AddVerbTensesS("sisear", "siseo", "siseas", "sisea", "siseamos", "siseáis", "sisean", "siseé", "siseaste", "siseó", "siseamos", "siseasteis", "sisearon", "siseaba", "siseabas", "siseaba", "siseábamos", "siseabais", "siseaban");

        vt = iff.VTL.AddVT(VT_giggle);
        vt.AddVerbTensesG("kichern", "kichere", "kicherst", "kichert", "kichern", "kichert", "kichern", "kicherte", "kichertest", "kicherte", "kicherten", "kichertet", "kicherten");
        vt.AddVerbTensesE("giggle", "giggle", "giggle", "giggles", "giggle", "giggle", "giggle", "giggled", "giggled", "giggled", "giggled", "giggled", "giggled");
        vt.AddVerbTensesS("reírse", "me río", "te ríes", "se ríe", "nos reímos", "os reís", "se ríen", "me reí", "te reíste", "se rio", "nos reímos", "os reísteis", "se rieron", "me reía", "te reías", "se reía", "nos reíamos", "os reíais", "se reían");

        vt = iff.VTL.AddVT(VT_explain);
        vt.AddVerbTensesG("erklären", "erkläre", "erklärst", "erklärt", "erklären", "erklärt", "erklären", "erklärte", "erklärtest", "erklärtet", "erklärten", "erklärtet", "erklärten");
        vt.AddVerbTensesE("explain", "explain", "explain", "explains", "explain", "explain", "explain", "explained", "explained", "explained", "explained", "explained", "explained");
        vt.AddVerbTensesS("explicar", "explico", "explicas", "explica", "explicamos", "explicáis", "explican", "expliqué", "explicaste", "explicó", "explicamos", "explicasteis", "explicaron", "explicaba", "explicabas", "explicaba", "explicábamos", "explicabais", "explicaban");


        vt = iff.VTL.AddVT(VT_plead);
        vt.AddVerbTensesG("flehen", "flehe", "flehst", "fleht", "flehen", "fleht", "flehen", "flehte", "flehtest", "flehte", "flehten", "flehtet", "flehten");
        vt.AddVerbTensesE("plead", "plead", "plead", "pleads", "plead", "plead", "plead", "pleaded", "pleaded", "pleaded", "pleaded", "pleaded", "explained");
        vt.AddVerbTensesS("suplicar", "suplico", "suplicas", "suplica", "suplicamos", "suplicáis", "suplican", "supliqué", "suplicaste", "suplicó", "suplicamos", "suplicasteis", "suplicaron", "suplicaba", "suplicabas", "suplicaba", "suplicábamos", "suplicabais", "suplicaban");

        vt = iff.VTL.AddVT(VT_fabulate);
        vt.AddVerbTensesG("fabulieren", "fabuliere", "fabulierst", "fabuliert", "fabulieren", "fabuliert", "fabulieren", "fabulierte", "fabuliertest", "fabulierte", "fabulierten", "fabuliertet", "fabulierten");
        vt.AddVerbTensesE("fabulate", "fabulate", "fabulate", "fabulates", "fabulate", "fabulate", "fabulate", "fabulated", "fabulated", "fabulated", "fabulated", "fabulated", "fabulated");
        vt.AddVerbTensesS("fabular", "fabulo", "fabulas", "fabula", "fabulamos", "fabuláis", "fabulan", "fabulé", "fabulaste", "fabuló", "fabulamos", "fabulasteis", "fabularon", "fabulaba", "fabulabas", "fabulaba", "fabulábamos", "fabulabais", "fabulaban");

        vt = iff.VTL.AddVT(VT_lecture);
        vt.AddVerbTensesG("dozieren", "doziere", "dozierst", "doziert", "dozieren", "doziert", "dozieren", "dozierte", "doziertest", "dozierte", "dozierten", "doziertet", "dozierten");
        vt.AddVerbTensesE("lecture", "lecture", "lecture", "lectures", "lecture", "lecture", "lecture", "lectured", "lectured", "lectured", "lectured", "lectured", "lectured");
        vt.AddVerbTensesS("disertar", "diserto", "disertas", "diserta", "disertamos", "disertáis", "disertan", "diserté", "disertaste", "disertó", "disertamos", "disertasteis", "disertaron", "disertaba", "disertabas", "disertaba", "disertábamos", "disertabais", "disertaban");

        vt = iff.VTL.AddVT(VT_threaten);
        vt.AddVerbTensesG("drohen", "drohe", "drohst", "droht", "drohen", "droht", "drohen", "drohte", "drohtest", "drohte", "drohten", "drohtet", "drohten");
        vt.AddVerbTensesE("threaten", "threaten", "threaten", "threatens", "threaten", "threaten", "threaten", "threatened", "threatened", "threatened", "threatened", "threatened", "threatened");
        vt.AddVerbTensesS("amenazar", "amenazo", "amenazas", "amenaza", "amenazamos", "amenazáis", "amenazan", "amenacé", "amenazaste", "amenazó", "amenazamos", "amenazasteis", "amenazaron", "amenazaba", "amenazabas", "amenazaba", "amenazábamos", "amenazabais", "amenazaban");

        vt = iff.VTL.AddVT(VT_rejoice);
        vt.AddVerbTensesG("frohlocken", "frohlocke", "frohlockst", "frohlockt", "frohlocken", "frohlockt", "frohlocken", "frohlockte", "frohlocktest", "frohlockte", "frohlockten", "frohlocktet", "frohlockten");
        vt.AddVerbTensesE("rejoice", "rejoice", "rejoice", "rejoices", "rejoice", "rejoice", "rejoice", "rejoiced", "rejoiced", "rejoiced", "rejoiced", "rejoiced", "rejoiced");
        vt.AddVerbTensesS("alegrarse", "me alegro", "te alegras", "se alegra", "nos alegramos", "os alegráis", "se alegran", "me alegré", "te alegraste", "se alegró", "nos alegramos", "os alegrasteis", "se alegraron", "me alegraba", "te alegrabas", "se alegraba", "nos alegrábamos", "os alegrabais", "se alegraban");

        vt = iff.VTL.AddVT(VT_grumble);
        vt.AddVerbTensesG("grummeln", "grummle", "grummelst", "grummelt", "grummeln", "grummelt", "grummeln", "grummelte", "grummeltest", "grummelte", "grummelten", "grummeltet", "grummelten");
        vt.AddVerbTensesE("grumble", "grumble", "grumble", "grumbles", "grumble", "grumble", "grumble", "grumbled", "grumbled", "grumbled", "grumbled", "grumbled", "grumbled");
        vt.AddVerbTensesS("refunfuñar", "refunfuño", "refunfuñas", "refunfuña", "refunfuñamos", "refunfuñáis", "refunfuñan", "refunfuñé", "refunfuñaste", "refunfuñó", "refunfuñamos", "refunfuñasteis", "refunfuñaron", "refunfuñaba", "refunfuñabas", "refunfuñaba", "refunfuñábamos", "refunfuñabais", "refunfuñaban");

        vt = iff.VTL.AddVT(VT_grumble2);
        vt.AddVerbTensesG("maulen", "maule", "maulst", "mault", "maulen", "mault", "maulen", "maulte", "maultest", "maulte", "maulten", "maultet", "maulten");
        vt.AddVerbTensesE("grumble", "grumble", "grumble", "grumbles", "grumble", "grumble", "grumble", "grumbled", "grumbled", "grumbled", "grumbled", "grumbled", "grumbled");
        vt.AddVerbTensesS("protestar", "protesto", "protestas", "protesta", "protestamos", "protestáis", "protestan", "protesté", "protestaste", "protestó", "protestamos", "protestasteis", "protestaron", "protestaba", "protestabas", "protestaba", "protestábamos", "protestabais", "protestaban");

        vt = iff.VTL.AddVT(VT_brag);
        vt.AddVerbTensesG("prahlen", "prahle", "prahlst", "prahlt", "prahlen", "prahlt", "prahlen", "prahlte", "prahltest", "prahlte", "prahlten", "prahltet", "prahlten");
        vt.AddVerbTensesE("brag", "brag", "brag", "brags", "brag", "brag", "brag", "bragged", "bragged", "bragged", "bragged", "bragged", "bragged");
        vt.AddVerbTensesS("presumir", "presumo", "presumes", "presume", "presumimos", "presumís", "presumen", "presumí", "presumiste", "presumió", "presumimos", "presumisteis", "presumieron", "presumía", "presumías", "presumía", "presumíamos", "presumíais", "presumían");

        vt = iff.VTL.AddVT(VT_sigh);
        vt.AddVerbTensesG("seufzen", "seufze", "seufzst", "seufzt", "seufzen", "seufzt", "seufzen", "seufzte", "seufztest", "seufzte", "seufzten", "seufztet", "seufzten");
        vt.AddVerbTensesE("sigh", "sigh", "sigh", "sighs", "sigh", "sigh", "sigh", "sighed", "sighed", "sighed", "sighed", "sighed", "sighed");
        vt.AddVerbTensesS("suspirar", "suspiro", "suspiras", "suspira", "suspiramos", "suspiráis", "suspiran", "suspiré", "suspiraste", "suspiró", "suspiramos", "suspirasteis", "suspiraron", "suspiraba", "suspirabas", "suspiraba", "suspirábamos", "suspirabais", "suspiraban");

        vt = iff.VTL.AddVT(VT_moan);
        vt.AddVerbTensesG("stöhnen", "stöhne", "stöhnst", "stöhnt", "stöhnen", "stöhnt", "stöhnen", "stöhnte", "stöhntest", "stöhnte", "stöhnten", "stöhntet", "stöhnten");
        vt.AddVerbTensesE("moan", "moan", "moan", "moans", "moan", "moan", "moan", "moaned", "moaned", "moaned", "moaned", "moaned", "moaned");
        vt.AddVerbTensesS("gemir", "gemo", "gemes", "geme", "gemimos", "gemís", "gemen", "gemí", "gemiste", "gemió", "gemimos", "gemisteis", "gemieron", "gemía", "gemías", "gemía", "gemíamos", "gemíais", "gemían");

        vt = iff.VTL.AddVT(VT_report);
        vt.AddVerbTensesG("berichten", "berichte", "berichtest", "berichtet", "berichten", "berichtet", "berichten", "berichtete", "berichtetest", "berichtete", "berichteten", "berichtetet", "berichteten");
        vt.AddVerbTensesE("report", "report", "report", "reports", "report", "report", "report", "reported", "reported", "reported", "reported", "reported", "reported");
        vt.AddVerbTensesS("informar", "informo", "informas", "informa", "informamos", "informáis", "informan", "informé", "informaste", "informó", "informamos", "informasteis", "informaron", "informaba", "informabas", "informaba", "informábamos", "informabais", "informaban");

        vt = iff.VTL.AddVT(VT_groan);
        vt.AddVerbTensesG("ächzen", "ächze", "ächzst", "ächzt", "ächzen", "ächzt", "ächzen", "ächzte", "ächztest", "ächzte", "ächzten", "ächztet", "ächzten");
        vt.AddVerbTensesE("groan", "groan", "groan", "groans", "groan", "groan", "groan", "groaned", "groaned", "groaned", "groaned", "groaned", "groaned");
        vt.AddVerbTensesS("gemir", "gemo", "gemes", "geme", "gemimos", "gemís", "gemen", "gemí", "gemiste", "gemió", "gemimos", "gemisteis", "gemieron", "gemía", "gemías", "gemía", "gemíamos", "gemíais", "gemían");

        vt = iff.VTL.AddVT(VT_beg);
        vt.AddVerbTensesG("betteln", "bettle", "bettelst", "bettelt", "betteln", "bettelt", "betteln", "bettelte", "betteltest", "bettelte", "bettelten", "betteltet", "bettelten");
        vt.AddVerbTensesE("beg", "beg", "beg", "begs", "beg", "beg", "beg", "begged", "begged", "begged", "begged", "begged", "begged");
        vt.AddVerbTensesS("mendigar", "mendigo", "mendigas", "mendiga", "mendigamos", "mendigáis", "mendigan", "mendigué", "mendigaste", "mendigó", "mendigamos", "mendigasteis", "mendigaron", "mendigaba", "mendigabas", "mendigaba", "mendigábamos", "mendigabais", "mendigaban");

        vt = iff.VTL.AddVT(VT_swagger);
        vt.AddVerbTensesG("schwadronieren", "schwadroniere", "schwadronierst", "schwadroniert", "schwadronieren", "schwadroniert", "schwadronieren", "schwadronierte", "schwadroniertest", "schwadronierte", "schwadronierten", "schwadroniertet", "schwadronierten");
        vt.AddVerbTensesE("swagger", "swagger", "swagger", "swaggers", "swagger", "swagger", "swagger", "swaggered", "swaggered", "swaggered", "swaggered", "swaggered", "swaggered");
        vt.AddVerbTensesS("fanfarronear", "fanfarroneo", "fanfarroneas", "fanfarronea", "fanfarroneamos", "fanfarroneáis", "fanfarronean", "fanfarroneé", "fanfarroneaste", "fanfarroneó", "fanfarroneamos", "fanfarroneasteis", "fanfarronearon", "fanfarroneaba", "fanfarroneabas", "fanfarroneaba", "fanfarroneábamos", "fanfarroneabais", "fanfarroneaban");

        vt = iff.VTL.AddVT(VT_answer);
        vt.AddVerbTensesG("antworten", "antworte", "antwortest", "antwortet", "antworten", "antwortet", "antworten", "antwortete", "antwortetest", "antwortete", "antworteten", "antwortetet", "antworteten");
        vt.AddVerbTensesE("answer", "answer", "answer", "answers", "answer", "answer", "answer", "answered", "answered", "answered", "answered", "answered", "answered");
        vt.AddVerbTensesS("responder", "respondo", "respondes", "responde", "respondemos", "respondéis", "responden", "respondí", "respondiste", "respondió", "respondimos", "respondisteis", "respondieron", "respondía", "respondías", "respondía", "respondíamos", "respondíais", "respondían");

        vt = iff.VTL.AddVT(VT_mumble);
        vt.AddVerbTensesG("murmeln", "murmle", "murmelst", "murmelt", "murmeln", "murmelt", "murmeln", "murmelte", "murmeltest", "murmelte", "murmelten", "murmeltet", "murmelten");
        vt.AddVerbTensesE("mumble", "mumble", "mumble", "mumbles", "mumble", "mumble", "mumble", "mumbled", "mumbled", "mumbled", "mumbled", "mumbled", "mumbled");
        vt.AddVerbTensesS("murmurar", "murmuro", "murmuras", "murmura", "murmuramos", "murmuráis", "murmuran", "murmuré", "murmuraste", "murmuró", "murmuramos", "murmurasteis", "murmuraron", "murmuraba", "murmurabas", "murmuraba", "murmurábamos", "murmurabais", "murmuraban");

        vt = iff.VTL.AddVT(VT_implore);
        vt.AddVerbTensesG("beschwören", "beschwöre", "beschwörst", "beschwört", "beschwören", "beschwört", "beschwören", "beschwörte", "beschwörtest", "beschwörte", "beschwörten", "beschwörtet", "beschwörten");
        vt.AddVerbTensesE("implore", "implore", "implore", "implores", "implore", "implore", "implore", "implored", "implored", "implored", "implored", "implored", "implored");
        vt.AddVerbTensesS("implorar", "imploro", "imploras", "implora", "imploramos", "imploráis", "imploran", "imploré", "imploraste", "imploró", "imploramos", "implorasteis", "imploraron", "imploraba", "implorabas", "imploraba", "implorábamos", "implorabais", "imploraban");

        vt = iff.VTL.AddVT(VT_shout);
        vt.AddVerbTensesG("rufen", "rufe", "rufst", "ruft", "rufen", "ruft", "rufen", "rief", "riefst", "rief", "riefen", "rieft", "riefen");
        vt.AddVerbTensesE("shout", "shout", "shout", "shouts", "shout", "shout", "shout", "shouted", "shouted", "shouted", "shouted", "shouted", "shouted");
        vt.AddVerbTensesS("gritar", "grito", "gritas", "grita", "gritamos", "gritáis", "gritan", "grité", "gritaste", "gritó", "gritamos", "gritasteis", "gritaron", "gritaba", "gritabas", "gritaba", "gritábamos", "gritabais", "gritaban");

        vt = iff.VTL.AddVT(VT_urge);
        vt.AddVerbTensesG("drängeln", "drängle", "drängelst", "drängelt", "drängeln", "drängelt", "drängeln", "drängelte", "drängeltest", "drängelte", "drängelten", "drängeltet", "drängelten");
        vt.AddVerbTensesE("urge", "urge", "urge", "urges", "urge", "urge", "urge", "urged", "urged", "urged", "urged", "urged", "urged");
        vt.AddVerbTensesS("apremiar", "apremio", "apremias", "apremia", "apremiamos", "apremiáis", "apremian", "apremié", "apremiaste", "apremió", "apremiamos", "apremiasteis", "apremiaron", "apremiaba", "apremiabas", "apremiaba", "apremiábamos", "apremiabais", "apremiaban");

        vt = iff.VTL.AddVT(VT_appease);
        vt.AddVerbTensesG("beschwichtigen", "beschwichtige", "beschwichtigst", "beschwichtigt", "beschwichtigen", "beschwichtigt", "beschwichtigen", "beschwichtigte", "beschwichtigtest", "beschwichtigte", "beschwichtigten", "beschwichtigtet", "beschwichtigten");
        vt.AddVerbTensesE("appease", "appease", "appease", "appeases", "appease", "appease", "appease", "appeased", "appeased", "appeased", "appeased", "appeased", "appeased");
        vt.AddVerbTensesS("apaciguar", "apaciguo", "apaciguas", "apacigua", "apaciguamos", "apaciguáis", "apaciguan", "apacigué", "apaciguaste", "apaciguó", "apaciguamos", "apaciguasteis", "apaciguaron", "apaciguaba", "apaciguabas", "apaciguaba", "apaciguábamos", "apaciguabais", "apaciguaban");

        vt = iff.VTL.AddVT(VT_stutter);
        vt.AddVerbTensesG("stottern", "stottere", "stotterst", "stottert", "stottern", "stottert", "stottern", "stotterte", "stottertest", "stotterte", "stotterten", "stottertet", "stotterten");
        vt.AddVerbTensesE("stutter", "stutter", "stutter", "stutters", "stutter", "stutter", "stutter", "stuttered", "stuttered", "stuttered", "stuttered", "stuttered", "stuttered");
        vt.AddVerbTensesS("tartamudear", "tartamudeo", "tartamudeas", "tartamudea", "tartamudeamos", "tartamudeáis", "tartamudean", "tartamudeé", "tartamudeaste", "tartamudeó", "tartamudeamos", "tartamudeasteis", "tartamudearon", "tartamudeaba", "tartamudeabas", "tartamudeaba", "tartamudeábamos", "tartamudeabais", "tartamudeaban");

        vt = iff.VTL.AddVT(VT_slurr);
        vt.AddVerbTensesG("lallen", "lalle", "lallst", "lallt", "lallen", "lallt", "lallen", "lallte", "lalltest", "lallte", "lallten", "lalltet", "lallten");
        vt.AddVerbTensesE("slurr", "slurr", "slurr", "slurrs", "slurr", "slurr", "slurr", "slurred", "slurred", "slurred", "slurred", "slurred", "slurred");
        vt.AddVerbTensesS("farfullar", "farfullo", "farfullas", "farfulla", "farfullamos", "farfulláis", "farfullan", "farfullé", "farfullaste", "farfulló", "farfullamos", "farfullasteis", "farfullaron", "farfullaba", "farfullabas", "farfullaba", "farfullábamos", "farfullabais", "farfullaban");

        vt = iff.VTL.AddVT(VT_nothing);
        vt.AddVerbTensesG("nothing", "nothinge", "nothingst", "nothingt", "nothingen", "nothingt", "nothingen", "nothingte", "nothingtest", "nothingte", "nothingten", "nothingtet", "nothingten");
        vt.AddVerbTensesE("nothing", "nothing", "nothing", "nothings", "nothing", "nothing", "nothing", "nothinged", "nothinged", "nothinged", "nothinged", "nothinged", "nothinged");
        vt.AddVerbTensesS("nada", "nada", "nada", "nada", "nada", "nada", "nada", "nada", "nada", "nada", "nada", "nada", "nada", "nada", "nada", "nada", "nada", "nada", "nada");

        vt = iff.VTL.AddVT(VT_fume);
        vt.AddVerbTensesG("schäumen", "schäume", "schäumst", "schäumt", "schäumen", "schäumt", "schäumen", "schäumte", "schäumtest", "schäumte", "schäumten", "schäumtet", "schäumten");
        vt.AddVerbTensesE("fume", "fume", "fume", "fumes", "fume", "fume", "fume", "fumed", "fumed", "fumed", "fumed", "fumed", "fumed");
        vt.AddVerbTensesS("echar humo", "echo humo", "echas humo", "echa humo", "echamos humo", "echáis humo", "echan humo", "eché humo", "echaste humo", "echó humo", "echamos humo", "echasteis humo", "echaron humo", "echaba humo", "echabas humo", "echaba humo", "echábamos humo", "echabais humo", "echaban humo");

        vt = iff.VTL.AddVT(VT_snort);
        vt.AddVerbTensesG("schnauben", "schnaube", "schnaubst", "schnaubt", "schnauben", "schnaubt", "schnauben", "schnaubte", "schnaubtest", "schnaubte", "schnaubten", "schnaubtet", "schnaubten");
        vt.AddVerbTensesE("snort", "snort", "snort", "snorts", "snort", "snort", "snort", "snorted", "snorted", "snorted", "snorted", "snorted", "snorted");
        vt.AddVerbTensesS("resoplar", "resoplo", "resoplas", "resopla", "resoplamos", "resopláis", "resoplan", "resoplé", "resoplaste", "resopló", "resoplamos", "resoplasteis", "resoplaron", "resoplaba", "resoplabas", "resoplaba", "resoplábamos", "resoplabais", "resoplaban");

        vt = iff.VTL.AddVT(VT_murmur);
        vt.AddVerbTensesG("raunen", "raune", "raunst", "raunt", "raunen", "raunt", "raunen", "raunte", "rauntest", "raunte", "raunten", "rauntet", "raunten");
        vt.AddVerbTensesE("murmur", "murmur", "murmur", "murmurs", "murmur", "murmur", "murmur", "murmured", "murmured", "murmured", "murmured", "murmured", "murmured");
        vt.AddVerbTensesS("murmurar", "murmuro", "murmuras", "murmura", "murmuramos", "murmuráis", "murmuran", "murmuré", "murmuraste", "murmuró", "murmuramos", "murmurasteis", "murmuraron", "murmuraba", "murmurabas", "murmuraba", "murmurábamos", "murmurabais", "murmuraban");

        vt = iff.VTL.AddVT(VT_urge2);
        vt.AddVerbTensesG("drängen", "dränge", "drängst", "drängt", "drängen", "drängt", "drängen", "drängte", "drängtest", "drängte", "drängten", "drängtet", "drängten");
        vt.AddVerbTensesE("urge", "urge", "urge", "urges", "urge", "urge", "urge", "urged", "urged", "urged", "urged", "urged", "urged");
        vt.AddVerbTensesS("apremiar", "apremio", "apremias", "apremia", "apremiamos", "apremiáis", "apremian", "apremié", "apremiaste", "apremió", "apremiamos", "apremiasteis", "apremiaron", "apremiaba", "apremiabas", "apremiaba", "apremiábamos", "apremiabais", "apremiaban");

        vt = iff.VTL.AddVT(VT_ponder);
        vt.AddVerbTensesG("grübeln", "grüble", "grübelst", "grübelt", "grübeln", "grübelt", "grübeln", "grübelte", "grübeltest", "grübelte", "grübelten", "grübeltet", "grübelten");
        vt.AddVerbTensesE("ponder", "ponder", "ponder", "ponders", "ponder", "ponder", "ponder", "pondered", "pondered", "pondered", "pondered", "pondered", "pondered");
        vt.AddVerbTensesS("reflexionar", "reflexiono", "reflexionas", "reflexiona", "reflexionamos", "reflexionáis", "reflexionan", "reflexioné", "reflexionaste", "reflexionó", "reflexionamos", "reflexionasteis", "reflexionaron", "reflexionaba", "reflexionabas", "reflexionaba", "reflexionábamos", "reflexionabais", "reflexionaban");

        vt = iff.VTL.AddVT(VT_hoot);
        vt.AddVerbTensesG("johlen", "johle", "johlst", "johlt", "johlen", "johlt", "johlen", "johlte", "johltest", "johlte", "johlten", "johltet", "johlten");
        vt.AddVerbTensesE("hoot", "hoot", "hoot", "hoots", "hoot", "hoot", "hoot", "hooted", "hooted", "hooted", "hooted", "hooted", "hooted");
        vt.AddVerbTensesS("vitorear", "vitoreo", "vitoreas", "vitorea", "vitoreamos", "vitoreáis", "vitorean", "vitoreé", "vitoreaste", "vitoreó", "vitoreamos", "vitoreasteis", "vitorearon", "vitoreaba", "vitoreabas", "vitoreaba", "vitoreábamos", "vitoreabais", "vitoreaban");

        vt = iff.VTL.AddVT(VT_muse);
        vt.AddVerbTensesG("sinnieren", "sinniere", "sinnierst", "sinniert", "sinnieren", "sinniert", "sinnieren", "sinnierte", "sinniertest", "sinnierte", "sinnierten", "sinniertet", "sinnierten");
        vt.AddVerbTensesE("muse", "muse", "muse", "muses", "muse", "muse", "muse", "mused", "mused", "mused", "mused", "mused", "mused");
        vt.AddVerbTensesS("reflexionar", "reflexiono", "reflexionas", "reflexiona", "reflexionamos", "reflexionáis", "reflexionan", "reflexioné", "reflexionaste", "reflexionó", "reflexionamos", "reflexionasteis", "reflexionaron", "reflexionaba", "reflexionabas", "reflexionaba", "reflexionábamos", "reflexionabais", "reflexionaban");

        vt = iff.VTL.AddVT(VT_tell);
        vt.AddVerbTensesG("erzählen", "erzähle", "erzählst", "erzählt", "erzählen", "erzählt", "erzählen", "erzählte", "erzähltest", "erzählte", "erzählten", "erzähltet", "erzählten");
        vt.AddVerbTensesE("tell", "tell", "tell", "tells", "tell", "tell", "tell", "told", "told", "told", "told", "told", "told");
        vt.AddVerbTensesS("contar", "cuento", "cuentas", "cuenta", "contamos", "contáis", "cuentan", "conté", "contaste", "contó", "contamos", "contasteis", "contaron", "contaba", "contabas", "contaba", "contábamos", "contabais", "contaban");

        vt = iff.VTL.AddVT(VT_wonder);
        vt.AddVerbTensesG("staunen", "staune", "staunst", "staunt", "staunen", "staunt", "staunen", "staunte", "stauntest", "staunte", "staunten", "stauntet", "staunten");
        vt.AddVerbTensesE("wonder", "wonder", "wonder", "wonders", "wonder", "wonder", "wonder", "wondered", "wondered", "wondered", "wondered", "wondered", "wondered");
        vt.AddVerbTensesS("asombrarse", "me asombro", "te asombras", "se asombra", "nos asombramos", "os asombráis", "se asombran", "me asombré", "te asombraste", "se asombró", "nos asombramos", "os asombrasteis", "se asombraron", "me asombraba", "te asombrabas", "se asombraba", "nos asombrábamos", "os asombrabais", "se asombraban");

        vt = iff.VTL.AddVT(VT_claim);
        vt.AddVerbTensesG("behaupten", "behaupte", "behauptest", "behauptet", "behaupten", "behauptet", "behaupten", "behauptete", "behauptetest", "behauptete", "behaupteten", "behauptetet", "behaupteten");
        vt.AddVerbTensesE("claim", "claim", "claim", "claims", "claim", "claim", "claim", "claimed", "claimed", "claimed", "claimed", "claimed", "claimed");
        vt.AddVerbTensesS("afirmar", "afirmo", "afirmas", "afirma", "afirmamos", "afirmáis", "afirman", "afirmé", "afirmaste", "afirmó", "afirmamos", "afirmasteis", "afirmaron", "afirmaba", "afirmabas", "afirmaba", "afirmábamos", "afirmabais", "afirmaban");

        vt = iff.VTL.AddVT(VT_whine);
        vt.AddVerbTensesG("jammern", "jammere", "jammerst", "jammert", "jammern", "jammert", "jammern", "jammerte", "jammertest", "jammerte", "jammerten", "jammertet", "jammerten");
        vt.AddVerbTensesE("whine", "whine", "whine", "whines", "whine", "whine", "whine", "whined", "whined", "whined", "whined", "whined", "claimed");
        vt.AddVerbTensesS("lloriquear", "lloriqueo", "lloriqueas", "lloriquea", "lloriqueamos", "lloriqueáis", "lloriquean", "lloriqueé", "lloriqueaste", "lloriqueó", "lloriqueamos", "lloriqueasteis", "lloriquearon", "lloriqueaba", "lloriqueabas", "lloriqueaba", "lloriqueábamos", "lloriqueabais", "lloriqueaban");

        vt = iff.VTL.AddVT(VT_bicker);
        vt.AddVerbTensesG("keifen", "keife", "keifst", "keift", "keifen", "keift", "keifen", "keifte", "keiftest", "keifte", "keiften", "keiftet", "keiften");
        vt.AddVerbTensesE("bicker", "bicker", "bicker", "bickers", "bicker", "bicker", "bicker", "bickered", "bickered", "bickered", "bickered", "bickered", "bickered");
        vt.AddVerbTensesS("discutir", "discuto", "discutes", "discute", "discutimos", "discutís", "discuten", "discutí", "discutiste", "discutió", "discutimos", "discutisteis", "discutieron", "discutía", "discutías", "discutía", "discutíamos", "discutíais", "discutían");

        vt = iff.VTL.AddVT(VT_gush);
        vt.AddVerbTensesG("schwärmen", "schwärme", "schwärmst", "schwärmt", "schwärmen", "schwärmt", "schwärmen", "schwärmte", "schwärmtest", "schwärmte", "schwärmten", "schwärmtet", "schwärmten");
        vt.AddVerbTensesE("gush", "gush", "gush", "gushs", "gush", "gush", "gush", "gushed", "gushed", "gushed", "gushed", "gushed", "gushed");
        vt.AddVerbTensesS("entusiasmarse", "me entusiasmo", "te entusiasmas", "se entusiasma", "nos entusiasmamos", "os entusiasmáis", "se entusiasman", "me entusiasmé", "te entusiasmaste", "se entusiasmó", "nos entusiasmamos", "os entusiasmasteis", "se entusiasmaron", "me entusiasmaba", "te entusiasmabas", "se entusiasmaba", "nos entusiasmábamos", "os entusiasmabais", "se entusiasmaban");

        vt = iff.VTL.AddVT(VT_announce);
        vt.AddVerbTensesG("verkünden", "verkünde", "verkündest", "verkündet", "verkünden", "verkündet", "verkünden", "verkündete", "verkündetest", "verkündete", "verkündeten", "verkündetet", "verkündeten");
        vt.AddVerbTensesE("announce", "announce", "announce", "announces", "announce", "announce", "announce", "announced", "announced", "announced", "announced", "announced", "announced");
        vt.AddVerbTensesS("anunciar", "anuncio", "anuncias", "anuncia", "anunciamos", "anunciáis", "anuncian", "anuncié", "anunciaste", "anunció", "anunciamos", "anunciasteis", "anunciaron", "anunciaba", "anunciabas", "anunciaba", "anunciábamos", "anunciabais", "anunciaban");

        vt = iff.VTL.AddVT(VT_puff);
        vt.AddVerbTensesG("schnaufen", "schnaufe", "schnaufst", "schnauft", "schnaufen", "schnauft", "schnaufen", "schnaufte", "schnauftest", "schnaufte", "schnauften", "schnauftet", "schnauften");
        vt.AddVerbTensesE("puff", "puff", "puff", "puffs", "puff", "puff", "puff", "puffed", "puffed", "puffed", "puffed", "puffed", "puffed");
        vt.AddVerbTensesS("resoplar", "resoplo", "resoplas", "resopla", "resoplamos", "resopláis", "resoplan", "resoplé", "resoplaste", "resopló", "resoplamos", "resoplasteis", "resoplaron", "resoplaba", "resoplabas", "resoplaba", "resoplábamos", "resoplabais", "resoplaban");

        vt = iff.VTL.AddVT(VT_yawn);
        vt.AddVerbTensesG("gähnen", "gähne", "gähnst", "gähnt", "gähnen", "gähnt", "gähnen", "gähnte", "gähntest", "gähnte", "gähnten", "gähntet", "gähnten");
        vt.AddVerbTensesE("yawn", "yawn", "yawn", "yawns", "yawn", "yawn", "yawn", "yawned", "yawned", "yawned", "yawned", "yawned", "yawned");
        vt.AddVerbTensesS("bostezar", "bostezo", "bostezas", "bosteza", "bostezamos", "bostezáis", "bostezan", "bostecé", "bostezaste", "bostezó", "bostezamos", "bostezasteis", "bostezaron", "bostezaba", "bostezabas", "bostezaba", "bostezábamos", "bostezabais", "bostezaban");

        vt = iff.VTL.AddVT(VT_rejoice2);
        vt.AddVerbTensesG("freuen", "freue", "freust", "freut", "freuen", "freut", "freuen", "freute", "freutest", "freute", "freuten", "freutet", "freuten");
        vt.AddVerbTensesE("rejoice", "rejoice", "rejoice", "rejoices", "rejoice", "rejoice", "rejoice", "rejoiced", "rejoiced", "rejoiced", "rejoiced", "rejoiced", "rejoiced");
        vt.AddVerbTensesS("celebrar", "celebro", "celebras", "celebra", "celebramos", "celebráis", "celebran", "celebré", "celebraste", "celebró", "celebramos", "celebrasteis", "celebraron", "celebraba", "celebrabas", "celebraba", "celebrábamos", "celebrabais", "celebraban");

        vt = iff.VTL.AddVT(VT_praise);
        vt.AddVerbTensesG("loben", "lobe", "lobst", "lobt", "loben", "lobt", "loben", "lobte", "lobtest", "lobte", "lobten", "lobtet", "lobten");
        vt.AddVerbTensesE("praise", "praise", "praise", "praises", "praise", "praise", "praise", "praised", "praised", "praised", "praised", "praised", "praised");
        vt.AddVerbTensesS("elogiar", "elogio", "elogias", "elogia", "elogiamos", "elogiáis", "elogian", "elogié", "elogiaste", "elogió", "elogiamos", "elogiasteis", "elogiaron", "elogiaba", "elogiabas", "elogiaba", "elogiábamos", "elogiabais", "elogiaban");

        vt = iff.VTL.AddVT(VT_howl);
        vt.AddVerbTensesG("heulen", "heule", "heulst", "heult", "heulen", "heult", "heulen", "heulte", "heultest", "heulte", "heulten", "heultet", "heulten");
        vt.AddVerbTensesE("howl", "howl", "howl", "howls", "howl", "howl", "howl", "howled", "howled", "howled", "howled", "howled", "howled");
        vt.AddVerbTensesS("aullar", "aullo", "aullas", "aulla", "aullamos", "aulláis", "aullan", "aullé", "aullaste", "aulló", "aullamos", "aullasteis", "aullaron", "aullaba", "aullabas", "aullaba", "aullábamos", "aullabais", "aullaban");

        vt = iff.VTL.AddVT(VT_growl2);
        vt.AddVerbTensesG("räuspern", "räuspere", "räusperst", "räuspert", "räuspern", "räuspert", "räuspern", "räusperte", "räuspertest", "räusperte", "räusperten", "räuspertet", "räusperten");
        vt.AddVerbTensesE("growl", "growl", "growl", "growls", "growl", "growl", "growl", "growled", "growled", "growled", "growled", "growled", "growled");
        vt.AddVerbTensesS("carraspear", "carraspeo", "carraspeas", "carraspea", "carraspeamos", "carraspeáis", "carraspean", "carraspeé", "carraspeaste", "carraspeó", "carraspeamos", "carraspeasteis", "carraspearon", "carraspeaba", "carraspeabas", "carraspeaba", "carraspeábamos", "carraspeabais", "carraspeaban");

        vt = iff.VTL.AddVT(VT_rasp);
        vt.AddVerbTensesG("röcheln", "röchle", "röchelst", "röchelt", "röcheln", "röchelt", "röcheln", "röchelte", "röcheltest", "röchelte", "röchelten", "röcheltet", "röchelten");
        vt.AddVerbTensesE("rattle", "rattle", "rattle", "rattles", "rattle", "rattle", "rattle", "rattled", "rattled", "rattled", "rattled", "rattled", "rattled");
        vt.AddVerbTensesS("estertorar", "estertoro", "estertoras", "estertora", "estertoramos", "estertoráis", "estertoran", "estertoré", "estertoraste", "estertoró", "estertoramos", "estertorasteis", "estertoraron", "estertoraba", "estertorabas", "estertoraba", "estertorábamos", "estertorabais", "estertoraban");

        vt = iff.VTL.AddVT(VT_swallow);
        vt.AddVerbTensesG("schlucken", "schlucke", "schluckst", "schluckt", "schlucken", "schluckt", "schlucken", "schluckte", "schlucktest", "schluckte", "schluckten", "schlucktet", "schluckten");
        vt.AddVerbTensesE("swallow", "swallow", "swallow", "swallows", "swallow", "swallow", "swallow", "swallowed", "swallowed", "swallowed", "swallowed", "swallowed", "swallowed");
        vt.AddVerbTensesS("tragar", "trago", "tragas", "traga", "tragamos", "tragáis", "tragan", "tragué", "tragaste", "tragó", "tragamos", "tragasteis", "tragaron", "tragaba", "tragabas", "tragaba", "tragábamos", "tragabais", "tragaban");

        vt = iff.VTL.AddVT(VT_whimper);
        vt.AddVerbTensesG("winseln", "winsle", "winselst", "winselt", "winseln", "winselt", "winseln", "winselte", "winseltest", "winselte", "winselten", "winseltet", "winselten");
        vt.AddVerbTensesE("whimper", "whimper", "whimper", "whimpers", "whimper", "whimper", "whimper", "whimpered", "whimpered", "whimpered", "whimpered", "whimpered", "whimpered");
        vt.AddVerbTensesS("gimotear", "gimoteo", "gimoteas", "gimotea", "gimoteamos", "gimoteáis", "gimotean", "gimoteé", "gimoteaste", "gimoteó", "gimoteamos", "gimoteasteis", "gimotearon", "gimoteaba", "gimoteabas", "gimoteaba", "gimoteábamos", "gimoteabais", "gimoteaban");

        vt = iff.VTL.AddVT(VT_look_at);
        vt.AddVerbTensesG("betrachten", "betrachte", "betrachtest", "betrachtet", "betrachten", "betrachtet", "betrachten", "betrachtete", "betrachtetest", "betrachtete", "betrachteten", "betrachtetet", "betrachteten");
        vt.AddVerbTensesE("look at", "look at", "look at", "looks at", "look at", "look at", "look at", "looked at", "looked at", "looked at", "looked at", "looked at", "looked at");
        vt.AddVerbTensesS("mirar", "miro", "miras", "mira", "miramos", "miráis", "miran", "miré", "miraste", "miró", "miramos", "mirasteis", "miraron", "miraba", "mirabas", "miraba", "mirábamos", "mirabais", "miraban");

        vt = iff.VTL.AddVT(VT_hum2);
        vt.AddVerbTensesG("summen", "summe", "summst", "summt", "summen", "summt", "summen", "summte", "summtest", "summte", "summten", "summtet", "summten");
        vt.AddVerbTensesE("hum", "hum", "hum", "hums", "hum", "hum", "hum", "hummed", "hummed", "hummed", "hummed", "hummed", "hummed");
        vt.AddVerbTensesS("tararear", "tarareo", "tarareas", "tararea", "tarareamos", "tarareáis", "tararean", "tarareé", "tarareaste", "tarareó", "tarareamos", "tarareasteis", "tararearon", "tarareaba", "tarareabas", "tarareaba", "tarareábamos", "tarareabais", "tarareaban");

        vt = iff.VTL.AddVT(VT_should);
        vt.AddVerbTensesG("sollen", "soll", "sollst", "soll", "sollen", "sollt", "sollen", "sollte", "solltest", "sollte", "sollten", "solltet", "sollten");
        vt.AddVerbTensesE("should", "should", "should", "should", "should", "should", "should", "should", "should", "should", "should", "should", "should");
        vt.AddVerbTensesS("deber", "debo", "debes", "debe", "debemos", "debéis", "deben", "debí", "debiste", "debió", "debimos", "debisteis", "debieron", "debía", "debías", "debía", "debíamos", "debíais", "debían");

        vt = iff.VTL.AddVT(VT_drink);
        vt.AddVerbTensesG("trinken", "trinke", "trinkst", "trinkt", "trinken", "trinkt", "trinken", "trank", "trankst", "trank", "tranken", "trankt", "tranken");
        vt.AddVerbTensesE("drink", "drink", "drink", "drinks", "drink", "drink", "drink", "drank", "drank", "drank", "drank", "drank", "drank");
        vt.AddVerbTensesS("beber", "bebo", "bebes", "bebe", "bebemos", "bebéis", "beben", "bebí", "bebiste", "bebió", "bebimos", "bebisteis", "bebieron", "bebía", "bebías", "bebía", "bebíamos", "bebíais", "bebían");

        vt = iff.VTL.AddVT(VT_move);
        vt.AddVerbTensesG("bewegen", "bewege", "bewegst", "bewegt", "bewegen", "bewegt", "bewegen", "bewegte", "bewegtest", "bewegte", "bewegten", "bewegtet", "bewegten");
        vt.AddVerbTensesE("move", "move", "move", "moves", "move", "move", "move", "moved", "moved", "moved", "moved", "moved", "moved");
        vt.AddVerbTensesS("mover", "movo", "moves", "move", "movemos", "movéis", "moven", "moví", "moviste", "movió", "movimos", "movisteis", "movieron", "movía", "movías", "movía", "movíamos", "movíais", "movían");

        vt = iff.VTL.AddVT(VT_meditate);
        vt.AddVerbTensesG("meditieren", "meditiere", "meditierst", "meditiert", "meditieren", "meditiert", "meditieren", "meditierte", "meditiertest", "meditierte", "meditierten", "meditiertet", "meditierten");
        vt.AddVerbTensesE("meditate", "meditate", "meditate", "meditates", "meditate", "meditate", "meditate", "meditated", "meditated", "meditated", "meditated", "meditated", "meditated");
        vt.AddVerbTensesS("meditar", "medito", "meditas", "medita", "meditamos", "meditáis", "meditan", "medité", "meditaste", "meditó", "meditamos", "meditasteis", "meditaron", "meditaba", "meditabas", "meditaba", "meditábamos", "meditabais", "meditaban");

        vt = iff.VTL.AddVT(VT_attach);
        vt.AddVerbTensesG("befestigen", "befestige", "befestigst", "befestigt", "befestigen", "befestigt", "befestigen", "befestigte", "befestigtest", "befestigtet", "befestigten", "befestigtet", "befestigten");
        vt.AddVerbTensesE("attach", "attach", "attach", "attaches", "attach", "attach", "attach", "attached", "attached", "attached", "attached", "attached", "attached");
        vt.AddVerbTensesS("sujetar", "sujeto", "sujetas", "sujeta", "sujetamos", "sujetáis", "sujetan", "sujeté", "sujetaste", "sujetó", "sujetamos", "sujetasteis", "sujetaron", "sujetaba", "sujetabas", "sujetaba", "sujetábamos", "sujetabais", "sujetaban");

        vt = iff.VTL.AddVT(VT_light);
        vt.AddVerbTensesG("entzünden", "entzünde", "entzündest", "entzündet", "entzünden", "entzündet", "entzünden", "entzündete", "entzündetest", "entzündetet", "entzündeten", "entzündetet", "entzündeten");
        vt.AddVerbTensesE("light", "light", "light", "lights", "light", "light", "light", "lit", "lit", "lit", "lit", "lit", "lit");
        vt.AddVerbTensesS("encender", "enciendo", "enciendes", "enciende", "encendemos", "encendéis", "encienden", "encendí", "encendiste", "encendió", "encendimos", "encendisteis", "encendieron", "encendía", "encendías", "encendía", "encendíamos", "encendíais", "encendían");

        vt = iff.VTL.AddVT(VT_listen);
        vt.AddVerbTensesG("lauschen", "lausche", "lauschst", "lauscht", "lauschen", "lauscht", "lauschen", "lauschte", "lauschtest", "lauschte", "lauschten", "lauschtet", "lauschten");
        vt.AddVerbTensesE("listen", "listen", "listen", "listens", "listen", "listen", "listen", "listened", "listened", "listened", "listened", "listened", "listened");
        vt.AddVerbTensesS("escuchar", "escucho", "escuchas", "escucha", "escuchamos", "escucháis", "escuchan", "escuché", "escuchaste", "escuchó", "escuchamos", "escuchasteis", "escucharon", "escuchaba", "escuchabas", "escuchaba", "escuchábamos", "escuchabais", "escuchaban");

        vt = iff.VTL.AddVT(VT_search);
        vt.AddVerbTensesG("durchsuchen", "durchsuche", "durchsuchst", "durchsucht", "durchsuchen", "durchsucht", "durchsuchen", "durchsuchte", "durchsuchtest", "durchsuchte", "durchsuchten", "durchsuchtet", "durchsuchten");
        vt.AddVerbTensesE("search", "search", "search", "searchs", "search", "search", "search", "searched", "searched", "searched", "searched", "searched", "searched");
        vt.AddVerbTensesS("registrar", "registro", "registras", "registra", "registramos", "registráis", "registran", "registré", "registraste", "registró", "registramos", "registrasteis", "registraron", "registraba", "registrabas", "registraba", "registrábamos", "registrabais", "registraban");

        vt = iff.VTL.AddVT(VT_throw);
        vt.AddVerbTensesG("werfen", "werfe", "wirfst", "wirft", "werfen", "werft", "werfen", "warf", "warfst", "warf", "warfen", "warft", "warfen");
        vt.AddVerbTensesE("throw", "throw", "throw", "throws", "throw", "throw", "throw", "threw", "threw", "threw", "threw", "threw", "threw");
        vt.AddVerbTensesS("lanzar", "lanzo", "lanzas", "lanza", "lanzamos", "lanzáis", "lanzan", "lancé", "lanzaste", "lanzó", "lanzamos", "lanzasteis", "lanzaron", "lanzaba", "lanzabas", "lanzaba", "lanzábamos", "lanzabais", "lanzaban");

        vt = iff.VTL.AddVT(VT_exist);
        vt.AddVerbTensesG("existieren", "existiere", "existierst", "existiert", "existieren", "existiert", "existieren", "existierte", "existiertest", "existierte", "existierten", "existiertet", "existierten");
        vt.AddVerbTensesE("exist", "exist", "exist", "exists", "exist", "exist", "exist", "existed", "existed", "existed", "existed", "existed", "existed");
        vt.AddVerbTensesS("existir", "existo", "existes", "existe", "existimos", "existís", "existen", "existí", "exististe", "existió", "existimos", "exististeis", "existieron", "existía", "existías", "existía", "existíamos", "existíais", "existían");

        vt = iff.VTL.AddVT(VT_dig);
        vt.AddVerbTensesG("graben", "grabe", "gräbst", "gräbt", "graben", "grabt", "graben", "grub", "grubst", "grub", "gruben", "grubt", "gruben");
        vt.AddVerbTensesE("dig", "dig", "dig", "digs", "dig", "dig", "dig", "dug", "dug", "dug", "dug", "dug", "dug");
        vt.AddVerbTensesS("cavar", "cavo", "cavas", "cava", "cavamos", "caváis", "cavan", "cavé", "cavaste", "cavó", "cavamos", "cavasteis", "cavaron", "cavaba", "cavabas", "cavaba", "cavábamos", "cavabais", "cavaban");

        vt = iff.VTL.AddVT(VT_jump);
        vt.AddVerbTensesG("springen", "springe", "springst", "springt", "springen", "springt", "springen", "sprang", "sprangst", "sprang", "sprangen", "sprangt", "sprangen");
        vt.AddVerbTensesE("jump", "jump", "jump", "jumps", "jump", "jump", "jump", "jumped", "jumped", "jumped", "jumped", "jumped", "jumped");
        vt.AddVerbTensesS("saltar", "salto", "saltas", "salta", "saltamos", "saltáis", "saltan", "salté", "saltaste", "saltó", "saltamos", "saltasteis", "saltaron", "saltaba", "saltabas", "saltaba", "saltábamos", "saltabais", "saltaban");

        vt = iff.VTL.AddVT(VT_use);
        vt.AddVerbTensesG("benutzen", "benutze", "benutzt", "benutzt", "benutzen", "benutzt", "benutzen", "benutzte", "benutztest", "benutzte", "benutzten", "benutztet", "benutzten");
        vt.AddVerbTensesE("use", "use", "use", "uses", "use", "use", "use", "used", "used", "used", "used", "used", "used");
        vt.AddVerbTensesS("usar", "uso", "usas", "usa", "usamos", "usáis", "usan", "usé", "usaste", "usó", "usamos", "usasteis", "usaron", "usaba", "usabas", "usaba", "usábamos", "usabais", "usaban");

        vt = iff.VTL.AddVT(VT_breath);
        vt.AddVerbTensesG("atmen", "atme", "atmest", "atmet", "atmen", "atmet", "atmen", "atmete", "atmetest", "atmete", "atmeten", "atmetet", "atmeten");
        vt.AddVerbTensesE("breath", "breath", "breath", "breathes", "breath", "breath", "breath", "breathed", "breathed", "breathed", "breathed", "breathed", "breathed");
        vt.AddVerbTensesS("respirar", "respiro", "respiras", "respira", "respiramos", "respiráis", "respiran", "respiré", "respiraste", "respiró", "respiramos", "respirasteis", "respiraron", "respiraba", "respirabas", "respiraba", "respirábamos", "respirabais", "respiraban");

        vt = iff.VTL.AddVT(VT_count);
        vt.AddVerbTensesG("zählen", "zähle", "zählst", "zählt", "zählen", "zählt", "zählen", "zählte", "zähltest", "zählte", "zählten", "zähltet", "zählten");
        vt.AddVerbTensesE("count", "count", "count", "counts", "count", "count", "count", "counted", "counted", "counted", "counted", "counted", "counted");
        vt.AddVerbTensesS("contar", "cuento", "cuentas", "cuenta", "contamos", "contáis", "cuentan", "conté", "contaste", "contó", "contamos", "contasteis", "contaron", "contaba", "contabas", "contaba", "contábamos", "contabais", "contaban");

        vt = iff.VTL.AddVT(VT_beat);
        vt.AddVerbTensesG("schlagen", "schlage", "schlägst", "schlägt", "schlagen", "schlagt", "schlagen", "schlug", "schlugst", "schlug", "schlugen", "schlugt", "schlugen");
        vt.AddVerbTensesE("beat", "beat", "beat", "beats", "beat", "beat", "beat", "beat", "beat", "beat", "beat", "beat", "beat");
        vt.AddVerbTensesS("golpear", "golpeo", "golpeas", "golpea", "golpeamos", "golpeáis", "golpean", "golpeé", "golpeaste", "golpeó", "golpeamos", "golpeasteis", "golpearon", "golpeaba", "golpeabas", "golpeaba", "golpeábamos", "golpeabais", "golpeaban");

        vt = iff.VTL.AddVT(VT_brush);
        vt.AddVerbTensesG("bürsten", "bürste", "bürstest", "bürstet", "bürsten", "bürstet", "bürsten", "bürstete", "bürstetest", "bürstete", "bürsteten", "bürstetet", "bürsteten");
        vt.AddVerbTensesE("brush", "brush", "brush", "brushes", "brush", "brush", "brush", "brushed", "brushed", "brushed", "brushed", "brushed", "brushed");
        vt.AddVerbTensesS("cepillar", "cepillo", "cepillas", "cepilla", "cepillamos", "cepilláis", "cepillan", "cepillé", "cepillaste", "cepilló", "cepillamos", "cepillasteis", "cepillaron", "cepillaba", "cepillabas", "cepillaba", "cepillábamos", "cepillabais", "cepillaban");

        vt = iff.VTL.AddVT(VT_chop);
        vt.AddVerbTensesG("hacken", "hacke", "hackst", "hackt", "hacken", "hackt", "hacken", "hackte", "hacktest", "hackte", "hackten", "hacktet", "hackten");
        vt.AddVerbTensesE("chop", "chop", "chop", "chops", "chop", "chop", "chop", "chopped", "chopped", "chopped", "chopped", "chopped", "chopped");
        vt.AddVerbTensesS("picar", "pico", "picas", "pica", "picamos", "picáis", "pican", "piqué", "picaste", "picó", "picamos", "picasteis", "picaron", "picaba", "picabas", "picaba", "picábamos", "picabais", "picaban");

        vt = iff.VTL.AddVT(VT_compare);
        vt.AddVerbTensesG("vergleichen", "vergleiche", "vergleichst", "vergleicht", "vergleichen", "vergleicht", "vergleichen", "verglich", "verglichst", "verglich", "verglichen", "verglicht", "verglichen");
        vt.AddVerbTensesE("compare", "compare", "compare", "compares", "compare", "compare", "compare", "compared", "compared", "compared", "compared", "compared", "compared");
        vt.AddVerbTensesS("comparar", "comparo", "comparas", "compara", "comparamos", "comparáis", "comparan", "comparé", "comparaste", "comparó", "comparamos", "comparasteis", "compararon", "comparaba", "comparabas", "comparaba", "comparábamos", "comparabais", "comparaban");

        vt = iff.VTL.AddVT(VT_clean);
        vt.AddVerbTensesG("reinigen", "reinige", "reinigst", "reinigt", "reinigen", "reinigt", "reinigen", "reinigte", "reinigtet", "reinigten", "reinigten", "reinigtet", "reinigten");
        vt.AddVerbTensesE("clean", "clean", "clean", "cleans", "clean", "clean", "clean", "cleaned", "cleaned", "cleaned", "cleaned", "cleaned", "cleaned");
        vt.AddVerbTensesS("limpiar", "limpio", "limpias", "limpia", "limpiamos", "limpiáis", "limpian", "limpié", "limpiaste", "limpió", "limpiamos", "limpiasteis", "limpiaron", "limpiaba", "limpiabas", "limpiaba", "limpiábamos", "limpiabais", "limpiaban");

        vt = iff.VTL.AddVT(VT_swim);
        vt.AddVerbTensesG("schwimmen", "schwimme", "schwimmst", "schwimmt", "schwimmen", "schwimmt", "schwimmen", "schwamm", "schwammst", "schwamm", "schwammen", "schwammt", "schwammen");
        vt.AddVerbTensesE("swim", "swim", "swim", "swims", "swim", "swim", "swim", "swam", "swam", "swam", "swam", "swam", "swam");
        vt.AddVerbTensesS("nadar", "nado", "nadas", "nada", "nadamos", "nadáis", "nadan", "nadé", "nadaste", "nadó", "nadamos", "nadasteis", "nadaron", "nadaba", "nadabas", "nadaba", "nadábamos", "nadabais", "nadaban");

        vt = iff.VTL.AddVT(VT_follow);
        vt.AddVerbTensesG("folgen", "folge", "folgst", "folgt", "folgen", "folgt", "folgen", "folgte", "folgtest", "folgte", "folgten", "folgtet", "folgten");
        vt.AddVerbTensesE("follow", "follow", "follow", "follows", "follow", "follow", "follow", "followed", "followed", "followed", "followed", "followed", "followed");
        vt.AddVerbTensesS("seguir", "sigo", "sigues", "sigue", "seguimos", "seguís", "siguen", "seguí", "seguiste", "siguió", "seguimos", "seguisteis", "siguieron", "seguía", "seguías", "seguía", "seguíamos", "seguíais", "seguían");

        vt = iff.VTL.AddVT(VT_catch);
        vt.AddVerbTensesG("fangen", "fange", "fängst", "fängt", "fangen", "fangt", "fangen", "fing", "fingst", "fing", "fingen", "fingt", "fingen");
        vt.AddVerbTensesE("catch", "catch", "catch", "catches", "catch", "catch", "catch", "caught", "caught", "caught", "caught", "caught", "caught");
        vt.AddVerbTensesS("atrapar", "atrapo", "atrapas", "atrapa", "atrapamos", "atrapáis", "atrapan", "atrapé", "atrapaste", "atrapó", "atrapamos", "atrapasteis", "atraparon", "atrapaba", "atrapabas", "atrapaba", "atrapábamos", "atrapabais", "atrapaban");

        vt = iff.VTL.AddVT(VT_tie);
        vt.AddVerbTensesG("verknoten", "verknote", "verknotest", "verknotet", "verknoten", "verknotet", "verknoten", "verknotete", "verknotetest", "verknotetet", "verknoteten", "verknotetet", "verknoteten");
        vt.AddVerbTensesE("tie", "tie", "tie", "ties", "tie", "tie", "tie", "tied", "tied", "tied", "tied", "tied", "tied");
        vt.AddVerbTensesS("atar", "ato", "atas", "ata", "atamos", "atáis", "atan", "até", "ataste", "ató", "atamos", "atasteis", "ataron", "ataba", "atabas", "ataba", "atábamos", "atabais", "ataban");

        vt = iff.VTL.AddVT(VT_shoot);
        vt.AddVerbTensesG("schießen", "schieße", "schießst", "schießt", "schießen", "schießt", "schießen", "schoss", "schosst", "schoss", "schossen", "schosst", "schossen");
        vt.AddVerbTensesE("shoot", "shoot", "shoot", "shoots", "shoot", "shoot", "shoot", "shot", "shot", "shot", "shot", "shot", "shot");
        vt.AddVerbTensesS("disparar", "disparo", "disparas", "dispara", "disparamos", "disparáis", "disparan", "disparé", "disparaste", "disparó", "disparamos", "disparasteis", "dispararon", "disparaba", "disparabas", "disparaba", "disparábamos", "disparabais", "disparaban");

        vt = iff.VTL.AddVT(VT_write);
        vt.AddVerbTensesG("schreiben", "schreibe", "schreibst", "schreibt", "schreiben", "schreibt", "schreiben", "schrieb", "schriebst", "schrieb", "schrieben", "schriebt", "schrieben");
        vt.AddVerbTensesE("write", "write", "write", "writes", "write", "write", "write", "wrote", "wrote", "wrote", "wrote", "wrote", "wrote");
        vt.AddVerbTensesS("escribir", "escribo", "escribes", "escribe", "escribimos", "escribís", "escriben", "escribí", "escribiste", "escribió", "escribimos", "escribisteis", "escribieron", "escribía", "escribías", "escribía", "escribíamos", "escribíais", "escribían");

        vt = iff.VTL.AddVT(VT_rake);
        vt.AddVerbTensesG("rechen", "reche", "rechst", "recht", "rechen", "recht", "rechen", "rechte", "rechtest", "rechte", "rechten", "rechtet", "rechten");
        vt.AddVerbTensesE("rake", "rake", "rake", "rakes", "rake", "rake", "rake", "raked", "raked", "raked", "raked", "raked", "raked");
        vt.AddVerbTensesS("rastrillar", "rastrillo", "rastrillas", "rastrilla", "rastrillamos", "rastrilláis", "rastrillan", "rastrillé", "rastrillaste", "rastrilló", "rastrillamos", "rastrillasteis", "rastrillaron", "rastrillaba", "rastrillabas", "rastrillaba", "rastrillábamos", "rastrillabais", "rastrillaban");

        vt = iff.VTL.AddVT(VT_fill);
        vt.AddVerbTensesG("füllen", "fülle", "füllst", "füllt", "füllen", "füllt", "füllen", "füllte", "fülltest", "füllte", "füllten", "fülltet", "füllten");
        vt.AddVerbTensesE("fill", "fill", "fill", "fills", "fill", "fill", "fill", "filled", "filled", "filled", "filled", "filled", "filled");
        vt.AddVerbTensesS("llenar", "lleno", "llenas", "llena", "llenamos", "llenáis", "llenan", "llené", "llenaste", "llenó", "llenamos", "llenasteis", "llenaron", "llenaba", "llenabas", "llenaba", "llenábamos", "llenabais", "llenaban");

        vt = iff.VTL.AddVT(VT_shouldnt);
        vt.AddVerbTensesG("nicht sollen", "soll nicht", "sollst nicht", "soll nicht", "sollen nicht", "sollt nicht", "sollen nicht", "sollte nicht", "solltest nicht", "sollte nicht", "sollten nicht", "solltet nicht", "sollten nicht");
        vt.AddVerbTensesE("shouldn't", "shouldn't", "shouldn't", "shouldn't", "shouldn't", "shouldn't", "shouldn't", "shouldn't", "shouldn't", "shouldn't", "shouldn't", "shouldn't", "shouldn't");
        vt.AddVerbTensesS("no_deber", "no debo", "no debes", "no debe", "no debemos", "no debéis", "no deben", "no debí", "no debiste", "no debió", "no debimos", "no debisteis", "no debieron", "no debía", "no debías", "no debía", "no debíamos", "no debíais", "no debían");

        vt = iff.VTL.AddVT(VT_activate);
        vt.AddVerbTensesG("aktivieren", "aktiviere", "aktivierst", "aktiviert", "aktivieren", "aktiviert", "aktivieren", "aktivierte", "aktiviertest", "aktivierte", "aktivierten", "aktiviertet", "aktivierten");
        vt.AddVerbTensesE("activate", "activate", "activate", "activates", "activate", "activate", "activate", "activated", "activated", "activated", "activated", "activated", "activated");
        vt.AddVerbTensesS("activar", "activo", "activas", "activa", "activamos", "activáis", "activan", "activé", "activaste", "activó", "activamos", "activasteis", "activaron", "activaba", "activabas", "activaba", "activábamos", "activabais", "activaban");

        vt = iff.VTL.AddVT(VT_fire);
        vt.AddVerbTensesG("feuern", "feuere", "feuerst", "feuert", "feuern", "feuert", "feuern", "feuerte", "feuertest", "feuerte", "feuerten", "feuertet", "feuerten");
        vt.AddVerbTensesE("fire", "fire", "fire", "fires", "fire", "fire", "fire", "fired", "fired", "fired", "fired", "fired", "fired");
        vt.AddVerbTensesS("disparar", "disparo", "disparas", "dispara", "disparamos", "disparáis", "disparan", "disparé", "disparaste", "disparó", "disparamos", "disparasteis", "dispararon", "disparaba", "disparabas", "disparaba", "disparábamos", "disparabais", "disparaban");

        vt = iff.VTL.AddVT(VT_tip);
        vt.AddVerbTensesG("kippen", "kippe", "kippst", "kippt", "kippen", "kippt", "kippen", "kippte", "kipptest", "kippte", "kippten", "kipptet", "kippten");
        vt.AddVerbTensesE("tip", "tip", "tip", "tips", "tip", "tip", "tip", "tipped", "tipped", "tipped", "tipped", "tipped", "tipped");
        vt.AddVerbTensesS("derramar", "derramo", "derramas", "derrama", "derramamos", "derramáis", "derraman", "derramé", "derramaste", "derramó", "derramamos", "derramasteis", "derramaron", "derramaba", "derramabas", "derramaba", "derramábamos", "derramabais", "derramaban");

        vt = iff.VTL.AddVT(VT_connect);
        vt.AddVerbTensesG("verbinden", "verbinde", "verbindest", "verbindet", "verbinden", "verbindet", "verbinden", "verband", "verbandest", "verband", "verbanden", "verbandet", "verbanden");
        vt.AddVerbTensesE("connect", "connect", "connect", "connects", "connect", "connect", "connect", "connected", "connected", "connected", "connected", "connected", "connected");
        vt.AddVerbTensesS("conectar", "conecto", "conectas", "conecta", "conectamos", "conectáis", "conectan", "conecté", "conectaste", "conectó", "conectamos", "conectasteis", "conectaron", "conectaba", "conectabas", "conectaba", "conectábamos", "conectabais", "conectaban");

        vt = iff.VTL.AddVT(VT_spread);
        vt.AddVerbTensesG("streuen", "streue", "streust", "streue", "streuen", "streut", "streuen", "streute", "streutest", "streute", "streuten", "streutet", "streuten");
        vt.AddVerbTensesE("spread", "spread", "spread", "spreads", "spread", "spread", "spread", "spreaded", "spreaded", "spreaded", "spreaded", "spreaded", "spreaded");
        vt.AddVerbTensesS("extender", "extendo", "extendes", "extende", "extendemos", "extendéis", "extenden", "extendí", "extendiste", "extendió", "extendimos", "extendisteis", "extendieron", "extendía", "extendías", "extendía", "extendíamos", "extendíais", "extendían");

        vt = iff.VTL.AddVT(VT_pour);
        vt.AddVerbTensesG("schütten", "schütte", "schüttest", "schüttet", "schütten", "schüttet", "schütten", "schüttete", "schüttetest", "schüttete", "schütteten", "schüttetet", "schütteten");
        vt.AddVerbTensesE("pour", "pour", "pour", "pours", "pour", "pour", "pour", "poured", "poured", "poured", "poured", "poured", "poured");
        vt.AddVerbTensesS("verter", "verto", "vertes", "verte", "vertemos", "vertéis", "verten", "vertí", "vertiste", "vertió", "vertimos", "vertisteis", "vertieron", "vertía", "vertías", "vertía", "vertíamos", "vertíais", "vertían");

        vt = iff.VTL.AddVT(VT_start);
        vt.AddVerbTensesG("starten", "starte", "startest", "startet", "starten", "startet", "starten", "startete", "startetest", "startete", "starteten", "startetet", "starteten");
        vt.AddVerbTensesE("start", "start", "start", "starts", "start", "start", "start", "started", "started", "started", "started", "started", "started");
        vt.AddVerbTensesS("empezar", "empezo", "empezas", "empeza", "empezamos", "empezáis", "empezan", "empecé", "empezaste", "empezó", "empezamos", "empezasteis", "empezaron", "empezaba", "empezabas", "empezaba", "empezábamos", "empezabais", "empezaban");

        vt = iff.VTL.AddVT(VT_repair);
        vt.AddVerbTensesG("reparieren", "repariere", "reparierst", "repariert", "reparieren", "repariert", "reparieren", "reparierte", "repariertest", "repariert", "reparierten", "repariertet", "reparierten");
        vt.AddVerbTensesE("repair", "repair", "repair", "repairs", "repair", "repair", "repair", "repaired", "repaired", "repaired", "repaired", "repaired", "repaired");
        vt.AddVerbTensesS("reparar", "reparo", "reparas", "repara", "reparamos", "reparáis", "reparan", "reparé", "reparaste", "reparó", "reparamos", "reparasteis", "repararon", "reparaba", "reparabas", "reparaba", "reparábamos", "reparabais", "reparaban");

        vt = iff.VTL.AddVT(VT_switch);
        vt.AddVerbTensesG("schalten", "schalte", "schaltest", "schaltet", "schalten", "schaltet", "schalten", "schaltete", "schaltetest", "schaltete", "schalteten", "schaltetet", "schalteten");
        vt.AddVerbTensesE("switch", "switch", "switch", "switches", "switch", "switch", "switch", "switched", "switched", "switched", "switched", "switched", "switched");
        vt.AddVerbTensesS("conmutar", "conmuto", "conmutas", "conmuta", "conmutamos", "conmutáis", "conmutan", "conmuté", "conmutaste", "conmutó", "conmutamos", "conmutasteis", "conmutaron", "conmutaba", "conmutabas", "conmutaba", "conmutábamos", "conmutabais", "conmutaban");

        vt = iff.VTL.AddVT(VT_dive);
        vt.AddVerbTensesG("tauchen", "tauche", "tauchst", "taucht", "tauchen", "taucht", "tauchen", "tauchte", "tauchtest", "tauchte", "tauchten", "tauchtet", "tauchten");
        vt.AddVerbTensesE("dive", "dive", "dive", "dives", "dive", "dive", "dive", "dived", "dived", "dived", "dived", "dived", "dived");
        vt.AddVerbTensesS("bucear", "buceo", "buceas", "bucea", "buceamos", "buceáis", "bucean", "buceé", "buceaste", "buceó", "buceamos", "buceasteis", "bucearon", "buceaba", "buceabas", "buceaba", "buceábamos", "buceabais", "buceaban");

        vt = iff.VTL.AddVT(VT_paddle);
        vt.AddVerbTensesG("paddeln", "paddle", "paddelst", "paddelt", "paddeln", "paddelt", "paddeln", "paddelte", "paddeltest", "paddelte", "paddelten", "paddeltet", "paddelten");
        vt.AddVerbTensesE("paddle", "paddle", "paddle", "paddles", "paddle", "paddle", "paddle", "paddled", "paddled", "paddled", "paddled", "paddled", "paddled");
        vt.AddVerbTensesS("remar", "remo", "remas", "rema", "remamos", "remáis", "reman", "remé", "remaste", "remó", "remamos", "remasteis", "remaron", "remaba", "remabas", "remaba", "remábamos", "remabais", "remaban");

        vt = iff.VTL.AddVT(VT_wrap);
        vt.AddVerbTensesG("wickeln", "wickle", "wickelst", "wickelt", "wickeln", "wickelt", "wickeln", "wickelte", "wickeltest", "wickelte", "wickelten", "wickeltet", "wickelten");
        vt.AddVerbTensesE("wrap", "wrap", "wrap", "wraps", "wrap", "wrap", "wrap", "wrapped", "wrapped", "wrapped", "wrapped", "wrapped", "wrapped");
        vt.AddVerbTensesS("envolver", "envolvo", "envolves", "envolve", "envolvemos", "envolvéis", "envolven", "envolví", "envolviste", "envolvió", "envolvimos", "envolvisteis", "envolvieron", "envolvía", "envolvías", "envolvía", "envolvíamos", "envolvíais", "envolvían");

        vt = iff.VTL.AddVT(VT_remove);
        vt.AddVerbTensesG("entfernen", "entferne", "entfernst", "entfernt", "entfernen", "entfernt", "entfernen", "entfernte", "entferntest", "entfernte", "entfernten", "entferntet", "entfernten");
        vt.AddVerbTensesE("remove", "remove", "remove", "removes", "remove", "remove", "remove", "removed", "removed", "removed", "removed", "removed", "removed");
        vt.AddVerbTensesS("quitar", "quito", "quitas", "quita", "quitamos", "quitáis", "quitan", "quité", "quitaste", "quitó", "quitamos", "quitasteis", "quitaron", "quitaba", "quitabas", "quitaba", "quitábamos", "quitabais", "quitaban");

        vt = iff.VTL.AddVT(VT_dip);
        vt.AddVerbTensesG("tunken", "tunke", "tunkst", "tunkt", "tunken", "tunkt", "tunken", "tunkte", "tunktest", "tunkte", "tunkten", "tunktet", "tunkten");
        vt.AddVerbTensesE("dip", "dip", "dip", "dips", "dip", "dip", "dip", "dipped", "dipped", "dipped", "dipped", "dipped", "dipped");
        vt.AddVerbTensesS("sumergir", "sumergo", "sumerges", "sumerge", "sumergimos", "sumergís", "sumergen", "sumergí", "sumergiste", "sumergió", "sumergimos", "sumergisteis", "sumergieron", "sumergía", "sumergías", "sumergía", "sumergíamos", "sumergíais", "sumergían");

        vt = iff.VTL.AddVT(VT_cover);
        vt.AddVerbTensesG("abdecken", "decke", "deckst", "deckt", "decken", "deckt", "decken", "deckte", "decktest", "deckte", "deckten", "decktet", "deckten");
        vt.AddVerbTensesE("cover", "cover", "cover", "covers", "cover", "cover", "cover", "covered", "covered", "covered", "covered", "covered", "covered");
        vt.AddVerbTensesS("cubrir", "cubro", "cubres", "cubre", "cubrimos", "cubrís", "cubren", "cubrí", "cubriste", "cubrió", "cubrimos", "cubristeis", "cubrieron", "cubría", "cubrías", "cubría", "cubríamos", "cubríais", "cubrían");

        vt = iff.VTL.AddVT(VT_grease);
        vt.AddVerbTensesG("einschmieren", "schmiere", "schmierst", "schmiert", "schmieren", "schmiert", "schmieren", "schmierte", "schmiertest", "schmierte", "schmierten", "schmiertet", "schmierten");
        vt.AddVerbTensesE("grease", "grease", "grease", "greases", "grease", "grease", "grease", "greased", "greased", "greased", "greased", "greased", "greased");
        vt.AddVerbTensesS("engrasar", "engraso", "engrasas", "engrasa", "engrasamos", "engrasáis", "engrasan", "engrasé", "engrasaste", "engrasó", "engrasamos", "engrasasteis", "engrasaron", "engrasaba", "engrasabas", "engrasaba", "engrasábamos", "engrasabais", "engrasaban");

        vt = iff.VTL.AddVT(VT_dance);
        vt.AddVerbTensesG("tanzen", "tanze", "tanzst", "tanzt", "tanzen", "tanzt", "tanzen", "tanzte", "tanztest", "tanzte", "tanzten", "tanztet", "tanzten");
        vt.AddVerbTensesE("dance", "dance", "dance", "dances", "dance", "dance", "dance", "danced", "danced", "danced", "danced", "danced", "danced");
        vt.AddVerbTensesS("bailar", "bailo", "bailas", "baila", "bailamos", "bailáis", "bailan", "bailé", "bailaste", "bailó", "bailamos", "bailasteis", "bailaron", "bailaba", "bailabas", "bailaba", "bailábamos", "bailabais", "bailaban");

        vt = iff.VTL.AddVT(VT_stuff);
        vt.AddVerbTensesG("stopfen", "stopfe", "stopfst", "stopft", "stopfen", "stopft", "stopfen", "stopfte", "stopftest", "stopfte", "stopften", "stopftet", "stopften");
        vt.AddVerbTensesE("stuff", "stuff", "stuff", "stuffs", "stuff", "stuff", "stuff", "stuffed", "stuffed", "stuffed", "stuffed", "stuffed", "stuffed");
        vt.AddVerbTensesS("rellenar", "relleno", "rellenas", "rellena", "rellenamos", "rellenáis", "rellenan", "rellené", "rellenaste", "rellenó", "rellenamos", "rellenasteis", "rellenaron", "rellenaba", "rellenabas", "rellenaba", "rellenábamos", "rellenabais", "rellenaban");

        vt = iff.VTL.AddVT(VT_sleep);
        vt.AddVerbTensesG("schlafen", "schlafe", "schläfst", "schläft", "schlafen", "schlaft", "schlafen", "schlief", "schliefst", "schlief", "schliefen", "schlieft", "schliefen");
        vt.AddVerbTensesE("sleep", "sleep", "sleep", "sleeps", "sleep", "sleep", "sleep", "sleeped", "sleeped", "sleeped", "sleeped", "sleeped", "sleeped");
        vt.AddVerbTensesS("dormir", "duermo", "duermes", "duerme", "dormimos", "dormís", "duermen", "dormí", "dormiste", "durmió", "dormimos", "dormisteis", "durmieron", "dormía", "dormías", "dormía", "dormíamos", "dormíais", "dormían");

        vt = iff.VTL.AddVT(VT_get);
        vt.AddVerbTensesG("erhalten", "erhalte", "erhältst", "erhält", "erhalten", "erhaltet", "erhalten", "erhielt", "erhieltest", "erhielt", "erhielten", "erhieltet", "erhielten");
        vt.AddVerbTensesE("get", "get", "get", "gets", "get", "get", "get", "got", "got", "got", "got", "got", "got");
        vt.AddVerbTensesS("obtener", "obteno", "obtenes", "obtene", "obtenemos", "obtenéis", "obtenen", "obtení", "obteniste", "obtenió", "obtenimos", "obtenisteis", "obtenieron", "obtenía", "obtenías", "obtenía", "obteníamos", "obteníais", "obtenían");

        vt = iff.VTL.AddVT(VT_charge);
        vt.AddVerbTensesG("laden", "lade", "lädst", "läd", "laden", "ladet", "laden", "lud", "ludest", "lud", "luden", "ludet", "luden");
        vt.AddVerbTensesE("charge", "charge", "charge", "charges", "charge", "charge", "charge", "charged", "charged", "charged", "charged", "charged", "charged");
        vt.AddVerbTensesS("cargar", "cargo", "cargas", "carga", "cargamos", "cargáis", "cargan", "cargué", "cargaste", "cargó", "cargamos", "cargasteis", "cargaron", "cargaba", "cargabas", "cargaba", "cargábamos", "cargabais", "cargaban");

        vt = iff.VTL.AddVT(VT_scatter);
        vt.AddVerbTensesG("streuen", "streue", "streust", "streut", "streuen", "streut", "streuen", "streute", "streutest", "streute", "streuten", "streutet", "streuten");
        vt.AddVerbTensesE("scatter", "scatter", "scatter", "scatters", "scatter", "scatter", "scatter", "scattered", "scattered", "scattered", "scattered", "scattered", "scattered");
        vt.AddVerbTensesS("esparcir", "esparco", "esparces", "esparce", "esparcimos", "esparcís", "esparcen", "esparcí", "esparciste", "esparció", "esparcimos", "esparcisteis", "esparcieron", "esparcía", "esparcías", "esparcía", "esparcíamos", "esparcíais", "esparcían");

        vt = iff.VTL.AddVT(VT_rub);
        vt.AddVerbTensesG("reiben", "reibe", "reibst", "reibt", "reiben", "reibt", "reiben", "rieb", "riebst", "rieb", "rieben", "riebt", "rieben");
        vt.AddVerbTensesE("rub", "rub", "rub", "rubs", "rub", "rub", "rub", "rubbed", "rubbed", "rubbed", "rubbed", "rubbed", "rubbed");
        vt.AddVerbTensesS("frotar", "froto", "frotas", "frota", "frotamos", "frotáis", "frotan", "froté", "frotaste", "frotó", "frotamos", "frotasteis", "frotaron", "frotaba", "frotabas", "frotaba", "frotábamos", "frotabais", "frotaban");

        vt = iff.VTL.AddVT(VT_pick);
        vt.AddVerbTensesG("pflücken", "pflücke", "pflückst", "pflückt", "pflücken", "pflückt", "pflücken", "pflückte", "pflücktest", "pflückte", "pflückten", "pflücktet", "pflückten");
        vt.AddVerbTensesE("pick", "pick", "pick", "picks", "pick", "pick", "pick", "picked", "picked", "picked", "picked", "picked", "picked");
        vt.AddVerbTensesS("recoger", "recogo", "recoges", "recoge", "recogemos", "recogéis", "recogen", "recogí", "recogiste", "recogió", "recogimos", "recogisteis", "recogieron", "recogía", "recogías", "recogía", "recogíamos", "recogíais", "recogían");

        vt = iff.VTL.AddVT(VT_kick);
        vt.AddVerbTensesG("treten", "trete", "tritts", "tritt", "treten", "tretet", "treten", "trat", "tratest", "trat", "traten", "tratet", "traten");
        vt.AddVerbTensesE("kick", "kick", "kick", "kicks", "kick", "kick", "kick", "kicked", "kicked", "kicked", "kicked", "kicked", "kicked");
        vt.AddVerbTensesS("patear", "pateo", "pateas", "patea", "pateamos", "pateáis", "patean", "pateé", "pateaste", "pateó", "pateamos", "pateasteis", "patearon", "pateaba", "pateabas", "pateaba", "pateábamos", "pateabais", "pateaban");

        vt = iff.VTL.AddVT(VT_kill);
        vt.AddVerbTensesG("töten", "töte", "tötest", "tötet", "töten", "tötet", "töten", "tötete", "tötetest", "tötete", "töteten", "tötetet", "töteten");
        vt.AddVerbTensesE("kill", "kill", "kill", "kills", "kill", "kill", "kill", "killed", "killed", "killed", "killed", "killed", "killed");
        vt.AddVerbTensesS("matar", "mato", "matas", "mata", "matamos", "matáis", "matan", "maté", "mataste", "mató", "matamos", "matasteis", "mataron", "mataba", "matabas", "mataba", "matábamos", "matabais", "mataban");

        vt = iff.VTL.AddVT(VT_empty);
        vt.AddVerbTensesG("leeren", "leere", "leerst", "leert", "leeren", "leert", "leeren", "leerte", "leertest", "leerte", "leerten", "leertet", "leerten");
        vt.AddVerbTensesE("empty", "empty", "empty", "empties", "empty", "empty", "empty", "emptied", "emptied", "emptied", "emptied", "emptied", "emptied");
        vt.AddVerbTensesS("vaciar", "vacio", "vacias", "vacia", "vaciamos", "vaciáis", "vacian", "vacié", "vaciaste", "vació", "vaciamos", "vaciasteis", "vaciaron", "vaciaba", "vaciabas", "vaciaba", "vaciábamos", "vaciabais", "vaciaban");

        vt = iff.VTL.AddVT(VT_extinguish);
        vt.AddVerbTensesG("löschen", "lösche", "löschst", "löscht", "löschen", "löscht", "löschen", "löschte", "löschtest", "löschte", "löschten", "löschtet", "löschten");
        vt.AddVerbTensesE("extinguish", "extinguish", "extinguish", "extinguishes", "extinguish", "extinguish", "extinguish", "extinguished", "extinguished", "extinguished", "extinguished", "extinguished", "extinguished");
        vt.AddVerbTensesS("apagar", "apago", "apagas", "apaga", "apagamos", "apagáis", "apagan", "apagué", "apagaste", "apagó", "apagamos", "apagasteis", "apagaron", "apagaba", "apagabas", "apagaba", "apagábamos", "apagabais", "apagaban");

        vt = iff.VTL.AddVT(VT_burn);
        vt.AddVerbTensesG("brennen", "brenne", "brennst", "brennt", "brennen", "brennt", "brennen", "brannte", "branntest", "brannte", "brannten", "branntet", "brannten");
        vt.AddVerbTensesE("burn", "burn", "burn", "burns", "burn", "burn", "burn", "burned", "burned", "burned", "burned", "burned", "burned");
        vt.AddVerbTensesS("quemar", "quemo", "quemas", "quema", "quemamos", "quemáis", "queman", "quemé", "quemaste", "quemó", "quemamos", "quemasteis", "quemaron", "quemaba", "quemabas", "quemaba", "quemábamos", "quemabais", "quemaban");

        vt = iff.VTL.AddVT(VT_shake);
        vt.AddVerbTensesG("schütteln", "schüttle", "schüttelst", "schüttelt", "schütteln", "schüttelt", "schütteln", "schüttelte", "schütteltest", "schüttelte", "schüttelten", "schütteltet", "schüttelten");
        vt.AddVerbTensesE("shake", "shake", "shake", "shakes", "shake", "shake", "shake", "shaked", "shaked", "shaked", "shaked", "shaked", "shaked");
        vt.AddVerbTensesS("sacudir", "sacudo", "sacudes", "sacude", "sacudimos", "sacudís", "sacuden", "sacudí", "sacudiste", "sacudió", "sacudimos", "sacudisteis", "sacudieron", "sacudía", "sacudías", "sacudía", "sacudíamos", "sacudíais", "sacudían");

        vt = iff.VTL.AddVT(VT_lever);
        vt.AddVerbTensesG("hebeln", "heble", "hebelst", "hebelt", "hebeln", "hebelt", "hebeln", "hebelte", "hebeltest", "hebelte", "hebelten", "hebeltet", "hebelten");
        vt.AddVerbTensesE("lever", "lever", "lever", "levers", "lever", "lever", "lever", "levered", "levered", "levered", "levered", "levered", "levered");
        vt.AddVerbTensesS("apalancar", "apalanco", "apalancas", "apalanca", "apalancamos", "apalancáis", "apalancan", "apalanqué", "apalancaste", "apalancó", "apalancamos", "apalancasteis", "apalancaron", "apalancaba", "apalancabas", "apalancaba", "apalancábamos", "apalancabais", "apalancaban");

        vt = iff.VTL.AddVT(VT_bite);
        vt.AddVerbTensesG("beißen", "beiße", "beißst", "beißt", "beißen", "beißt", "beißen", "biss", "bissest", "biss", "bissen", "bisst", "bissen");
        vt.AddVerbTensesE("bite", "bite", "bite", "bites", "bite", "bite", "bite", "bit", "bit", "bit", "bit", "bit", "bit");
        vt.AddVerbTensesS("morder", "mordo", "mordes", "morde", "mordemos", "mordéis", "morden", "mordí", "mordiste", "mordió", "mordimos", "mordisteis", "mordieron", "mordía", "mordías", "mordía", "mordíamos", "mordíais", "mordían");

        vt = iff.VTL.AddVT(VT_know);
        vt.AddVerbTensesG("wissen", "weiß", "weißst", "weiß", "wissen", "wisst", "wissen", "wusste", "wusstest", "wusste", "wussten", "wusstet", "wussten");
        vt.AddVerbTensesE("know", "know", "know", "knows", "know", "know", "know", "knew", "knew", "knew", "knew", "knew", "knew");
        vt.AddVerbTensesS("saber", "sé", "sabes", "sabe", "sabemos", "sabéis", "saben", "supe", "supiste", "supo", "supimos", "supisteis", "supieron", "sabía", "sabías", "sabía", "sabíamos", "sabíais", "sabían");

        vt = iff.VTL.AddVT(VT_come);
        vt.AddVerbTensesG("kommen", "komme", "kommst", "kommt", "kommen", "kommt", "kommen", "kam", "kamst", "kam", "kamen", "kamt", "kamen");
        vt.AddVerbTensesE("come", "come", "come", "comes", "come", "come", "come", "came", "came", "came", "came", "came", "came");
        vt.AddVerbTensesS("venir", "vengo", "vienes", "viene", "venimos", "venís", "vienen", "vine", "viniste", "vino", "vinimos", "vinisteis", "vinieron", "venía", "venías", "venía", "veníamos", "veníais", "venían");

        vt = iff.VTL.AddVT(VT_produce);
        vt.AddVerbTensesG("ergeben", "ergebe", "ergibst", "ergibt", "ergeben", "ergebt", "ergeben", "ergab", "ergabst", "ergab", "ergaben", "ergabt", "ergaben");
        vt.AddVerbTensesE("produce", "produce", "produce", "produces", "produce", "produce", "produce", "produced", "produced", "produced", "produced", "produced", "produced");
        vt.AddVerbTensesS("producir", "produzco", "produces", "produce", "producimos", "producís", "producen", "produje", "produjiste", "produjo", "produjimos", "produjisteis", "produjeron", "producía", "producías", "producía", "producíamos", "producíais", "producían");

        vt = iff.VTL.AddVT(VT_be_not);
        vt.AddVerbTensesG("nicht sein", "bin nicht", "bist nicht", "ist nicht", "sind nicht", "seid nicht", "sind nicht", "war nicht", "warst nicht", "war nicht", "waren nicht", "wart nicht", "war nicht");
        vt.AddVerbTensesE("be not", "am not", "aren't", "isn't", "aren't", "aren't", "aren't", "wasn't", "weren't", "wasn't", "weren't", "weren't", "weren't");
        vt.AddVerbTensesS("no ser", "no soy", "no eres", "no es", "no somos", "no sois", "no son", "no fui", "no fuiste", "no fue", "no fuimos", "no fuisteis", "no fueron", "no era", "no eras", "no era", "no éramos", "no erais", "no eran");

        vt = iff.VTL.AddVT(VT_clap);
        vt.AddVerbTensesG("klatschen", "klatsche", "klatschst", "klatscht", "klatschen", "klatscht", "klatschen", "klatschte", "klatschtest", "klatschte", "klatschten", "klatschtet", "klatschten");
        vt.AddVerbTensesE("clap", "clap", "clap", "claps", "clap", "clap", "clap", "clapped", "clapped", "clapped", "clapped", "clapped", "clapped");
        vt.AddVerbTensesS("aplaudir", "aplaudo", "aplaudes", "aplaude", "aplaudimos", "aplaudís", "aplauden", "aplaudí", "aplaudiste", "aplaudió", "aplaudimos", "aplaudisteis", "aplaudieron", "aplaudía", "aplaudías", "aplaudía", "aplaudíamos", "aplaudíais", "aplaudían");

        vt = iff.VTL.AddVT(VT_do);
        vt.AddVerbTensesG("tut", "tue", "tust", "tut", "tun", "tut", "tun", "tat", "tatest", "tat", "taten", "tatet", "taten");
        vt.AddVerbTensesE("do", "do", "do", "dos", "do", "do", "do", "did", "did", "did", "did", "did", "did");
        vt.AddVerbTensesS("hacer", "hago", "haces", "hace", "hacemos", "hacéis", "hacen", "hice", "hiciste", "hizo", "hicimos", "hicisteis", "hicieron", "hacía", "hacías", "hacía", "hacíamos", "hacíais", "hacían");

        vt = iff.VTL.AddVT(VT_happen);
        vt.AddVerbTensesG("passieren", "passiere", "passierst", "passiert", "passieren", "passiert", "passieren", "passierte", "passiertest", "passierte", "passierten", "passiertet", "passierten");
        vt.AddVerbTensesE("happen", "happen", "happen", "happens", "happen", "happen", "happen", "happened", "happened", "happened", "happened", "happened", "happened");
        vt.AddVerbTensesS("suceder", "sucedo", "sucedes", "sucede", "sucedemos", "sucedéis", "suceden", "sucedí", "sucediste", "sucedió", "sucedimos", "sucedisteis", "sucedieron", "sucedía", "sucedías", "sucedía", "sucedíamos", "sucedíais", "sucedían");

        vt = iff.VTL.AddVT(VT_feel);
        vt.AddVerbTensesG("fühlen", "fühle", "fühlst", "fühlt", "fühlen", "fühlt", "fühlen", "fühlte", "fühltest", "fühlte", "fühlten", "fühltet", "fühlten");
        vt.AddVerbTensesE("feel", "feel", "feel", "feels", "feel", "feel", "feel", "felt", "felt", "felt", "felt", "felt", "felt");
        vt.AddVerbTensesS("sentir", "siento", "sientes", "siente", "sentimos", "sentís", "sienten", "sentí", "sentiste", "sintió", "sentimos", "sentisteis", "sintieron", "sentía", "sentías", "sentía", "sentíamos", "sentíais", "sentían");

        vt = iff.VTL.AddVT(VT_manage);
        vt.AddVerbTensesG("gelingen", "gelingt", "gelingt", "gelingt", "gelingt", "gelingt", "gelingt", "gelang", "gelang", "gelang", "gelang", "gelang", "gelang");
        vt.AddVerbTensesE("manage", "manage", "manage", "manages", "manage", "manage", "manage", "managed", "managed", "managed", "managed", "managed", "managed");
        vt.AddVerbTensesS("lograr", "logro", "logras", "logra", "logramos", "lográis", "logran", "logré", "lograste", "logró", "logramos", "lograsteis", "lograron", "lograba", "lograbas", "lograba", "lográbamos", "lograbais", "lograban");

        vt = iff.VTL.AddVT(VT_wipe);
        vt.AddVerbTensesG("wischen", "wische", "wischst", "wischt", "wischen", "wischt", "wischen", "wischte", "wischtest", "wischte", "wischten", "wischtet", "wischten");
        vt.AddVerbTensesE("wipe", "wipe", "wipe", "wipes", "wipe", "wipe", "wipe", "wiped", "wiped", "wiped", "wiped", "wiped", "wiped");
        vt.AddVerbTensesS("limpiar", "limpio", "limpias", "limpia", "limpiamos", "limpiáis", "limpian", "limpié", "limpiaste", "limpió", "limpiamos", "limpiasteis", "limpiaron", "limpiaba", "limpiabas", "limpiaba", "limpiábamos", "limpiabais", "limpiaban");


        vt = iff.VTL.AddVT(VT_canref);
        vt.AddVerbTensesG("können", "kann", "kannst", "kann", "können", "könnt", "können", "konnte", "konntet", "konnte", "konnten", "konntet", "konnten");
        vt.AddVerbTensesE("can", "can", "can", "can", "can", "can", "can", "could", "could", "could", "could", "could", "could");
        vt.AddVerbTensesS("poderse", "me puedo", "te puedes", "se puede", "nos podemos", "os podéis", "se pueden", "me pude", "te pudiste", "se pudo", "nos pudimos", "os pudisteis", "se pudieron", "me podía", "te podías", "se podía", "nos podíamos", "os podíais", "se podían");

        vt = iff.VTL.AddVT(VT_cantref);
        vt.AddVerbTensesG("können", "kann", "kannst", "kann", "können", "könnt", "können", "konnte", "konntet", "konnte", "konnten", "konntet", "konnten");
        vt.AddVerbTensesE("can't", "can't", "can't", "can't", "can't", "can't", "can't", "couldn't", "couldn't", "couldn't", "couldn't", "couldn't", "couldn't");
        vt.AddVerbTensesS("no poderse", "no me puedo", "no te puedes", "no se puede", "no nos podemos", "no os podéis", "no se pueden", "no me pude", "no te pudiste", "no se pudo", "no nos pudimos", "no os pudisteis", "no se pudieron", "no me podía", "no te podías", "no se podía", "no nos podíamos", "no os podíais", "no se podían");

        vt = iff.VTL.AddVT(VT_nowant);
        vt.AddVerbTensesG("wollen", "will", "willst", "will", "wollen", "wollt", "wollen", "wollte", "wolltest", "wollte", "wollten", "wolltet", "wollten");
        vt.AddVerbTensesE("want", "want", "want", "wants", "want", "want", "want", "wanted", "wanted", "wanted", "wanted", "wanted", "wanted");
        vt.AddVerbTensesS("no querer", "no quiero", "no quieres", "no quiere", "no queremos", "no queréis", "no quieren", "no quise", "no quisiste", "no quiso", "no quisimos", "no quisisteis", "no quisieron", "no quería", "no querías", "no quería", "no queríamos", "no queríais", "no querían");

        vt = iff.VTL.AddVT(VT_nobe);
        vt.AddVerbTensesG("nicht sein", "bin nicht", "bist nicht", "ist nicht", "sind nicht", "seid nicht", "sind nicht", "war nicht", "warst nicht", "war nicht", "waren nicht", "wart nicht", "war nicht");
        vt.AddVerbTensesE("be not", "am not", "aren't", "isn't", "aren't", "aren't", "aren't", "wasn't", "weren't", "wasn't", "weren't", "weren't", "weren't");
        vt.AddVerbTensesS("no ser", "no soy", "no eres", "no es", "no somos", "no sois", "no son", "no fui", "no fuiste", "no fue", "no fuimos", "no fuisteis", "no fueron", "no era", "no eras", "no era", "no éramos", "no erais", "no eran");

        vt = iff.VTL.AddVT(VT_nohave);
        vt.AddVerbTensesG("haben", "habe", "hast", "hat", "haben", "habt", "haben", "hatte", "hattest", "hatte", "hatten", "hattet", "hatten");
        vt.AddVerbTensesE("have", "have", "have", "has", "have", "have", "have", "had", "had", "had", "had", "had", "had");
        vt.AddVerbTensesS("no tener", "no tengo", "no tienes", "no tiene", "no tenemos", "no tenéis", "no tienen", "no tuve", "no tuviste", "no tuvo", "no tuvimos", "no tuvisteis", "no tuvieron", "no tenía", "no tenías", "no tenía", "no teníamos", "no teníais", "no tenían");

        vt = iff.VTL.AddVT(VT_nohaveref);
        vt.AddVerbTensesG("haben", "habe", "hast", "hat", "haben", "habt", "haben", "hatte", "hattest", "hatte", "hatten", "hattet", "hatten");
        vt.AddVerbTensesE("have", "have", "have", "has", "have", "have", "have", "had", "had", "had", "had", "had", "had");
        vt.AddVerbTensesS("no tenerse", "no me tengo", "no te tienes", "no se tiene", "no nos tenemos", "no os tenéis", "no se tienen", "no me tuve", "no te tuviste", "no se tuvo", "no nos tuvimos", "no os tuvisteis", "no se tuvieron", "no me tenía", "no te tenías", "no se tenía", "no nos teníamos", "no os teníais", "no se tenían");

        vt = iff.VTL.AddVT(VT_moveref);
        vt.AddVerbTensesG("bewegen", "bewege", "bewegst", "bewegt", "bewegen", "bewegt", "bewegen", "bewegte", "bewegtest", "bewegte", "bewegten", "bewegtet", "bewegten");
        vt.AddVerbTensesE("move", "move", "move", "moves", "move", "move", "move", "moved", "moved", "moved", "moved", "moved", "moved");
        vt.AddVerbTensesS("moverse", "me movo", "te moves", "se move", "nos movemos", "os movéis", "se moven", "me moví", "te moviste", "se movió", "nos movimos", "os movisteis", "se movieron", "me movía", "te movías", "se movía", "nos movíamos", "os movíais", "se movían");

        vt = iff.VTL.AddVT(VT_nomoveref);
        vt.AddVerbTensesG("bewegen", "bewege", "bewegst", "bewegt", "bewegen", "bewegt", "bewegen", "bewegte", "bewegtest", "bewegte", "bewegten", "bewegtet", "bewegten");
        vt.AddVerbTensesE("move", "move", "move", "moves", "move", "move", "move", "moved", "moved", "moved", "moved", "moved", "moved");
        vt.AddVerbTensesS("no moverse", "no me movo", "no te moves", "no se move", "no nos movemos", "no os movéis", "no se moven", "no me moví", "no te moviste", "no se movió", "no nos movimos", "no os movisteis", "no se movieron", "no me movía", "no te movías", "no se movía", "no nos movíamos", "no os movíais", "no se movían");

        vt = iff.VTL.AddVT(VT_putref);
        vt.AddVerbTensesG("stellen", "stelle", "stellst", "stellt", "stellen", "stellt", "stellen", "stellte", "stelltest", "stellte", "stellten", "stelltet", "stellten");
        vt.AddVerbTensesE("put", "put", "put", "put", "put", "put", "put", "put", "put", "put", "put", "put", "put");
        vt.AddVerbTensesS("ponerse", "me pongo", "te pones", "se pone", "nos ponemos", "os ponéis", "se ponen", "me puse", "te pusiste", "se puso", "nos pusimos", "os pusisteis", "se pusieron", "me ponía", "te ponías", "se ponía", "nos poníamos", "os poníais", "se ponían");

        vt = iff.VTL.AddVT(VT_takeoff);
        vt.AddVerbTensesG("entfernen", "entferne", "entfernst", "entfernt", "entfernen", "entfernt", "entfernen", "entfernte", "entferntest", "entfernte", "entfernten", "entferntet", "entfernten");
        vt.AddVerbTensesE("remove", "remove", "remove", "removes", "remove", "remove", "remove", "removed", "removed", "removed", "removed", "removed", "removed");
        vt.AddVerbTensesS("quitarse", "me quito", "te quitas", "se quita", "nos quitamos", "os quitáis", "se quitan", "me quité", "te quitaste", "se quitó", "nos quitamos", "os quitasteis", "se quitaron", "me quitaba", "te quitabas", "se quitaba", "nos quitábamos", "os quitabais", "se quitaban");

        vt = iff.VTL.AddVT(VT_nowear);
        vt.AddVerbTensesG("stellen", "stelle", "stellst", "stellt", "stellen", "stellt", "stellen", "stellte", "stelltest", "stellte", "stellten", "stelltet", "stellten");
        vt.AddVerbTensesE("put", "put", "put", "put", "put", "put", "put", "put", "put", "put", "put", "put", "put");
        vt.AddVerbTensesS("no ponerse", "no me pongo", "no te pones", "no se pone", "no nos ponemos", "no os ponéis", "no se ponen", "no me puse", "no te pusiste", "no se puso", "no nos pusimos", "no os pusisteis", "no se pusieron", "no me ponía", "no te ponías", "no se ponía", "no nos poníamos", "no os poníais", "no se ponían");

        vt = iff.VTL.AddVT(VT_eatref);
        vt.AddVerbTensesG("essen", "esse", "isst", "isst", "essen", "esst", "essen", "aß", "aßest", "aß", "aßen", "aßt", "aßen");
        vt.AddVerbTensesE("eat", "eat", "eat", "eats", "eat", "eat", "eat", "ate", "ate", "ate", "ate", "ate", "ate");
        vt.AddVerbTensesS("comerse", "me como", "te comes", "se come", "nos comemos", "os coméis", "se comen", "me comí", "te comiste", "se comió", "nos comimos", "os comisteis", "se comieron", "me comía", "te comías", "se comía", "nos comíamos", "os comíais", "se comían");

        vt = iff.VTL.AddVT(VT_sitref);
        vt.AddVerbTensesG("sitzen", "sitze", "sitzst", "sitzt", "sitzen", "sitzt", "sitzen", "saß", "saßest", "saß", "saßen", "saßt", "saßen");
        vt.AddVerbTensesE("sit", "sit", "sit", "sits", "sit", "sit", "sit", "sat", "sat", "sat", "sat", "sat", "sat");
        vt.AddVerbTensesS("sentarse", "me siento", "te sientas", "se sienta", "nos sentamos", "os sentáis", "se sientan", "me senté", "tu sentaste", "se sentó", "nos sentamos", "os sentasteis", "se sentaron", "me sentaba", "tu sentabas", "se sentaba", "nos sentábamos", "os sentabais", "se sentaban");

        vt = iff.VTL.AddVT(VT_trepar);
        vt.AddVerbTensesS("trepar", "trepo", "trepas", "trepa", "trepamos", "trepáis", "trepan", "trepé", "trepaste", "trepó", "trepamos", "trepasteis", "treparon", "trepaba", "trepabas", "trepaba", "trepábamos", "trepabais", "trepaban");

        vt = iff.VTL.AddVT(VT_noburn);
        vt.AddVerbTensesG("brennen", "brenne", "brennst", "brennt", "brennen", "brennt", "brennen", "brannte", "branntest", "brannte", "brannten", "branntet", "brannten");
        vt.AddVerbTensesE("burn", "burn", "burn", "burns", "burn", "burn", "burn", "burned", "burned", "burned", "burned", "burned", "burned");
        vt.AddVerbTensesS("no quemar", "no quemo", "no quemas", "no quema", "no quemamos", "no quemáis", "no queman", "no quemé", "no quemaste", "no quemó", "no quemamos", "no quemasteis", "no quemaron", "no quemaba", "no quemabas", "no quemaba", "no quemábamos", "no quemabais", "no quemaban");

        vt = iff.VTL.AddVT(VT_feelref);
        vt.AddVerbTensesG("fühlen", "fühle", "fühlst", "fühlt", "fühlen", "fühlt", "fühlen", "fühlte", "fühltest", "fühlte", "fühlten", "fühltet", "fühlten");
        vt.AddVerbTensesE("feel", "feel", "feel", "feels", "feel", "feel", "feel", "felt", "felt", "felt", "felt", "felt", "felt");
        vt.AddVerbTensesS("sentirse", "me siento", "te sientes", "se siente", "nos sentimos", "os sentís", "se  sienten", "me sentí", "te sentiste", "se sintió", "nos sentimos", "os sentisteis", "se sintieron", "me sentía", "te sentías", "se sentía", "nos sentíamos", "os sentíais", "se sentían");


        vt = iff.VTL.AddVT(VT_bajar);
        vt.AddVerbTensesS("bajar", "bajo", "bajas", "baja", "bajamos", "bajáis", "bajan", "bajé", "bajaste", "bajó", "bajamos", "bajasteis", "bajaron", "bajaba", "bajabas", "bajaba", "bajábamos", "bajabais", "bajaban");

        vt = iff.VTL.AddVT(VT_haber);
        vt.AddVerbTensesS("haber", "he", "has", "hay", "hemos", "habéis", "han", "hube", "hubiste", "hubo", "hubimos", "hubisteis", "hubieron", "había", "habías", "había", "habíamos", "habíais", "habían");

        vt = iff.VTL.AddVT(VT_nohaber);
        vt.AddVerbTensesS("no haber", "no he", "no has", "no hay", "no hemos", "no habéis", "no han", "no hube", "no hubiste", "no hubo", "no hubimos", "no hubisteis", "no hubieron", "no había", "no habías", "no había", "no habíamos", "no habíais", "no habían");

        vt = iff.VTL.AddVT(VT_servir);
        vt.AddVerbTensesS("servir", "sirvo", "sirves", "sirve", "servimos", "servís", "sirven", "serví", "serviste", "sirvió", "servimos", "servisteis", "sirvieron", "servía", "servías", "servía", "servíamos", "servíais", "servían");

        vt = iff.VTL.AddVT(VT_noservir);
        vt.AddVerbTensesS("no servir", "no sirvo", "no sirves", "no sirve", "no servimos", "no servís", "no sirven", "no serví", "no serviste", "no sirvió", "no servimos", "no servisteis", "no sirvieron", "no servía", "no servías", "no servía", "no servíamos", "no servíais", "no servían");

        vt = iff.VTL.AddVT(VT_llamar);
        vt.AddVerbTensesS("llamar", "llamo", "llamas", "llama", "llamamos", "llamáis", "llaman", "llamé", "llamaste", "llamó", "llamamos", "llamasteis", "llamaron", "llamaba", "llamabas", "llamaba", "llamábamos", "llamabais", "llamaban");

        vt = iff.VTL.AddVT(VT_squawk);
        vt.AddVerbTensesG("krächzen", "krächze", "krächzst", "krächzt", "krächzen", "krächzt", "krächzen", "krächzte", "krächztet", "krächzte", "krächzten", "krächztet", "krächzten");
        vt.AddVerbTensesE("squawk", "squawk", "squawk", "squawks", "squawk", "squawk", "squawk", "squawked", "squawked", "squawked", "squawked", "squawked", "squawked");
        vt.AddVerbTensesS("graznar", "grazno", "graznas", "grazna", "graznamos", "graznáis", "graznan", "grazné", "graznaste", "graznó", "graznamos", "graznasteis", "graznaron", "graznaba", "graznabas", "graznaba", "graznábamos", "graznabais", "graznaban");

    }
}
