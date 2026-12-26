using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using GameCore.Model;
using GameCore.Core;

namespace GameCore;

public partial class IFGame : BaseIFGame
{
    public static string General_Info
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Lorum Ipsum";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Lorum Ipsum";
            else
                return "Lorum Ipsum";
        }
    }
    public static string Chapter_01
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Lorum Ipsum";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Lorum Ipsum";
            else
                return "Lorum Ipsum";
        }
    }
    public static string Credits_Ok
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Lorum Ipsum";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Lorum Ipsum";
            else
                return "Lorum Ipsum";
        }
    }
    public static string Examine_Under_Item_Fail
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "<i>[Olv1,can,Nom] nicht unter [Ol2,Akk] schauen.</i>";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "<i>[Olv1,cant,Nom] mirar debajo de [Ol2,Akk].</i>";
            else
                return "<i>[Olv1,cant,Nom] look under [Ol2,Akk].</i>";
        }
    }
    public static string Examine_In_Item_Fail
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "<i>[Olv1,can,Nom] nicht in [Ol2,Akk] schauen.</i>";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "<i>[Olv1,cant,Nom] mirar dentro de [Ol2,Akk].</i>";
            else
                return "<i>[Olv1,cant,Nom] look in [Ol2,Akk].</i>";
        }
    }
    public static string Examine_In_Item_Fail2
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "<i>[Olv2,be,Nom] geschlossen.</i>";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "<i>[Olv2,be2,Nom] cerrado.</i>";
            else
                return "<i>[Olv2,be,Nom] closed.</i>";
        }
    }
    public static string Intro_01
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Lorum Ipsum";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Lorum Ipsum";
            else
                return "Lorum Ipsum";
        }
    }

    public static string Examine_On_Item_Fail
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "<i>[Olv1,can,Nom] nicht auf [Ol2,Akk] schauen.</i>";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "<i>[Olv1,cant,Nom] examinar [Ol2,Akk].</i>";
            else
                return "<i>[Olv1,cant,Nom] look on [Ol2,Akk].</i>";
        }
    }

    public static string Examine_At_Item_Fail
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "<i>[Olv1,can,Nom] nicht an [Ol2,Akk] schauen.</i>";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "<i>[Olv1,cant,Nom] examinar [Ol2,Akk].</i>";
            else
                return "<i>[Olv1,cant,Nom] look at [Ol2,Akk].</i>";
        }
    }
    public static string Examine_Through_Item_Fail
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "<i>[Olv1,can,Nom] nicht durch [Ol2,Akk] schauen.</i>";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "<i>[Olv1,cant,Nom] mirar a través de [Ol2,Akk].</i>";
            else
                return "<i>[Olv1,cant,Nom] look through [Ol2,Akk].</i>";
        }
    }
    public static string Examine_Through_Item
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "<i>[Olv1,look,Nom] durch [Ol2,Akk].</i>";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "<i>[Olv1,look,Nom] través de [Ol2,Akk].</i>";
            else
                return "<i>[Olv1,look,Nom] through [Ol2,Akk].</i>";
        }
    }
    public static string Examine_Behind_Item_Fail
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "<i>[Olv1,can,Nom] nicht hinter [Ol2,Akk] schauen.</i>";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "<i>[Olv1,cant,Nom] mirar detrás de [Ol2,Akk].</i>";
            else
                return "<i>[Olv1,cant,Nom] look behind [Ol2,Akk].</i>";
        }
    }
    public static string Dance_Solo_Standard
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Lorum Ipsum";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Lorum Ipsum";
            else
                return "Lorum Ipsum";
        }
    }
    public static string Stomp_Solo_Standard
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Lorum Ipsum";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Lorum Ipsum";
            else
                return "Lorum Ipsum";
        }
    }
    public static string Turn_Solo_Standard
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Lorum Ipsum";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Lorum Ipsum";
            else
                return "Lorum Ipsum";
        }
    }
    public static string Sleep_Solo_Standard
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Lorum Ipsum";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Lorum Ipsum";
            else
                return "Lorum Ipsum";
        }
    }
    public static string Bow_Solo_Standard
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Lorum Ipsum";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Lorum Ipsum";
            else
                return "Lorum Ipsum";
        }
    }
    public static string Help_Failed
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Hier war wohl keine Hilfe zu erwarten.";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Aquí no podía esperar ninguna ayuda.";
            else
                return "No help was to be expected here.";
        }
    }
    public static string Indoor_Ground_Desc
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Lorum Ipsum";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Lorum Ipsum";
            else
                return "Lorum Ipsum";
        }
    }   //     

    //
    public static string Manual_Start
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Spielanleitung";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Instrucciones del juego";
            else
                return "Game instructions";
        }
    }
    public static string Manual_Headline
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Spielanleitung";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Instrucciones del juego";
            else
                return "Game instructions";
        }
    }
    public static string Manual_Topic_IF
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Über Interactive Fiction";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Acerca de la ficción interactiva";
            else
                return "About Interactive Fiction";
        }
    }
    public static string Manual_Topic_This_Game
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Über dieses Spiel";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Acerca de este juego";
            else
                return "About this game";
        }
    }
    public static string Manual_Topic_MC
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Spielen über Multiple Choice";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Jugar mediante opciones múltiples";
            else
                return "Playing via multiple choice";
        }
    }
    public static string Manual_Topic_Input
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Spielen über Texteingabe";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Jugar mediante entrada de texto";
            else
                return "Play via text input";
        }
    }
    public static string Manual_Topic_Orders
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Die wichtigsten Befehle";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Los comandos principales";
            else
                return "The main commands";
        }
    }
    public static string Manual_Topic_Close
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Anleitung schließen";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Cerrar la guía";
            else
                return "Close guide";
        }
    }
    public static string Manual_Topic_IF2
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Interactive Fiction ist eine Geschichte, die du als Spieler selbst vorantreiben musst.<br>Du bewegst dich durch eine fremde Welt, begegnest Leuten und findest Dinge. Wie die Geschichte sich entwickelt, hängt davon ab, was du den Leuten erzählst, was du mit den Gegenständen anfängst und zu welchen Orten du dich wendest. Dabei kommunizierst du mit der Geschichte über Texteingaben oder Multiple Choice. Lorum Ipsum.";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "La ficción interactiva es una historia que tú, como jugador, debes hacer avanzar.<br>Te mueves por un mundo desconocido, conoces personajes y encuentras objetos. El desarrollo de la historia depende de lo que les digas a los personajes, de lo que hagas con los objetos y de los lugares a los que vayas. Te comunicas con la historia mediante texto u opciones múltiples. Lorum Ipsum.";
            else
                return "Interactive Fiction is a story that you, the player, must drive yourself.<br>You move through an alien world, meeting people and finding things. How the story unfolds depends on what you tell people, what you do with the items, and what places you turn to. You communicate with the story through text input or multiple choice. Lorum Ipsum.";
        }
    }
    public static string Manual_Topic_This_Game2
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Lorum Ipsum";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Lorum Ipsum";
            else
                return "Lorum Ipsum";
        }
    }
    public static string Manual_Topic_MC2
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "\"Lorum Ipsum\" lässt sich komplett mit Multiple Choice spielen, und zwar in zwei Modi: Aktivierst du \"Simples Multiple Choice\" in den Optionen, wirst du weniger Optionen erhalten, was du machen kannst. Die Lösungen werden dadurch etwas einfacher. Aktivierst du diese Option nicht, erhältst du mehr Optionen. Lösbar ist das Spiel in jedem Fall. Wähle die einfachere Option, wenn du dich von zuvielen Handlungsmöglichkeiten umzingelt fühlst.<br>Bei Multiple Choice kannst du Gegenstände, Personen oder Orte direkt anklicken: Entweder im Fließtext oder in einer der zuschaltbaren Listen. Sogleich erhältst du eine Auswahl an Möglichkeiten, die du nun hast. Einfach was auswählen - und schon wird es ausgeführt, oder dir mitgeteilt, warum das gerade eine schlechte Idee war.<br>Du kannst über die Befehlsliste auch den umgekehrten Weg gehen und zuerst einmal einen Befehl auswählen. Wenn der Befehl nur mit einem Objekt funktioniert, wirst du danach gefragt.<br>Dialoge und alle Entscheidungen im Spiel funktionieren grundsätzlich über Multiple Choice. ";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "\"Lorum Ipsum\" se puede jugar por completo mediante opciones múltiples, en dos modalidades: si activas \"Opciones múltiples sencillas\", tendrás menos acciones entre las que elegir. Esto facilitará un poco las soluciones. Si no activas esta opción, tendrás más posibilidades. En cualquier caso, el juego se puede completar. Elige la modalidad más sencilla si te abruma la cantidad de opciones.<br>Con las opciones múltiples puedes hacer clic directamente en objetos, personajes o lugares, ya sea en el texto o en una de las listas que puedes alternar. Inmediatamente aparecerá una selección de acciones disponibles. Solo tienes que elegir una: se ejecutará o se te explicará por qué no era una buena idea.<br>También puedes hacerlo al revés: elegir primero un comando de la lista de comandos. Si el comando requiere un objeto, se te preguntará cuál.<br>Los diálogos y todas las decisiones del juego funcionan, en principio, mediante opciones múltiples. ";
            else
                return "\"Lorum Ipsum\" can be played completely with multiple choice, in two modes: If you activate \"Simple Multiple Choice\", in the options you will get fewer options what to do. This will make the solutions a bit easier. If you don't activate this option, you will get more options. The game is solvable in any case. Choose the easier option if you feel surrounded by too many options.<br>With multiple choice you can click on objects, people or places directly: either in the text or in one of the switchable lists. Immediately you get a selection of options that you now have. Just select something - and it will be executed, or you will be told why that was a bad idea.<br>You can also go the other way via the command list and select a command first. If the command only works with an object, you will be asked about it.<br>Dialogs and all decisions in the game basically work via multiple choice. ";
        }
    }
    public static string Manual_Topic_Input2
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "\"Lorum Ipsum\" beinhaltet einen klassischen Textparser. Eingaben wie \"töte die spröde Kröte mit der schnöden Tröte\" werden selbstverständlich verstanden (sofern Kröte und Tröte vor Ort sind). Wenn es für deine Eingaben mehrere Interpretationsmöglichkeiten gibt, fragt das Spiel nach. Redest du mit Personen oder musst du eine Entscheidung treffen, kommt immer auch Multiple Choice ins Spiel. Alle Multiple Choice Menüs können übrigens auch mit der Tastatur bedient werden.<br>Wenn du ein fortgeschrittener Spieler bist und die volle Spieltiefe haben willst, sei dir die Texteingabe empfohlen.";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "\"Lorum Ipsum\" incluye un analizador de texto clásico. Por supuesto, entiende órdenes como \"matar al dragón con la espada\" (si hay un dragón y una espada presentes). Si tu entrada admite varias interpretaciones, el juego te preguntará. Cuando hablas con personajes o tienes que tomar una decisión, siempre se utilizan opciones múltiples. Por cierto, todos los menús de opciones múltiples también se pueden manejar con el teclado.<br>Si eres un jugador avanzado y quieres disfrutar de toda la profundidad del juego, se recomienda introducir comandos de texto.";
            else
                return "\"Lorum Ipsum\" contains a classic text parser. Inputs like \"kill the dragon with the sword\" are of course understood (if sword and dragon are present). If there are several possible interpretations for your input, the game will ask. If you talk to people or have to make a decision, multiple choice always comes into play. By the way, all multiple choice menus can also be operated with the keyboard.<br>If you are an advanced player and want the full depth of the game, text input is recommended.";
        }
    }
    public static string Manual_Topic_Orders_Headline
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Die wichtigsten Befehle";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Los comandos más importantes";
            else
                return "The most important commands";
        }
    }
    public static string Manual_Topic_Orders_Items
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Standard-Aktionen mit Gegenständen";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Acciones habituales con objetos";
            else
                return "Standard actions with items";
        }
    }
    public static string Manual_Topic_Orders_Persons
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Standard-Aktionen mit Personen";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Acciones habituales con personajes";
            else
                return "Standard actions with people";
        }
    }
    public static string Manual_Topic_Orders_Advanced_Items
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Fortgeschrittene Aktionen mit Gegenständen";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Acciones avanzadas con objetos";
            else
                return "Advanced actions with objects";
        }
    }
    public static string Manual_Topic_Orders_Movement
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Bewegen im Spiel";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Desplazarse por el juego";
            else
                return "Move in the game";
        }
    }
    public static string Manual_Topic_Orders_Specials
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Einige hilfreiche Specials";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Algunos comandos especiales útiles";
            else
                return "Some helpful specials";
        }
    }
    public static string Manual_Topic_Orders_Back
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Zurück zur Hauptseite";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Volver a la página principal";
            else
                return "Back to the main page";
        }
    }
    public static string Manual_Topic_Orders_Items2
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "\"nimm Gegenstand\": Gegenstand wird eingesteckt (wenn möglich). Man kann beliebig viele Gegenstände dabei haben.";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "\"tomar objeto\": Guarda el objeto en el inventario (si es posible). Puedes llevar tantos objetos como quieras.";
            else
                return "\"take item\": Item is pocketed (if possible). You can have any number of items with you.";
        }
    }
    public static string Manual_Topic_Orders_Items3
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "\"lege Gegenstand ab\": Gegenstand weglegen und nicht mehr länger mit sich rumschleppen.";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "\"soltar objeto\": Deja el objeto y deja de llevarlo contigo.";
            else
                return "\"drop object\": Drop object and stop carrying it around.";
        }
    }
    public static string Manual_Topic_Orders_Items4
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "\"schiebe Gegenstand\": Gegenstand wird durch die Gegend geschoben. Ideal zum Möbelrücken.";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "\"empujar objeto\": Empuja el objeto por la zona. Ideal para mover muebles.";
            else
                return "\"push object\": Object is pushed through the area. Ideal for moving furniture.";
        }
    }
    public static string Manual_Topic_Orders_Items5
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "\"ziehe Gegenstand\": Gegenstand wird durch die Gegend gezogen. So kommen die Möbel wieder an ihren alten Platz.";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "\"tirar de objeto\": Arrastra el objeto. Así puedes devolver los muebles a su lugar anterior.";
            else
                return "\"pull item\": Item is dragged around. This puts the furniture back in its old place.";
        }
    }
    public static string Manual_Topic_Orders_Items6
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "\"benutze Gegenstand\": Gegenstand wird angewendet. Kontext sollte sich aus der Art des Gegenstands ergeben, zum Beispiel \"benutze Klingel\"";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "\"usar objeto\": Utiliza el objeto. La acción concreta depende del tipo de objeto; por ejemplo, \"usar campana\".";
            else
                return "\"use item\": Item is applied. Context should be derived from the type of item, for example \"use bell\".";
        }
    }
    public static string Manual_Topic_Orders_Items7
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "\"Benutze Gegenstand mit anderem Gegenstand\": Wendet einen Gegenstand mit einem anderen an. Was genau passiert, sollte sich aus dem Kontext ergeben: \"Benutze Feuerzeug mit Zigarette\". Lorum Ipsum.";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "\"usar objeto con otro objeto\": Utiliza un objeto con otro. Lo que sucede debería deducirse del contexto: \"usar encendedor con cigarrillo\". Lorum Ipsum.";
            else
                return "\"use item with other item\": Applies one item with another. What exactly happens should be clear from the context: \"Use lighter with cigarette\". Lorum Ipsum.";
        }
    }
    public static string Manual_Topic_Orders_Items8
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "\"betrachte Gegenstand\": Schaut einen Gegenstand genau an und entdeckt bisweilen erstaunliches.";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "[\"examinar objeto\": Observa un objeto de cerca y a veces descubre cosas sorprendentes.";
            else
                return "[\"examine object\": Looks closely at an object and sometimes discovers amazing things.";
        }
    }
    public static string Manual_Topic_Orders_Items9
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "\"schaue hinter/unter/neben/auf Gegenstand\": Schaut hinter/unter/neben/auf Gegenstand. Wenn unter dem Bett ein Monster lauert, wird’s gefunden.";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "\"mirar detrás/debajo/al lado/encima de un objeto\": Mira detrás, debajo, al lado o encima de un objeto. Si hay un monstruo escondido debajo de la cama, lo encontrarás.";
            else
                return "\"look behind/under/beside/on object\": Look behind/under/next to/on object. If there is a monster lurking under the bed, it will be found.";
        }
    }
    public static string Manual_Topic_Orders_Items10
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "\"öffne Gegenstand\" \"schließe Gegenstand\": Ideal für Türen, Truhen, Schubladen.";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "\"abrir objeto\" \"cerrar objeto\": Ideal para puertas, cofres y cajones.";
            else
                return "\"open item\" \"close item\": Ideal for doors, chests, drawers.";
        }
    }
    public static string Manual_Topic_Orders_Items11
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "\"schließe Gegenstand mit anderem Gegenstand auf\": Öffnet abgeschlossenes, sofern der andere Gegenstand ein passender Schlüssel ist.";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "\"desbloquear objeto con otro objeto\": Abre un objeto cerrado con llave si el otro objeto es la llave adecuada.";
            else
                return "\"unlock item with other item\": Opens locked item if the other item is a matching key.";
        }
    }
    public static string Manual_Topic_Orders_Items12
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "\"lege Gegenstand in/auf/hinter/unter anderen Gegenstand\": Legt Gegenstand in/auf/hinter/unter anderem Gegenstand ab. Manchmal ist das nötig!";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "\"poner objeto dentro/encima/detrás/debajo de otro objeto\": Coloca un objeto dentro, encima, detrás o debajo de otro. ¡A veces es necesario!";
            else
                return "\"place object in/on/behind/under other object\": Places object in/on/behind/under other object. Sometimes this is necessary!";
        }
    }
    public static string Manual_Topic_Orders_Items13
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "\"Inventar\" oder \"i\": Listet alles auf, was man dabei hat.";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "\"Inventario\" o \"i\": Enumera todo lo que llevas contigo.";
            else
                return "\"Inventory\" or \"i\": Lists everything you have with you.";
        }
    }
    public static string Manual_Topic_Orders_Persons2
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "\"rede mit Person\": Ein Gespräch mit dieser Person beginnen. Üblicherweise beginnt dann ein Multiple Choice Dialog.";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "\"hablar con persona\": Inicia una conversación con esa persona. Normalmente se abre un diálogo de opciones múltiples.";
            else
                return "\"talk to person\": Start a conversation with this person. Usually, a multiple choice dialog then begins.";
        }
    }
    public static string Manual_Topic_Orders_Persons3
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "\"betrachte Person\": Diese Person näher anschauen, bevor man weitere Zeit mit ihr verplempert.";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "\"examinar persona\": Observa a esa persona más de cerca antes de perder más tiempo con ella.";
            else
                return "\"examine person\": Take a closer look at this person before wasting any more time with him.";
        }
    }
    public static string Manual_Topic_Orders_Persons4
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "\"gib Gegenstand an Person\": Dieser Person einen mühsam erarbeiteten Gegenstand geben. Sollte man sich vorher gut überlegen!";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "\"dar objeto a persona\": Entrega a esa persona un objeto que tanto te ha costado conseguir. ¡Conviene pensárselo bien!";
            else
                return "\"give item to person\": Give this person a hard-earned item. Should be well thought out beforehand!";
        }
    }
    public static string Manual_Topic_Orders_Persons5
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "\"zeige Gegenstand Person\": Dieser Person einen Gegenstand zeigen.";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "\"mostrar objeto a persona\": Muestra un objeto a esa persona.";
            else
                return "\"show object to person\": Show this person an object.";
        }
    }
    public static string Manual_Topic_Orders_Persons6
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "\"töte Person mit Gegenstand\": Lorum Ipsum.";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "\"matar persona con objeto\": Lorum Ipsum.";
            else
                return "\"kill person with object\": Lorum Ipsum.";
        }
    }
    public static string Manual_Topic_Orders_Advanced_Items2
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Es gibt in diesem Spiel eine ganze Reihe von fortgeschrittenen Befehlen, mit denen man jede Menge Unsinn anstellen kann.";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "En este juego hay bastantes comandos avanzados con los que puedes hacer toda clase de disparates.";
            else
                return "There are quite a few advanced commands in this game, with which you can do all sorts of nonsense.";
        }
    }
    public static string Manual_Topic_Orders_Advanced_Items3
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Durch Türen kann man hindurch gehen, Häuser kann man betreten, Papier kann man zerreißen, aus Gläsern kann man trinken, viele Dinge kann man essen, mit einem Feuerzeug kann man Dinge anzünden, mit einer Gießkanne Dinge gießen, auf Stühlen kann man sitzen, Kleidungsstücke kann man anlegen, mit einer Säge kann man sägen, viele Gegenstännde kann man werfen, an manche Gegenstände kann man klopfen, manches kann man miteinander verbinden, Schalter kann man drehen, Knöpfe drücken, Steine kann man schleudern...";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Puedes atravesar puertas, entrar en casas, rasgar papel, beber de vasos, comer muchas cosas, encender objetos con un encendedor, regar con una regadera, sentarte en sillas, ponerte ropa, serrar con una sierra, lanzar muchos objetos, golpear algunos, unir ciertas cosas, girar interruptores, pulsar botones, tirar piedras...";
            else
                return "You can go through doors, you can enter houses, you can tear paper, you can drink from glasses, you can eat many things, you can light things with a lighter, you can pour things with a watering can, you can sit on chairs, you can put on clothes, you can saw with a saw, you can throw many objects, you can knock on some objects, you can connect some things, you can turn switches, press buttons, you can throw stones....";
        }
    }
    public static string Manual_Topic_Orders_Advanced_Items4
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Ok, für den Anfang reichts. Es gibt noch ein paar mehr. Einfach ausprobieren.";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Bueno, por ahora basta. Hay algunos más. ¡Pruébalos!";
            else
                return "Okay, that's enough for now. There are a few more. Just try them out.";
        }
    }
    public static string Manual_Topic_Orders_Specials2
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "\"Hilfe\": Ruft eine Art Quest-Tagebuch auf. Hier sind alle aktuellen Spielaufgaben gelistet. Wenn \"Tipps\" am Zeilenanfang steht, bekommt man auch Spoiler angeboten, wenn man die Menüebene darunter öffnet. Wichtig: Wer sich spoilern lässt, bekommt für eine Rätsellösung nicht die volle Punktzahl!";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "\"Ayuda\": Abre una especie de diario de misiones. Aquí aparecen todas las tareas actuales del juego. Si una línea empieza por \"Consejos\", al abrir el siguiente nivel del menú también se te ofrecerán pistas que revelan soluciones. Importante: ¡Si recurres a esas pistas, no obtendrás todos los puntos por resolver el acertijo!";
            else
                return "\"Help\": Calls up a kind of quest diary. All current game tasks are listed here. If \"Tips\" is at the beginning of the line, you will also be offered spoilers when you open the menu level below. Important: If you allow yourself to be spoiled, you will not get full points for a puzzle solution!";
        }
    }
    public static string Manual_Topic_Orders_Specials3
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "\"Save\": Speichert den aktuellen Spielstand. Der Name wird automatisch generiert.";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "\"Guardar\": Guarda el estado actual de la partida. El nombre se genera automáticamente.";
            else
                return "\"Save\": Saves the current game state. The name is generated automatically.";
        }
    }
    public static string Manual_Topic_Orders_Specials4
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "\"Load\": Lädt einen Spielstand aus einer Liste.";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "\"Cargar\": Carga una partida guardada de una lista.";
            else
                return "\"Load\": Loads a game state from a list.";
        }
    }
    public static string Manual_Topic_Orders_Specials5
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "\"Restart\": Startet das Spiel von vorne.";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "\"Reiniciar\": Empieza el juego desde el principio.";
            else
                return "\"Restart\": Starts the game from the beginning.";
        }
    }
    public static string Manual_Topic_Orders_Specials6
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "\"Quit\": Beendet das Spiel (und hinterlegt einen Autosave-Spielstand).";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "\"Salir\": Sale del juego (y crea un guardado automático).";
            else
                return "\"Quit\": Quits the game (and saves an autosave).";
        }
    }
    public static string Manual_Topic_Orders_Specials7
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "\"Warte\": Wartet eine Runde. Ab und zu passiert dann etwas, jemand kommt herein oder geht weg. Ab und zu explodiert etwas.";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "\"Esperar\": Espera un turno. De vez en cuando pasa algo, alguien entra o sale. De vez en cuando algo explota.";
            else
                return "\"Wait\": Wait a round. Every now and then something happens, someone comes in or leaves. Every now and then something explodes.";
        }
    }
    public static string Manual_Topic_Orders_Specials8
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "\"Info\" und \"Credits\": Hier gibt’s weitere Infos über dieses Spiel.";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "\"Información\" y \"Créditos\": Aquí encontrarás más información sobre este juego.";
            else
                return "\"Info\" and \"Credits\": Here you can find more information about this game.";
        }
    }
    public static string Manual_Topic_Orders_Specials9
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "\"Anleitung\": Ruft diese Anleitung auf.";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "\"Manual\": Abre estas instrucciones.";
            else
                return "\"Manual\": Calls this instruction.";
        }
    }
    public static string Manual_Topic_Orders_Movement2
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Mit \"gehe nach Richtung\" kann zwischen den Orten gereist werden. Als Richtung ist die Himmelrichtung einzugeben oder 'hoch' oder 'runter'. Abkürzungen wie n, s, w, o, no, so, sw, nw gehen selbstverständlich auch.";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Con \"ir dirección\" puedes desplazarte de un lugar a otro. La dirección puede ser un punto cardinal, \"arriba\" o \"abajo\". También puedes usar abreviaturas como n, s, o, e, ne, se, so y no.";
            else
                return "With \"go to direction\" you can travel between the places. The direction is the direction of the sky or 'up' or 'down'. Abbreviations like n, s, w, e, ne, se, sw, nw are also possible.";
        }
    }
    public static string Manual_Topic_Orders_Movement3
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "\"Loc\" oder \"Ort\": Ruft die volle Beschreibung des Ortes auf.";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "\"Lugar\" o \"ubicación\": Muestra la descripción completa del lugar.";
            else
                return "\"Loc\" or \"location\": Calls the full description of the location.";
        }
    }
    public static string Manual_Topic_Orders_Movement4
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "\"Exits\": Listet alle Himmelsrichtungen auf, in denen Exits liegen.";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "\"Salidas\": Enumera todos los puntos cardinales en los que hay salidas.";
            else
                return "\"Exits\": Lists all cardinal points where exits are located.";
        }
    }
    public static string Manual_Topic_Orders_Movement5
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "\"Verlasse\": Verlässt einen Ort, wenn das Ziel sich automatisch ergibt.";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "\"Salir\": Abandona un lugar cuando el destino está claro.";
            else
                return "\"Leave\": Leaves a place when the destination is clear.";
        }
    }
    public static string Manual_Topic_Close2
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Genug nachgelesen";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Basta de leer";
            else
                return "Enough reading";
        }
    }
    public static string Me_Talk_Fail
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Lorum Ipsum";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Lorum Ipsum";
            else
                return "Lorum Ipsum";
        }
    }
    public static string Yoho_Failed
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Lorum Ipsum";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Lorum Ipsum";
            else
                return "Lorum Ipsum";
        }
    }
    public static string Pray_Failed
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Lorum Ipsum";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Lorum Ipsum";
            else
                return "Lorum Ipsum";
        }
    }
    public static string Sing_Failed
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Lorum Ipsum";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Lorum Ipsum";
            else
                return "Lorum Ipsum";
        }
    }
    public static string Remember_Failed
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Lorum Ipsum";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Lorum Ipsum";
            else
                return "Lorum Ipsum";
        }
    }
    public static string Current_Chapter
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Aktuelles Kapitel";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Capítulo actual";
            else
                return "Current chapter";
        }
    }
    public static string Map_Start
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Lorum Ipsum";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Lorum Ipsum";
            else
                return "Lorum Ipsum";
        }
    }

    // ---- identity of the game (title, storage name, about texts; formerly in loca_iff.cs) ----
    public static string Game_Title
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Lorum Ipsum";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Lorum Ipsum";
            else
                return "Lorum Ipsum";
        }
    }
    public static string Current_IDB_Collection
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "IFFEmpty";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "IFFEmpty";
            else
                return "IFFEmpty";
        }
    }
    public static string UI_Info_Block01
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Lorum Ipsum";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Lorum Ipsum";
            else
                return "Lorum Ipsum";
        }
    }
    public static string UI_Info_Block02
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Lorum Ipsum";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Lorum Ipsum";
            else
                return "Lorum Ipsum";
        }
    }

    // ---- IFFEmpty: placeholder texts and texts of the base objects ----
    public static string Lorum_Ipsum
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Lorum Ipsum";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Lorum Ipsum";
            else
                return "Lorum Ipsum";
        }
    }
    public static string L01_Empty_Room_Short
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Leerer Raum";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Habitación vacía";
            else
                return "Empty room";
        }
    }
    public static string L01_Empty_Room_Long
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Lorum Ipsum";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Lorum Ipsum";
            else
                return "Lorum Ipsum";
        }
    }
    public static string Examine_P_ME
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Lorum Ipsum";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Lorum Ipsum";
            else
                return "Lorum Ipsum";
        }
    }
    public static string Examine_I_Hammer
    {
        get
        {
            if (GS.Language == GameCore.Defs.Language.german)
                return "Lorum Ipsum";
            else if (GS.Language == GameCore.Defs.Language.spanish)
                return "Lorum Ipsum";
            else
                return "Lorum Ipsum";
        }
    }
}



