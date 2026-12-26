using GameCore.Core;
using GameCore.Defs;
using GlobalDefines;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GameCore;

public partial class IFGame : BaseIFGame
{
    public static int instCt = 0;

    // ---- Locations -------------------------------------------------------------------------------------------------
    public IFObject? L01_Empty_Room;

    // ---- Persons ---------------------------------------------------------------------------------------------------
    public IFObject? P_ME;

    // ---- Items -----------------------------------------------------------------------------------------------------
    public IFObject? I_Hammer;

    // ---- Chapters --------------------------------------------------------------------------------------------------
    IFChapter? CH_01;

    // ---- Dialog tokens ---------------------------------------------------------------------------------------------
    IFToken? Test_Dialog;

    IF? EmptyGame;


    public IFGame(DelIF Initializer ) : base()
    {
        instNo = ++instCt;

        _initializerCB = Initializer;
        if( Initializer == null )
        {
            _initializerCBName = null;
        }
        else
        {
            _initializerCBName = Initializer.Method.Name;
        }
        // create the IF object
        EmptyGame = new IF(Initializer, this);
    }

    public override void IFInit()
    {
        GG.Tense = Tenses.Past;

        GG.ItemCompleter = DoItemCompleter;

        // vocabulary
        Init_Spanish_Dictionary(EmptyGame);
        Init_English_Dictionary(EmptyGame);
        Init_German_Dictionary(EmptyGame);

        Init_Orders(EmptyGame);

        Init_Spanish_Parse_Syntaxes(EmptyGame);
        Init_English_Parse_Syntaxes(EmptyGame);
        Init_German_Parse_Syntaxes(EmptyGame);

        Init_Verb_Tenses(EmptyGame);

        Init_Globals(EmptyGame);

        // ---- Locations: define all locations first, link them afterwards --------------------------------------------
        L01_Empty_Room = new IFObject(true);
        L01_Empty_Room.SetLocation(LocRef.In, EmptyGame.L_Indoor);
        L01_Empty_Room.SetLocationId((TypeID)1);
        L01_Empty_Room.GetLocation().Accessible = true;
        L01_Empty_Room.AddLocation(() => L01_Empty_Room_Short, () => L01_Empty_Room_Long);

        EmptyGame.L_Indoor.AddContainer(1000);
        EmptyGame.L_Outdoor.AddContainer(1000);

        // ---- Player character --------------------------------------------------------------------------------------
        P_ME = new IFObject(LocRef.In, L01_Empty_Room, Handle_P_ME);
        P_ME.AddNamesG(Sex.neuter, Article.none, N_G_Ich);
        P_ME.AddNamesE(Sex.neuter, Article.none, VN_E_I);
        P_ME.AddNamesS(Sex.neuter, Article.none, N_S_Yo);
        P_ME.AddSynNamesG(N_G_Mich, N_G_Mir, N_G_Dich);
        P_ME.AddSynNamesE(N_E_Me);
        P_ME.AddSynNamesS(VN_S_Mi);
        P_ME.AddPerson();
        P_ME.Probability = 0.1d;
        P_ME.AddContainer(10000);
        P_ME.AddDescription(() => Examine_P_ME);
        P_ME.IsMentionable = false;
        P_ME.SetDialogPartnerId( (TypeID) 101);
        L01_Empty_Room.LocationProp.Visited = true;

        // Mandatory step: Definition of CurrentChar
        EmptyGame.CurrentChar = EmptyGame.CurrentCharI = EmptyGame.CurrentCharYou = P_ME;

        // ---- Items -------------------------------------------------------------------------------------------------
        I_Hammer = new IFObject(LocRef.In, L01_Empty_Room, Handle_I_Hammer)
        .AddNamesG(Sex.male, Article.yes, N_G_Hammer)
        .AddNamesE(Sex.neuter, Article.yes, N_E_Hammer)
        .AddNamesS(Sex.male, Article.yes, N_S_Martillo)
        .AddDescription(() => Examine_I_Hammer)
        .AddProperties(Property.takeable, Property.hittool, Property.beatTool, Property.breaktool, Property.weapon, Property.throwable, Property.giveable, Property.showable);

        // ---- Dialog tokens, chapters -------------------------------------------------------------------------------
        Test_Dialog = new IFToken();

        CH_01 = new IFChapter(1, () => Chapter_01 );

        GG.CurrentChapter = CH_01.Id;
        GG.LatestLocId = P_ME.Location.Id;
        GG.PlayerName = Player_Name_Anonymous;

        if (GG.IFInputList.IT.Count > 0)
            GG.IFInputList.IT[0].Chapter = CH_01.No;
    }

    /// <summary>Typed access to the current game (GG.Game is BaseIFGame in the framework).</summary>
    public static IFGame CG => (IFGame)GlobalSpecs.CurrentGame!.Game;

    /// <summary>Registers IFFEmpty as the game of the framework (BaseIFGame.IFStart creates it).</summary>
    public static void Register()
    {
        BaseIFGame.GameFactory = initializer => new IFGame(initializer!);
        BaseIFGame.GameType = typeof(IFGame);
    }

    public override void IFIntro()
    {
        StoryOutput(Intro_01);
        DoLocation(null);
    }
}
