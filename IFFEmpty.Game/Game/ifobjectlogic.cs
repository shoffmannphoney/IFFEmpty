using System;
using System.Collections.Generic;
using System.Linq;
using GameCore.Defs;
using GameCore;
using GlobalDefines;

using GameCore.Core;

namespace GameCore;

// Object logic of IFFEmpty: handlers of the base objects and the game hooks called by the generic orders
// (iforders.cs). A hook returns false if the game does not handle the order, the generic order then answers.
public partial class IFGame : BaseIFGame
{
    // ---- Manual (generic IF manual, dialog) ------------------------------------------------------------------------

    public enum ManualDial
    {
        start = 0,
        main = 100,
        main_if = 200,
        main_this_game = 300,
        main_mc = 400,
        main_input = 500,
        main_orders = 600,
        main_close = 700,
        orders = 800,
        orders_advanced_items = 900,
        orders_items = 1000,
        orders_movement = 1100,
        orders_persons = 1200,
        orders_specials = 1300,
    }

    public bool Talk_Manual(IFDialog ifd, bool flag)
    {
        ifd.entryIx = (int)ManualDial.start;

        ifd.CurrentId = (ID)(int)(ManualDial.start);
        ifd.Add(ManualDial.start, Manual_Start, ManualDial.main );

        ifd.StartChoice(ManualDial.main, Manual_Headline);
        ifd.AddChoice(Manual_Topic_IF, ManualDial.main_if, State.fix);
        ifd.AddChoice(Manual_Topic_This_Game, ManualDial.main_this_game, State.fix);
        ifd.AddChoice(Manual_Topic_MC, ManualDial.main_mc, State.fix);
        ifd.AddChoice(Manual_Topic_Input, ManualDial.main_input, State.fix);
        ifd.AddChoice(Manual_Topic_Orders, ManualDial.orders, State.fix);
        ifd.AddChoice(Manual_Topic_Close, ManualDial.main_close, State.fix);
        ifd.EndChoice();

        ifd.Add(ManualDial.main_if, Manual_Topic_IF2, ManualDial.main);

        ifd.Add(ManualDial.main_this_game, Manual_Topic_This_Game2, ManualDial.main);

        ifd.Add(ManualDial.main_mc, Manual_Topic_MC2, ManualDial.main);

        ifd.Add(ManualDial.main_input, Manual_Topic_Input2, ManualDial.main);

        ifd.Add(ManualDial.main_orders, Manual_Topic_Orders_Headline, ManualDial.orders);

        ifd.StartChoice(ManualDial.orders, Manual_Topic_Orders_Headline);
        ifd.AddChoice(Manual_Topic_Orders_Items, ManualDial.orders_items, State.fix);
        ifd.AddChoice(Manual_Topic_Orders_Persons, ManualDial.orders_persons, State.fix);
        ifd.AddChoice(Manual_Topic_Orders_Advanced_Items, ManualDial.orders_advanced_items, State.fix);
        ifd.AddChoice(Manual_Topic_Orders_Movement, ManualDial.orders_movement, State.fix);
        ifd.AddChoice(Manual_Topic_Orders_Specials, ManualDial.orders_specials, State.fix);
        ifd.AddChoice(Manual_Topic_Orders_Back, ManualDial.main, State.fix);
        ifd.EndChoice();

        ifd.Add(ManualDial.orders_items, Manual_Topic_Orders_Items2 );
        ifd.Add(Manual_Topic_Orders_Items3);
        ifd.Add(Manual_Topic_Orders_Items4);
        ifd.Add(Manual_Topic_Orders_Items5);
        ifd.Add(Manual_Topic_Orders_Items6);
        ifd.Add(Manual_Topic_Orders_Items7);
        ifd.Add(Manual_Topic_Orders_Items8);
        ifd.Add(Manual_Topic_Orders_Items9);
        ifd.Add(Manual_Topic_Orders_Items10);
        ifd.Add(Manual_Topic_Orders_Items11);
        ifd.Add(Manual_Topic_Orders_Items12);
        ifd.Add(Manual_Topic_Orders_Items13, ManualDial.orders);

        ifd.Add(ManualDial.orders_persons, Manual_Topic_Orders_Persons2);
        ifd.Add(Manual_Topic_Orders_Persons3);
        ifd.Add(Manual_Topic_Orders_Persons4);
        ifd.Add(Manual_Topic_Orders_Persons5);
        ifd.Add(Manual_Topic_Orders_Persons6, ManualDial.orders);

        ifd.Add(ManualDial.orders_advanced_items, Manual_Topic_Orders_Advanced_Items2);
        ifd.Add(Manual_Topic_Orders_Advanced_Items3);
        ifd.Add(Manual_Topic_Orders_Advanced_Items4, ManualDial.orders);

        ifd.Add(ManualDial.orders_movement, Manual_Topic_Orders_Movement2);
        ifd.Add(Manual_Topic_Orders_Movement3);
        ifd.Add(Manual_Topic_Orders_Movement4);
        ifd.Add(Manual_Topic_Orders_Movement5, ManualDial.orders);

        ifd.Add(ManualDial.orders_specials, Manual_Topic_Orders_Specials2 );
        ifd.Add(Manual_Topic_Orders_Specials3);
        ifd.Add(Manual_Topic_Orders_Specials4);
        ifd.Add(Manual_Topic_Orders_Specials5);
        ifd.Add(Manual_Topic_Orders_Specials6);
        ifd.Add(Manual_Topic_Orders_Specials7);
        ifd.Add(Manual_Topic_Orders_Specials8);
        ifd.Add(Manual_Topic_Orders_Specials9, ManualDial.orders);

        ifd.Add(ManualDial.main_close, Manual_Topic_Close2);
        ifd.End();

        return true;
    }

    public bool StartDialog(IFObject? speaker, IFToken? token, DelIFDialog createFunc, ID? startId = null)
    {
        if( speaker != null )
            GG.LastSpeaker = speaker;
        IFDialog ifd = GenericDialog(speaker, token, createFunc);

        if (startId != null)
        {
            ifd.entryIx = (int)startId;
            ifd.CurrentChoiceId = (ID)(int)startId;
            ifd.CurrentId = (ID)(int)startId;

            IFDialogEntry ifde = ifd.FindIdEntry(ifd.CurrentId);
            if (ifde != null)
            {
                if (ifde.GetState() == IFGame.State.once)
                {
                    ifd.SetUsed(ifde.Id);
                }
            }
        }

        if (_dialogPlayer != null)
        {
            _dialogPlayer(ifd, true);
        }
        return true;
    }

    // ---- Object handlers -------------------------------------------------------------------------------------------

    public bool Handle_P_ME(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Talk.Id)
        {
            StoryOutput(Me_Talk_Fail);
            handled = true;
        }
        else if (order.Id == O_Examine.Id)
        {
            StoryOutput(Examine_P_ME);
            ListItems(P_ME!.Id, LocRef.In, S_Inventory, true, S_None);
            handled = true;
        }
        else if (order.Id == O_Turn.Id && order.ObjectId2 == Hero.Id)
        {
            DoOrder(O_Turn_Solo, null, null, null);
            handled = true;
        }

        return (handled);
    }

    public bool Handle_I_Hammer(IFOrderSummary order)
    {
        // no special behavior: the generic orders handle the hammer
        return false;
    }

    public bool Handle_Indoor_Ground(IFOrderSummary order)
    {
        bool handled = false;

        if (order.Id == O_Examine.Id || order.Id == O_Smell.Id || order.Id == O_Touch.Id)
        {
            StoryOutput(Indoor_Ground_Desc);
            handled = true;
        }
        return (handled);
    }

    // ---- Order helpers ---------------------------------------------------------------------------------------------

    bool DoOrder(IFOrder or, IFObject? ob1, IFObject? ob2, IFObject? ob3)
    {
        IFOrderSummary ifos = CreateOrder(or, ob1, ob2, ob3);
        return GG.Parser.DoParser(ifos);
    }

    IFOrderSummary CreateOrder(IFOrder or, IFObject? ob1, IFObject? ob2, IFObject? ob3)
    {
        IFOrderSummary ifos = new();
        ifos.Id = or.Id;
        ifos.Object1 = ob1;
        ifos.Object2 = ob2;
        ifos.Object3 = ob3;
        if (ob1 != null)
            ifos.ObjectId1 = ob1.Id;
        if (ob2 != null)
            ifos.ObjectId2 = ob2.Id;
        if (ob3 != null)
            ifos.ObjectId3 = ob3.Id;
        ifos.OrderCallback = or.OrderCallback;

        return ifos;
    }

    // ---- Movement hooks --------------------------------------------------------------------------------------------

    /// <summary>Called if there is no exit in this direction; true = the game has answered.</summary>
    public bool DoGoBlockedCheck(ID start, Dir dir)
    {
        return false;
    }

    /// <summary>Called before a move; false = the move is blocked (the game has answered).</summary>
    public bool DoPreGoCheck(ID start, Dir dir)
    {
        return true;
    }

    /// <summary>Called before a move to the destination; false = the move is blocked (the game has answered).</summary>
    public bool DoGoCheck(ID start, ID end, bool regularGo = false )
    {
        return true;
    }

    public bool TransferAToB( ID source, ID dest )
    {
        foreach( IFObject ifo in GG.IFObjectList.Values)
        {
            if( ifo.Id == source && ifo.IsMoveable == true )
            {
                ifo.Id = dest;
            }
        }
        return true;
    }

    // ---- Order hooks (false = generic answer of the order) ---------------------------------------------------------

    public bool DoUnmoorSoloGame(IFOrderSummary order) => false;
    public bool DoDiveSoloGame(IFOrderSummary order) => false;
    public bool DoPaddleSoloGame(IFOrderSummary order) => false;
    public bool DoTurnSoloGame(IFOrderSummary order) => false;
    public bool DoSleepSoloGame(IFOrderSummary order) => false;
    public bool DoListenSoloGame(IFOrderSummary order) => false;
    public bool DoDigSoloGame(IFOrderSummary order) => false;
    public bool DoDanceSoloGame(IFOrderSummary order) => false;
    public bool DoStompSoloGame(IFOrderSummary order) => false;
    public bool DoBowSoloGame(IFOrderSummary order) => false;
    public bool DoClapSoloGame(IFOrderSummary order) => false;
    public bool DoClapInSoloGame(IFOrderSummary order) => false;
    public bool DoGetOutGame(IFOrderSummary order) => false;
    public bool DoLeaveSoloGame(IFOrderSummary order) => false;
    public bool DoSurfaceGame(IFOrderSummary order) => false;
    public bool DoHelpGame(IFOrderSummary order) => false;
    public bool DoYohoGame(IFOrderSummary order) => false;
    public bool DoEnterGame(IFOrderSummary order) => false;
    public bool DoShineGame(IFOrderSummary order) => false;
    public bool DoLightGame(IFOrderSummary order) => false;
    public bool DoPrayGame(IFOrderSummary order) => false;
    public bool DoSingGame(IFOrderSummary order) => false;
    public bool DoRememberGame(IFOrderSummary order) => false;

    public bool DoManual(IFOrderSummary order)
    {
        StartDialog(null, null, Talk_Manual);
        return true;
    }

    /// <summary>Completes an incomplete order (e.g. "light X" -> "light X with Y"); true = completed and executed.</summary>
    public bool DoItemCompleter( IFOrderSummary order )
    {
        return false;
    }

    public bool DoScoreGame( IFOrderSummary order)
    {
        int val = GlobalSpecs.CurrentGame!.TotalScore()!;

        StoryOutput(String.Format(Score_Info, val, GlobalSpecs.CurrentGame!.MaximumScore()));

        if (GG.CurrentChapter == CH_01.Id)
            StoryOutput(Current_Chapter + ": 1. " + Chapter_01);

        return true;
    }
}
