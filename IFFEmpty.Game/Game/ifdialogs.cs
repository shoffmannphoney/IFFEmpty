using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameCore.Defs;
using GlobalDefines;

using GameCore.Core;

namespace GameCore;

public partial class IFGame : BaseIFGame
{
    public enum TDial { none = 0,
                        path = 100,
                        path_yes = 200, 
                        path_no = 300,
                        path_more = 400,
                        path_more1 = 401,
                        path_path1 = 500,
                        path_path2 = 600,
                        path_path3 = 700,
                        path_more_plus = 800,
                        path_extra_info = 900

    }

    public bool Quit_Game( ID val )
    {
        return true;
    }
    public bool ActivateMorePlus_Game( ID val)
    {
        int idInt = (int)TDial.path_extra_info;
        ID id = (ID)idInt;
        IFDCurrent.SetActive(id );
        return true;
    }


    public IFDialog? GenericDialog(IFObject connectedObject, IFToken connectedToken, DelIFDialog callFunc)
    {
        ID connectedIFObjectId = (ID)0;
        ID connectedIFTokenId = (ID)0;

        if (connectedObject != null)
            connectedIFObjectId = connectedObject.Id;
        if (connectedToken != null)
            connectedIFTokenId = connectedToken.Id;

        IFDialog ifd = new(connectedIFObjectId, connectedIFTokenId, callFunc.Method.Name.ToString(), true);


        callFunc( ifd, true );
        ifd.RestoreStatus();
        IFDCurrent = ifd;

        return ifd;
    }

    public IFDialog? TestDialog( IFObject connectedObject, IFToken connectedToken)
    {
        try
        {
            ID connectedIFObjectId = (ID) 0;
            ID connectedIFTokenId = (ID) 0;

            if (connectedObject != null)
                connectedIFObjectId = connectedObject.Id;
            if (connectedToken != null)
                connectedIFTokenId = connectedToken.Id;

            IFDialog ifd = new(connectedIFObjectId, connectedIFTokenId, "TestDialog", true);

            /*
            if(connectedObject != null )
                ifd.ConnectedIFObjectId = connectedObject.Id;
            if (connectedToken != null)
                ifd.ConnectedIFTokenId = connectedToken.Id;

            IFDCurrent = ifd;
            */
            ifd.entryIx = (int) TDial.none;

            // test dialog of the framework (order "test"): structure only, text placeholders
            ifd.Add( TDial.none, Lorum_Ipsum, TDial.path, P_ME!.Id, "say" );
            ifd.StartChoice( TDial.path, Lorum_Ipsum);
            ifd.AddChoice(Lorum_Ipsum + " 1", TDial.path_yes, P_ME!.Id, "say", State.fix);
            ifd.AddChoice(Lorum_Ipsum + " 2", TDial.path_no, P_ME!.Id, "say", State.fix);
            ifd.AddChoice(Lorum_Ipsum + " 3", TDial.path_more, P_ME!.Id, "say", State.once );
            ifd.AddChoice( TDial.path_extra_info, Lorum_Ipsum + " 4", TDial.path_more_plus, P_ME!.Id, "say", Active.Off);
            ifd.EndChoice();
            ifd.Add( TDial.path_yes, Lorum_Ipsum, P_ME!.Id, "say");
            ifd.SetCallback(Quit_Game);
            ifd.End();
            ifd.Add( TDial.path_no, Lorum_Ipsum, P_ME!.Id, "say");
            ifd.End();
            ifd.Add(TDial.path_more, Lorum_Ipsum, P_ME!.Id, "say");
            ifd.SetCallback(ActivateMorePlus_Game);
            ifd.StartChoice(TDial.path_more1, Lorum_Ipsum);
            ifd.AddChoice(Lorum_Ipsum + " 1", TDial.path_path1, P_ME!.Id, "say");
            ifd.AddChoice(Lorum_Ipsum + " 2", TDial.path_path2, P_ME!.Id, "say");
            ifd.AddChoice(Lorum_Ipsum + " 3", TDial.path_path3, P_ME!.Id, "say");
            ifd.AddChoice(Lorum_Ipsum + " 4", TDial.path, P_ME!.Id, "say");
            ifd.EndChoice();
            ifd.Add(TDial.path_path1, Lorum_Ipsum, TDial.path_more1, P_ME!.Id, "say");
            ifd.Add(TDial.path_path2, Lorum_Ipsum, TDial.path_more1, P_ME!.Id, "say");
            ifd.Add(TDial.path_path3, Lorum_Ipsum, P_ME!.Id, "say");
            ifd.Add(Lorum_Ipsum, TDial.path_more1, P_ME!.Id, "say");
            ifd.Add(TDial.path_more_plus, Lorum_Ipsum, TDial.path, P_ME!.Id, "say");

            ifd.RestoreStatus();
            return (ifd);

        }
        catch (Exception ex)
        {
            GlobalSpecs.AddLog("TestDialog" + ex.Message, ProtMode.Crisp);
            return null;
        }
    }
    public enum RRDial
    {
        none = 0,
        choice = 100,
        path_yes = 200,
        path_yes_g = 300,
        path_yes_e = 400,
        path_yes_s = 600,
        path_no = 500

    }
    public enum SRDial
    {
        none = 0,
        choice = 100,
        path_yes = 200,
        path_no = 300

    }
    public bool DoRestart( ID Id )
    {
        IFOrderSummary? ifos = null;
        DoRestartNoAsk(ifos);
        return true;
    }
    public bool DoRestartE(ID Id)
    {
        IFOrderSummary? ifos = null;
        DoRestartNoAskEnglish(ifos);
        return true;
    }
    public bool DoRestartS(ID Id)
    {
        IFOrderSummary? ifos = null;
        DoRestartNoAskSpanish(ifos);
        return true;
    }
    public bool DoRestartG(ID Id)
    {
        IFOrderSummary? ifos = null;
        DoRestartNoAskGerman(ifos);
        return true;
    }

    public ID InqID( object o )
    {
        int oint = (int)o;
        return ((ID)(oint));
    }
    
    public IFDialog? RestartRequest(IFObject? connectedObject, IFToken? connectedToken)
    {
        try
        {
            IFDialog ifd = new((ID)0, (ID)0, "RestartRequest", true);
            IFDCurrent = ifd;
            ifd.CurrentId = InqID( RRDial.choice);
            ifd.StoryRelevant = false;

            ifd.StartChoice(RRDial.choice, Restart_Request);
            ifd.AddChoice(Restart_Request_Yes, RRDial.path_yes );

            if (GlobalSpecs.CurrentGlobalSpecs.Language == Language.german)
            {
                ifd.AddChoice(Restart_Request_Yes_English, RRDial.path_yes_e);
                ifd.AddChoice(Restart_Request_Yes_Spanish, RRDial.path_yes_s);
            }
            else if( GlobalSpecs.CurrentGlobalSpecs.Language == Language.english)
            {
                ifd.AddChoice(Restart_Request_Yes_German, RRDial.path_yes_g);
                ifd.AddChoice(Restart_Request_Yes_Spanish, RRDial.path_yes_s);
            }
            else if (GlobalSpecs.CurrentGlobalSpecs.Language == Language.spanish)
            {
                ifd.AddChoice(Restart_Request_Yes_German, RRDial.path_yes_g);
                ifd.AddChoice(Restart_Request_Yes_English, RRDial.path_yes_e);
            }
            ifd.AddChoice(Restart_Request_No, RRDial.path_no);
            ifd.EndChoice();


            ifd.Add(RRDial.path_yes, Restart_Done);
            ifd.SetCallback(DoRestart);
            ifd.End();
            ifd.Add(RRDial.path_yes_e, Restart_English_Done);
            ifd.SetCallback(DoRestartE);
            ifd.End();
            ifd.Add(RRDial.path_yes_s, Restart_Spanish_Done);
            ifd.SetCallback(DoRestartS);
            ifd.End();
            ifd.Add(RRDial.path_yes_g, Restart_German_Done);
            ifd.SetCallback(DoRestartG);
            ifd.End();
            ifd.Add(RRDial.path_no, Restart_Request_No);
            ifd.End();
            return ifd;
        }
        catch (Exception ex)
        {
            GlobalSpecs.AddLog("RestartRequest" + ex.Message, ProtMode.Crisp);
            return null;
        }
    }
    public IFDialog? ShareRequest(IFObject? connectedObject, IFToken? connectedToken)
    {
        try
        {
            IFDialog ifd = new((ID)0, (ID)0, "ShareRequest", true);
            IFDCurrent = ifd;
            ifd.CurrentId = InqID(SRDial.choice);
            ifd.StoryRelevant = false;


            if ( GG.PlayerName == Player_Name_Anonymous)
            {
                ifd.StartChoice(SRDial.choice, Share_Request);
            }
            else
            {
                string s = string.Format(Share_Request_Name, GG.PlayerName);
                ifd.StartChoice(SRDial.choice, s);

            }
            ifd.AddChoice(Share_Request_Yes, SRDial.path_yes);
            ifd.AddChoice(Share_Request_No, SRDial.path_no);
            ifd.EndChoice();


            ifd.Add(SRDial.path_yes, Share_Done);
            ifd.SetCallback(DoShareTranscriptFinal);
            ifd.End();
            ifd.Add(SRDial.path_no, Share_Request_No);
            ifd.End();
            return ifd;
        }
        catch (Exception ex)
        {
            GlobalSpecs.AddLog("RestartRequest" + ex.Message, ProtMode.Crisp);
            return null;
        }
    }
    /*
    try
    {
        // 1 
        mcM.Add(MCMenuEntry.MCMenuEntryLoca(null, "Order_SetupDialog_10144", 1, CB!.MCE_Choice1, true));
        mcM.Last()!.SetSpeaker(CB!.VT_murmeln);

        cFollower.Add(99);
        mcM.Add(MCMenuEntry.MCMenuEntryLoca(null, "Order_SetupDialog_10144a", 99, -1, false, false));

        cFollower.Add(100);
        mcM.Add(MCMenuEntry.MCMenuEntryLoca(CA!.Person_Self, "Order_SetupDialog_Person_Self_10145", 100, 200, false, false));
        mcM.Last()!.SetSpeaker(CB!.VT_sagen);

        cFollower.Add(101);
        mcM.Add(MCMenuEntry.MCMenuEntryLoca(CA!.Person_Self, "Order_SetupDialog_Person_Self_10146", 101, 210, false, false));
        mcM.Last()!.SetSpeaker(CB!.VT_sagen);

        cFollower.Add(102);
        mcM.Add(MCMenuEntry.MCMenuEntryLoca(CA!.Person_Self, "Order_SetupDialog_Person_Self_10147", 102, 220, false, false));
        mcM.Last()!.SetSpeaker(CB!.VT_sagen);

        cFollower.Add(103);
        mcM.Add(MCMenuEntry.MCMenuEntryLoca(CA!.Person_Self, "Order_SetupDialog_Person_Self_10148", 103, 230, false, false));
        mcM.Last()!.SetSpeaker(CB!.VT_sagen);

        cFollower.Add(104);
        mcM.Add(MCMenuEntry.MCMenuEntryLoca(CA!.Person_Self, "Order_SetupDialog_Person_Self_10149", 104, 240, false, false));

        mcM.Add(new MCMenuEntry(CB!.MCE_Choice1, cFollower));

        mcM.Add(MCMenuEntry.MCMenuEntryLoca(null, "Order_SetupDialog_Person_Self_10150", 230, CB!.MCE_Choice1, true));

        mcM.Add(MCMenuEntry.MCMenuEntryLoca(null, "Order_SetupDialog_Person_Self_10151", 240, CB!.MCE_Choice1, true));

        mcM.Add(MCMenuEntry.MCMenuEntryLoca(null, "Order_SetupDialog_Person_Self_10152", 200, -1, true));
        mcM.Last()!.SetDel(SetupDialogSimpleMC);

        mcM.Add(MCMenuEntry.MCMenuEntryLoca(null, "Order_SetupDialog_Person_Self_10153", 210, -1, true));
        mcM.Last()!.SetDel(SetupDialogComplexMC);

        mcM.Add(MCMenuEntry.MCMenuEntryLoca(null, "Order_SetupDialog_Person_Self_10154", 220, -1, true));
        mcM.Last()!.SetDel(SetupDialogTextInput);

    }
    catch (Exception e)
    {
        GameCore.Core.GlobalData.AddLog("Order.SetupDialog" + e.Message, GameCore.Model.IGlobalData.protMode.crisp);
    }
*/
}



