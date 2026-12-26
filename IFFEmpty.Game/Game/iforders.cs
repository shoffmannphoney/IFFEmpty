using GameCore.Core;
using GameCore.Defs;
using GameCore.Model;
using GlobalDefines;
using Microsoft.AspNetCore.Components.Forms;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameCore;

public partial class IFGame : BaseIFGame
{

    public bool FindTakeable(IFObject o)
    {
        if (o.IsTakeable)
        {

        }
        return o.IsTakeable;
    }
    public bool DoTakeMC(IFOrderSummary Order)
    {
        bool handled = true;

        List<IFObject> lifo = ObjectsFromComparison(FindTakeable);
        List<IFParseSyntaxSingle>? lifpss = null;
        if (GlobalSpecs.CurrentGlobalSpecs.Language == Language.german)
            lifpss = ObjectListtoParseSyntax(PS_G_Take, lifo, null);
        else if (GlobalSpecs.CurrentGlobalSpecs.Language == Language.english)
            lifpss = ObjectListtoParseSyntax(PS_E_Take, lifo, null);
        else if (GlobalSpecs.CurrentGlobalSpecs.Language == Language.spanish)
        {
            lifpss = ObjectListtoParseSyntax(PS_S_Take, lifo, null);
        }
        List<string> pStrings = GlobalSpecs.CurrentGame.Parser.ParseLinesToParseStrings(lifpss);
        if( pStrings.Count == 0 )
        {
            StoryOutput(Fail_Take_MC, Hero);
        }
        else if (pStrings.Count == 1)
        {
            GG.Parser.DoParseLine(pStrings[0]);            
        }
        else if (CG._ambiguousCallback != null)
        {
            CG._ambiguousCallback(pStrings, null);
        }


        return handled;
    }

    public bool DoItemMCIntern(IFOrderSummary Order, bool LocRef = false)
    {
        bool handled = true;
        List<string> pStrings = new();

        try
        {
            if (Order.Object1.IsLocation == false)
            {
                string s = "";
                if (LocRef == false)
                    s = Helper.Insert(Examine_MC, Order.Object1);
                else if (Order.Object1.Location.Id == Hero.Id)
                {
                    // s = Helper.Insert(Examine_MC_Inv, Order.Object1);
                    s = Helper.Insert(Examine_MC, Order.Object1, Order.Object2);

                }
                else if (Order.Object1.Location.Id == Hero.Location.Id)
                {
                    // s = Helper.Insert(Examine_MC_Ground, Order.Object1);
                    s = Helper.Insert(Examine_MC, Order.Object1, Order.Object2);

                }
                else if (Order.Object1.LocRef == Defs.LocRef.In)
                {
                    // s = Helper.Insert(Examine_MC_In, Order.Object1, Order.Object2);
                    s = Helper.Insert(Examine_MC, Order.Object1, Order.Object2);

                }
                else if (Order.Object1.LocRef == Defs.LocRef.On)
                {
                    // s = Helper.Insert(Examine_MC_On, Order.Object1, Order.Object2);
                    s = Helper.Insert(Examine_MC, Order.Object1, Order.Object2);

                }
                else if (Order.Object1.LocRef == Defs.LocRef.At)
                {
                    // s = Helper.Insert(Examine_MC_At, Order.Object1, Order.Object2);
                    s = Helper.Insert(Examine_MC, Order.Object1, Order.Object2);

                }
                else if (Order.Object1.LocRef == Defs.LocRef.Behind)
                {
                    // s = Helper.Insert(Examine_MC_Behind, Order.Object1, Order.Object2);
                    s = Helper.Insert(Examine_MC, Order.Object1, Order.Object2);

                }
                else if (Order.Object1.LocRef == Defs.LocRef.Under)
                {
                    // s = Helper.Insert(Examine_MC_Under, Order.Object1, Order.Object2);
                    s = Helper.Insert(Examine_MC, Order.Object1, Order.Object2);
                }

                pStrings.Add(s);

                if (Order.Object1.IsTakeable == true && ((Order.Object1.IsTakeMCAbleP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsTakeMCAbleP1))
                {
                    string s1 = BaseIFGame.ReplaceContractions( Helper.Insert(Take_MC, Order.Object1) );

                    if (LocRef == false)
                        s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Take_MC, Order.Object1) );
                    else if (Order.Object1.Location.Id == Hero.Id)
                    {
                        // s1 = Helper.Insert(Take_MC_Inv, Order.Object1);
                        s1 = BaseIFGame.ReplaceContractions( Helper.Insert(Take_MC, Order.Object1));

                    }
                    else if (Order.Object1.Location.Id == Hero.Location.Id)
                    {
                        // s1 = Helper.Insert(Take_MC_Ground, Order.Object1);
                        s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Take_MC, Order.Object1));

                    }
                    else if (Order.Object1.LocRef == Defs.LocRef.In)
                    {
                        // s1 = Helper.Insert(Take_MC_In, Order.Object1, Order.Object2);
                        s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Take_MC, Order.Object1, Order.Object2));

                    }
                    else if (Order.Object1.LocRef == Defs.LocRef.On)
                    {
                        // s1 = Helper.Insert(Take_MC_On, Order.Object1, Order.Object2);
                        s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Take_MC, Order.Object1, Order.Object2));

                    }
                    else if (Order.Object1.LocRef == Defs.LocRef.At)
                    {
                        // s1 = Helper.Insert(Take_MC_At, Order.Object1, Order.Object2);
                        s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Take_MC, Order.Object1, Order.Object2));

                    }
                    else if (Order.Object1.LocRef == Defs.LocRef.Behind)
                    {
                        // s1 = Helper.Insert(Take_MC_Behind, Order.Object1, Order.Object2);
                        s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Take_MC, Order.Object1, Order.Object2));

                    }
                    else if (Order.Object1.LocRef == Defs.LocRef.Under)
                    {
                        // s1 = Helper.Insert(Take_MC_Under, Order.Object1, Order.Object2);
                        s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Take_MC, Order.Object1, Order.Object2));
                    }

                    pStrings.Add(s1);

                }
                if (Order.Object1.Location.Id == Hero.Id)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Drop_MC, Order.Object1));
                    pStrings.Add(s1);
                }

                if ((Order.Object1.IsAttachableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsAttachableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Attach_MC, Order.Object1));
                    pStrings.Add(s1);

                }
                if ((Order.Object1.IsCloseable) || Order.Object1.IsCloseableP1)
                {
                    if (Order.Object1.IsClosed == true)
                    {
                        string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Open_MC, Order.Object1));
                        pStrings.Add(s1);
                    }
                    else
                    {
                        string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Close_MC, Order.Object1));
                        pStrings.Add(s1);
                    }
                }
                if ((Order.Object1.IsPressableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsPressableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Press_MC, Order.Object1));
                    pStrings.Add(s1);

                }
                if ((Order.Object1.IsPressagainstableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsPressagainstableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Press_Against_MC, Order.Object1));
                    pStrings.Add(s1);

                }
                if ((Order.Object1.IsPlantableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsPlantableP1)
                {
                    List<IFObject> lifo = GG.FindObject(o => o.IsPlantTarget);
                    // List<IFObject> lifo = GG.FindObject(Property.planttargetP3);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Plant_MC, Order.Object1, lifo[ix]) );
                                pStrings.Add(s1);
                            }
                        }
                    }
                }
                if (( (Order.Object1.IsShineableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsShineableP1) && Order.Object1.Location.Id == Hero.Id ) 
                {
                    List<IFObject> lifo = GG.FindObject(o => o.IsShineTargetP2);
                    // List<IFObject> lifo = GG.FindObject(Property.planttargetP3);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Shine_At_MC, Order.Object1, lifo[ix]));
                                pStrings.Add(s1);
                            }
                        }
                    }
                }
                if ((Order.Object1.IsGreaseableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsGreaseableP1)
                {
                    List<IFObject> lifo = GG.FindObject(o => o.IsGreaseTarget);
                    // List<IFObject> lifo = GG.FindObject(Property.planttargetP3);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Grease_At_MC, Order.Object1, lifo[ix]));
                                pStrings.Add(s1);
                            }
                        }
                    }
                }
                if ((Order.Object1.IsStuffableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsStuffableP1)
                {
                    List<IFObject> lifo = GG.FindObject(o => o.IsStuffTarget);
                    // List<IFObject> lifo = GG.FindObject(Property.planttargetP3);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Stuff_MC, Order.Object1, lifo[ix]));
                                pStrings.Add(s1);
                            }
                        }
                    }
                }
                if ((Order.Object1.IsPushableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsPushableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Push_MC, Order.Object1));
                    pStrings.Add(s1);

                    /*
                    List<IFObject> lifo = GG.FindObject(Property.pushtoolP3);
                    */

                    List<IFObject> lifo = GG.FindObject(o => o.IsPushTarget);
                    // lifo = GG.FindObject(Property.pushtargetP3);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s2 = BaseIFGame.ReplaceContractions(Helper.Insert(Push_To_MC, Order.Object1, lifo[ix]));
                                pStrings.Add(s2);
                            }
                        }
                    }
                }
                if ((Order.Object1.IsPushwithableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsPushwithableP1)
                {
                    /*
                    List<IFObject> lifo = GG.FindObject(Property.pushtoolP3);
                    */
                    List<IFObject> lifo = GG.FindObject(o => o.IsPushTool);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s2 = BaseIFGame.ReplaceContractions(Helper.Insert(Push_With_MC, Order.Object1, lifo[ix]));
                                pStrings.Add(s2);
                            }
                        }
                    }
                }
                if ((Order.Object1.IsPushAsideableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsPushAsideableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Push_Aside_MC, Order.Object1));
                    pStrings.Add(s1);

                    /*
                    List<IFObject> lifo = GG.FindObject(Property.pushtoolP3);
                    */
                    List<IFObject> lifo = GG.FindObject(o => o.IsPushTool);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s2 = BaseIFGame.ReplaceContractions(Helper.Insert(Push_With_Aside_MC, Order.Object1, lifo[ix]));
                                pStrings.Add(s2);
                            }
                        }
                    }

                }
                if ((Order.Object1.IsTouchableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsTouchableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Touch_MC, Order.Object1));
                    pStrings.Add(s1);

                    List<IFObject> lifo = GG.FindObject(o => o.IsTouchTool);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s2 = BaseIFGame.ReplaceContractions(Helper.Insert(Touch_With_MC, Order.Object1, lifo[ix]));
                                pStrings.Add(s2);
                            }
                        }
                    }
                }
                if ((Order.Object1.IsSleepableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsSleepableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Sleep_In_MC, Order.Object1));
                    pStrings.Add(s1);
                }
                if ((Order.Object1.IsFireableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsFireableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Fire_MC, Order.Object1));
                    pStrings.Add(s1);
                }
                if ((Order.Object1.IsJumpinableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsJumpinableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Jump_In_MC, Order.Object1));
                    pStrings.Add(s1);
                }

                if ((Order.Object1.IsStartableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsStartableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Start_MC, Order.Object1));
                    pStrings.Add(s1);
                }
                if ((Order.Object1.IsFollowableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsFollowableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Follow_MC, Order.Object1));
                    pStrings.Add(s1);
                }

                // Property.fireable, Property.startable, Property.shootable)

                if ((Order.Object1.IsUntieableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsUntieableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Untie_MC, Order.Object1));
                    pStrings.Add(s1);
                }
                if ((Order.Object1.IsPluckableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsPluckableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Pluck_MC, Order.Object1));
                    pStrings.Add(s1);
                }
                if ((Order.Object1.IsPullableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsPullableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Pull_MC, Order.Object1));
                    pStrings.Add(s1);
                }

                if ((Order.Object1.IsPullwithableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsPullwithableP1)
                {
                    List<IFObject> lifo = GG.FindObject(o => o.IsPullTool);
                    // List<IFObject> lifo = GG.FindObject(Property.cuttoolP3);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s2 = BaseIFGame.ReplaceContractions(Helper.Insert(Pull_With_MC, Order.Object1, lifo[ix]));
                                pStrings.Add(s2);
                            }
                        }
                    }
                }
                if ((Order.Object1.IsPulloffableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsPulloffableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Pull_Off_MC, Order.Object1));
                    pStrings.Add(s1);

                    /*
                    List<IFObject> lifo = GG.FindObject(o => o.IsPullTool);
                    // List<IFObject> lifo = GG.FindObject(Property.cuttoolP3);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s2 = Helper.Insert(Pull_With_MC, Order.Object1, lifo[ix]);
                                pStrings.Add(s2);
                            }
                        }
                    }
                    */
                }
                if ((Order.Object1.IsPulloutableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsPulloutableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Pull_Out_MC, Order.Object1));
                    pStrings.Add(s1);

                    /*
                    List<IFObject> lifo = GG.FindObject(o => o.IsPullTool);
                    // List<IFObject> lifo = GG.FindObject(Property.cuttoolP3);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s2 = Helper.Insert(Pull_Out_With_MC, Order.Object1, lifo[ix]);
                                pStrings.Add(s2);
                            }
                        }
                    }
                    */
                }
                if ((Order.Object1.IsLiftableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsLiftableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Pull_MC, Order.Object1));
                    pStrings.Add(s1);

                    List<IFObject> lifo = GG.FindObject(o => o.IsLiftTool);
                    // List<IFObject> lifo = GG.FindObject(Property.cuttoolP3);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s2 = BaseIFGame.ReplaceContractions(Helper.Insert(Lift_With_MC, Order.Object1, lifo[ix]));
                                pStrings.Add(s2);
                            }
                        }
                    }
                }
                if ((Order.Object1.IsRakeableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsRakeableP1)
                {
                    List<IFObject> lifo = GG.FindObject(o => o.IsRakeTool);
                    // List<IFObject> lifo = GG.FindObject(Property.cuttoolP3);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s2 = BaseIFGame.ReplaceContractions(Helper.Insert(Rake_With_MC, Order.Object1, lifo[ix]));
                                pStrings.Add(s2);
                            }
                        }
                    }
                }
                if ((Order.Object1.IsTipableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsTipableP1)
                {
                    List<IFObject> lifo = GG.FindObject(o => o.IsTipTarget);
                    // List<IFObject> lifo = GG.FindObject(Property.cuttoolP3);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s2 = BaseIFGame.ReplaceContractions(Helper.Insert(Tip_At_MC, Order.Object1, lifo[ix]));
                                pStrings.Add(s2);
                            }
                        }
                    }
                }
                if ((Order.Object1.IsPourableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsPourableP1)
                {
                    List<IFObject> lifo = GG.FindObject(o => o.IsPourTarget);
                    // List<IFObject> lifo = GG.FindObject(Property.cuttoolP3);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s2 = BaseIFGame.ReplaceContractions(Helper.Insert(Pour_At_MC, Order.Object1, lifo[ix]));
                                pStrings.Add(s2);
                            }
                        }
                    }
                    lifo = GG.FindObject(o => o.IsPourInTarget);
                    // List<IFObject> lifo = GG.FindObject(Property.cuttoolP3);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s2 = BaseIFGame.ReplaceContractions(Helper.Insert(Pour_In_MC, Order.Object1, lifo[ix]));
                                pStrings.Add(s2);
                            }
                        }
                    }
                }
                if ((Order.Object1.IsPouraroundableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsPouraroundableP1)
                {
                    List<IFObject> lifo = GG.FindObject(o => o.IsPourTarget);
                    // List<IFObject> lifo = GG.FindObject(Property.cuttoolP3);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s2 = BaseIFGame.ReplaceContractions(Helper.Insert(Pour_Around_MC, Order.Object1, lifo[ix]));
                                pStrings.Add(s2);
                            }
                        }
                    }
                }
                if ((Order.Object1.IsWrapableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsWrapableP1)
                {
                    List<IFObject> lifo = GG.FindObject(o => o.IsWrapTarget);
                    // List<IFObject> lifo = GG.FindObject(Property.cuttoolP3);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {   
                                string s2 = BaseIFGame.ReplaceContractions(Helper.Insert(Wrap_around_MC, Order.Object1, lifo[ix]));
                                pStrings.Add(s2);
                            }
                        }
                    }
                }
                if ((Order.Object1.IsSpreadableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsSpreadableP1)
                {
                    List<IFObject> lifo = GG.FindObject(o => o.IsSpreadTarget);
                    // List<IFObject> lifo = GG.FindObject(Property.cuttoolP3);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s2 = BaseIFGame.ReplaceContractions(Helper.Insert(Spread_At_MC, Order.Object1, lifo[ix]));
                                pStrings.Add(s2);
                            }
                        }
                    }
                }
                if ((Order.Object1.IsSpreadaroundableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsSpreadaroundableP1)
                {
                    List<IFObject> lifo = GG.FindObject(o => o.IsSpreadTarget);
                    // List<IFObject> lifo = GG.FindObject(Property.cuttoolP3);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s2 = BaseIFGame.ReplaceContractions(Helper.Insert(Spread_Around_MC, Order.Object1, lifo[ix]));
                                pStrings.Add(s2);
                            }   
                        }
                    }
                }
                if ((Order.Object1.IsLoadableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsLoadableP1)
                {
                    List<IFObject> lifo = GG.FindObject(o => o.IsLoadTool);
                    // List<IFObject> lifo = GG.FindObject(Property.cuttoolP3);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s2 = BaseIFGame.ReplaceContractions(Helper.Insert(Load_With_MC, Order.Object1, lifo[ix]));
                                pStrings.Add(s2);
                            }
                        }
                    }
                }
                if ((Order.Object1.IsLockableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsLockableP1)
                {
                    if (Order.Object1.IsLocked == true)
                    {
                        List<IFObject> lifo = GG.FindObject(o => o.IsKey);
                        // List<IFObject> lifo = GG.FindObject(Property.keyP3);
                        if (lifo.Count > 0)
                        {
                            for (int ix = 0; ix < lifo.Count; ix++)
                            {
                                if (lifo[ix].Id != Order.Object1.Id)
                                {
                                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Unlock_MC, Order.Object1, lifo[ix]));
                                    pStrings.Add(s1);
                                }
                            }
                        }
                    }
                    else
                    {
                        List<IFObject> lifo = GG.FindObject(o => o.IsKey);
                        // List<IFObject> lifo = GG.FindObject(Property.keyP3);
                        if (lifo.Count > 0)
                        {
                            for (int ix = 0; ix < lifo.Count; ix++)
                            {
                                if (lifo[ix].Id != Order.Object1.Id)
                                {
                                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Lock_MC, Order.Object1, lifo[ix]));
                                    pStrings.Add(s1);
                                }
                            }
                        }

                    }
                }
                if ((Order.Object1.IsDressableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsDressableP1)
                {
                    if (Order.Object1.IsDressed == false)
                    {
                        string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Dress_MC, Order.Object1));
                        pStrings.Add(s1);

                    }
                    else
                    {
                        string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Undress_MC, Order.Object1));
                        pStrings.Add(s1);

                    }

                }
                if ((Order.Object1.IsSitableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsSitableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Sit_MC, Order.Object1));
                    pStrings.Add(s1);

                }
                if ((Order.Object1.IsSitinableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsSitinableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Sit_In_MC, Order.Object1));
                    pStrings.Add(s1);

                }
                if ((Order.Object1.IsTurnableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsTurnableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Turn_MC, Order.Object1));
                    pStrings.Add(s1);

                }
                if ((Order.Object1.IsEatableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsEatableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Eat_MC, Order.Object1));
                    pStrings.Add(s1);

                }
                if ((Order.Object1.IsDrinkableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsDrinkableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Drink_MC, Order.Object1));
                    pStrings.Add(s1);

                }
                if ((Order.Object1.IsDrinkfromableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsDrinkfromableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Drink_From_MC, Order.Object1));
                    pStrings.Add(s1);

                }
                if ((Order.Object1.IsGotoableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsGotoableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(GoTo_MC, Order.Object1));
                    pStrings.Add(s1);

                }
                if ((Order.Object1.IsGothroughableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsGothroughableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(GoThrough_MC, Order.Object1));
                    pStrings.Add(s1);

                }
                if ((Order.Object1.IsClimbableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsClimbableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Climb_MC, Order.Object1));
                    pStrings.Add(s1);

                }
                if ((Order.Object1.IsClimbupableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsClimbupableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(ClimbUp_MC, Order.Object1));
                    pStrings.Add(s1);

                }
                if ((Order.Object1.IsClimbuptoableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsClimbuptoableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(ClimbUpTo_MC, Order.Object1));
                    pStrings.Add(s1);

                }
                if ((Order.Object1.IsClimbdownableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsClimbdownableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(ClimbDown_MC, Order.Object1));
                    pStrings.Add(s1);

                }
                if ((Order.Object1.IsClimbdownfromableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsClimbdownfromableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(ClimbDownFrom_MC, Order.Object1));
                    pStrings.Add(s1);

                }
                if ((Order.Object1.IsClimboutableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsClimboutableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Climb_Out_MC, Order.Object1));
                    pStrings.Add(s1);

                }
                if ((Order.Object1.IsLeaveableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsLeaveableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Leave_MC, Order.Object1));
                    pStrings.Add(s1);

                }
                if ((Order.Object1.IsEnterableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsEnterableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Enter_MC, Order.Object1));
                    pStrings.Add(s1);

                }

                if ((Order.Object1.IsReadableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsReadableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Read_MC, Order.Object1));
                    pStrings.Add(s1);

                    List<IFObject> lifo = GG.FindObject(o => o.IsReadTool);

                    // List<IFObject> lifo = GG.FindObject(Property.readtoolP3);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s2 = BaseIFGame.ReplaceContractions(Helper.Insert(Read_With_MC, Order.Object1, lifo[ix]));
                                pStrings.Add(s2);
                            }
                        }
                    }

                }
                if ((Order.Object1.IsClimbonableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsClimbonableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Climbon_MC, Order.Object1));
                    pStrings.Add(s1);
                }
                if ((Order.Object1.IsClimbinableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsClimbinableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Climbin_MC, Order.Object1));
                    pStrings.Add(s1);
                }
                if ((Order.Object1.IsClimbthroughableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsClimbthroughableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Climbthrough_MC, Order.Object1));
                    pStrings.Add(s1);
                }
                if ((Order.Object1.IsTalkableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsTalkableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Talk_MC, Order.Object1));
                    pStrings.Add(s1);
                }
                if ((Order.Object1.IsCuttableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsCuttableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Cut_MC, Order.Object1));
                    pStrings.Add(s1);

                }
                if ((Order.Object1.IsCutwithableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsCutwithableP1)
                {
                    List<IFObject> lifo = GG.FindObject(o => o.IsCutTool);
                    // List<IFObject> lifo = GG.FindObject(Property.cuttoolP3);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s2 = BaseIFGame.ReplaceContractions(Helper.Insert(Cut_With_MC, Order.Object1, lifo[ix]));
                                pStrings.Add(s2);
                            }
                        }
                    }
                }
                if ((Order.Object1.IsCutToolP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsCutToolP1)
                {
                    List<IFObject> lifo = GG.FindObject(o => o.IsCutwithable);
                    // List<IFObject> lifo = GG.FindObject(Property.cuttoolP3);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s2 = Helper.Insert(Cut_With_MC, lifo[ix], Order.Object1);
                                pStrings.Add(s2);
                            }
                        }
                    }
                }
                if ((Order.Object1.IsMoveableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsMoveableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Move_MC, Order.Object1));
                    pStrings.Add(s1);

                    List<IFObject> lifo = GG.FindObject(o => o.IsMoveTool);

                    // List<IFObject> lifo = GG.FindObject(Property.attachtargetP3);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s2 = BaseIFGame.ReplaceContractions(Helper.Insert(Move_With_MC, Order.Object1, lifo[ix]));
                                pStrings.Add(s2);
                            }
                        }
                    }
                }
                if ((Order.Object1.IsAttachableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsAttachableP1)
                {
                    List<IFObject> lifo = GG.FindObject(o => o.IsAttachTarget);

                    // List<IFObject> lifo = GG.FindObject(Property.attachtargetP3);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s2 = BaseIFGame.ReplaceContractions(Helper.Insert(Attach_To_MC, Order.Object1, lifo[ix]));
                                pStrings.Add(s2);
                            }
                        }
                    }

                    List<IFObject> lifo2 = GG.FindObject(O => O.IsAttachTool);
                    // List<IFObject> lifo2 = GG.FindObject(Property.attachtoolP3);
                    if (lifo2.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            for (int ix2 = 0; ix2 < lifo2.Count; ix2++)
                            {
                                if (lifo[ix].Id != Order.Object1.Id)
                                {
                                    string s2 = BaseIFGame.ReplaceContractions(Helper.Insert(Attach_To_With_MC, Order.Object1, lifo[ix], lifo2[ix]));
                                    pStrings.Add(s2);
                                }
                            }

                        }

                    }
                }
                if ((Order.Object1.IsKnockableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsKnockableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Knock_MC, Order.Object1));
                    pStrings.Add(s1);
                }
                if ((Order.Object1.IsKnockatableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsKnockatableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Knock_At_MC, Order.Object1));
                    pStrings.Add(s1);
                }
                if ((Order.Object1.IsPaddleableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsPaddleableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Paddle_With_MC, Order.Object1));
                    pStrings.Add(s1);
                }
                if ((Order.Object1.IsBreakableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsBreakableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Break_MC, Order.Object1));
                    pStrings.Add(s1);

                    List<IFObject> lifo = GG.FindObject(o => o.IsBreakTool);
                    // List<IFObject> lifo = GG.FindObject(Property.lighterP3);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s2 = BaseIFGame.ReplaceContractions(Helper.Insert(Break_With_MC, Order.Object1, lifo[ix]));
                                pStrings.Add(s2);
                            }
                        }
                    }
                }
                if ((Order.Object1.IsBreakopenableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsBreakopenableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Break_Open_MC, Order.Object1));
                    pStrings.Add(s1);

                    List<IFObject> lifo = GG.FindObject(o => o.IsBreakTool);
                    // List<IFObject> lifo = GG.FindObject(Property.lighterP3);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s2 = BaseIFGame.ReplaceContractions(Helper.Insert(Break_Open_With_MC, Order.Object1, lifo[ix]));
                                pStrings.Add(s2);
                            }
                        }
                    }
                }
                if ((Order.Object1.IsLightableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsLightableP1)
                {
                    List<IFObject> lifo = GG.FindObject(o => o.IsLighter);
                    // List<IFObject> lifo = GG.FindObject(Property.lighterP3);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s2 = BaseIFGame.ReplaceContractions(Helper.Insert(Light_MC, Order.Object1, lifo[ix]));
                                pStrings.Add(s2);
                            }
                        }
                    }
                }
                if (Order.Object1.IsPlaceableP2 || Order.Object1.IsPlace2ableP2 )
                {
                    List<IFObject> lifo = GG.FindObject(o => o.IsPlaceOnTarget);
                    // List<IFObject> lifo = GG.FindObject(Property.lighterP3);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s2 = BaseIFGame.ReplaceContractions(Helper.Insert(Place_On_MC, Order.Object1, lifo[ix]));
                                if( Order.Object1.IsPlace2able == true )
                                {
                                    s2 = Helper.Insert(Place2_On_MC, Order.Object1, lifo[ix]);
                                }
                                pStrings.Add(s2);
                            }
                        }
                    }
                }
                if ((Order.Object1.IsSoundEmitterP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsSoundEmitterP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Listen_To_MC, Order.Object1));
                    pStrings.Add(s1);
                }
                if ((Order.Object1.IsSearchableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsSearchableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Search_MC, Order.Object1));
                    pStrings.Add(s1);

                    List<IFObject> lifo = GG.FindObject(o => o.IsSearchTool);

                    // List<IFObject> lifo = GG.FindObject(Property.searchtoolP3);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s2 = BaseIFGame.ReplaceContractions(Helper.Insert(Search_With_MC, Order.Object1, lifo[ix]));
                                pStrings.Add(s2);
                            }
                        }
                    }
                }
                if (((Order.Object1.IsThrowableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsThrowableP1) && Order.Object1.Location.Id == Hero.Id)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Throw_MC, Order.Object1));
                    pStrings.Add(s1);

                    List<IFObject> lifo = GG.FindObject(o => o.IsThrowTargetP2);
                    // List<IFObject> lifo = GG.FindObject(Property.throwtargetP3);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s2 = BaseIFGame.ReplaceContractions(Helper.Insert(Throw_To_MC, Order.Object1, lifo[ix]));
                                pStrings.Add(s2);
                            }
                        }
                    }
                }
                if ((Order.Object1.IsDigableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsDigableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Dig_MC, Order.Object1));
                    pStrings.Add(s1);

                    List<IFObject> lifo = GG.FindObject(o => o.IsDigTool);

                    // List<IFObject> lifo = GG.FindObject(Property.digtoolP3);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s2 = BaseIFGame.ReplaceContractions(Helper.Insert(Dig_With_MC, Order.Object1, lifo[ix]));
                                pStrings.Add(s2);
                            }
                        }
                    }
                }
                if ((Order.Object1.IsBarkableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsBarkableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Bark_At_MC, Order.Object1));
                    pStrings.Add(s1);
                }
                if ((Order.Object1.IsBeatableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsBeatableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Beat_MC, Order.Object1));
                    pStrings.Add(s1);

                    List<IFObject> lifo = GG.FindObject(o => o.IsBeatTool);

                    // List<IFObject> lifo = GG.FindObject(Property.beatToolP3);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s2 = BaseIFGame.ReplaceContractions(Helper.Insert(Beat_With_MC, Order.Object1, lifo[ix]));
                                pStrings.Add(s2);
                            }
                        }
                    }
                }
                if ((Order.Object1.IsCountableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsCountableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Count_MC, Order.Object1));
                    pStrings.Add(s1);
                }
                if ((Order.Object1.IsBrushableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsBrushableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Brush_MC, Order.Object1));
                    pStrings.Add(s1);

                    List<IFObject> lifo = GG.FindObject(o => o.IsBrushTool);

                    // List<IFObject> lifo = GG.FindObject(Property.brushtoolP3);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s2 = BaseIFGame.ReplaceContractions(Helper.Insert(Brush_With_MC, Order.Object1, lifo[ix]));
                                pStrings.Add(s2);
                            }
                        }
                    }
                }
                if ((Order.Object1.IsChopableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsChopableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Chop_MC, Order.Object1));
                    pStrings.Add(s1);

                    List<IFObject> lifo = GG.FindObject(o => o.IsChopTool);

                    // List<IFObject> lifo = GG.FindObject(Property.choptoolP3);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s2 = BaseIFGame.ReplaceContractions(Helper.Insert(Chop_With_MC, Order.Object1, lifo[ix]));
                                pStrings.Add(s2);
                            }
                        }
                    }
                }
                if ((Order.Object1.IsCleanableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsCleanableP1)
                {
                    // Es gibt noch kein Reinigen ohne Reinigungsmittel
                    /*
                    string s1 = Helper.Insert(Clean_MC, Order.Object1);
                    pStrings.Add(s1);
                    */

                    List<IFObject> lifo = GG.FindObject(o => o.IsCleanToolP2);

                    // List<IFObject> lifo = GG.FindObject(Property.cleantoolP3);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s2 = BaseIFGame.ReplaceContractions(Helper.Insert(Clean_With_MC, Order.Object1, lifo[ix]));
                                pStrings.Add(s2);
                            }
                        }
                    }
                }
                if ((Order.Object1.IsCompareableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsCompareableP1)
                {
                    List<IFObject> lifo = GG.FindObject(o => o.IsCompareTarget);
                    // List<IFObject> lifo = GG.FindObject(Property.cleantoolP3);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s2 = BaseIFGame.ReplaceContractions(Helper.Insert(Compare_With_MC, Order.Object1, lifo[ix]));
                                pStrings.Add(s2);
                            }
                        }
                    }
                }
                if ((Order.Object1.IsFillableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsFillableP1)
                {
                    List<IFObject> lifo = GG.FindObject(o => o.IsFillItem);
                    // List<IFObject> lifo = GG.FindObject(Property.cleantoolP3);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s2 = BaseIFGame.ReplaceContractions(Helper.Insert(Fill_With_MC, Order.Object1, lifo[ix]));
                                pStrings.Add(s2);
                            }
                        }
                    }
                }
                /*
                if ((Order.Object1.IsFillableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsFillableP1)
                {
                    List<IFObject> lifo = GG.FindObject(o => o.IsFillItemP2);
                    // List<IFObject> lifo = GG.FindObject(Property.cleantoolP3);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s2 = Helper.Insert(Fill_With_MC, Order.Object1, lifo[ix]);
                                pStrings.Add(s2);
                            }
                        }
                    }
                }
                */
                if ((Order.Object1.IsShootableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsShootableP1)
                {
                    List<IFObject> lifo = GG.FindObject(o => o.IsShootTarget);
                    // List<IFObject> lifo = GG.FindObject(Property.cleantoolP3);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s2 = BaseIFGame.ReplaceContractions(Helper.Insert(Shoot_At_MC, Order.Object1, lifo[ix]));
                                pStrings.Add(s2);
                            }
                        }
                    }
                }
                if ((Order.Object1.IsTieableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsTieableP1)
                {
                    List<IFObject> lifo = GG.FindObject(o => o.IsTieTarget);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s2 = BaseIFGame.ReplaceContractions(Helper.Insert(Tie_With_MC, Order.Object1, lifo[ix]));
                                pStrings.Add(s2);
                            }
                        }
                    }
                }
                if ((Order.Object1.IsActivateableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsActivateableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Activate_MC, Order.Object1));
                    pStrings.Add(s1);
                }
                if ((Order.Object1.IsSwitchonableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsSwitchonableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Switch_On_MC, Order.Object1));
                    pStrings.Add(s1);
                }
                if ((Order.Object1.IsUsableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsUsableP1)
                {
                    string s1 = BaseIFGame.ReplaceContractions(Helper.Insert(Use_MC, Order.Object1));
                    pStrings.Add(s1);

                    List<IFObject> lifo = GG.FindObject(o => o.IsUseTarget);

                    // List<IFObject> lifo = GG.FindObject(Property.cleantoolP3);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s2 = BaseIFGame.ReplaceContractions(Helper.Insert(Use_With_MC, Order.Object1, lifo[ix]));
                                pStrings.Add(s2);
                            }
                        }
                    }
                }
                if (((Order.Object1.IsGiveableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsGiveableP1) && Order.Object1.Location.Id == Hero.Id)
                {
                    List<IFObject> lifo = GG.FindObject(o => o.IsTalkable);
                    // List<IFObject> lifo = GG.FindObject(Property.lighterP3);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s2 = BaseIFGame.ReplaceContractions(Helper.Insert(Give_To_MC, Order.Object1, lifo[ix]));
                                pStrings.Add(s2);
                            }
                        }
                    }
                }
                if ((Order.Object1.IsShowableP2 && GG.SimpleMCMode == IF.SimpleMCModes.off) || Order.Object1.IsShowableP1)
                {
                    List<IFObject> lifo = GG.FindObject(o => o.IsTalkable);
                    // List<IFObject> lifo = GG.FindObject(Property.lighterP3);
                    if (lifo.Count > 0)
                    {
                        for (int ix = 0; ix < lifo.Count; ix++)
                        {
                            if (lifo[ix].Id != Order.Object1.Id)
                            {
                                string s2 = BaseIFGame.ReplaceContractions(Helper.Insert(Show_To_MC, Order.Object1, lifo[ix]));
                                pStrings.Add(s2);
                            }
                        }
                    }
                }
                /*
    o	Compare
    o	CompareW

                */
                if (CG._ambiguousCallback != null)
                {
                    CG._ambiguousCallback(pStrings, Ask_Ambiguous_Action);
                }
            }
        }
        catch // ( Exception ex)
        {

        }
        return handled;

    }
    public bool DoItemMC(IFOrderSummary Order)
    {
        return DoItemMCIntern(Order, false);
    }
    public bool DoItemMCUnder(IFOrderSummary Order)
    {
        bool handled = true;
        DoItemMCIntern(Order, true);
        return handled;
    }
    public bool DoItemMCOut(IFOrderSummary Order)
    {
        bool handled = true;
        DoItemMCIntern(Order, true);
        return handled;
    }
    public bool DoItemMCOff(IFOrderSummary Order)
    {
        bool handled = true;
        DoItemMCIntern(Order, true);
        return handled;
    }
    public bool DoItemMCGround(IFOrderSummary Order)
    {
        bool handled = true;
        DoItemMCIntern(Order, true);
        return handled;
    }
    public bool DoItemMCFrom(IFOrderSummary Order)
    {
        bool handled = true;
        DoItemMCIntern(Order, true);
        return handled;
    }
    public bool DoItemMCBehind(IFOrderSummary Order)
    {
        bool handled = true;
        DoItemMCIntern(Order, true);
        return handled;
    }
    public bool DoItemMCInv(IFOrderSummary Order)
    {
        bool handled = true;
        DoItemMCIntern(Order, true);
        return handled;
    }

    public bool FindDropable(IFObject o)
    {
        if (o.Location != null && o.Location.Id == CurrentChar.Id)
            return true;
        else
            return false;
    }
    public bool DoDropMC(IFOrderSummary Order)
    {
        bool handled = true;

        List<IFObject> lifo = ObjectsFromComparison(FindDropable);
        List<IFParseSyntaxSingle>? lifpss = null;
        if (GlobalSpecs.CurrentGlobalSpecs.Language == Language.german)
            lifpss = ObjectListtoParseSyntax(PS_G_Drop, lifo, null);
        else if (GlobalSpecs.CurrentGlobalSpecs.Language == Language.english)
            lifpss = ObjectListtoParseSyntax(PS_E_Drop, lifo, null);
        else if (GlobalSpecs.CurrentGlobalSpecs.Language == Language.spanish)
        {
            lifpss = ObjectListtoParseSyntax(PS_S_Drop, lifo, null);
        }
        List<string> pStrings = GlobalSpecs.CurrentGame.Parser.ParseLinesToParseStrings(lifpss);
        if (CG._ambiguousCallback != null)
        {
            CG._ambiguousCallback(pStrings, null);
        }

        return handled;

    }

    // On --> Off
    public bool DoTakeOff(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsTakeable == true && Order.Object1.IsImmobile == false)
        {
            if (Order.Object1.Kind > 0 && Order.Object1.IsCountable == true)
            {
                IFObject? ifo = GlobalSpecs.CurrentGame!.FindObjectByKindLoc(Order.Object1.Kind, Order.Object1.Location.Id, LocRef.On);
                IFObject? ifo2 = GlobalSpecs.CurrentGame!.FindObjectByKindLoc(Order.Object1.Kind, Hero.Id, LocRef.In);

                if (Order.Object1.Count == 0)
                {
                    StoryOutput(Helper.Insert(Take_Off_Standard_Item_None, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1));

                }
                else if (Order.Object1.Count > ifo.Count)
                {
                    StoryOutput(Helper.Insert(Take_Off_Standard_Fail_Not_Enough, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, ifo, Order.Object2, VT_be));
                }
                else if (Order.Object1.Count == ifo.Count)
                {
                    if (ifo.Count == 1)
                        StoryOutput(Helper.Insert(Take_Off_Standard_Item_All1, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, Order.Object2));
                    else
                        StoryOutput(Helper.Insert(Take_Off_Standard_Item_All, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, Order.Object2));
                    GlobalSpecs.CurrentGame.IFObjectList.Remove(ifo.Id);
                    if (ifo2 != null)
                    {
                        ifo2.Count += Order.Object1.Count;
                    }
                    else
                    {
                        GlobalSpecs.CurrentGame.IFObjectList.Add(Order.Object1.Kind, Order.Object1);

                    }
                }
                else if (Order.Object1.Count < ifo.Count)
                {
                    StoryOutput(Helper.Insert(Take_Off_Standard_Item_Partly, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, ifo, Order.Object2));
                    ifo.Count -= Order.Object1.Count;
                    if (ifo2 != null)
                    {
                        ifo2.Count += Order.Object1.Count;
                    }
                    else
                    {
                        // Das hier ist hochgradig fishy: Dieses Objekt wird auf regulärem Wege nicht gefunden!
                        GlobalSpecs.CurrentGame.IFObjectList.Add(Order.Object1.Id, Order.Object1);
                        TransferObject(Order.Object1, LocRef.In, GlobalSpecs.CurrentGame!.CurrentChar);

                    }

                }

            }
            else
            {
                if (Order.Object1.Location.Id != Order.Object2.Id || Order.Object1.LocRef != LocRef.On)
                {
                    StoryOutput(Helper.Insert(Take_Off_Standard_Item_Fail, Order.Object1, Order.Object2));

                }
                else
                {
                    if (TransferObject(Order.Object1, LocRef.In, GlobalSpecs.CurrentGame!.CurrentChar) == true)
                    {
                        StoryOutput(Helper.Insert(Take_Off_Standard_Item, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, Order.Object2));

                    }
                }
            }
            handled = true;
        }
        else if (Order.Object1.Location.Id == CurrentChar.Id)
        {
            StoryOutput(Helper.Insert(Take_Standard_Item_Failed2, GlobalSpecs.CurrentGame!.CurrentChar!, Order.Object1));
            handled = true;
        }
        else
        {
            StoryOutput(Helper.Insert(Take_Standard_Item_Failed, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1));
            handled = true;

        }
        return handled;

    }

    // In --> Out
    public bool DoTakeOut(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsTakeable == true && Order.Object1.IsImmobile == false)
        {
            if (Order.Object1.Kind > 0 && Order.Object1.IsCountable == true)
            {
                IFObject? ifo = GlobalSpecs.CurrentGame!.FindObjectByKindLoc(Order.Object1.Kind, Order.Object1.Location.Id, LocRef.In);
                IFObject? ifo2 = GlobalSpecs.CurrentGame!.FindObjectByKindLoc(Order.Object1.Kind, Hero.Id, LocRef.In);

                if (Order.Object1.Count == 0)
                {
                    StoryOutput(Helper.Insert(Take_Out_Standard_Item_None, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1));

                }
                else if (Order.Object1.Count > ifo.Count)
                {
                    StoryOutput(Helper.Insert(Take_Out_Standard_Fail_Not_Enough, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, ifo, Order.Object2, VT_be));
                }
                else if (Order.Object1.Count == ifo.Count)
                {
                    if (ifo.Count == 1)
                        StoryOutput(Helper.Insert(Take_Out_Standard_Item_All1, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, Order.Object2));
                    else
                        StoryOutput(Helper.Insert(Take_Out_Standard_Item_All, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, Order.Object2));

                    GlobalSpecs.CurrentGame.IFObjectList.Remove(ifo.Id);
                    if (ifo2 != null)
                    {
                        ifo2.Count += Order.Object1.Count;
                    }
                    else
                    {
                        GlobalSpecs.CurrentGame.IFObjectList.Add(Order.Object1.Kind, Order.Object1);

                    }
                }
                else if (Order.Object1.Count < ifo.Count)
                {
                    StoryOutput(Helper.Insert(Take_Out_Standard_Item_Partly, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, ifo, Order.Object2));
                    ifo.Count -= Order.Object1.Count;
                    if (ifo2 != null)
                    {
                        ifo2.Count += Order.Object1.Count;
                    }
                    else
                    {
                        // Das hier ist hochgradig fishy: Dieses Objekt wird auf regulärem Wege nicht gefunden!
                        GlobalSpecs.CurrentGame.IFObjectList.Add(Order.Object1.Id, Order.Object1);
                        TransferObject(Order.Object1, LocRef.In, GlobalSpecs.CurrentGame!.CurrentChar);

                    }

                }

            }
            else
            {
                if (Order.Object1.Location.Id != Order.Object2.Id || Order.Object1.LocRef != LocRef.On)
                {
                    StoryOutput(Helper.Insert(Take_Out_Standard_Item_Fail, Order.Object1, Order.Object2));

                }
                else
                {
                    if (TransferObject(Order.Object1, LocRef.In, GlobalSpecs.CurrentGame!.CurrentChar) == true)
                    {
                        StoryOutput(Helper.Insert(Take_Out_Standard_Item, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, Order.Object2));
                    }
                }
            }
            handled = true;
        }
        else if (Order.Object1.Location.Id == CurrentChar.Id)
        {
            StoryOutput(Helper.Insert(Take_Standard_Item_Failed2, GlobalSpecs.CurrentGame!.CurrentChar!, Order.Object1));
            handled = true;
        }
        else
        {
            StoryOutput(Helper.Insert(Take_Standard_Item_Failed, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1));
            handled = true;

        }
        return handled;

    }

    // At --> From
    public bool DoTakeFrom(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsTakeable == true && Order.Object1.IsImmobile == false)
        {
            if (Order.Object1.Kind > 0 && Order.Object1.IsCountable == true)
            {
                IFObject? ifo = GlobalSpecs.CurrentGame!.FindObjectByKindLoc(Order.Object1.Kind, Order.Object1.Location.Id, LocRef.At);
                IFObject? ifo2 = GlobalSpecs.CurrentGame!.FindObjectByKindLoc(Order.Object1.Kind, Hero.Id, LocRef.In);

                if (Order.Object1.Count == 0)
                {
                    StoryOutput(Helper.Insert(Take_From_Standard_Item_None, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1));

                }
                else if (Order.Object1.Count > ifo.Count)
                {
                    StoryOutput(Helper.Insert(Take_From_Standard_Fail_Not_Enough, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, ifo, Order.Object2, VT_be));
                }
                else if (Order.Object1.Count == ifo.Count)
                {
                    if (ifo.Count == 1)
                        StoryOutput(Helper.Insert(Take_From_Standard_Item_All1, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, Order.Object2));
                    else
                        StoryOutput(Helper.Insert(Take_From_Standard_Item_All, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, Order.Object2));

                    GlobalSpecs.CurrentGame.IFObjectList.Remove(ifo.Id);
                    if (ifo2 != null)
                    {
                        ifo2.Count += Order.Object1.Count;
                    }
                    else
                    {
                        GlobalSpecs.CurrentGame.IFObjectList.Add(Order.Object1.Kind, Order.Object1);

                    }
                }
                else if (Order.Object1.Count < ifo.Count)
                {
                    StoryOutput(Helper.Insert(Take_From_Standard_Item_Partly, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, ifo, Order.Object2));
                    ifo.Count -= Order.Object1.Count;
                    if (ifo2 != null)
                    {
                        ifo2.Count += Order.Object1.Count;
                    }
                    else
                    {
                        // Das hier ist hochgradig fishy: Dieses Objekt wird auf regulärem Wege nicht gefunden!
                        GlobalSpecs.CurrentGame.IFObjectList.Add(Order.Object1.Id, Order.Object1);
                        TransferObject(Order.Object1, LocRef.In, GlobalSpecs.CurrentGame!.CurrentChar);

                    }

                }

            }
            else
            {
                if (Order.Object1.Location.Id != Order.Object2.Id || Order.Object1.LocRef != LocRef.On)
                {
                    StoryOutput(Helper.Insert(Take_From_Standard_Item_Fail, Order.Object1, Order.Object2));

                }
                else
                {
                    if (TransferObject(Order.Object1, LocRef.In, GlobalSpecs.CurrentGame!.CurrentChar) == true)
                    {
                        StoryOutput(Helper.Insert(Take_From_Standard_Item, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, Order.Object2));
                    }
                }
            }
            handled = true;
        }
        else if (Order.Object1.Location.Id == CurrentChar.Id)
        {
            StoryOutput(Helper.Insert(Take_Standard_Item_Failed2, GlobalSpecs.CurrentGame!.CurrentChar!, Order.Object1));
            handled = true;
        }
        else
        {
            StoryOutput(Helper.Insert(Take_Standard_Item_Failed, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1));
            handled = true;

        }
        return handled;

    }

    // Under --> Under
    public bool DoTakeUnder(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsTakeable == true && Order.Object1.IsImmobile == false)
        {
            if (Order.Object1.Kind > 0 && Order.Object1.IsCountable == true)
            {
                IFObject? ifo = GlobalSpecs.CurrentGame!.FindObjectByKindLoc(Order.Object1.Kind, Order.Object1.Location.Id, LocRef.Under);
                IFObject? ifo2 = GlobalSpecs.CurrentGame!.FindObjectByKindLoc(Order.Object1.Kind, Hero.Id, LocRef.In);

                if (Order.Object1.Count == 0)
                {
                    StoryOutput(Helper.Insert(Take_Under_Standard_Item_None, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1));

                }
                else if (Order.Object1.Count > ifo.Count)
                {
                    StoryOutput(Helper.Insert(Take_Under_Standard_Fail_Not_Enough, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, ifo, Order.Object2, VT_be));
                }
                else if (Order.Object1.Count == ifo.Count)
                {
                    if (ifo.Count == 1)
                        StoryOutput(Helper.Insert(Take_Under_Standard_Item_All1, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, Order.Object2));
                    else
                        StoryOutput(Helper.Insert(Take_Under_Standard_Item_All, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, Order.Object2));

                    GlobalSpecs.CurrentGame.IFObjectList.Remove(ifo.Id);
                    if (ifo2 != null)
                    {
                        ifo2.Count += Order.Object1.Count;
                    }
                    else
                    {
                        GlobalSpecs.CurrentGame.IFObjectList.Add(Order.Object1.Kind, Order.Object1);

                    }
                }
                else if (Order.Object1.Count < ifo.Count)
                {
                    StoryOutput(Helper.Insert(Take_Under_Standard_Item_Partly, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, ifo, Order.Object2));
                    ifo.Count -= Order.Object1.Count;
                    if (ifo2 != null)
                    {
                        ifo2.Count += Order.Object1.Count;
                    }
                    else
                    {
                        // Das hier ist hochgradig fishy: Dieses Objekt wird auf regulärem Wege nicht gefunden!
                        GlobalSpecs.CurrentGame.IFObjectList.Add(Order.Object1.Id, Order.Object1);
                        TransferObject(Order.Object1, LocRef.In, GlobalSpecs.CurrentGame!.CurrentChar);

                    }

                }
            }
            else
            {
                if (Order.Object1.Location.Id != Order.Object2.Id || Order.Object1.LocRef != LocRef.On)
                {
                    StoryOutput(Helper.Insert(Take_Under_Standard_Item_Fail, Order.Object1, Order.Object2));

                }
                else
                {
                    if (TransferObject(Order.Object1, LocRef.In, GlobalSpecs.CurrentGame!.CurrentChar) == true)
                    {

                        StoryOutput(Helper.Insert(Take_Under_Standard_Item, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, Order.Object2));
                    }
                }
            }
            handled = true;
        }
        else if (Order.Object1.Location.Id == CurrentChar.Id)
        {
            StoryOutput(Helper.Insert(Take_Standard_Item_Failed2, GlobalSpecs.CurrentGame!.CurrentChar!, Order.Object1));
            handled = true;
        }
        else
        {
            StoryOutput(Helper.Insert(Take_Standard_Item_Failed, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1));
            handled = true;

        }
        return handled;

    }
    // Behind --> Behind
    public bool DoTakeBehind(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsTakeable == true && Order.Object1.IsImmobile == false)
        {
            if (Order.Object1.Kind > 0 && Order.Object1.IsCountable == true)
            {
                IFObject? ifo = GlobalSpecs.CurrentGame!.FindObjectByKindLoc(Order.Object1.Kind, Order.Object1.Location.Id, LocRef.Behind);
                IFObject? ifo2 = GlobalSpecs.CurrentGame!.FindObjectByKindLoc(Order.Object1.Kind, Hero.Id, LocRef.In);

                if (Order.Object1.Count == 0)
                {
                    StoryOutput(Helper.Insert(Take_Behind_Standard_Item_None, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1));

                }
                else if (Order.Object1.Count > ifo.Count)
                {
                    StoryOutput(Helper.Insert(Take_Behind_Standard_Fail_Not_Enough, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, ifo, Order.Object2, VT_be));
                }
                else if (Order.Object1.Count == ifo.Count)
                {
                    if (ifo.Count == 1)
                        StoryOutput(Helper.Insert(Take_Behind_Standard_Item_All1, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, Order.Object2));
                    else
                        StoryOutput(Helper.Insert(Take_Behind_Standard_Item_All, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, Order.Object2));

                    GlobalSpecs.CurrentGame.IFObjectList.Remove(ifo.Id);
                    if (ifo2 != null)
                    {
                        ifo2.Count += Order.Object1.Count;
                    }
                    else
                    {
                        GlobalSpecs.CurrentGame.IFObjectList.Add(Order.Object1.Kind, Order.Object1);

                    }
                }
                else if (Order.Object1.Count < ifo.Count)
                {
                    StoryOutput(Helper.Insert(Take_Behind_Standard_Item_Partly, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, ifo, Order.Object2));
                    ifo.Count -= Order.Object1.Count;
                    if (ifo2 != null)
                    {
                        ifo2.Count += Order.Object1.Count;
                    }
                    else
                    {
                        // Das hier ist hochgradig fishy: Dieses Objekt wird auf regulärem Wege nicht gefunden!
                        GlobalSpecs.CurrentGame.IFObjectList.Add(Order.Object1.Id, Order.Object1);
                        TransferObject(Order.Object1, LocRef.In, GlobalSpecs.CurrentGame!.CurrentChar);

                    }

                }

            }
            else
            {
                if (Order.Object1.Location.Id != Order.Object2.Id || Order.Object1.LocRef != LocRef.On)
                {
                    StoryOutput(Helper.Insert(Take_Behind_Standard_Item_Fail, Order.Object1, Order.Object2));

                }
                else
                {
                    if (TransferObject(Order.Object1, LocRef.In, GlobalSpecs.CurrentGame!.CurrentChar) == true)
                    {
                        StoryOutput(Helper.Insert(Take_Behind_Standard_Item, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, Order.Object2));

                    }
                }
            }
            handled = true;
        }
        else if (Order.Object1.Location.Id == CurrentChar.Id)
        {
            StoryOutput(Helper.Insert(Take_Standard_Item_Failed2, GlobalSpecs.CurrentGame!.CurrentChar!, Order.Object1));
            handled = true;
        }
        else
        {
            StoryOutput(Helper.Insert(Take_Standard_Item_Failed, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1));
            handled = true;

        }
        return handled;

    }
    public bool DoTake(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsTakeable == true && Order.Object1.IsImmobile == false)
        {
            if (Order.Object1.Kind > 0 && Order.Object1.IsCountable == true)
            {
                IFObject? ifo = GlobalSpecs.CurrentGame!.FindObjectByKindLoc(Order.Object1.Kind, Order.Object1.Location.Id, LocRef.None);
                IFObject? ifo2 = GlobalSpecs.CurrentGame!.FindObjectByKindLoc(Order.Object1.Kind, Hero.Id, LocRef.In);

                if (Order.Object1.Count == 0)
                {
                    StoryOutput(Helper.Insert(Take_Standard_Item_None, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1));

                }
                else if (Order.Object1.Count > ifo.Count)
                {
                    StoryOutput(Helper.Insert(Take_Standard_Fail_Not_Enough, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, ifo, VT_be));
                }
                else if (Order.Object1.Count == ifo.Count)
                {
                    if (ifo.Count == 1)
                        StoryOutput(Helper.Insert(Take_Standard_Item_All1, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1));
                    else
                        StoryOutput(Helper.Insert(Take_Standard_Item_All, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1));
                    GlobalSpecs.CurrentGame.IFObjectList.Remove(ifo.Id);

                    if (ifo2 != null)
                    {
                        ifo2.Count += Order.Object1.Count;
                    }
                    else
                    {
                        GlobalSpecs.CurrentGame.IFObjectList.Add(Order.Object1.Kind, Order.Object1);
                        TransferObject(Order.Object1, LocRef.In, GlobalSpecs.CurrentGame!.CurrentChar);

                    }
                }
                else if (Order.Object1.Count < ifo.Count)
                {
                    StoryOutput(Helper.Insert(Take_Standard_Item_Partly, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, ifo));
                    ifo.Count -= Order.Object1.Count;
                    if (ifo2 != null)
                    {
                        ifo2.Count += Order.Object1.Count;
                    }
                    else
                    {
                        // Das hier ist hochgradig fishy: Dieses Objekt wird auf regulärem Wege nicht gefunden!
                        GlobalSpecs.CurrentGame.IFObjectList.Add(Order.Object1.Id, Order.Object1);
                        TransferObject(Order.Object1, LocRef.In, GlobalSpecs.CurrentGame!.CurrentChar);

                    }

                }

            }
            else
            {
                if (TransferObject(Order.Object1, LocRef.In, GlobalSpecs.CurrentGame!.CurrentChar) == true)
                {
                    StoryOutput(Helper.Insert(Take_Standard_Item, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1));

                }

            }
            handled = true;
        }
        else if (Order.Object1.Location.Id == CurrentChar.Id)
        {
            StoryOutput(Helper.Insert(Take_Standard_Item_Failed2, GlobalSpecs.CurrentGame!.CurrentChar!, Order.Object1));
            handled = true;
        }
        else
        {
            StoryOutput(Helper.Insert(Take_Standard_Item_Failed, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1));
            handled = true;

        }
        return handled;
    }
    public bool DoPutIn(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object2.IsContainer == false)
        {
            StoryOutput(Helper.Insert(Put_In_Standard_Item_Failed, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object2));
            handled = true;

        }
        else
        {
            if (Order.Object1.Location.Id != Hero.Id)
            {
                CallParser(O_Take, Order.Object1);
                handled = true;
            }
            if (Order.Object1.IsDressed == true)
            {
                StoryOutput(Helper.Insert(Drop_Standard_Fail_Dressed, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1));

            }
            else if (Order.Object1.Location.Id == Hero.Id)
            {


                bool DoOpenClose = false;

                if (Order.Object2.IsCloseable == true && Order.Object2.IsClosed == true)
                {
                    DoOpenClose = true;
                }

                if (DoOpenClose)
                {
                    IFOrderSummary Order2 = new(O_Open!.OrderCallback);
                    Order2.Id = O_Open.Id;
                    Order2.Object1 = Order.Object2;
                    CallParser(Order2);
                }
                if (Order.Object2.IsCloseable == false || Order.Object2.IsClosed == false)
                {
                    if (Order.Object1.Kind > 0 && Order.Object1.IsCountable == true)
                    {
                        IFObject? ifo = GlobalSpecs.CurrentGame!.FindObjectByKindLoc(Order.Object1.Kind, Order.Object1.Location.Id, LocRef.None);
                        IFObject? ifo2 = GlobalSpecs.CurrentGame!.FindObjectByKindLoc(Order.Object1.Kind, Order.Object2.Id, LocRef.In);

                        if (Order.Object1.Count == 0)
                        {
                            StoryOutput(Helper.Insert(Putin_Standard_Item_None, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1));

                        }
                        else if (Order.Object1.Count > ifo.Count)
                        {
                            StoryOutput(Helper.Insert(Putin_Standard_Fail_Not_Enough, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, ifo, Order.Object2, VT_be));
                        }
                        else if (Order.Object1.Count == ifo.Count)
                        {
                            if (ifo.Count == 1)
                                StoryOutput(Helper.Insert(Putin_Standard_Item_All1, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, Order.Object2));
                            else
                                StoryOutput(Helper.Insert(Putin_Standard_Item_All, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, Order.Object2));

                            GlobalSpecs.CurrentGame.IFObjectList.Remove(ifo.Id);
                            if (ifo2 != null && ifo2.LocRef == LocRef.In)
                            {
                                ifo2.Count += Order.Object1.Count;
                            }
                            else
                            {
                                GlobalSpecs.CurrentGame.IFObjectList.Add(Order.Object1.Kind, Order.Object1);
                                TransferObject(Order.Object1, LocRef.In, Order.Object2);

                            }
                        }
                        else if (Order.Object1.Count < ifo.Count)
                        {
                            StoryOutput(Helper.Insert(Putin_Standard_Item_Partly, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, ifo, Order.Object2));
                            ifo.Count -= Order.Object1.Count;
                            if (ifo2 != null && ifo2.LocRef == LocRef.In)
                            {
                                ifo2.Count += Order.Object1.Count;
                            }
                            else
                            {
                                GlobalSpecs.CurrentGame.IFObjectList.Add(Order.Object1.Id, Order.Object1);
                                TransferObject(Order.Object1, LocRef.In, Order.Object2);

                            }

                        }
                        handled = true;

                    }
                    else
                    {
                        if (TransferObject(Order.Object1, LocRef.In, Order.Object2) == true)
                            StoryOutput(Helper.Insert(Put_In_Standard_Item, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, Order.Object2));
                        handled = true;
                    }
                }

                if (DoOpenClose && Order.Object2.IsClosed == false)
                {
                    IFOrderSummary Order2 = new(O_Close!.OrderCallback);
                    Order2.Id = O_Close.Id;
                    Order2.Object1 = Order.Object2;
                    CallParser(Order2);

                }
            }
        }
        if (!handled)
        {
            StoryOutput(Helper.Insert(Put_In_Standard_Item_Failed2, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, Order.Object2));
            handled = true;

        }

        return handled;
    }
    public bool DoPutOn(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object2.IsContentOn == false)
        {
            StoryOutput(Helper.Insert(Put_On_Standard_Item_Failed, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object2));
            handled = true;

        }
        else
        {

            if (Order.Object1.Location.Id != Hero.Id)
            {
                CallParser(O_Take, Order.Object1);
                handled = true;
            }
            if (Order.Object1.IsDressed == true)
            {
                StoryOutput(Helper.Insert(Drop_Standard_Fail_Dressed, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1));

            }
            else if (Order.Object1.Location.Id == Hero.Id)
            {

                if (Order.Object1.Kind > 0 && Order.Object1.IsCountable == true)
                {
                    IFObject? ifo = GlobalSpecs.CurrentGame!.FindObjectByKindLoc(Order.Object1.Kind, Order.Object1.Location.Id, LocRef.None);
                    IFObject? ifo2 = GlobalSpecs.CurrentGame!.FindObjectByKindLoc(Order.Object1.Kind, Order.Object2.Id, LocRef.On);

                    if (Order.Object1.Count == 0)
                    {
                        StoryOutput(Helper.Insert(Puton_Standard_Item_None, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1));

                    }
                    else if (Order.Object1.Count > ifo.Count)
                    {
                        StoryOutput(Helper.Insert(Puton_Standard_Fail_Not_Enough, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, ifo, Order.Object2, VT_be));
                    }
                    else if (Order.Object1.Count == ifo.Count)
                    {
                        if (ifo.Count == 1)
                            StoryOutput(Helper.Insert(Puton_Standard_Item_All1, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, Order.Object2));
                        else
                            StoryOutput(Helper.Insert(Puton_Standard_Item_All, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, Order.Object2));


                        GlobalSpecs.CurrentGame.IFObjectList.Remove(ifo.Id);
                        if (ifo2 != null && ifo2.LocRef == LocRef.On)
                        {
                            ifo2.Count += Order.Object1.Count;
                        }
                        else
                        {
                            GlobalSpecs.CurrentGame.IFObjectList.Add(Order.Object1.Kind, Order.Object1);
                            TransferObject(Order.Object1, LocRef.On, Order.Object2);

                        }
                    }
                    else if (Order.Object1.Count < ifo.Count)
                    {
                        StoryOutput(Helper.Insert(Puton_Standard_Item_Partly, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, ifo, Order.Object2));
                        ifo.Count -= Order.Object1.Count;
                        if (ifo2 != null && ifo2.LocRef == LocRef.On)
                        {
                            ifo2.Count += Order.Object1.Count;
                        }
                        else
                        {
                            GlobalSpecs.CurrentGame.IFObjectList.Add(Order.Object1.Id, Order.Object1);
                            TransferObject(Order.Object1, LocRef.On, Order.Object2);

                        }

                    }
                    handled = true;

                }
                else
                {
                    if (TransferObject(Order.Object1, LocRef.On, Order.Object2) == true)
                        StoryOutput(Helper.Insert(Put_On_Standard_Item, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, Order.Object2));
                    handled = true;
                }
            }
        }
        if (!handled)
        {
            StoryOutput(Helper.Insert(Put_On_Standard_Item_Failed2, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, Order.Object2));
            handled = true;

        }

        return handled;
    }
    public bool DoPutAt(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object2.IsContentAt == false)
        {
            StoryOutput(Helper.Insert(Put_At_Standard_Item_Failed, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object2));
            handled = true;

        }
        else
        {
            if (Order.Object1.Location.Id != Hero.Id)
            {
                CallParser(O_Take, Order.Object1);
                handled = true;
            }
            if (Order.Object1.IsDressed == true)
            {
                StoryOutput(Helper.Insert(Drop_Standard_Fail_Dressed, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1));

            }
            else if (Order.Object1.Location.Id == Hero.Id)
            {
                if (Order.Object1.Kind > 0 && Order.Object1.IsCountable == true)
                {
                    IFObject? ifo = GlobalSpecs.CurrentGame!.FindObjectByKindLoc(Order.Object1.Kind, Order.Object1.Location.Id, LocRef.None);
                    IFObject? ifo2 = GlobalSpecs.CurrentGame!.FindObjectByKindLoc(Order.Object1.Kind, Order.Object2.Id, LocRef.At);

                    if (Order.Object1.Count == 0)
                    {
                        StoryOutput(Helper.Insert(Putat_Standard_Item_None, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1));

                    }
                    else if (Order.Object1.Count > ifo.Count)
                    {
                        StoryOutput(Helper.Insert(Putat_Standard_Fail_Not_Enough, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, ifo, Order.Object2, VT_be));
                    }
                    else if (Order.Object1.Count == ifo.Count)
                    {
                        if (ifo.Count == 1)
                            StoryOutput(Helper.Insert(Putat_Standard_Item_All1, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, Order.Object2));
                        else
                            StoryOutput(Helper.Insert(Putat_Standard_Item_All, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, Order.Object2));


                        GlobalSpecs.CurrentGame.IFObjectList.Remove(ifo.Id);
                        if (ifo2 != null && ifo2.LocRef == LocRef.At)
                        {
                            ifo2.Count += Order.Object1.Count;
                        }
                        else
                        {
                            GlobalSpecs.CurrentGame.IFObjectList.Add(Order.Object1.Kind, Order.Object1);
                            TransferObject(Order.Object1, LocRef.At, Order.Object2);

                        }
                    }
                    else if (Order.Object1.Count < ifo.Count)
                    {
                        StoryOutput(Helper.Insert(Putat_Standard_Item_Partly, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, ifo, Order.Object2));
                        ifo.Count -= Order.Object1.Count;
                        if (ifo2 != null && ifo2.LocRef == LocRef.At)
                        {
                            ifo2.Count += Order.Object1.Count;
                        }
                        else
                        {
                            GlobalSpecs.CurrentGame.IFObjectList.Add(Order.Object1.Id, Order.Object1);
                            TransferObject(Order.Object1, LocRef.At, Order.Object2);

                        }

                    }
                    handled = true;

                }
                else
                {
                    if (TransferObject(Order.Object1, LocRef.At, Order.Object2) == true)
                        StoryOutput(Helper.Insert(Put_At_Standard_Item, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, Order.Object2));
                    handled = true;
                }
            }
        }
        if (!handled)
        {
            StoryOutput(Helper.Insert(Put_At_Standard_Item_Failed2, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, Order.Object2));
            handled = true;

        }

        return handled;
    }
    public bool DoPutBehind(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object2.IsContentBehind == false)
        {
            StoryOutput(Helper.Insert(Put_Behind_Standard_Item_Failed, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object2));
            handled = true;

        }
        else
        {
            if (Order.Object1.Location.Id != Hero.Id)
            {
                CallParser(O_Take, Order.Object1);
                handled = true;
            }
            if (Order.Object1.IsDressed == true)
            {
                StoryOutput(Helper.Insert(Drop_Standard_Fail_Dressed, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1));

            }
            else if (Order.Object1.Location.Id == Hero.Id)
            {
                if (Order.Object1.Kind > 0 && Order.Object1.IsCountable == true)
                {
                    IFObject? ifo = GlobalSpecs.CurrentGame!.FindObjectByKindLoc(Order.Object1.Kind, Order.Object1.Location.Id, LocRef.None);
                    IFObject? ifo2 = GlobalSpecs.CurrentGame!.FindObjectByKindLoc(Order.Object1.Kind, Order.Object2.Id, LocRef.Behind);

                    if (Order.Object1.Count == 0)
                    {
                        StoryOutput(Helper.Insert(Putbehind_Standard_Item_None, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1));

                    }
                    else if (Order.Object1.Count > ifo.Count)
                    {
                        StoryOutput(Helper.Insert(Putbehind_Standard_Fail_Not_Enough, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, ifo, Order.Object2, VT_be));
                    }
                    else if (Order.Object1.Count == ifo.Count)
                    {
                        if (ifo.Count == 1)
                            StoryOutput(Helper.Insert(Putbehind_Standard_Item_All1, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, Order.Object2));
                        else
                            StoryOutput(Helper.Insert(Putbehind_Standard_Item_All, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, Order.Object2));

                        GlobalSpecs.CurrentGame.IFObjectList.Remove(ifo.Id);
                        if (ifo2 != null && ifo2.LocRef == LocRef.Behind)
                        {
                            ifo2.Count += Order.Object1.Count;
                        }
                        else
                        {
                            GlobalSpecs.CurrentGame.IFObjectList.Add(Order.Object1.Kind, Order.Object1);
                            TransferObject(Order.Object1, LocRef.Behind, Order.Object2);

                        }
                    }
                    else if (Order.Object1.Count < ifo.Count)
                    {
                        StoryOutput(Helper.Insert(Putbehind_Standard_Item_Partly, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, ifo, Order.Object2));
                        ifo.Count -= Order.Object1.Count;
                        if (ifo2 != null && ifo2.LocRef == LocRef.Behind)
                        {
                            ifo2.Count += Order.Object1.Count;
                        }
                        else
                        {
                            GlobalSpecs.CurrentGame.IFObjectList.Add(Order.Object1.Id, Order.Object1);
                            TransferObject(Order.Object1, LocRef.Behind, Order.Object2);

                        }

                    }
                    handled = true;

                }
                else
                {
                    if (TransferObject(Order.Object1, LocRef.Behind, Order.Object2) == true)
                        StoryOutput(Helper.Insert(Put_Behind_Standard_Item, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, Order.Object2));
                    handled = true;
                }
            }
        }
        if (!handled)
        {
            StoryOutput(Helper.Insert(Put_Behind_Standard_Item_Failed2, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, Order.Object2));
            handled = true;

        }

        return handled;
    }
    public bool DoPutUnder(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object2.IsContentUnder == false)
        {
            StoryOutput(Helper.Insert(Put_Under_Standard_Item_Failed, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object2));
            handled = true;

        }
        else
        {
            if (Order.Object1.Location.Id != Hero.Id)
            {
                CallParser(O_Take, Order.Object1);
                handled = true;
            }
            if (Order.Object1.IsDressed == true)
            {
                StoryOutput(Helper.Insert(Drop_Standard_Fail_Dressed, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1));

            }
            else if (Order.Object1.Location.Id == Hero.Id)
            {
                if (Order.Object1.Kind > 0 && Order.Object1.IsCountable == true)
                {
                    IFObject? ifo = GlobalSpecs.CurrentGame!.FindObjectByKindLoc(Order.Object1.Kind, Order.Object1.Location.Id, LocRef.None);
                    IFObject? ifo2 = GlobalSpecs.CurrentGame!.FindObjectByKindLoc(Order.Object1.Kind, Order.Object2.Id, LocRef.Under);

                    if (Order.Object1.Count == 0)
                    {
                        StoryOutput(Helper.Insert(Putunder_Standard_Item_None, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1));

                    }
                    else if (Order.Object1.Count > ifo.Count)
                    {
                        StoryOutput(Helper.Insert(Putunder_Standard_Fail_Not_Enough, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, ifo, Order.Object2, VT_be));
                    }
                    else if (Order.Object1.Count == ifo.Count)
                    {
                        if (ifo.Count == 1)
                            StoryOutput(Helper.Insert(Putunder_Standard_Item_All1, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, Order.Object2));
                        else
                            StoryOutput(Helper.Insert(Putunder_Standard_Item_All, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, Order.Object2));


                        GlobalSpecs.CurrentGame.IFObjectList.Remove(ifo.Id);
                        if (ifo2 != null && ifo2.LocRef == LocRef.Under)
                        {
                            ifo2.Count += Order.Object1.Count;
                        }
                        else
                        {
                            GlobalSpecs.CurrentGame.IFObjectList.Add(Order.Object1.Kind, Order.Object1);
                            TransferObject(Order.Object1, LocRef.Under, Order.Object2);

                        }
                    }
                    else if (Order.Object1.Count < ifo.Count)
                    {
                        StoryOutput(Helper.Insert(Putunder_Standard_Item_Partly, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, ifo, Order.Object2));
                        ifo.Count -= Order.Object1.Count;
                        if (ifo2 != null && ifo2.LocRef == LocRef.Under)
                        {
                            ifo2.Count += Order.Object1.Count;
                        }
                        else
                        {
                            GlobalSpecs.CurrentGame.IFObjectList.Add(Order.Object1.Id, Order.Object1);
                            TransferObject(Order.Object1, LocRef.Under, Order.Object2);

                        }

                    }
                    handled = true;

                }
                else
                {
                    if (TransferObject(Order.Object1, LocRef.Under, Order.Object2))
                        StoryOutput(Helper.Insert(Put_Under_Standard_Item, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, Order.Object2));
                    handled = true;
                }
            }
        }
        if (!handled)
        {
            StoryOutput(Helper.Insert(Put_Under_Standard_Item_Failed2, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, Order.Object2));
            handled = true;

        }

        return handled;
    }



    public bool DoDrop(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsDropable == true && Order.Object1.IsImmobile == false)
        {
            if( Order.Object1.IsDressed == true )
            {
                StoryOutput(Helper.Insert(Drop_Standard_Fail_Dressed, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1 ));

            }
            else if (Order.Object1.Kind > 0 && Order.Object1.IsCountable == true)
            {
                IFObject? ifo = GlobalSpecs.CurrentGame!.FindObjectByKindLoc(Order.Object1.Kind, Hero.Id, LocRef.In);
                IFObject? ifo2 = GlobalSpecs.CurrentGame!.FindObjectByKindLoc(Order.Object1.Kind, Hero.Location.Id, LocRef.In);

                if (Order.Object1.Count == 0)
                {
                    StoryOutput(Helper.Insert(Drop_Standard_Item_None, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1));

                }
                else if (Order.Object1.Count > ifo.Count)
                {
                    StoryOutput(Helper.Insert(Drop_Standard_Fail_Not_Enough, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, ifo, VT_be));
                }
                else if (Order.Object1.Count == ifo.Count)
                {
                    if (ifo.Count == 1)
                        StoryOutput(Helper.Insert(Drop_Standard_Item_All, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1));
                    else
                        StoryOutput(Helper.Insert(Drop_Standard_Item_All1, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1));


                    GlobalSpecs.CurrentGame.IFObjectList.Remove(ifo.Id);

                    if (ifo2 != null)
                    {
                        ifo2.Count += Order.Object1.Count;
                    }
                    else
                    {
                        GlobalSpecs.CurrentGame.IFObjectList.Add(Order.Object1.Kind, Order.Object1);
                        TransferObject(Order.Object1, LocRef.In, Hero.Location);

                    }
                }
                else if (Order.Object1.Count < ifo.Count)
                {
                    StoryOutput(Helper.Insert(Drop_Standard_Item_Partly, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1, ifo));
                    ifo.Count -= Order.Object1.Count;
                    if (ifo2 != null)
                    {
                        ifo2.Count += Order.Object1.Count;
                    }
                    else
                    {
                        // Das hier ist hochgradig fishy: Dieses Objekt wird auf regulärem Wege nicht gefunden!
                        GlobalSpecs.CurrentGame.IFObjectList.Add(Order.Object1.Id, Order.Object1);
                        TransferObject(Order.Object1, LocRef.In, Hero.Location);

                    }

                }
            }
            else
            {
                if (ObjectFromInv(Order.Object1) == true)
                {
                    StoryOutput(Helper.Insert(Drop_Standard_Item, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1));
                    TransferObject(Order.Object1, LocRef.In, GlobalSpecs.CurrentGame!.CurrentChar!.Location);
                }
            }
            handled = true;
        }
        else if (Order.Object1.Location.Id == CurrentChar.Location.Id)
        {
            StoryOutput(Helper.Insert(Drop_Standard_Item_Failed2, Order.Object1));
            handled = true;

        }
        else if (Order.Object1.Location.Id != CurrentChar.Id)
        {
            StoryOutput(Helper.Insert(Drop_Standard_Item_Failed3, Order.Object1));
            handled = true;

        }
        else
        {
            StoryOutput(Helper.Insert(Drop_Standard_Item_Failed, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1));
            handled = true;

        }
        return handled;
    }

    public bool DoExamineItemGround(IFOrderSummary Order)
    {
        return (DoExamine(Order));
    }
    public bool DoExamineItemInv(IFOrderSummary Order)
    {
        return (DoExamine(Order));
    }
    public bool DoExamineItemOn(IFOrderSummary Order)
    {
        return (DoExamine(Order));
    }
    public bool DoExamineItemIn(IFOrderSummary Order)
    {
        return (DoExamine(Order));
    }
    public bool DoExamineItemAt(IFOrderSummary Order)
    {
        return (DoExamine(Order));
    }
    public bool DoExamineItemUnder(IFOrderSummary Order)
    {
        return (DoExamine(Order));
    }
    public bool DoExamineItemBehind(IFOrderSummary Order)
    {
        return (DoExamine(Order));
    }
    public bool DoExamineUnder(IFOrderSummary Order)
    {
        bool handled = true;
        if (Order.Object1.ContentUnder == null)
        {
            StoryOutput(Helper.Insert(Examine_Under_Item_Fail, Hero, Order.Object1));
            
        }
        else
        { 
            ListItems(Order.Object1.Id, LocRef.Under, Helper.Insert(S_Under_Item_Inventory, Order.Object1, Hero), true, Helper.Insert(S_Under_Item_Inventory_Nothing, Order.Object1, Hero), Gcase.nom_indef);
        }
        return handled;
    }
    public bool DoExamineIn(IFOrderSummary Order)
    {
        bool handled = true;
        if (Order.Object1.ContentIn == null)
        {
            StoryOutput(Helper.Insert(Examine_In_Item_Fail, Hero, Order.Object1));

        }
        else if (Order.Object1.IsCloseable == true && Order.Object1.IsClosed )
        {
            StoryOutput(Helper.Insert(Examine_In_Item_Fail2, Hero, Order.Object1));

        }
        else
        {
            ListItems(Order.Object1.Id, LocRef.In, Helper.Insert(S_Item_Inventory, Order.Object1, Hero), true, Helper.Insert(S_Item_Inventory_Nothing, Hero, Order.Object1), Gcase.nom_indef);
        }
        return handled;
    }
    public bool DoExamineOn(IFOrderSummary Order)
    {
        bool handled = true;
        if (Order.Object1.ContentOn == null)
        {
            StoryOutput(Helper.Insert(Examine_On_Item_Fail, Hero, Order.Object1));

        }
        else
        {
            ListItems(Order.Object1.Id, LocRef.On, Helper.Insert(S_Item_On_Inventory, Order.Object1, VT_be, Hero), true, Helper.Insert(S_Item_On_Inventory_Nothing, Order.Object1, VT_be, Hero), Gcase.nom_indef);
        }
        return handled;
    }
    public bool DoExamineBehind(IFOrderSummary Order)
    {
        bool handled = true;
        if (Order.Object1.ContentBehind == null)
        {
            StoryOutput(Helper.Insert(Examine_Behind_Item_Fail, Hero, Order.Object1));

        }
        else
        {
            ListItems(Order.Object1.Id, LocRef.Behind, Helper.Insert(S_Item_Behind_Inventory, Order.Object1, Hero), true, Helper.Insert(S_Item_Behind_Inventory_Nothing, Order.Object1, Hero), Gcase.nom_indef);
        }
        return handled;
    }
    public bool DoExamineAt(IFOrderSummary Order)
    {
        bool handled = true;
        if (Order.Object1.ContentAt == null)
        {
            StoryOutput(Helper.Insert(Examine_At_Item_Fail, Hero, Order.Object1));

        }
        else
        {
            ListItems(Order.Object1.Id, LocRef.At, Helper.Insert(S_Item_At_Inventory, Order.Object1, Hero), true, Helper.Insert(S_Item_At_Inventory_Nothing, Order.Object1, Hero), Gcase.nom_indef);
        }
        return handled;
    }
    public bool DoExamineThrough(IFOrderSummary Order)
    {
        bool handled = true;
        if (Order.Object1.IsExamineThroughable == false )
        {
            StoryOutput(Helper.Insert(Examine_Through_Item_Fail, Hero, Order.Object1));

        }
        else
        {
            StoryOutput(Helper.Insert(Examine_Through_Item, Hero, Order.Object1));
        }
        return handled;
    }

    public bool DoCountGround(IFOrderSummary Order)
    {
        return (DoCount(Order));
    }
    public bool DoCountInv(IFOrderSummary Order)
    {
        return (DoCount(Order));
    }
    public bool DoCountOn(IFOrderSummary Order)
    {
        return (DoCount(Order));
    }
    public bool DoCountIn(IFOrderSummary Order)
    {
        return (DoCount(Order));
    }
    public bool DoCountAt(IFOrderSummary Order)
    {
        return (DoCount(Order));
    }
    public bool DoCountUnder(IFOrderSummary Order)
    {
        return (DoCount(Order));
    }
    public bool DoCountBehind(IFOrderSummary Order)
    {
        return (DoCount(Order));
    }

    public bool DoShowContent( IFOrderSummary Order )
    {
        if (Order.Object1!.IsCloseable == true)
        {
            if (Order.Object1.IsClosed == true)
            {
                if (Order.Object1.IsLockable && Order.Object1.IsLocked)
                    StoryOutput(Helper.Insert(Examine_Item_Closed_Locked, Order.Object1));
                else
                    StoryOutput(Helper.Insert(Examine_Item_Closed, Order.Object1));

            }
            else if (Order.Object1.IsClosed == false && Order.Object1.IsContainer == false)
            {
                StoryOutput(Helper.Insert(Examine_Item_Open, Order.Object1));

            }
            else
            {
                ListItems(Order.Object1.Id, LocRef.In, Helper.Insert(S_Item_Inventory, Order.Object1, Hero), false, Helper.Insert(S_Item_Inventory_Nothing, Hero, Order.Object1), Gcase.nom_indef);

            }
        }
        else if (Order.Object1.IsContainer == true)
        {
            ListItems(Order.Object1.Id, LocRef.In, Helper.Insert(S_Item_Inventory, Order.Object1, Hero), false, Helper.Insert(S_Item_Inventory_Nothing, Hero, Order.Object1), Gcase.nom_indef);

        }
        if (Order.Object1!.IsContentOn == true)
        {
            ListItems(Order.Object1.Id, LocRef.On, Helper.Insert(S_Item_On_Inventory, Order.Object1, VT_be, Hero), false, Helper.Insert(S_Item_Inventory_On_Nothing, Order.Object1, Hero), Gcase.nom_indef);

        }
        if (Order.Object1!.IsContentAt == true)
        {
            ListItems(Order.Object1.Id, LocRef.At, Helper.Insert(S_Item_At_Inventory, Order.Object1, Hero), false, Helper.Insert(S_Item_Inventory_At_Nothing, Order.Object1, Hero), Gcase.nom_indef);

        }
        if (Order.Object1!.IsContentBehind == true)
        {
            ListItems(Order.Object1.Id, LocRef.Behind, Helper.Insert(S_Item_Behind_Inventory, Order.Object1,Hero), false, Helper.Insert(S_Item_Inventory_Behind_Nothing, Order.Object1, Hero), Gcase.nom_indef);

        }
        if (Order.Object1!.IsContentUnder == true)
        {
            ListItems(Order.Object1.Id, LocRef.Under, Helper.Insert(S_Item_Under_Inventory, Order.Object1, Hero), false, Helper.Insert(S_Item_Inventory_Under_Nothing, Order.Object1, Hero), Gcase.nom_indef);

        }
        return true;
    }
    public bool DoExamine(IFOrderSummary Order)
    {
        try
        {
            if (Order.Object1 != null && Order.Object1.Description != null)
            {
                StoryOutput(Order.Object1.Description() );
            }
            DoShowContent(Order);
            if( Order.Object1.Note != null )
            {
                StoryOutput("<b>" + IFGame.Note_Info + Order.Object1.Note + "</b>");

            }
            return true;
        }
        catch (Exception ex)
        {
            GlobalSpecs.AddLog("DoExamine" + ex.Message, ProtMode.Crisp);
            return false;
        }
    }


    public override bool UpdateLocation()
    {
        HeadlineOutput(P_ME.Location.LocationProp.DescShort());
        if (P_ME.Location.PictureFile != null)
        {
            if (_setNextPicture != null)
                _setNextPicture(P_ME.Location.PictureFile);
        }

        return true;
    }

    public override bool ShowLocation()
    {
        return DoLocation(null);
    }
    public override bool DoLocation(IFOrderSummary? Order)
    {
        StoryOutput(P_ME.Location.LocationProp.DescLong!());
        HeadlineOutput(P_ME.Location.LocationProp.DescShort());

        if (GlobalSpecs.CurrentGlobalSpecs.LayoutDescription.PicPlaceMode == Model.ILayoutDescription.PicPlaceModes.RunningText && GlobalSpecs.CurrentGlobalSpecs.LayoutDescription.PicMode != Model.ILayoutDescription.PicModes.off)
        {
            if (GlobalSpecs.CurrentGame.CurrentChar.Location.PictureFile != null)
            {
                string size = "20%";
                if (GlobalSpecs.CurrentGlobalSpecs.LayoutDescription.PicMode == Model.ILayoutDescription.PicModes.medium)
                    size = "40%";
                if (GlobalSpecs.CurrentGlobalSpecs.LayoutDescription.PicMode == Model.ILayoutDescription.PicModes.big)
                    size = "60%";

                string s1 = GlobalSpecs.CurrentGame.CurrentChar.Location.PictureFile;

                // string s = string.Format( "<center><img src=\"localfolder:./{0}\" width=\"{1}\" align=\"middle\" /> </center>", this.Find( locationID ).LocPicture, size );
                string s = string.Format("<center><img src=\"{0}\" width=\"{1}\" align=\"middle\" /> </center>", "Pictures/" + s1, size);
                StoryOutput(s);

            }
        }
        ListItems(P_ME.Location.Id, LocRef.In, S_Loc, false, S_None);

        if (P_ME.Location.PictureFile != null)
        {
            if (_setNextPicture != null)
                _setNextPicture(P_ME.Location.PictureFile);
        }
        if (P_ME.Location.Note != null)
        {
            StoryOutput("<b>" + IFGame.Note_Info2 + P_ME.Location.Note + "</b>");
        }

        return true;
    }
    public bool DoOptions(IFOrderSummary Order)
    {
        _setNextMenu((int)NavMenus.settings);
        return true;
    }
    public bool DoInfo(IFOrderSummary Order)
    {
        StoryOutput(General_Info);

        string s1 = String.Format("IFF Version {0}.{1}.{2}, {3}/{4}/{5}", GlobalConstants.GlobalConstants.Version_IFF_V1, GlobalConstants.GlobalConstants.Version_IFF_V2, GlobalConstants.GlobalConstants.Version_IFF_V3, GlobalConstants.GlobalConstants.Version_IFF_Year, GlobalConstants.GlobalConstants.Version_IFF_Month, GlobalConstants.GlobalConstants.Version_IFF_Day);

        if( GlobalConstants.GlobalConstants.Version_Beta == true )
            s1 += " (BETA)";

        StoryOutput(s1 );

        s1 = String.Format("Game Version {0}.{1}.{2}, {3}/{4}/{5}", GlobalConstants.GlobalConstants.Version_Game_V1, GlobalConstants.GlobalConstants.Version_Game_V2, GlobalConstants.GlobalConstants.Version_Game_V3, GlobalConstants.GlobalConstants.Version_Game_Year, GlobalConstants.GlobalConstants.Version_Game_Month, GlobalConstants.GlobalConstants.Version_Game_Day);

        if (GlobalConstants.GlobalConstants.Version_Beta == true)
            s1 += " (BETA)";

        StoryOutput(s1);

        StoryOutput(GS.IsMobileDevice.ToString());
        string s2 = String.Format("{0}x{1} --- {2}x{3}", GS.ScreenWidth, GS.ScreenHeight, GS.ScreenTWidth, GS.ScreenTHeight );
        StoryOutput(s2);

        return true;
    }
    public bool DoScore(IFOrderSummary Order)
    {
        DoScoreGame(Order);
        return true;
    }
    public bool DoWait(IFOrderSummary Order)
    {
        try
        {
            StoryOutput(Helper.Insert(Wait_Done, GlobalSpecs.CurrentGame.CurrentCharI));
            return (true);
        }
        catch (Exception ex)
        {
            GlobalSpecs.AddLog("base_order.Wait: " + ex.Message, ProtMode.Crisp);
            return false;
        }

    }

    public bool DoInventory(IFOrderSummary Order)
    {
        ListItems(P_ME!.Id, LocRef.In, S_Inventory, true, S_None);
        return true;
    }
    public bool DoGo(IFOrderSummary Order)
    {
        return true;
    }
    public bool DoGerman(IFOrderSummary Order)
    {
        bool handled = true;
        if (GS.Language == Language.german)
        {
            StoryOutput(Switch_German_Failed);
        }
        else
        {
            GS.Language = Language.german;
            StoryOutput(Switch_German_Ok);
            UpdateLocation();
            if (_saveCFG != null)
                _saveCFG();
        }
        return handled;
    }
    public bool DoEnglish(IFOrderSummary Order)
    {
        bool handled = true;
        if (GS.Language == Language.english)
        {
            StoryOutput(Switch_English_Failed);
        }
        else
        {
#if IFGP
            GS.Language = Language.german;
#else
            GS.Language = Language.english;
#endif
            StoryOutput(Switch_English_Ok);
            if (_saveCFG != null )
                _saveCFG();
            UpdateLocation();
        }
        return handled;
    }
    public bool DoSpanish(IFOrderSummary Order)
    {
        bool handled = true;
        if (GS.Language == Language.spanish)
        {
            StoryOutput(Switch_Spanish_Failed);
        }
        else
        {
            GS.Language = Language.spanish;
            StoryOutput(Switch_Spanish_Ok);
            if (_saveCFG != null)
                _saveCFG();
            UpdateLocation();
        }
        return handled;
    }
    public bool DoOpen(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsCloseable == true && Order.Object1.IsClosed == true)
        {
            if (Order.Object1.IsLockable && Order.Object1.IsLocked)
            {
                StoryOutput(Helper.Insert(Open_Standard_Item_Failed3, Order.Object1));
            }
            else
            {

                if( Order.Object1.IsContainer == true )
                {
                    int found = 0;
                    foreach( IFObject ifo in GG.IFObjectList.Values)
                    {
                        if( ifo.Location != null && ifo.Location.Id == Order.Object1.Id && ifo.LocRef == LocRef.In)
                        {
                            found++;
                        }
                    }

                    if( found == 0)
                    {
                        StoryOutput(Helper.Insert(Open_Standard_Item_Empty, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1));

                    }
                    else
                    {
                        StoryOutput(Helper.Insert(Open_Standard_Item_List, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1));


                        ListItems(Order.Object1.Id, LocRef.In, null, false, null);
                    }
                }
                else
                {
                    StoryOutput(Helper.Insert(Open_Standard_Item, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1));

                }

                Order.Object1.IsClosed = false;
                if (Order.Object1.IsDoor)
                {
                    Order.Object1.DoorProp.CounterDoor.IsClosed = false;
                }
            }
            handled = true;
        }
        else if (Order.Object1.IsCloseable == true && Order.Object1.IsClosed == false)
        {
            StoryOutput(Helper.Insert(Open_Standard_Item_Failed2, Order.Object1));
            handled = true;
        }
        else
        {
            StoryOutput(Helper.Insert(Open_Standard_Item_Failed, Order.Object1));
            handled = true;

        }
        return handled;
    }
    public bool DoClose(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsCloseable == true && Order.Object1.IsClosed == false)
        {
            StoryOutput(Helper.Insert(Close_Standard_Item, GlobalSpecs.CurrentGame!.CurrentChar, Order.Object1));
            Order.Object1.IsClosed = true;
            if (Order.Object1.IsDoor)
            {
                Order.Object1.DoorProp.CounterDoor.IsClosed = true;
            }
            handled = true;
        }
        else if (Order.Object1.IsCloseable == true && Order.Object1.IsClosed == true)
        {
            StoryOutput(Helper.Insert(Close_Standard_Item_Failed2, Order.Object1));
            handled = true;
        }
        else
        {
            StoryOutput(Helper.Insert(Close_Standard_Item_Failed, Order.Object1));
            handled = true;

        }
        return handled;
    }

    public bool GoDir(IFOrderSummary? Order, Dir Dir)
    {
        bool handled = false;

        IFObject loc = Hero!.Location;

        if (loc.IsLocation)
        {
            if (DoPreGoCheck(Hero.Location.Id, Dir ) == false )
            {
            }
            else if (loc.LocationProp.LocDir[(int)Dir] > 0)
            {
                bool clear = true;
                if (loc.LocationProp.LocDirBlocker[(int)Dir] > 0)
                {
                    ID id = loc.LocationProp.LocDirBlocker[(int)Dir];
                    IFObject? ifo = GlobalSpecs.CurrentGame!.FindObject(id);

                    if (ifo.IsCloseable && ifo.IsClosed && ifo.IsDoorOpenerBlocked == false )
                    {
                        IFOrderSummary ifos = new();
                        ifos.Id = CG.O_Open.Id;
                        ifos.Object1 = ifo;
                        ifos.OrderCallback = DoOpen;

                        if (GlobalSpecs.CurrentGame!.Parser.DoParser(ifos) == false)
                        {
                            clear = false;
                        }
                    }
                    if (ifo.IsCloseable && ifo.IsClosed && ifo.IsDoorOpenerBlocked == false)  
                    {
                        clear = false;
                    }
                }
                if (clear == true)
                {


                    int x = (int)Dir;
                    int y = (ID)x;
                    ID destLoc = loc.LocationProp.LocDir[y];
                    IFObject? dest = GlobalSpecs.CurrentGame!.FindObject(destLoc);

                    if (DoGoCheck(Hero.Location.Id, destLoc, true) == true)
                    {

                        CG.TransferObject(Hero, LocRef.In, dest);
                        // Hero.SetLocation(LocRef.In, dest);

                        if (GG.Parser.Silence == false)
                        {
                            if (Dir == Dir.U)
                                StoryOutput(Helper.Insert(Go_Standard_Up, Hero, Dir));
                            else if (Dir == Dir.D)
                                StoryOutput(Helper.Insert(Go_Standard_Down, Hero, Dir));
                            else
                                StoryOutput(Helper.Insert(Go_Standard, Hero, Dir));

                            DoLocation(Order);
                        }
                        List<IFInputTable>? it = GG.IFInputList.IT;

                        // Gab es eine Ortsveränderung beim letzten Eintrag?
                        /*
                        if (GG.CurrentChar.Location.Id != GG.LatestLocId && GG.LatestLocId != (ID)0 && it.Count > 1)
                        {
                            int ix = it.Count - 1;
                            if (it[ix].StartLocID == (ID)0)
                            {
                                if (ix > 1 && it[ix - 1].StartLocID != (ID)0)
                                {
                                    it[ix].StartLocID = it[ix - 1].StartLocID;

                                }
                                else
                                {
                                    it[ix].StartLocID = GG.CurrentChar.Location.Id;
                                }
                                it[ix].EndLocID = GG.CurrentChar.Location.Id;
                            }
                        }
                        */
                    }
                }
                handled = true;
            }
            else
            {
                if(DoGoBlockedCheck(Hero.Location.Id, Dir) == false )
                {
                    StoryOutput(Helper.Insert(Go_No_Way, Hero, Dir));
                }
                handled = true;
            }
        }
        else
        {
            StoryOutput(Helper.Insert(Go_No_Way, Hero, Dir));
            handled = true;

        }
        return handled;
    }
    public bool DoNorth(IFOrderSummary? Order)
    {
        GoDir(Order, Dir.N);
        return true;
    }
    public bool DoSouth(IFOrderSummary? Order)
    {
        GoDir(Order, Dir.S);
        return true;
    }
    public bool DoNortheast(IFOrderSummary? Order)
    {
        GoDir(Order, Dir.NE);
        return true;
    }
    public bool DoEast(IFOrderSummary? Order)
    {
        GoDir(Order, Dir.E);
        return true;
    }
    public bool DoSoutheast(IFOrderSummary? Order)
    {
        GoDir(Order, Dir.SE);
        return true;
    }
    public bool DoSouthwest(IFOrderSummary? Order)
    {
        GoDir(Order, Dir.SW);
        return true;
    }
    public bool DoWest(IFOrderSummary? Order)
    {
        GoDir(Order, Dir.W);
        return true;
    }
    public bool DoNorthwest(IFOrderSummary? Order)
    {
        GoDir(Order, Dir.NW);
        return true;
    }
    public bool DoUp(IFOrderSummary? Order)
    {
        GoDir(Order, Dir.U);
        return true;
    }
    public bool DoDown(IFOrderSummary? Order)
    {
        GoDir(Order, Dir.D);
        return true;
    }

    public bool DoTest(IFOrderSummary Order)
    {
        IFDialog ifd = TestDialog(P_ME, Test_Dialog);

        if (_dialogPlayer != null)
        {
            _dialogPlayer(ifd, true);
        }
        return true;
    }
    public bool DoPush(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsPushable == true)
        {
            StoryOutput(Helper.Insert(Push_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsPushable == false)
        {
            StoryOutput(Helper.Insert(Push_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoPushUp(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsPushable == true)
        {
            StoryOutput(Helper.Insert(Push_Up_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsPushable == false)
        {
            StoryOutput(Helper.Insert(Push_Up_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoMove(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsMoveable == true)
        {
            StoryOutput(Helper.Insert(Move_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsMoveable == false)
        {
            StoryOutput(Helper.Insert(Move_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoPushTo(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsPushable == true && Order.Object2.IsPushTarget)
        {
            StoryOutput(Helper.Insert(Push_To_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsPushable == false)
        {
            StoryOutput(Helper.Insert(Push_To_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsPushTarget == false)
        {
            StoryOutput(Helper.Insert(Push_To_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoPushWith(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsPushable == true && Order.Object2.IsPushTool)
        {
            StoryOutput(Helper.Insert(Push_With_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsPushable == false)
        {
            StoryOutput(Helper.Insert(Push_With_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsPushTool == false)
        {
            StoryOutput(Helper.Insert(Push_With_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoHitWith(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsHittable == true && Order.Object2.IsHitTool)
        {
            StoryOutput(Helper.Insert(Hit_With_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsHittable == false)
        {
            StoryOutput(Helper.Insert(Hit_With_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsHitTool == false)
        {
            StoryOutput(Helper.Insert(Hit_With_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoRead(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsReadable == true)
        {
            StoryOutput(Helper.Insert(Read_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsReadable == false)
        {
            StoryOutput(Helper.Insert(Read_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoSmell(IFOrderSummary Order)
    {
        bool handled = false;

        StoryOutput(Helper.Insert(Smell_Standard_Item, Hero, Order.Object1));
        handled = true;

        return handled;
    }
    public bool DoDrinkFrom(IFOrderSummary Order)
    {
        return DoDrink(Order);
    }
    public bool DoExits(IFOrderSummary Order)
    {
        bool handled = true;

        int ctExits = 0;
        int tmpExits = 0;
        string s;

        StoryOutput(I_Looked_Around);

        IFObject l = GlobalSpecs.CurrentGame.CurrentChar.Location;


        foreach (int x in l.LocationProp.LocDir!)
        {
            if (x != 0) ctExits++;
        }

        if (ctExits == 0)
            s = Helper.Insert( Exits_No_Exit, P_ME);
        else if (ctExits == 1)
            s = Helper.Insert( Exits_One_Exit, P_ME);
        else
            s = Helper.Insert( Exits_Exits_To, P_ME);

        for (int i = 1; i <= 10; i++)
        {
            if (l.LocationProp.LocDir[i] > 0)
            {
                switch (i)
                {
                    case 1: s += Exits_To_N; break;
                    case 2: s += Exits_To_NE; break;
                    case 3: s += Exits_To_E; break;
                    case 4: s += Exits_To_SE; break;
                    case 5: s += Exits_To_S; break;
                    case 6: s += Exits_To_SW; break;
                    case 7: s += Exits_To_W; break;
                    case 8: s += Exits_To_NW; break;
                    case 9: s += Exits_To_Up; break;
                    case 10: s += Exits_To_Down; break;

                }
                tmpExits++;
                if (tmpExits == ctExits - 1)
                {
                    s += Exits_And;
                }
                else if (tmpExits != ctExits)
                {
                    s += Exits_Comma;
                }
            }
        }
        s += Exits_Dot;
        StoryOutput(s);

        return handled;
    }
    public bool DoDrink(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsDrinkable == true || Order.Object1.IsDrinkfromable == true )
        {
            StoryOutput(Helper.Insert(Drink_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsDrinkable == false && Order.Object1.IsDrinkfromable == false )
        {
            StoryOutput(Helper.Insert(Drink_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoShootAt(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object2.IsShootTarget == true && Order.Object1.IsShootable== true)
        {
            StoryOutput(Helper.Insert(Shoot_At_Standard_Item_Ok, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsShootTarget == true)
        {
            StoryOutput(Helper.Insert(Shoot_At_Standard_Item, Hero, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsShootTarget == false)
        {
            StoryOutput(Helper.Insert(Shoot_At_Standard_Item_Failed, Hero, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoShootWith(IFOrderSummary Order)
    {
        bool handled = DoOrder(O_Shoot_At, Order.Object2, Order.Object1, null);

        return handled;
    }
    public bool DoClimb(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsClimbable == true)
        {
            StoryOutput(Helper.Insert(Climb_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsClimbable == false)
        {
            StoryOutput(Helper.Insert(Climb_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoClimbUp(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsClimbupable == true)
        {
            StoryOutput(Helper.Insert(Climb_Up_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsClimbupable == false)
        {
            StoryOutput(Helper.Insert(Climb_Up_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoClimbDown(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsClimbdownable == true)
        {
            StoryOutput(Helper.Insert(Climb_Down_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsClimbdownable == false)
        {
            StoryOutput(Helper.Insert(Climb_Down_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoClimbOn(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsClimbonable == true)
        {
            StoryOutput(Helper.Insert(Climb_On_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsClimbonable == false)
        {
            StoryOutput(Helper.Insert(Climb_On_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoClimbIn(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsClimbinable == true)
        {
            StoryOutput(Helper.Insert(Climb_In_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsClimbinable == false)
        {
            StoryOutput(Helper.Insert(Climb_In_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoClimbAt(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsClimbable == true)
        {
            StoryOutput(Helper.Insert(Climb_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsClimbable == false)
        {
            StoryOutput(Helper.Insert(Climb_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoClimbThrough(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsClimbthroughable == true)
        {
            StoryOutput(Helper.Insert(Climb_Through_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsClimbthroughable == false)
        {
            StoryOutput(Helper.Insert(Climb_Through_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }

    public bool DoReadWith(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsReadable == true && Order.Object2.IsReadTool)
        {
            StoryOutput(Helper.Insert(Read_With_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsReadable == false)
        {
            StoryOutput(Helper.Insert(Read_With_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsReadTool == false)
        {
            StoryOutput(Helper.Insert(Read_With_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoCut(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsCuttable == true)
        {
            StoryOutput(Helper.Insert(Cut_Standard_Item, Hero, Order.Object1, VT_should));
            handled = true;
        }
        else if (Order.Object1.IsCuttable == false)
        {
            StoryOutput(Helper.Insert(Cut_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }

    public bool DoCutWith(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsCuttable == true && Order.Object2.IsCutTool)
        {
            StoryOutput(Helper.Insert(Cut_With_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsCuttable == false)
        {
            StoryOutput(Helper.Insert(Cut_With_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsCutTool == false)
        {
            StoryOutput(Helper.Insert(Cut_With_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoGiveTo(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsDropable == true && Order.Object2.IsTalkable)
        {
            StoryOutput(Helper.Insert(Give_To_Standard_Ok, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsDropable == false)
        {
            StoryOutput(Helper.Insert(Give_To_Standard_Fail, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsTalkable == false)
        {
            StoryOutput(Helper.Insert(Give_To_Standard_Fail2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoGive(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsDropable == true )
        {
            StoryOutput(Helper.Insert(Give_Standard_Ok, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsDropable == false)
        {
            StoryOutput(Helper.Insert(Give_Standard_Fail, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoSpread(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsSpreadable== true)
        {
            StoryOutput(Helper.Insert(Spread_Standard_Ok, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsSpreadable == false)
        {
            StoryOutput(Helper.Insert(Spread_Standard_Fail, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoShow(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsDropable == true)
        {
            StoryOutput(Helper.Insert(Show_Standard_Ok, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsDropable == false)
        {
            StoryOutput(Helper.Insert(Show_Standard_Fail, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoShowTo(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsDropable == true && Order.Object2.IsTalkable)
        {
            StoryOutput(Helper.Insert(Show_To_Standard_Ok, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsDropable == false)
        {
            StoryOutput(Helper.Insert(Show_To_Standard_Fail, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsTalkable == false)
        {
            StoryOutput(Helper.Insert(Show_To_Standard_Fail2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoPull(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsPullable == true)
        {
            StoryOutput(Helper.Insert(Pull_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsPullable == false)
        {
            StoryOutput(Helper.Insert(Pull_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoPick(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsPickable== true)
        {
            StoryOutput(Helper.Insert(Pick_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsPickable == false)
        {
            StoryOutput(Helper.Insert(Pick_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoDisable(IFOrderSummary Order)
    {
        bool handled = false;

        {
            StoryOutput(Helper.Insert(Disable_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoUnwind(IFOrderSummary Order)
    {
        bool handled = false;

        {
            StoryOutput(Helper.Insert(Unwind_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoPullOff(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsPullable == true)
        {
            StoryOutput(Helper.Insert(Pull_Off_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsPullable == false)
        {
            StoryOutput(Helper.Insert(Pull_Off_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoRemove(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsRemoveable== true)
        {
            StoryOutput(Helper.Insert(Remove_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsRemoveable == false)
        {
            StoryOutput(Helper.Insert(Remove_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoKiss(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsKissable == true)
        {
            if( Order.Object1.IsTalkable)
                StoryOutput(Helper.Insert(Kiss_Standard_Item, Hero, Order.Object1));
            else
                StoryOutput(Helper.Insert(Kiss_Standard_Item2, Hero, Order.Object1));

            handled = true;
        }
        else if (Order.Object1.IsKissable == false)
        {
            if (Order.Object1.IsTalkable)
                StoryOutput(Helper.Insert(Kiss_Standard_Item_Failed, Hero, Order.Object1));
            else
                StoryOutput(Helper.Insert(Kiss_Standard_Item_Failed2, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoDress(IFOrderSummary Order)
    {
        bool handled = false;
        bool handledTake = true;

        if (Order.Object1.IsDressable == true)
        {
            if (Order.Object1.Location.Id != Hero.Id)
            {
                handledTake = DoOrder(O_Take, Order.Object1, null, null);
            }
            if (Order.Object1.Location.Id == Hero.Id )
            {
                if (Order.Object1.IsDressed == true)
                {
                    StoryOutput(Helper.Insert(Dress_Standard_Item_Failed3, Hero, Order.Object1));
                }
                else
                {
                    Order.Object1.IsDressed = true;
                    StoryOutput(Helper.Insert(Dress_Standard_Item, Hero, Order.Object1));
                }
            }
            else if( handledTake == false )
            {
                StoryOutput(Helper.Insert(Dress_Standard_Item_Failed2, Hero, Order.Object1));

            }
            handled = true;
        }
        else
        {
            StoryOutput(Helper.Insert(Dress_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public override bool DoUndress(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsDressed == true)
        {
            StoryOutput(Helper.Insert(Undress_Standard_Item, Hero, Order.Object1));
            Order.Object1.IsDressed = false;
            handled = true;
        }
        else
        {
            StoryOutput(Helper.Insert(Undress_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoTurnToNumber(IFOrderSummary Order)
    {
        bool handled = true;

        StoryOutput(Helper.Insert(Turn_Number_Fail, Order.Object1));

        return handled;
    }
    public bool DoEat(IFOrderSummary Order)
    {
        bool handled = true;

        if (Order.Object1.IsEatable == false)
        {
            StoryOutput(Helper.Insert(Eat_Fail1, Hero, Order.Object1));
            handled = true;
        }
        else
        {
            if (Order.Object1.IsCountable == true)
            {
                IFObject? ifo = GlobalSpecs.CurrentGame!.FindObjectByKindLoc(Order.Object1.Kind, Hero.Id, LocRef.In);

                if (ifo == null)
                {
                    handled = DoOrder(O_Take, ifo, null, null);
                    ifo = GlobalSpecs.CurrentGame!.FindObjectByKindLoc(Order.Object1.Kind, Hero.Id, LocRef.In);
                }

                if (ifo == null)
                {
                    handled = false;
                }

                else if (Order.Object1.Count > ifo.Count)
                {
                    StoryOutput(Eat_Fail_Count_Not_Enough, Hero, Order.Object1, ifo, VT_be);
                    handled = true;
                }
                else if (Order.Object1.Count == ifo.Count)
                {
                    if( ifo.Count == 1)
                        StoryOutput(Eat_Ok_Count_All1, Hero, Order.Object1, ifo);
                    else
                        StoryOutput(Eat_Ok_Count_All, Hero, Order.Object1, ifo);
                    TransferObject(ifo, LocRef.In, null);
                    handled = true;

                }
                else if (Order.Object1.Count < ifo.Count)
                {
                    StoryOutput(Helper.Insert(Eat_Ok_Count_Partly, Hero, Order.Object1, ifo));

                    ifo.Count -= Order.Object1.Count;

                    if( ifo.Count <= 0 )
                    {
                        TransferObject(Order.Object1, LocRef.In, null);

                    }
                    handled = true;
                }
            }
            else
            {
                StoryOutput(Helper.Insert(Eat_Ok, Hero, Order.Object1));
                // TransferObject(Order.Object1, LocRef.In, null);

                handled = true;
            }
        }

        if (handled == false)
        {
            StoryOutput(Helper.Insert(Eat_Fail, Order.Object1));
        }
        return handled;
    }
    public bool DoRestart(IFOrderSummary Order)
    {
        bool handled = true;

        IFDialog ifd = RestartRequest(null, null);

        if (_dialogPlayer != null)
        {
            _dialogPlayer(ifd, true);
        }


        return handled;
    }
    public override bool DoRestartNoAsk(IFOrderSummary Order)
    {
        bool handled = true;
        IFGame.IFStart(_initializerCB);
        CG.IFInit();
        CG.IFIntro();
        GG.SetScoreOutput();
        if (CG._restartGame != null)
        {
            CG._restartGame();
        }

        return handled;
    }
    public bool DoRestartNoAskGerman(IFOrderSummary Order)
    {
        bool handled = true;

        GlobalSpecs.CurrentGlobalSpecs.Language = Language.german;
        IFGame.IFStart(_initializerCB);
        CG.IFInit();
        CG.IFIntro();
        GG.SetScoreOutput();
        if ( CG._restartGame != null )
        {
            CG._restartGame();
        }
        return handled;
    }
    public bool DoRestartNoAskEnglish(IFOrderSummary Order)
    {
        bool handled = true;
#if IFGP
       GlobalSpecs.CurrentGlobalSpecs.Language = Language.german;
#else
        GlobalSpecs.CurrentGlobalSpecs.Language = Language.english;
#endif
        IFGame.IFStart(_initializerCB);
        CG.IFInit();
        CG.IFIntro();
        GG.SetScoreOutput();
        if (CG._restartGame != null)
        {
            CG._restartGame();
        }

        return handled;
    }
    public bool DoRestartNoAskSpanish(IFOrderSummary Order)
    {
        bool handled = true;
#if IFGP
       GlobalSpecs.CurrentGlobalSpecs.Language = Language.german;
#else
        GlobalSpecs.CurrentGlobalSpecs.Language = Language.spanish;
#endif
        IFGame.IFStart(_initializerCB);
        CG.IFInit();
        CG.IFIntro();
        GG.SetScoreOutput();
        if (CG._restartGame != null)
        {
            CG._restartGame();
        }

        return handled;
    }
    public bool DoUnlockWith(IFOrderSummary Order)
    {
        bool handled = true;

        if (Order.Object1.IsLockable && Order.Object1.IsLocked && Order.Object2.IsKey && Order.Object1.LockProp.Key.Id == Order.Object2.Id)
        {
            StoryOutput(Unlock_With_Door_Ok, Hero, Order.Object1, Order.Object2);
            Order.Object1.IsLocked = false;
            // GG.CurrentChapter = CG.CH_End.Id;
            handled = true;
        }
        else if (Order.Object1.IsLockable && Order.Object1.IsLocked && Order.Object2.IsKey && Order.Object1.LockProp.Key.Id != Order.Object2.Id)
        {
            StoryOutput(Unlock_With_Door_Failed_No_Match, Hero, Order.Object1, Order.Object2);
            handled = true;
        }
        else if (Order.Object1.IsLockable == false)
        {
            StoryOutput(Unlock_With_Door_Failed_Not_Lockable, Hero, Order.Object1, Order.Object2);
            handled = true;

        }
        else if (Order.Object1.IsLocked == false)
        {
            StoryOutput(Unlock_With_Door_Failed_Not_Locked, Hero, Order.Object1, Order.Object2);
            handled = true;

        }
        else if (Order.Object2.IsKey == false)
        {
            StoryOutput(Unlock_With_Door_Failed_No_Key, Hero, Order.Object2);
            handled = true;

        }


        if (!handled)
        {
            StoryOutput(Unlock_With_Door_Failed, Hero, Order.Object1, Order.Object2);
            handled = true;
        }
        return handled;
    }
    public bool DoUnlock(IFOrderSummary Order)
    {
        bool handled = true;

        if (Order.Object1.IsLockable && Order.Object1.IsLocked)
        {
            StoryOutput(Unlock_Door_Failed_No_Key, Hero, Order.Object1, VT_should, VT_canref);
            handled = true;
        }
        else if (Order.Object1.IsLockable == false)
        {
            StoryOutput(Unlock_Door_Failed_Not_Lockable, Hero, Order.Object1);
            handled = true;

        }
        else if (Order.Object1.IsLocked == false)
        {
            StoryOutput(Unlock_Door_Failed_Not_Locked, Hero, Order.Object1);
            handled = true;

        }

        if (!handled)
        {
            StoryOutput(Unlock_Door_Failed, Hero, Order.Object1);
            handled = true;
        }
        return handled;
    }
    public bool DoLock(IFOrderSummary Order)
    {
        bool handled = true;

        if (Order.Object1.IsLockable && Order.Object1.IsLocked == false)
        {
            StoryOutput(Lock_Door_Failed_No_Key, Hero, Order.Object1, VT_should);
            handled = true;
        }
        else if (Order.Object1.IsLockable == false)
        {
            StoryOutput(Lock_Door_Failed_Not_Lockable, Hero, Order.Object1);
            handled = true;

        }
        else if (Order.Object1.IsLocked == true)
        {
            StoryOutput(Lock_Door_Failed_Not_Unlocked, Hero, Order.Object1);
            handled = true;

        }

        if (!handled)
        {
            StoryOutput(Lock_Door_Failed, Hero, Order.Object1);
            handled = true;
        }
        return handled;
    }
    public bool DoLockWith2(IFOrderSummary Order)
    {
        IFOrderSummary Order2 = new();
        Order2.Id = Order.Id;
        Order2.Object1 = Order.Object2;
        Order2.Object2 = Order.Object1;
        Order2.ObjectId1 = Order.ObjectId2;
        Order2.ObjectId2 = Order.ObjectId1;


        return (DoLockWith(Order2));
    }
    public bool DoLockWith(IFOrderSummary Order)
    {
        bool handled = true;

        if (Order.Object1.IsLockable && Order.Object1.IsLocked == false && Order.Object2.IsKey && Order.Object1.LockProp.Key.Id == Order.Object2.Id && Order.Object1.IsClosed == false && Order.Object1.IsCloseable == true)
        {
            StoryOutput(Lock_With_Door_Failed_Not_Closed, Hero, Order.Object1, Order.Object2);
            Order.Object1.IsLocked = true;
            handled = true;
        }
        else if (Order.Object1.IsLockable && Order.Object1.IsLocked == false && Order.Object2.IsKey && Order.Object1.LockProp.Key.Id == Order.Object2.Id)
        {
            StoryOutput(Lock_With_Door_Ok, Hero, Order.Object1, Order.Object2);
            Order.Object1.IsLocked = true;
            handled = true;
        }
        else if (Order.Object1.IsLockable && Order.Object1.IsLocked == false && Order.Object2.IsKey && Order.Object1.LockProp.Key.Id != Order.Object2.Id)
        {
            StoryOutput(Lock_With_Door_Failed_No_Match, Hero, Order.Object1, Order.Object2);
            handled = true;
        }
        else if (Order.Object1.IsLockable == false)
        {
            StoryOutput(Lock_With_Door_Failed_Not_Lockable, Hero, Order.Object1, Order.Object2);
            handled = true;

        }
        else if (Order.Object1.IsLocked == true)
        {
            StoryOutput(Lock_With_Door_Failed_Already_Locked, Hero, Order.Object1, Order.Object2);
            handled = true;

        }
        else if (Order.Object2.IsKey == false)
        {
            StoryOutput(Lock_With_Door_Failed_No_Key, Hero, Order.Object2);
            handled = true;

        }


        if (!handled)
        {
            StoryOutput(Lock_With_Door_Failed, Hero, Order.Object1, Order.Object2);
            handled = true;
        }
        return handled;
    }
    public bool DoTalk(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsTalkable == true)
        {
            StoryOutput(Helper.Insert(Talk_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsTalkable == false)
        {
            StoryOutput(Helper.Insert(Talk_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoAttachTo(IFOrderSummary Order)
    {
        bool handled = true;

        if (Order.Object1.IsAttachable && Order.Object2.IsAttachTarget)
        {
            StoryOutput(Attach_To_Ok, Hero, Order.Object1, Order.Object2);
            handled = true;
        }
        else if (Order.Object1.IsAttachable == false && Order.Object2.IsAttachTarget)
        {
            StoryOutput(Attach_To_Fail_Obj1, Hero, Order.Object1, Order.Object2);
            handled = true;
        }
        else if (Order.Object1.IsAttachable && Order.Object2.IsAttachTarget == false)
        {
            StoryOutput(Attach_To_Fail_Obj2, Hero, Order.Object1, Order.Object2);
            handled = true;
        }
        else
        {
            StoryOutput(Attach_To_Fail_Obj1_2, Hero, Order.Object1, Order.Object2);
            handled = true;

        }
        if (!handled)
        {
            StoryOutput(Attach_To_Fail_General, Hero, Order.Object1, Order.Object2);
            handled = true;
        }

        return handled;
    }
    public bool DoAttachToWith(IFOrderSummary Order)
    {
        bool handled = true;

        if (Order.Object1.IsAttachable && Order.Object2.IsAttachTarget && Order.Object3.IsAttachTool)
        {
            StoryOutput(Attach_To_With_Ok, Hero, Order.Object1, Order.Object2, Order.Object3);
            handled = true;
        }
        else if (Order.Object1.IsAttachable == false)
        {
            StoryOutput(Attach_To_With_Fail_Obj1, Hero, Order.Object1, Order.Object2, Order.Object3);
            handled = true;
        }
        else if (Order.Object2.IsAttachTarget == false)
        {
            StoryOutput(Attach_To_With_Fail_Obj2, Hero, Order.Object1, Order.Object2, Order.Object3);
            handled = true;
        }
        else if (Order.Object3.IsAttachTool == false)
        {
            StoryOutput(Attach_To_With_Fail_Obj3, Hero, Order.Object1, Order.Object2, Order.Object3);
            handled = true;
        }

        if (!handled)
        {
            StoryOutput(Attach_To_With_Fail_General, Hero, Order.Object1, Order.Object2, Order.Object3);
            handled = true;
        }

        return handled;
    }
    public bool DoAttachWithTo(IFOrderSummary Order)
    {
        bool handled = true;

        IFOrderSummary Order2 = new();
        Order2.Id = Order.Id;
        Order2.Object1 = Order.Object1;
        Order2.Object2 = Order.Object3;
        Order2.Object3 = Order.Object2;
        Order2.ObjectId1 = Order.ObjectId1;
        Order2.ObjectId2 = Order.ObjectId3;
        Order2.ObjectId3 = Order.ObjectId2;

        DoAttachToWith(Order2);

        return handled;
    }
    public bool DoBreak(IFOrderSummary Order)
    {
        bool handled = true;

        if (Order.Object1.IsBreakable == false)
        {
            StoryOutput(Helper.Insert(Break_Fail1, Hero, Order.Object1));
            handled = true;
        }
        else
        {
            StoryOutput(Helper.Insert(Break_Ok, Hero, Order.Object1));
            handled = true;
        }

        if (handled == false)
        {
            StoryOutput(Helper.Insert(Break_Fail_General, Order.Object1));
        }

        return handled;
    }
    public bool DoLightWith(IFOrderSummary Order)
    {
        bool handled = true;

        if (Order.Object1.IsLightable && Order.Object2.IsLighter)
        {
            StoryOutput(Light_With_Ok, Hero, Order.Object1, Order.Object2);
            handled = true;
        }
        else if (Order.Object1.IsLightable == false && Order.Object2.IsLighter)
        {
            StoryOutput(Light_With_Fail_Obj1, Hero, Order.Object1, Order.Object2);
            handled = true;
        }
        else if (Order.Object1.IsLightable && Order.Object2.IsLighter == false)
        {
            StoryOutput(Light_With_Fail_Obj2, Hero, Order.Object1, Order.Object2);
            handled = true;
        }
        else
        {
            StoryOutput(Light_With_Fail_Obj1_2, Hero, Order.Object1, Order.Object2);
            handled = true;

        }
        if (!handled)
        {
            StoryOutput(Light_With_Fail_General, Hero, Order.Object1, Order.Object2);
            handled = true;
        }

        return handled;
    }
    public bool DoExtinguishWith(IFOrderSummary Order)
    {
        bool handled = true;

        if (Order.Object1.IsExtinguishable && Order.Object2.IsExtinguisher)
        {
            StoryOutput(Extinguish_With_Ok, Hero, Order.Object1, Order.Object2);
            handled = true;
        }
        else if (Order.Object1.IsExtinguishable == false && Order.Object2.IsExtinguisher)
        {
            StoryOutput(Extinguish_With_Fail_Obj1, Hero, Order.Object1, Order.Object2);
            handled = true;
        }
        else if (Order.Object1.IsExtinguishable && Order.Object2.IsExtinguisher == false)
        {
            StoryOutput(Extinguish_With_Fail_Obj2, Hero, Order.Object1, Order.Object2);
            handled = true;
        }
        else
        {
            StoryOutput(Extinguish_With_Fail_Obj1_2, Hero, Order.Object1, Order.Object2);
            handled = true;

        }
        if (!handled)
        {
            StoryOutput(Extinguish_With_Fail_General, Hero, Order.Object1, Order.Object2);
            handled = true;
        }

        return handled;
    }
    public bool DoListenTo(IFOrderSummary Order)
    {
        bool handled = true;

        if (Order.Object1.IsSoundEmitter == true)
        {
            StoryOutput(Helper.Insert(Listen_To_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsSoundEmitter == false)
        {
            StoryOutput(Helper.Insert(Listen_To_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoUndo(IFOrderSummary Order)
    {
        bool handled = true;

        if (GG.IFInputList.IT.Count > 2)
        {
            int ix = 0;
            GS.UndoMode = true;
            if (_startReplayUndo != null)
            {
                ix = GG.IFInputList.IT.Count - 1;

                if (GG.IFInputList.IT[ix].InputType == IFInputTable.InputTypes.Choice && ix > 0)
                {
                    while (GG.IFInputList.IT[ix].InputType == IFInputTable.InputTypes.Choice && ix > 0)
                    {
                        ix--;
                    }
                }

                while (GG.IFInputList.IT.Count > ix)
                {
                    GG.IFInputList.IT.RemoveAt(ix);
                }

                _startReplayUndo(GG.IFInputList.IT.Count);
            }

        }
        // Derzeit under construction == blocked
        // StoryOutput(Undo_Out_Of_Order);
        // return handled;


        return handled;
    }
    public bool DoMeditateSolo(IFOrderSummary Order)
    {
        bool handled = true;
        StoryOutput(Helper.Insert(Meditate_Standard_Ok, Hero));
        handled = true;

        return handled;
    }
    public bool DoBeSolo(IFOrderSummary Order)
    {
        bool handled = true;
        StoryOutput(Helper.Insert(Be_Standard_Ok, Hero));
        handled = true;

        return handled;
    }
    public bool DoBarkSolo(IFOrderSummary Order)
    {
        bool handled = true;
        StoryOutput(Helper.Insert(Bark_Solo_Standard_Ok, Hero));
        handled = true;

        return handled;
    }
    public bool DoListenSolo(IFOrderSummary Order)
    {
        bool handled = true;

        handled = DoListenSoloGame(Order);
        if (!handled)
        {
            StoryOutput(Helper.Insert(Listen_Solo_Standard_Ok, Hero));
            handled = true;
        }
        return handled;
    }


    public bool DoDigSolo(IFOrderSummary Order)
    {
        bool handled = false;

        handled = DoDigSoloGame(Order);
        if (!handled)
        {
            StoryOutput(Helper.Insert(Dig_Solo_Standard_Ok, Hero));
            handled = true;
        }
        return handled;
    }
    public bool DoDig(IFOrderSummary Order)
    {
        bool handled = true;

        if (Order.Object1.IsDigable == true)
        {
            StoryOutput(Helper.Insert(Dig_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsDigable == false)
        {
            StoryOutput(Helper.Insert(Dig_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoThrow(IFOrderSummary Order)
    {
        bool handled = true;

        if (Order.Object1.IsThrowable == true)
        {
            StoryOutput(Helper.Insert(Throw_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsThrowable == false)
        {
            StoryOutput(Helper.Insert(Throw_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoLight(IFOrderSummary Order)
    {
        bool handled = true;


        if (Order.Object1.IsShineTarget == true)
        {
            handled = DoLightGame(Order);
            /*
            StoryOutput(Helper.Insert(Light_Standard_Item, Hero, Order.Object1));
            handled = true;
            */
        }
        else if (Order.Object1.IsLightable == true)
        {
            // DoLightGame(Order);
            // handled = true;
            StoryOutput(Helper.Insert(Light_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsLightable == false)
        {
            StoryOutput(Helper.Insert(Light_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoExtinguish(IFOrderSummary Order)
    {
        bool handled = true;

        if (Order.Object1.IsExtinguishable == true)
        {
            StoryOutput(Helper.Insert(Extinguish_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsExtinguishable == false)
        {
            StoryOutput(Helper.Insert(Extinguish_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoDigWith(IFOrderSummary Order)
    {
        bool handled = true;

        if (Order.Object1.IsDigable && Order.Object2.IsDigTool)
        {
            StoryOutput(Dig_With_Ok, Hero, Order.Object1, Order.Object2);
            handled = true;
        }
        else if (Order.Object1.IsDigable == false && Order.Object2.IsDigTool)
        {
            StoryOutput(Dig_With_Fail_Obj1, Hero, Order.Object1, Order.Object2);
            handled = true;
        }
        else if (Order.Object1.IsDigable && Order.Object2.IsDigTool == false)
        {
            StoryOutput(Dig_With_Fail_Obj2, Hero, Order.Object1, Order.Object2);
            handled = true;
        }
        else
        {
            StoryOutput(Dig_With_Fail_Obj1_2, Hero, Order.Object1, Order.Object2);
            handled = true;
        }
        if (!handled)
        {
            StoryOutput(Dig_With_Fail_General, Hero, Order.Object1, Order.Object2);
            handled = true;
        }

        return handled;
    }
    public bool DoSearch(IFOrderSummary Order)
    {
        bool handled = true;

        if (Order.Object1.IsSearchable == true)
        {
            StoryOutput(Helper.Insert(Search_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsSearchable == false)
        {
            StoryOutput(Helper.Insert(Search_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoSearchWith(IFOrderSummary Order)
    {
        bool handled = true;

        if (Order.Object1.IsSearchable && Order.Object2.IsSearchTool)
        {
            StoryOutput(Search_With_Ok, Hero, Order.Object1, Order.Object2);
            handled = true;
        }
        else if (Order.Object1.IsSearchable == false && Order.Object2.IsSearchTool)
        {
            StoryOutput(Search_With_Fail_Obj1, Hero, Order.Object1, Order.Object2);
            handled = true;
        }
        else if (Order.Object1.IsSearchable && Order.Object2.IsSearchTool == false)
        {
            StoryOutput(Search_With_Fail_Obj2, Hero, Order.Object1, Order.Object2);
            handled = true;
        }
        else
        {
            StoryOutput(Search_With_Fail_Obj1_2, Hero, Order.Object1, Order.Object2);
            handled = true;

        }
        if (!handled)
        {
            StoryOutput(Search_With_Fail_General, Hero, Order.Object1, Order.Object2);
            handled = true;
        }

        return handled;
    }
    public bool DoThrowAt(IFOrderSummary Order)
    {
        bool handled = true;

        if (Order.Object1.IsThrowable && Order.Object2.IsThrowTarget)
        {
            StoryOutput(Throw_At_Ok, Hero, Order.Object1, Order.Object2);
            handled = true;
        }
        else if (Order.Object1.IsThrowable == false && Order.Object2.IsThrowTarget)
        {
            StoryOutput(Throw_At_Fail_Obj1, Hero, Order.Object1, Order.Object2);
            handled = true;
        }
        else if (Order.Object1.IsThrowable && Order.Object2.IsThrowTarget == false)
        {
            StoryOutput(Throw_At_Fail_Obj2, Hero, Order.Object1, Order.Object2);
            handled = true;
        }
        else
        {
            StoryOutput(Throw_At_Fail_Obj1_2, Hero, Order.Object1, Order.Object2);
            handled = true;

        }
        if (!handled)
        {
            StoryOutput(Throw_At_Fail_General, Hero, Order.Object1, Order.Object2);
            handled = true;
        }

        return handled;
    }

    public bool DoLoad(IFOrderSummary Order)
    {
        bool handled = true;

        if (GS.ReplayRunning != ReplayRunningModes.none) return false;


        IFDialog ifd = LoadDialog(null, null);


        if( ifd.DialogEntries.Count <= 13 )
        {
            StoryOutput( No_Savegames);
        }
        else if (_dialogPlayer != null)
        {
            _dialogPlayer(ifd, true);
        }

        return handled;
    }
    public enum SaveDial
    {
        none = 0,
        select = 100,
        slot1 = 200,
        slot2 = 300,
        slot3 = 400,
        slot4 = 500,
        slot5 = 600,
        slot6 = 700,
        slot7 = 800,
        slot8 = 900,
        slot9 = 1000,
        slot10 = 1100,
        end = 1200
    }

    public bool Save_Game(ID val)
    {
        int slot = (val - 100) / 100;

        string fName = "slot" + slot.ToString() + ".sav";

        CG.SaveGame(fName);
        GS.SlotDescription.SlotText[slot - 1] = CreateSlotDescription();
        WriteSlotDescription();
        return true;
    }

    public IFDialog? SaveDialog(IFObject? connectedObject, IFToken? connectedToken)
    {
        try
        {
            IFDialog ifd = new((ID)0, (ID)0, "SaveDialog", true);

            IFDCurrent = ifd;
            ifd.entryIx = 0;

            ifd.Add(IFGame.Save_Select, SaveDial.select);
            ifd.StartChoice(SaveDial.select, IFGame.Save_Select);

            ifd.AddChoice(GlobalSpecs.CurrentGlobalSpecs.SlotDescription.SlotText[0], SaveDial.slot1);
            ifd.AddChoice(GlobalSpecs.CurrentGlobalSpecs.SlotDescription.SlotText[1], SaveDial.slot2);
            ifd.AddChoice(GlobalSpecs.CurrentGlobalSpecs.SlotDescription.SlotText[2], SaveDial.slot3);
            ifd.AddChoice(GlobalSpecs.CurrentGlobalSpecs.SlotDescription.SlotText[3], SaveDial.slot4);
            ifd.AddChoice(GlobalSpecs.CurrentGlobalSpecs.SlotDescription.SlotText[4], SaveDial.slot5);
            ifd.AddChoice(GlobalSpecs.CurrentGlobalSpecs.SlotDescription.SlotText[5], SaveDial.slot6);
            ifd.AddChoice(GlobalSpecs.CurrentGlobalSpecs.SlotDescription.SlotText[6], SaveDial.slot7);
            ifd.AddChoice(GlobalSpecs.CurrentGlobalSpecs.SlotDescription.SlotText[7], SaveDial.slot8);
            ifd.AddChoice(GlobalSpecs.CurrentGlobalSpecs.SlotDescription.SlotText[8], SaveDial.slot9);
            ifd.AddChoice(GlobalSpecs.CurrentGlobalSpecs.SlotDescription.SlotText[9], SaveDial.slot10);
            ifd.AddChoice(Dialog_Cancel, SaveDial.end);
            ifd.EndChoice();

            ifd.Add(SaveDial.slot1, GlobalSpecs.CurrentGlobalSpecs.SlotDescription.SlotText[0]);
            ifd.SetCallback(Save_Game);
            ifd.End();

            ifd.Add(SaveDial.slot2, GlobalSpecs.CurrentGlobalSpecs.SlotDescription.SlotText[1]);
            ifd.SetCallback(Save_Game);
            ifd.End();

            ifd.Add(SaveDial.slot3, GlobalSpecs.CurrentGlobalSpecs.SlotDescription.SlotText[2]);
            ifd.SetCallback(Save_Game);
            ifd.End();

            ifd.Add(SaveDial.slot4, GlobalSpecs.CurrentGlobalSpecs.SlotDescription.SlotText[3]);
            ifd.SetCallback(Save_Game);
            ifd.End();

            ifd.Add(SaveDial.slot5, GlobalSpecs.CurrentGlobalSpecs.SlotDescription.SlotText[4]);
            ifd.SetCallback(Save_Game);
            ifd.End();

            ifd.Add(SaveDial.slot6, GlobalSpecs.CurrentGlobalSpecs.SlotDescription.SlotText[5]);
            ifd.SetCallback(Save_Game);
            ifd.End();

            ifd.Add(SaveDial.slot7, GlobalSpecs.CurrentGlobalSpecs.SlotDescription.SlotText[6]);
            ifd.SetCallback(Save_Game);
            ifd.End();

            ifd.Add(SaveDial.slot8, GlobalSpecs.CurrentGlobalSpecs.SlotDescription.SlotText[7]);
            ifd.SetCallback(Save_Game);
            ifd.End();

            ifd.Add(SaveDial.slot9, GlobalSpecs.CurrentGlobalSpecs.SlotDescription.SlotText[8]);
            ifd.SetCallback(Save_Game);
            ifd.End();

            ifd.Add(SaveDial.slot10, GlobalSpecs.CurrentGlobalSpecs.SlotDescription.SlotText[9]);
            ifd.SetCallback(Save_Game);
            ifd.End();

            ifd.Add(SaveDial.end, Dialog_Cancel);
            ifd.End();
            ifd.StoryRelevant = false;

            ifd.StoryRelevant = false;
            return (ifd);

        }
        catch (Exception ex)
        {
            GlobalSpecs.AddLog("SaveDialog" + ex.Message, ProtMode.Crisp);
            return null;
        }

    }

    // Hilfsfunktion innerhalb der IFGame-Klasse (z.B. am Anfang der Klasse)
    private static bool TryCreateDelegate<TDelegate>(object? target, string? methodName, out TDelegate? result) where TDelegate : class
    {
        result = null;
        if (target == null || string.IsNullOrEmpty(methodName)) return false;

        var targetType = target.GetType();
        var mi = targetType.GetMethod(methodName, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
        if (mi == null) return false;

        var invoke = typeof(TDelegate).GetMethod("Invoke");
        if (invoke == null) return false;

        // Prüfe Rückgabetyp
        if (invoke.ReturnType != mi.ReturnType) return false;

        var delParams = invoke.GetParameters();
        var methodParams = mi.GetParameters();
        if (delParams.Length != methodParams.Length) return false;

        for (int i = 0; i < delParams.Length; i++)
        {
            if (delParams[i].ParameterType != methodParams[i].ParameterType)
                return false;
        }

        // Erstelle Delegate sicher (throwOnBindFailure = false falls verfügbar)
        try
        {
            object? delObj = null;
            // Versuche CreateDelegate mit MethodInfo-Overload
            delObj = Delegate.CreateDelegate(typeof(TDelegate), target, mi, false);
            result = delObj as TDelegate;
            return result != null;
        }
        catch
        {
            return false;
        }
    }

    public bool SetZerogameLive( bool transferGeneral = true)
    {
        bool succeeded = true;

        try
        {
#if IFGP
            GS.LayoutDescription.Language = Language.german;
#else
            GS.LayoutDescription.Language = GS.ZeroGameStatus.ZeroLanguage;
#endif
            GG.IFObjectList = GS.ZeroGameStatus.ZeroObjects;
            GG.ITHistory = GS.ZeroGameStatus.ZeroITHistory;
            GG.ITLatest = "";
            GG.ITHPoint = GG.ITHistory.Count;
            GG.IFStatusList = GS.ZeroGameStatus.ZeroStats;
            GG.IFScore = GS.ZeroGameStatus.ZeroScores;
            GG.IFStory = GS.ZeroGameStatus.ZeroStory;
            GG.IFInputList = GS.ZeroGameStatus.ZeroInputList;
            GG.Version = GS.ZeroGameStatus.ZeroVersion;

            if (transferGeneral == true)
            {
                GG.MCMode = GS.ZeroGameStatus.ZeroIFGeneralData.MCMode;
                GG.L_Indoor = GG.FindObject(GS.ZeroGameStatus.ZeroIFGeneralData.L_Indoor);
                GG.I_Ground = GG.FindObject(GS.ZeroGameStatus.ZeroIFGeneralData.I_Ground);
                GG.LastSpeaker = GG.FindObject(GS.ZeroGameStatus.ZeroIFGeneralData.LastSpeaker);
                GG.LatestScoreId = GS.ZeroGameStatus.ZeroIFGeneralData.LatestScoreId;
                GG.CurrentChar = GG.FindObject(GS.ZeroGameStatus.ZeroIFGeneralData.CurrentCharID);
                GG.CurrentCharI = GG.FindObject(GS.ZeroGameStatus.ZeroIFGeneralData.CurrentCharIID);
                GG.CurrentCharYou = GG.FindObject(GS.ZeroGameStatus.ZeroIFGeneralData.CurrentCharYouID);
                GG.CurrentChapter = GS.ZeroGameStatus.ZeroIFGeneralData.CurrentChapter;
                GG.LatestLocId = GS.ZeroGameStatus.ZeroIFGeneralData.LatestLocId;
                GG.DialogRunning = GS.ZeroGameStatus.ZeroIFGeneralData.DialogRunning;
                GG.DialogPartnerId = GS.ZeroGameStatus.ZeroIFGeneralData.DialogPartnerId;
                GG.DialogTokenId = GS.ZeroGameStatus.ZeroIFGeneralData.DialogTokenId;
                GG.LatestWrongSentence = GS.ZeroGameStatus.ZeroIFGeneralData.LatestWrongSentence;
                GG.LatestWrongWord = GS.ZeroGameStatus.ZeroIFGeneralData.LatestWrongWord;
                CG._initializerCBName = GS.ZeroGameStatus.ZeroIFGeneralData.InitializeCBString;
            }
            GG.IFStory = GS.ZeroGameStatus.ZeroStory;

            // Word frequencies for the soft keyboard prediction (only if the savegame contains them)
            if (GS.ZeroGameStatus.ZeroIFDictionary != null)
            {
                GG.IFDictionaryG = new();
                GG.IFDictionaryE = new();
                GG.IFDictionaryS = new();
                foreach (var entry in GS.ZeroGameStatus.ZeroIFDictionary)
                {
                    if (entry.Key == Language.german) GG.IFDictionaryG[entry.Key] = entry.Value;
                    else if (entry.Key == Language.english) GG.IFDictionaryE[entry.Key] = entry.Value;
                    else if (entry.Key == Language.spanish) GG.IFDictionaryS[entry.Key] = entry.Value;
                }
            }

            CG._initializerCB(GG);
            GlobalSpecs.CurrentGame = GG;
            GlobalSpecs.CurrentGame.Game = GG.Game;


            GG.IFStory.RefreshStory();

            if (CG._scrollModes != null)
                CG._scrollModes(ScrollModes.JumpEnd, 0, 5);

            // Delegate.CreateDelegate(typeof(DelIF), GG.Game, CG._initializerCBName, true);
            // CG._initializerCB = (DelIF)Delegate.CreateDelegate(typeof(DelIF), GG.Game, CG._initializerCBName, true);

  

        }
        catch (Exception ex)
        {
            GlobalSpecs.AddLog("SetZerogameLive: " + ex.Message, ProtMode.Crisp);
            succeeded = false;
        }
        return succeeded;
    }
    public bool SetZerogameLiveParse(bool transferGeneral = true)
    {
        bool succeeded = true;

        try
        {
#if IFGP
            GS.LayoutDescription.Language = Language.german;
#else
            GS.LayoutDescription.Language = GS.ZeroGameStatus.ZeroLanguage;
#endif


            GG.IFStory.RefreshStory();

            if (CG._scrollModes != null)
                CG._scrollModes(ScrollModes.JumpEnd, 0, 5);

            // Delegate.CreateDelegate(typeof(DelIF), GG.Game, CG._initializerCBName, true);
            // CG._initializerCB = (DelIF)Delegate.CreateDelegate(typeof(DelIF), GG.Game, CG._initializerCBName, true);



        }
        catch (Exception ex)
        {
            GlobalSpecs.AddLog("SetZerogameLiveParse: " + ex.Message, ProtMode.Crisp);
            succeeded = false;
        }
        return succeeded;
    }

    public override bool SetSavegameActive(object data, GameCore.Defs.Language targetlanguage)
    {
        bool succeeded = true;

        try
        {
            SetZerogameLive();

            CG.DoLocation(null);
            
            if( _jumpEnd != null )
            {
                _jumpEnd( 5 );
            }

        }
        catch (Exception ex)
        {
            GlobalSpecs.AddLog("SetSavegameActive: " + ex.Message, ProtMode.Crisp);
            succeeded = false;
        }
        return succeeded;
    }
    public override bool SetSavegameActiveParse(object data, GameCore.Defs.Language targetlanguage)
    {
        bool succeeded = true;

        try
        {
            SetZerogameLiveParse();

        }
        catch (Exception ex)
        {
            GlobalSpecs.AddLog("SetSavegameActiveParse: " + ex.Message, ProtMode.Crisp);
            succeeded = false;
        }
        return succeeded;
    }

    public bool Load_Game(ID val)
    {
        int slot = (val - 100) / 100;

        string fName = "slot" + slot.ToString() + ".sav";

        CG.LoadGame(fName, SetSavegameActive, SetSavegameActiveParse );
        return true;
    }

    public IFDialog? LoadDialog(IFObject? connectedObject, IFToken? connectedToken)
    {
        try
        {
            IFDialog ifd = new((ID)0, (ID)0, "LoadDialog", true);

            IFDCurrent = ifd;
            ifd.entryIx = 0;

            ifd.Add(IFGame.Load_Select, SaveDial.select);
            ifd.StartChoice(SaveDial.select, IFGame.Load_Select);

            if (GS.ExistFile("slot1.sav"))
                ifd.AddChoice(GlobalSpecs.CurrentGlobalSpecs.SlotDescription.SlotText[0], SaveDial.slot1);
            if (GS.ExistFile("slot2.sav"))
                ifd.AddChoice(GlobalSpecs.CurrentGlobalSpecs.SlotDescription.SlotText[1], SaveDial.slot2);
            if (GS.ExistFile("slot3.sav"))
                ifd.AddChoice(GlobalSpecs.CurrentGlobalSpecs.SlotDescription.SlotText[2], SaveDial.slot3);
            if (GS.ExistFile("slot4.sav"))
                ifd.AddChoice(GlobalSpecs.CurrentGlobalSpecs.SlotDescription.SlotText[3], SaveDial.slot4);
            if (GS.ExistFile("slot5.sav"))
                ifd.AddChoice(GlobalSpecs.CurrentGlobalSpecs.SlotDescription.SlotText[4], SaveDial.slot5);
            if (GS.ExistFile("slot6.sav"))
                ifd.AddChoice(GlobalSpecs.CurrentGlobalSpecs.SlotDescription.SlotText[5], SaveDial.slot6);
            if (GS.ExistFile("slot7.sav"))
                ifd.AddChoice(GlobalSpecs.CurrentGlobalSpecs.SlotDescription.SlotText[6], SaveDial.slot7);
            if (GS.ExistFile("slot8.sav"))
                ifd.AddChoice(GlobalSpecs.CurrentGlobalSpecs.SlotDescription.SlotText[7], SaveDial.slot8);
            if (GS.ExistFile("slot9.sav"))
                ifd.AddChoice(GlobalSpecs.CurrentGlobalSpecs.SlotDescription.SlotText[8], SaveDial.slot9);
            if (GS.ExistFile("slot10.sav"))
                ifd.AddChoice(GlobalSpecs.CurrentGlobalSpecs.SlotDescription.SlotText[9], SaveDial.slot10);

            ifd.AddChoice(Dialog_Cancel, SaveDial.end);
            ifd.EndChoice();

            ifd.Add(SaveDial.slot1, GlobalSpecs.CurrentGlobalSpecs.SlotDescription.SlotText[0]);
            ifd.SetCallback(Load_Game);
            ifd.End();

            ifd.Add(SaveDial.slot2, GlobalSpecs.CurrentGlobalSpecs.SlotDescription.SlotText[1]);
            ifd.SetCallback(Load_Game);
            ifd.End();

            ifd.Add(SaveDial.slot3, GlobalSpecs.CurrentGlobalSpecs.SlotDescription.SlotText[2]);
            ifd.SetCallback(Load_Game);
            ifd.End();

            ifd.Add(SaveDial.slot4, GlobalSpecs.CurrentGlobalSpecs.SlotDescription.SlotText[3]);
            ifd.SetCallback(Load_Game);
            ifd.End();

            ifd.Add(SaveDial.slot5, GlobalSpecs.CurrentGlobalSpecs.SlotDescription.SlotText[4]);
            ifd.SetCallback(Load_Game);
            ifd.End();

            ifd.Add(SaveDial.slot6, GlobalSpecs.CurrentGlobalSpecs.SlotDescription.SlotText[5]);
            ifd.SetCallback(Load_Game);
            ifd.End();

            ifd.Add(SaveDial.slot7, GlobalSpecs.CurrentGlobalSpecs.SlotDescription.SlotText[6]);
            ifd.SetCallback(Load_Game);
            ifd.End();

            ifd.Add(SaveDial.slot8, GlobalSpecs.CurrentGlobalSpecs.SlotDescription.SlotText[7]);
            ifd.SetCallback(Load_Game);
            ifd.End();

            ifd.Add(SaveDial.slot9, GlobalSpecs.CurrentGlobalSpecs.SlotDescription.SlotText[8]);
            ifd.SetCallback(Load_Game);
            ifd.End();

            ifd.Add(SaveDial.slot10, GlobalSpecs.CurrentGlobalSpecs.SlotDescription.SlotText[9]);
            ifd.SetCallback(Load_Game);
            ifd.End();

            ifd.Add(SaveDial.end, Dialog_Cancel);
            ifd.End();
            ifd.StoryRelevant = false;

            ifd.StoryRelevant = false;
            return (ifd);

        }
        catch (Exception ex)
        {
            GlobalSpecs.AddLog("LoadDialog" + ex.Message, ProtMode.Crisp);
            return null;
        }

    }

    public bool DoSave(IFOrderSummary Order)
    {
        bool handled = true;

        if (GS.ReplayRunning != ReplayRunningModes.none) return false;

        IFDialog ifd = SaveDialog(null, null);

        if (_dialogPlayer != null)
        {
            _dialogPlayer(ifd, true);
        }

        return handled;
    }
    public override string CreateSlotDescription()
    {
        string s = "";

        s += GG.CurrentChar.Location.LocationProp.DescShort() + ", ";

        string s1 = IFGame.Person_Noone;
        if (GG.LastSpeaker != null)
        {
            s1 = GG.LastSpeaker.FullName(Gcase.dat)!;
        }
        s += IFGame.Latest_Speaker + s1 + ", ";

        string s2 = IFGame.Latest_Score + " ";
        string s3 = IFGame.Score_Info_None;

        if (GG.LatestScoreId != 0)
        {
            IFScore sc = GG.FindScore(GG.LatestScoreId);

            if (sc != null && sc.Name != null)
            {
                string s4 = sc.Name();
                if (s4 != null)
                {
                    s3 = s4;
                }

            }
        }

        s += s2 + s3 + ", ";

        s += String.Format(IFGame.Score_Val, GG.TotalScore());

        if (GS.LayoutDescription.Language == Language.german)
            s += IFGame.SaveGame_Add_German;
        else
            s += IFGame.SaveGame_Add_English;

        return s;
    }
    public bool WriteSlotDescription()
    {

        string? jsonDest = JsonConvert.SerializeObject(GS.SlotDescription, Newtonsoft.Json.Formatting.Indented);
        if (_saveString != null)
            _saveString("slotdescription.json", jsonDest);

        return true;
    }

    public bool FinishReadSlotDescription(string? s, string? fname)
    {
        if (s != null)
        {
            try
            {
                GS.SlotDescription.SlotText = null;
                var settings = new JsonSerializerSettings
                {
                    ObjectCreationHandling = ObjectCreationHandling.Replace
                };
                GameCore.Core.SlotDescription sd = JsonConvert.DeserializeObject<GameCore.Core.SlotDescription>(s, settings)!;
                GS.SlotDescription = sd!;


                if (GS.SlotDescription.SlotText.Count <= 11)
                {
                    for (int ix = GS.SlotDescription.SlotText.Count; ix <= 11; ix++)
                        GS.SlotDescription.SlotText!.Add(IFGame.SlotDescription_Empty);

                }
            }
            catch (Exception ex)
            {
                GlobalSpecs.AddLog("FinishReadSlotDescription" + ex.Message, ProtMode.Crisp);

            }
        }

        return true;
    }

    public override bool ReadSlotDescription()
    {
        try
        {
            // Ignores: 001
            string? pathfileName = "slotdescription.json";
            string? jsonSource;

            if (_loadString != null)
                jsonSource = _loadString(pathfileName, FinishReadSlotDescription);

            return true;
        }
        catch (Exception ex)
        {
            GlobalSpecs.AddLog("base_order.ReadSlotDescription: " + ex.Message, ProtMode.Crisp);
            return false;
        }

    }
    public bool DoEnter(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsEnterable == true)
        {
            StoryOutput(Helper.Insert(Enter_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsEnterable == false)
        {
            StoryOutput(Helper.Insert(Enter_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoFollow(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsFollowable == true)
        {
            StoryOutput(Helper.Insert(Follow_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsFollowable == false)
        {
            StoryOutput(Helper.Insert(Follow_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoLeaveSolo(IFOrderSummary Order)
    {
        bool handled = false;

        handled = DoLeaveSoloGame(Order);


        if ( handled == false )
        { 
            StoryOutput(Helper.Insert(Leave_Solo_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoFixate(IFOrderSummary Order)
    {
        return DoAttach(Order);
    }
    public bool DoFixateTo(IFOrderSummary Order)
    {
        return DoAttachTo(Order);
    }
    public bool DoFixateWith(IFOrderSummary Order)
    {
        return DoAttachWith(Order);
    }
    public bool DoFixateToWith(IFOrderSummary Order)
    {
        return DoAttachToWith(Order);
    }
    public bool DoBarkAt(IFOrderSummary Order)
    {
        bool handled = true;

        if (Order.Object1.IsBarkable == true)
        {
            StoryOutput(Helper.Insert(Bark_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsBarkable == false)
        {
            StoryOutput(Helper.Insert(Bark_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoAttach(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsAttachable == true)
        {
            StoryOutput(Helper.Insert(Attach_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsAttachable == false)
        {
            StoryOutput(Helper.Insert(Attach_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoAttachWith(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsAttachable == true && Order.Object2.IsAttachTool == true)
        {
            StoryOutput(Helper.Insert(Attach_With_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsAttachable == true && Order.Object2.IsAttachTool == false)
        {
            StoryOutput(Helper.Insert(Attach_With_Standard_Item_Fail01, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsAttachable == true && Order.Object2.IsAttachTool == false)
        {
            StoryOutput(Helper.Insert(Attach_With_Standard_Item_Fail02, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else
        {
            StoryOutput(Helper.Insert(Attach_With_Standard_Item_Fail03, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoWords(IFOrderSummary Order)
    {
        bool handled = false;

#if DEBUG
        string s1 = String.Format(IFGame.Words_Info, GG.IFWords.Count);
        StoryOutput(s1);

        string s2 = "";
        int ct = 0;
        foreach (var w in GG.IFWords)
        {
            s2 += " " + w.Value.Word;

            ct++;
            if( ct > 10)
            {
                StoryOutput(s2);
                s2 = "";
                ct = 0;
            }
        }
#endif
        handled = true;

        return handled; 
    }
    public bool DoCredits(IFOrderSummary Order)
    {
        bool handled = true;

        StoryOutput(IFGame.Credits_Ok);

        return handled;
    }
    public bool DoGetOutSolo(IFOrderSummary Order)
    {
        bool handled = true;

        DoLeaveSolo(Order);

        return handled;
    }
    public bool DoJumpSolo(IFOrderSummary Order)
    {
        bool handled = true;
        StoryOutput(IFGame.Jump_Ok, Hero);

        return handled;
    }
    public bool DoJump(IFOrderSummary Order)
    {
        bool handled = false;

        handled = DoJumpOn(Order);

        return handled;
    }
    public bool DoJumpIn(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsJumpinable == true)
        {
            StoryOutput(Helper.Insert(Jump_In_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsJumpinable == false)
        {
            StoryOutput(Helper.Insert(Jump_In_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoJumpAt(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsJumpatable == true)
        {
            StoryOutput(Helper.Insert(Jump_At_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsJumpatable == false)
        {
            StoryOutput(Helper.Insert(Jump_At_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoJumpOn(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsJumponable == true)
        {
            StoryOutput(Helper.Insert(Jump_On_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsJumponable == false)
        {
            StoryOutput(Helper.Insert(Jump_On_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoJumpWith(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsJumpwithable == true)
        {
            StoryOutput(Helper.Insert(Jump_With_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsJumpwithable == false)
        {
            StoryOutput(Helper.Insert(Jump_With_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoJumpOut(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsJumponable == true)
        {
            StoryOutput(Helper.Insert(Jump_Out_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsJumponable == false)
        {
            StoryOutput(Helper.Insert(Jump_Out_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoJumpThrough(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsJumpthroughable == true)
        {
            StoryOutput(Helper.Insert(Jump_Through_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsJumponable == false)
        {
            StoryOutput(Helper.Insert(Jump_Through_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoKnock(IFOrderSummary Order)
    {
        bool handled = false;

        handled = DoKnockOn(Order);

        return handled;
    }
    public bool DoKnockOn(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsKnockable == true)
        {
            StoryOutput(Helper.Insert(Knock_On_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsKnockable == false)
        {
            StoryOutput(Helper.Insert(Knock_On_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoKnockAt(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsKnockable == true)
        {
            StoryOutput(Helper.Insert(Knock_At_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsKnockable == false)
        {
            StoryOutput(Helper.Insert(Knock_At_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoUse(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsUsable == true)
        {
            StoryOutput(Helper.Insert(Use_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsKnockable == false)
        {
            StoryOutput(Helper.Insert(Use_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoUseW(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsUsable == true && Order.Object2.IsUseTarget == true)
        {
            StoryOutput(Helper.Insert(Use_With_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsUsable == true && Order.Object2.IsUseTarget == false)
        {
            StoryOutput(Helper.Insert(Use_With_Standard_Item_Fail01, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsUsable == true && Order.Object2.IsUseTarget == false)
        {
            StoryOutput(Helper.Insert(Use_With_Standard_Item_Fail02, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else
        {
            StoryOutput(Helper.Insert(Use_With_Standard_Item_Fail03, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoPutBeside(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsTakeable == true && Order.Object2.Location.Id  == Hero.Location.Id  )
        {
            StoryOutput(Helper.Insert(Put_Beside_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsTakeable == false )
        {
            StoryOutput(Helper.Insert(Put_Beside_Standard_Item_Fail01, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.Location.Id != Hero.Location.Id)
        {
            StoryOutput(Helper.Insert(Put_Beside_Standard_Item_Fail02, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoThink(IFOrderSummary Order)
    {
        bool handled = true;
        StoryOutput(IFGame.Think_Ok, Hero );

        return handled;
    }
    public bool DoBreathSolo(IFOrderSummary Order)
    {
        bool handled = true;
        StoryOutput(IFGame.Breath_Ok, Hero);

        return handled;
    }
    public bool DoCount(IFOrderSummary Order)
    {
        bool handled = true;
        if (Order.Object1.IsCountable == true)
        {
            StoryOutput(Helper.Insert(Count_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsKnockable == false)
        {
            StoryOutput(Helper.Insert(Count_Standard_Item_01, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoBeat(IFOrderSummary Order)
    {
        bool handled = true;

        if (Order.Object1.IsBeatable == true)
        {
            StoryOutput(Helper.Insert(Beat_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsBeatable == false)
        {
            StoryOutput(Helper.Insert(Beat_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoAttack(IFOrderSummary Order)
    {
        bool handled = true;

        if (Order.Object1.IsTalkable == true)
        {
            StoryOutput(Helper.Insert(Attack_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsTalkable == false)
        {
            StoryOutput(Helper.Insert(Attack_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoKick(IFOrderSummary Order)
    {
        bool handled = true;

        if (Order.Object1.IsKickable == true)
        {
            StoryOutput(Helper.Insert(Kick_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsKickable == false)
        {
            StoryOutput(Helper.Insert(Kick_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoKill(IFOrderSummary Order)
    {
        bool handled = true;

        if (Order.Object1.IsKillable== true)
        {
            StoryOutput(Helper.Insert(Kill_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsKillable == false)
        {
            StoryOutput(Helper.Insert(Kill_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoBeatWith(IFOrderSummary Order)
    {
        bool handled = true;

        if (Order.Object1.IsBeatable == true && Order.Object2.IsBeatTool == true)
        {
            StoryOutput(Helper.Insert(Beat_With_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsBeatable == true && Order.Object2.IsBeatTool == false)
        {
            StoryOutput(Helper.Insert(Beat_With_Standard_Item_Fail01, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsBeatable == true && Order.Object2.IsBeatTool == false)
        {
            StoryOutput(Helper.Insert(Beat_With_Standard_Item_Fail02, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else
        {
            StoryOutput(Helper.Insert(Beat_With_Standard_Item_Fail03, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoAttackWith(IFOrderSummary Order)
    {
        bool handled = true;

        if (Order.Object1.IsTalkable == true && Order.Object2.IsWeapon == true)
        {
            StoryOutput(Helper.Insert(Attack_With_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsTalkable == true && Order.Object2.IsWeapon == false)
        {
            StoryOutput(Helper.Insert(Attack_With_Standard_Item_Fail01, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsTalkable == true && Order.Object2.IsWeapon == false)
        {
            StoryOutput(Helper.Insert(Attack_With_Standard_Item_Fail02, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else
        {
            StoryOutput(Helper.Insert(Attack_With_Standard_Item_Fail03, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoKillWith(IFOrderSummary Order)
    {
        bool handled = true;

        if (Order.Object1.IsKillable == true && Order.Object2.IsKillTool == true)
        {
            StoryOutput(Helper.Insert(Kill_With_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsKillable == true && Order.Object2.IsKillTool == false)
        {
            StoryOutput(Helper.Insert(Kill_With_Standard_Item_Fail01, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsKillable == true && Order.Object2.IsKillTool == false)
        {
            StoryOutput(Helper.Insert(Kill_With_Standard_Item_Fail02, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else
        {
            StoryOutput(Helper.Insert(Kill_With_Standard_Item_Fail03, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoBrush(IFOrderSummary Order)
    {
        bool handled = true;

        if (Order.Object1.IsBrushable == true)
        {
            StoryOutput(Helper.Insert(Brush_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsBrushable == false)
        {
            StoryOutput(Helper.Insert(Brush_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoBrushWith(IFOrderSummary Order)
    {
        bool handled = true;

        if (Order.Object1.IsBrushable == true && Order.Object2.IsBrushTool == true)
        {
            StoryOutput(Helper.Insert(Brush_With_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsBrushable == true && Order.Object2.IsBrushTool == false)
        {
            StoryOutput(Helper.Insert(Brush_With_Standard_Item_Fail01, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsBrushable == true && Order.Object2.IsBrushTool == false)
        {
            StoryOutput(Helper.Insert(Brush_With_Standard_Item_Fail02, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else
        {
            StoryOutput(Helper.Insert(Brush_With_Standard_Item_Fail03, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoChop(IFOrderSummary Order)
    {
        bool handled = true;
        if (Order.Object1.IsChopable == true)
        {
            StoryOutput(Helper.Insert(Chop_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsChopable == false)
        {
            StoryOutput(Helper.Insert(Chop_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoChopWith(IFOrderSummary Order)
    {
        bool handled = true;

        if (Order.Object1.IsChopable == true && Order.Object2.IsChopTool == true)
        {
            StoryOutput(Helper.Insert(Chop_With_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsChopable == true && Order.Object2.IsChopTool == false)
        {
            StoryOutput(Helper.Insert(Chop_With_Standard_Item_Fail01, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsChopable == true && Order.Object2.IsChopTool == false)
        {
            StoryOutput(Helper.Insert(Chop_With_Standard_Item_Fail02, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else
        {
            StoryOutput(Helper.Insert(Chop_With_Standard_Item_Fail03, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoClean(IFOrderSummary Order)
    {
        bool handled = true;
        if (Order.Object1.IsCleanable== true)
        {
            StoryOutput(Helper.Insert(Clean_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsCleanable == false)
        {
            StoryOutput(Helper.Insert(Clean_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoCleanWith(IFOrderSummary Order)
    {
        bool handled = true;

        if (Order.Object1.IsCleanable == true && Order.Object2.IsCleanTool == true)
        {
            StoryOutput(Helper.Insert(Clean_With_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsCleanable == true && Order.Object2.IsCleanTool == false)
        {
            StoryOutput(Helper.Insert(Clean_With_Standard_Item_Fail01, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsCleanable == true && Order.Object2.IsCleanTool == false)
        {
            StoryOutput(Helper.Insert(Clean_With_Standard_Item_Fail02, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else
        {
            StoryOutput(Helper.Insert(Clean_With_Standard_Item_Fail03, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoCompare(IFOrderSummary Order)
    {
        bool handled = true;

        if (Order.Object1.IsCompareable== true)
        {
            StoryOutput(Helper.Insert(Compare_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsCompareable == false)
        {
            StoryOutput(Helper.Insert(Compare_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoCompareWith(IFOrderSummary Order)
    {
        bool handled = true;

        if (Order.Object1.IsCompareable == true && Order.Object2.IsCompareTarget == true)
        {
            StoryOutput(Helper.Insert(Compare_With_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsCompareable == true && Order.Object2.IsCompareTarget == false)
        {
            StoryOutput(Helper.Insert(Compare_With_Standard_Item_Fail01, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsCompareable == true && Order.Object2.IsCompareTarget == false)
        {
            StoryOutput(Helper.Insert(Compare_With_Standard_Item_Fail02, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else
        {
            StoryOutput(Helper.Insert(Clean_With_Standard_Item_Fail03, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoGoTo(IFOrderSummary Order)
    {
        bool handled = true;

        if (Order.Object1.IsGotoable== true)
        {
            StoryOutput(Helper.Insert(GoTo_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsGotoable == false)
        {
            StoryOutput(Helper.Insert(GoTo_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoGoThrough(IFOrderSummary Order)
    {
        bool handled = true;

        if (Order.Object1.IsGothroughable == true)
        {
            StoryOutput(Helper.Insert(GoThrough_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsGothroughable == false)
        {
            StoryOutput(Helper.Insert(GoThrough_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoGoBehind(IFOrderSummary Order)
    {
        bool handled = true;

        if (Order.Object1.IsGobehindable == true)
        {
            StoryOutput(Helper.Insert(GoBehind_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsGobehindable == false)
        {
            StoryOutput(Helper.Insert(GoBehind_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoSwim(IFOrderSummary Order)
    {
        bool handled = true;
        if (Order.Object1.IsSwimable == true)
        {
            StoryOutput(Helper.Insert(Swim_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsSwimable == false)
        {
            StoryOutput(Helper.Insert(Swim_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoSwimSolo(IFOrderSummary Order)
    {
        bool handled = true;
        StoryOutput(Helper.Insert(Swim_Standard_Fail, Hero));
        handled = true;

        return handled;
    }
    public bool DoMoveWith(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsMoveable == true && Order.Object2.IsMoveTool )
        {
            StoryOutput(Helper.Insert(Move_With_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsMoveable == false)
        {
            StoryOutput(Helper.Insert(Move_With_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsMoveTool == false)
        {
            StoryOutput(Helper.Insert(Move_With_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoTakeWith(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsTakeable == true && Order.Object2.IsTakeTool)
        {
            StoryOutput(Helper.Insert(Take_With_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsTakeable == false)
        {
            StoryOutput(Helper.Insert(Take_With_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsTakeTool == false)
        {
            StoryOutput(Helper.Insert(Take_With_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoPullWith(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsPullable == true && Order.Object2.IsPullTool)
        {
            StoryOutput(Helper.Insert(Pull_With_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsPullable == false)
        {
            StoryOutput(Helper.Insert(Pull_With_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsPullTool == false)
        {
            StoryOutput(Helper.Insert(Pull_With_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoPullTo(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsPullable == true )
        {
            StoryOutput(Helper.Insert(Pull_To_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsPullable == false)
        {
            StoryOutput(Helper.Insert(Pull_To_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoLiftWith(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsPullable == true && Order.Object2.IsLiftTool)
        {
            StoryOutput(Helper.Insert(Lift_With_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsPullable == false)
        {
            StoryOutput(Helper.Insert(Lift_With_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsLiftTool == false)
        {
            StoryOutput(Helper.Insert(Lift_With_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoPryWith(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsPryable  == true && Order.Object2.IsPryTool)
        {
            StoryOutput(Helper.Insert(Pry_With_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsPryable == false)
        {
            StoryOutput(Helper.Insert(Pry_With_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsPryTool == false)
        {
            StoryOutput(Helper.Insert(Pry_With_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoHoldOut(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsHoldoutable == true && Order.Object2.IsHoldoutTarget)
        {
            StoryOutput(Helper.Insert(Hold_Out_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsPullable == false)
        {
            StoryOutput(Helper.Insert(Hold_Out_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsPullTool == false)
        {
            StoryOutput(Helper.Insert(Hold_Out_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoCatchWith(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsCatchable == true && Order.Object2.IsCatchTool)
        {
            StoryOutput(Helper.Insert(Catch_With_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsCatchable == false)
        {
            StoryOutput(Helper.Insert(Catch_With_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsCatchable == false)
        {
            StoryOutput(Helper.Insert(Catch_With_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoCatch(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsCatchable == true )
        {
            StoryOutput(Helper.Insert(Catch_Standard_Item, Hero, Order.Object1, Order.Object2, VT_should));
            handled = true;
        }
        else if (Order.Object2.IsCatchable == false)
        {
            StoryOutput(Helper.Insert(Catch_Standard_Item_Failed, Hero, Order.Object1, Order.Object2, VT_should));
            handled = true;
        }

        return handled;
    }
    public bool DoOpenWith(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsCloseable == true && Order.Object2.IsOpenTool)
        {
            if (Order.Object1.IsClosed == true)
            {
                StoryOutput(Helper.Insert(Open_With_Standard_Item, Hero, Order.Object1, Order.Object2));
                handled = true;
            }
            else
            {
                StoryOutput(Helper.Insert(Open_With_Standard_Item_Failed3, Hero, Order.Object1, Order.Object2));
                handled = true;

            }
        }
        else if (Order.Object1.IsCloseable == false)
        {
            StoryOutput(Helper.Insert(Open_With_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsOpenTool == false)
        {
            StoryOutput(Helper.Insert(Open_With_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoUntie(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsUntieable == true)
        {
            StoryOutput(Helper.Insert(Untie_Standard_Item, Hero, Order.Object1, Order.Object2, VT_should));
            handled = true;
        }
        else if (Order.Object1.IsUntieable == false)
        {
            StoryOutput(Helper.Insert(Untie_Standard_Item_Failed, Hero, Order.Object1, Order.Object2, VT_should));
            handled = true;
        }

        return handled;
    }
    public bool DoTie(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsUntieable == true)
        {
            StoryOutput(Helper.Insert(Tie_Standard_Item, Hero, Order.Object1, Order.Object2, VT_should));
            handled = true;
        }
        else if (Order.Object1.IsUntieable == false)
        {
            StoryOutput(Helper.Insert(Tie_Standard_Item_Failed, Hero, Order.Object1, Order.Object2, VT_should));
            handled = true;
        }

        return handled;
    }
    public bool DoTieWith(IFOrderSummary Order)
    {
        bool handled = true;

        if (Order.Object1.IsTieable && Order.Object2.IsTieTarget )
        {
            StoryOutput(Tie_With_Ok, Hero, Order.Object1, Order.Object2);
            handled = true;
        }
        else if (Order.Object1.IsTieable == false && Order.Object2.IsTieTarget)
        {
            StoryOutput(Tie_With_Fail_Obj1, Hero, Order.Object1, Order.Object2);
            handled = true;
        }
        else if (Order.Object1.IsTieable && Order.Object2.IsTieTarget == false)
        {
            StoryOutput(Tie_With_Fail_Obj2, Hero, Order.Object1, Order.Object2);
            handled = true;
        }
        else
        {
            StoryOutput(Tie_With_Fail_Obj1_2, Hero, Order.Object1, Order.Object2);
            handled = true;

        }
        if (!handled)
        {
            StoryOutput(Tie_With_Fail_General, Hero, Order.Object1, Order.Object2);
            handled = true;
        }

        return handled;
    }
    public bool DoShootWithAt(IFOrderSummary Order)
    {
        bool handled = true;

        if (Order.Object1.IsShootable && Order.Object2.IsShootTarget)
        {
            StoryOutput(Shoot_At_Ok, Hero, Order.Object1, Order.Object2);
            handled = true;
        }
        else if (Order.Object1.IsShootable == false && Order.Object2.IsShootTarget)
        {
            StoryOutput(Shoot_At_Fail_Obj1, Hero, Order.Object1, Order.Object2);
            handled = true;
        }
        else if (Order.Object1.IsShootable && Order.Object2.IsShootTarget == false)
        {
            StoryOutput(Shoot_At_Fail_Obj2, Hero, Order.Object1, Order.Object2);
            handled = true;
        }
        else
        {
            StoryOutput(Shoot_At_Fail_Obj1_2, Hero, Order.Object1, Order.Object2);
            handled = true;

        }
        if (!handled)
        {
            StoryOutput(Shoot_At_Fail_General, Hero, Order.Object1, Order.Object2);
            handled = true;
        }

        return handled;
    }
    public bool DoPress(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsPressable == true)
        {
            StoryOutput(Helper.Insert(Press_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsPressable == false)
        {
            StoryOutput(Helper.Insert(Press_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoTouch(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsTouchable== true)
        {
            StoryOutput(Helper.Insert(Touch_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsTouchable == false)
        {
            StoryOutput(Helper.Insert(Touch_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoTouchWith(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsTouchable== true && Order.Object2.IsTouchTool)
        {
            StoryOutput(Helper.Insert(Touch_With_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsTouchable == false)
        {
            StoryOutput(Helper.Insert(Touch_With_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsTouchTool == false)
        {
            StoryOutput(Helper.Insert(Touch_With_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoRake(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsRakeable== true)
        {
            StoryOutput(Helper.Insert(Rake_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsRakeable == false)
        {
            StoryOutput(Helper.Insert(Rake_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoRakeWith(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsRakeable== true && Order.Object2.IsRakeTool)
        {
            StoryOutput(Helper.Insert(Rake_With_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsRakeable == false)
        {
            StoryOutput(Helper.Insert(Rake_With_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsRakeTool == false)
        {
            StoryOutput(Helper.Insert(Rake_With_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoFillWith(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsFillable == true && Order.Object2.IsFillItem)
        {
            StoryOutput(Helper.Insert(Fill_With_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsFillable == false)
        {
            StoryOutput(Helper.Insert(Fill_With_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsFillItem == false)
        {
            StoryOutput(Helper.Insert(Fill_With_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoFillIn(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object2.IsFillable == true && Order.Object1.IsFillItem)
        {
            StoryOutput(Helper.Insert(Fill_With_Standard_Item, Hero, Order.Object2, Order.Object1));
            handled = true;
        }
        else if (Order.Object2.IsFillable == false)
        {
            StoryOutput(Helper.Insert(Fill_With_Standard_Item_Failed, Hero, Order.Object2, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsFillItem == false)
        {
            StoryOutput(Helper.Insert(Fill_With_Standard_Item_Failed2, Hero, Order.Object2, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoFill(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsFillable == true )
        {
            StoryOutput(Helper.Insert(Fill_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else 
        {
            StoryOutput(Helper.Insert(Fill_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoActivate(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsActivateable== true)
        {
            StoryOutput(Helper.Insert(Activate_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsActivateable == false)
        {
            StoryOutput(Helper.Insert(Activate_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoDeactivate(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsActivateable == true)
        {
            StoryOutput(Helper.Insert(Deactivate_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsActivateable == false)
        {
            StoryOutput(Helper.Insert(Deactivate_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoFire(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsFireable == true)
        {
            StoryOutput(Helper.Insert(Fire_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsFireable == false)
        {
            StoryOutput(Helper.Insert(Fire_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoPour(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsPourable == true)
        {
            StoryOutput(Helper.Insert(Pour_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsPourable == false)
        {
            StoryOutput(Helper.Insert(Pour_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoEmpty(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsPourable== true)
        {
            StoryOutput(Helper.Insert(Empty_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsPourable == false)
        {
            StoryOutput(Helper.Insert(Empty_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoStart(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsStartable == true)
        {
            StoryOutput(Helper.Insert(Start_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsStartable == false)
        {
            StoryOutput(Helper.Insert(Start_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoLieOn(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsLieonable== true)
        {
            StoryOutput(Helper.Insert(Lie_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsLieonable == false)
        {
            StoryOutput(Helper.Insert(Lie_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoSit(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsSitable == true)
        {
            StoryOutput(Helper.Insert(Sit_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsSitable == false)
        {
            StoryOutput(Helper.Insert(Sit_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoSit2(IFOrderSummary Order)
    {
        bool handled = false;

        handled = true;
        StoryOutput(Sit2_Standard_Fail);

        return handled;
    }
    public bool DoSit3(IFOrderSummary Order)
    {
        bool handled = false;

        if( Order.Object1.Id == Hero.Id)
        {
            handled = DoOrder(O_Sit, Order.Object2, null, null);
        }
        else
        { 
            StoryOutput(Helper.Insert(Sit3_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoPourAt(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsPourable== true && Order.Object2.IsPourTarget)
        {
            StoryOutput(Helper.Insert(Pour_At_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsPourable == false)
        {
            StoryOutput(Helper.Insert(Pour_At_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsPourTarget == false)
        {
            StoryOutput(Helper.Insert(Pour_At_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoEmptyAt(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsPourable == true && Order.Object2.IsPourTarget)
        {
            StoryOutput(Helper.Insert(Empty_At_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsPourable == false)
        {
            StoryOutput(Helper.Insert(Empty_At_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsPourTarget == false)
        {
            StoryOutput(Helper.Insert(Empty_At_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoSpreadOn(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsSpreadable == true && Order.Object2.IsSpreadTarget)
        {
            StoryOutput(Helper.Insert(Spread_On_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsSpreadable == false)
        {
            StoryOutput(Helper.Insert(Spread_On_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsSpreadTarget == false)
        {
            StoryOutput(Helper.Insert(Spread_On_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoConnectWith(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsConnectable == true && Order.Object2.IsConnectTarget)
        {
            StoryOutput(Helper.Insert(Connect_With_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsConnectable == false)
        {
            StoryOutput(Helper.Insert(Connect_With_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsConnectTarget == false)
        {
            StoryOutput(Helper.Insert(Connect_With_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoTipAt(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsTipable== true && Order.Object2.IsTipTarget)
        {
            StoryOutput(Helper.Insert(Tip_At_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsTipable == false)
        {
            StoryOutput(Helper.Insert(Tip_At_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsTipTarget == false)
        {
            StoryOutput(Helper.Insert(Tip_At_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoTipIn(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsTipable == true && Order.Object2.IsTipTarget)
        {
            StoryOutput(Helper.Insert(Tip_In_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsTipable == false)
        {
            StoryOutput(Helper.Insert(Tip_In_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsTipTarget == false)
        {
            StoryOutput(Helper.Insert(Tip_In_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoClimbOut(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsClimboutable == true)
        {
            StoryOutput(Helper.Insert(Climb_Out_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsClimboutable == false)
        {
            StoryOutput(Helper.Insert(Climb_Out_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoLeave(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsLeaveable== true)
        {
            StoryOutput(Helper.Insert(Leave_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsLeaveable == false)
        {
            StoryOutput(Helper.Insert(Leave_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoRepair(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsRepairable == true)
        {
            StoryOutput(Helper.Insert(Repair_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsRepairable == false)
        {
            StoryOutput(Helper.Insert(Repair_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoSwitchOn(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsSwitchonable== true)
        {
            StoryOutput(Helper.Insert(Switch_On_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsSwitchonable == false)
        {
            StoryOutput(Helper.Insert(Switch_On_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoSwitchOff(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsSwitchoffable == true)
        {
            StoryOutput(Helper.Insert(Switch_Off_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsSwitchoffable == false)
        {
            StoryOutput(Helper.Insert(Switch_Off_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoStop(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsSwitchoffable == true)
        {
            StoryOutput(Helper.Insert(Stop_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsSwitchoffable == false)
        {
            StoryOutput(Helper.Insert(Stop_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoWipeOff(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsWipeoffable == true)
        {
            StoryOutput(Helper.Insert(Wipe_Off_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsWipeoffable == false)
        {
            StoryOutput(Helper.Insert(Wipe_Off_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoPaddleSolo(IFOrderSummary Order)
    {
        bool handled = false;

        handled = DoPaddleSoloGame(Order);

        if (handled == false)
        {

            StoryOutput(Helper.Insert(Paddle_Solo_Standard, Hero));
        }
        handled = true;

        return handled;
    }
    public bool DoDiveSolo(IFOrderSummary Order)
    {
        bool handled = false;

        handled = DoDiveSoloGame(Order);

        if (handled == false)
        {

            StoryOutput(Helper.Insert(Dive_Solo_Standard, Hero));
        }
        handled = true;

        return handled;
    }
    public bool DoUnmoorSolo(IFOrderSummary Order)
    {
        bool handled = false;

        handled = DoUnmoorSoloGame(Order);

        if (handled == false)
        {

            StoryOutput(Helper.Insert(Unmoor_Solo_Standard, Hero));
        }
        handled = true;

        return handled;
    }
    public bool DoPaddle(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsPaddleable == true)
        {
            StoryOutput(Helper.Insert(Paddle_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsPaddleable == false)
        {
            StoryOutput(Helper.Insert(Paddle_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }


        return handled;
    }
    public bool DoUnmoor(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsPaddleable == true)
        {
            StoryOutput(Helper.Insert(Unmoor_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsPaddleable == false)
        {
            StoryOutput(Helper.Insert(Unmoor_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }


        return handled;
    }
    public bool DoPaddleTo(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsPaddleTarget== true)
        {
            StoryOutput(Helper.Insert(Paddle_To_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsPaddleTarget == false)
        {
            StoryOutput(Helper.Insert(Paddle_To_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }


        return handled;
    }

    public bool DoWrap(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsWrapTarget == true)
        {
            StoryOutput(Helper.Insert(Wrap_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsWrapTarget == false)
        {
            StoryOutput(Helper.Insert(Wrap_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }


        return handled;
    }
    public bool DoWrapAround(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsWrapable == true && Order.Object2.IsWrapTarget)
        {
            StoryOutput(Helper.Insert(Wrap_Around_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsWrapable == false)
        {
            StoryOutput(Helper.Insert(Wrap_Around_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsWrapTarget == false)
        {
            StoryOutput(Helper.Insert(Wrap_Around_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoWrapAround2(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object2.IsWrapable == true && Order.Object1.IsWrapTarget)
        {
            StoryOutput(Helper.Insert(Wrap_Around_Standard_Item, Hero, Order.Object2, Order.Object1));
            handled = true;
        }
        else if (Order.Object2.IsWrapable == false)
        {
            StoryOutput(Helper.Insert(Wrap_Around_Standard_Item_Failed, Hero, Order.Object2, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsWrapTarget == false)
        {
            StoryOutput(Helper.Insert(Wrap_Around_Standard_Item_Failed2, Hero, Order.Object2, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoWrapIn(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object2.IsWrapable == true && Order.Object1.IsWrapTarget)
        {
            StoryOutput(Helper.Insert(Wrap_Around_Standard_Item, Hero, Order.Object2, Order.Object1));
            handled = true;
        }
        else if (Order.Object2.IsWrapable == false)
        {
            StoryOutput(Helper.Insert(Wrap_Around_Standard_Item_Failed, Hero, Order.Object2, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsWrapTarget == false)
        {
            StoryOutput(Helper.Insert(Wrap_Around_Standard_Item_Failed2, Hero, Order.Object2, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoTurn(IFOrderSummary Order)
    {
        bool handled = false;

        if( Order.Object1.Id == Hero.Id )
        {
            handled = DoOrder(O_Turn_Solo, null, null, null);
        }

        else if (Order.Object1.IsTurnable == true)
        {
            StoryOutput(Helper.Insert(Turn_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsTurnable == false)
        {
            StoryOutput(Helper.Insert(Turn_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoTwist(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsTwistable == true)
        {
            StoryOutput(Helper.Insert(Twist_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsTwistable == false)
        {
            StoryOutput(Helper.Insert(Twist_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoTurnOn(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsTurnonable == true)
        {
            StoryOutput(Helper.Insert(Turn_On_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsTurnonable == false)
        {
            StoryOutput(Helper.Insert(Turn_On_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoRemoveFrom(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsRemoveable == true && Order.Object2.IsRemoveSource )
        {
            StoryOutput(Helper.Insert(Remove_From_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsRemoveable == false)
        {
            StoryOutput(Helper.Insert(Remove_From_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsRemoveSource == false)
        {
            StoryOutput(Helper.Insert(Remove_From_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoPullFrom(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsPullable == true && Order.Object2.IsPullSource)
        {
            StoryOutput(Helper.Insert(Pull_From_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsPullable  == false)
        {
            StoryOutput(Helper.Insert(Pull_From_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsPullSource == false)
        {
            StoryOutput(Helper.Insert(Pull_From_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }


        return handled;
    }
    public bool DoDive(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsDiveable== true)
        {
            StoryOutput(Helper.Insert(Dive_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsDiveable == false)
        {
            StoryOutput(Helper.Insert(Dive_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoDipIn(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsDipable == true && Order.Object2.IsDipTarget)
        {
            StoryOutput(Helper.Insert(Dip_In_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsDipable == false)
        {
            StoryOutput(Helper.Insert(Dip_In_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsDipTarget == false)
        {
            StoryOutput(Helper.Insert(Dip_In_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }


        return handled;
    }
    public bool DoCoverWith(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsCoverable == true && Order.Object2.IsCoverTool)
        {
            StoryOutput(Helper.Insert(Cover_With_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsCoverable == false)
        {
            StoryOutput(Helper.Insert(Cover_With_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsCoverTool == false)
        {
            StoryOutput(Helper.Insert(Cover_With_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoSealWith(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsCoverable == true && Order.Object2.IsCoverTool)
        {
            StoryOutput(Helper.Insert(Cover_With_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsCoverable == false)
        {
            StoryOutput(Helper.Insert(Cover_With_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsCoverTool == false)
        {
            StoryOutput(Helper.Insert(Cover_With_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoShineAt2(IFOrderSummary Order)
    {
        return (DoOrder(O_Shine_At, Order.Object2, Order.Object1, null));
    }
    public bool DoShineAt(IFOrderSummary Order)
    {
        bool handled = true;

        if (Order.Object1.IsShineable && Order.Object2.IsShineTarget)
        {
            StoryOutput(Shine_At_Ok, Hero, Order.Object1, Order.Object2);
            handled = true;
        }
        else if (Order.Object1.IsShineable == false && Order.Object2.IsShineTarget)
        {
            StoryOutput(Shine_At_Fail_Obj1, Hero, Order.Object1, Order.Object2);
            handled = true;
        }
        else if (Order.Object1.IsShineable && Order.Object2.IsShineTarget == false)
        {
            StoryOutput(Shine_At_Fail_Obj2, Hero, Order.Object1, Order.Object2);
            handled = true;
        }
        else
        {
            StoryOutput(Shine_At_Fail_Obj1_2, Hero, Order.Object1, Order.Object2);
            handled = true;

        }
        if (!handled)
        {
            StoryOutput(Shine_At_Fail_General, Hero, Order.Object1, Order.Object2);
            handled = true;
        }

        return handled;
    }
    public bool DoShine(IFOrderSummary Order)
    {
        bool handled = true;

        if (Order.Object1.IsShineTarget)
        {
            handled = DoShineGame(Order);
        }
        else 
        {
            StoryOutput(Shine_Fail, Hero, Order.Object1);
            handled = true;
        }

        return handled;
    }
    public bool DoIlluminateWith(IFOrderSummary Order)
    {
        bool handled = true;

        if (Order.Object1.IsShineTarget && Order.Object2.IsShineable)
        {
            DoOrder(O_Shine_At, Order.Object2, Order.Object1, null);

            handled = true;
        }
        else if (Order.Object1.IsShineTarget == false && Order.Object2.IsShineable)
        {
            StoryOutput(Shine_At_Fail_Obj1, Hero, Order.Object2, Order.Object1);
            handled = true;
        }
        else if (Order.Object1.IsShineTarget && Order.Object2.IsShineable == false)
        {
            StoryOutput(Shine_At_Fail_Obj2, Hero, Order.Object2, Order.Object1);
            handled = true;
        }
        else
        {
            StoryOutput(Shine_At_Fail_Obj1_2, Hero, Order.Object2, Order.Object1);
            handled = true;

        }
        if (!handled)
        {
            StoryOutput(Shine_At_Fail_General, Hero, Order.Object2, Order.Object1);
            handled = true;
        }

        return handled;
    }
    public bool DoSleepSolo(IFOrderSummary Order)
    {
        bool handled = false;

        handled = DoSleepSoloGame(Order);

        if (handled == false)
        {

            StoryOutput(Helper.Insert(Sleep_Solo_Standard, Hero));
        }
        handled = true;

        return handled;
    }
    public bool DoTurnSolo(IFOrderSummary Order)
    {
        bool handled = false;

        handled = DoTurnSoloGame(Order);

        if (handled == false)
        {

            StoryOutput(Helper.Insert(Turn_Solo_Standard, Hero));
        }
        handled = true;

        return handled;
    }
    public bool DoDanceSolo(IFOrderSummary Order)
    {
        bool handled = false;

        handled = DoDanceSoloGame(Order);

        if (handled == false)
        {

            StoryOutput(Helper.Insert(Dance_Solo_Standard, Hero));
        }
        handled = true;

        return handled;
    }
    public bool DoStompSolo(IFOrderSummary Order)
    {
        bool handled = false;

        handled = DoStompSoloGame(Order);

        if (handled == false)
        {

            StoryOutput(Helper.Insert(Stomp_Solo_Standard, Hero));
        }
        handled = true;

        return handled;
    }
    public bool DoDanceWith(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsDanceable== true)
        {
            StoryOutput(Helper.Insert(Dance_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsDanceable == false)
        {
            StoryOutput(Helper.Insert(Dance_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoGreaseWith(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object2.IsGreaseable == true && Order.Object1.IsGreaseTarget)
        {
            StoryOutput(Helper.Insert(Grease_With_Standard_Item, Hero, Order.Object2, Order.Object1));
            handled = true;
        }
        else if (Order.Object2.IsGreaseable == false)
        {
            StoryOutput(Helper.Insert(Grease_With_Standard_Item_Failed, Hero, Order.Object2, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsGreaseTarget == false)
        {
            StoryOutput(Helper.Insert(Grease_With_Standard_Item_Failed2, Hero, Order.Object2, Order.Object1));
            handled = true;
        }


        return handled;
    }
    public bool DoRepairWith(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object2.IsRepairable == true && Order.Object1.IsRepairTool)
        {
            StoryOutput(Helper.Insert(Repair_With_Standard_Item, Hero, Order.Object2, Order.Object1));
            handled = true;
        }
        else if (Order.Object2.IsRepairable == false)
        {
            StoryOutput(Helper.Insert(Repair_With_Standard_Item_Failed, Hero, Order.Object2, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsRepairTool == false)
        {
            StoryOutput(Helper.Insert(Repair_With_Standard_Item_Failed2, Hero, Order.Object2, Order.Object1));
            handled = true;
        }


        return handled;
    }
    public bool DoGreaseAt(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsGreaseable == true && Order.Object2.IsGreaseTarget)
        {
            StoryOutput(Helper.Insert(Grease_With_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsGreaseable == false)
        {
            StoryOutput(Helper.Insert(Grease_With_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsGreaseTarget == false)
        {
            StoryOutput(Helper.Insert(Grease_With_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }


        return handled;
    }
    public bool DoBow(IFOrderSummary Order)
    {
        bool handled = false;

        handled = DoBowSoloGame(Order);

        if (handled == false)
        {

            StoryOutput(Helper.Insert(Bow_Solo_Standard, Hero));
        }
        handled = true;

        return handled;
    }
    public bool DoBow2(IFOrderSummary Order)
    {
        bool handled = false;

        if( Order.ObjectId1 == Hero.Id )
        {
            handled = DoOrder(O_Bow, null, null, null);

        }
        else
        {
            StoryOutput(Helper.Insert(Bow_Solo_Standard_Fail, Hero, Order.Object1));
        }
        handled = true;

        return handled;
    }
    public bool DoClap(IFOrderSummary Order)
    {
        bool handled = false;

        handled = DoClapSoloGame(Order);

        if (handled == false)
        {

            StoryOutput(Helper.Insert(Clap_Solo_Standard, Hero));
        }
        handled = true;

        return handled;
    }
    public bool DoClapIn(IFOrderSummary Order)
    {
        bool handled = false;

        handled = DoClapInSoloGame(Order);

        if (handled == false)
        {

            StoryOutput(Helper.Insert(Clap_Solo_Standard_Fail, Hero, Order.Object1 ));
        }
        handled = true;

        return handled;
    }
    public bool DoPlugIn(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object2.IsPlugable == true && Order.Object1.IsPlugItem)
        {
            StoryOutput(Helper.Insert(Plug_In_Standard_Item, Hero, Order.Object2, Order.Object1));
            handled = true;
        }
        else if (Order.Object2.IsPlugable == false)
        {
            StoryOutput(Helper.Insert(Plug_In_Standard_Item_Failed, Hero, Order.Object2, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsPlugItem == false)
        {
            StoryOutput(Helper.Insert(Plug_In_Standard_Item_Failed2, Hero, Order.Object2, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoPlugWith(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsPlugable == true && Order.Object2.IsPlugItem)
        {
            StoryOutput(Helper.Insert(Plug_With_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsFillable == false)
        {
            StoryOutput(Helper.Insert(Plug_With_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsFillItem == false)
        {
            StoryOutput(Helper.Insert(Plug_With_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoSitOn(IFOrderSummary Order)
    {
        bool handled = false;

        handled = DoSit(Order);
        /*
        if (Order.Object1.IsSitable == true)
        {
            Hero.IsSeated = true;
            StoryOutput(Helper.Insert(Sit_On_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsSitable == false)
        {
            StoryOutput(Helper.Insert(Sit_On_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }
        */
        return handled;
    }
    public bool DoPourIn(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsPourable == true && Order.Object2.IsPourTarget)
        {
            StoryOutput(Helper.Insert(Pour_In_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsPourable == false)
        {
            StoryOutput(Helper.Insert(Pour_In_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsPourTarget == false)
        {
            StoryOutput(Helper.Insert(Pour_In_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoEmptyIn(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsPourable == true && Order.Object2.IsPourTarget)
        {
            StoryOutput(Helper.Insert(Empty_In_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsPourable == false)
        {
            StoryOutput(Helper.Insert(Empty_In_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsPourTarget == false)
        {
            StoryOutput(Helper.Insert(Empty_In_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoStuffIn(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object2.IsStuffable == true && Order.Object1.IsStuffTarget)
        {
            StoryOutput(Helper.Insert(Stuff_In_Standard_Item, Hero, Order.Object2, Order.Object1));
            handled = true;
        }
        else if (Order.Object2.IsStuffable == false)
        {
            StoryOutput(Helper.Insert(Stuff_In_Standard_Item_Failed, Hero, Order.Object2, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsStuffTarget== false)
        {
            StoryOutput(Helper.Insert(Stuff_In_Standard_Item_Failed2, Hero, Order.Object2, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoPullOutOf(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object2.IsPullable == true && Order.Object1.IsHere)
        {
            StoryOutput(Helper.Insert(Pull_Out_Of_Standard_Item, Hero, Order.Object2, Order.Object1));
            handled = true;
        }
        else if (Order.Object2.IsPullable == false)
        {
            StoryOutput(Helper.Insert(Pull_Out_Of_Standard_Item_Failed, Hero, Order.Object2, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsHere == false)
        {
            StoryOutput(Helper.Insert(Pull_Out_Of_Standard_Item_Failed2, Hero, Order.Object2, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoPullOut(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsPullable == true)
        {
            StoryOutput(Helper.Insert(Pull_Out_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsPullable == false)
        {
            StoryOutput(Helper.Insert(Pull_Out_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoSleep(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsSleepable == true)
        {
            StoryOutput(Helper.Insert(Sleep_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsSleepable == false)
        {
            StoryOutput(Helper.Insert(Sleep_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoPluck(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsPluckable == true)
        {
            StoryOutput(Helper.Insert(Pluck_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsPluckable == false)
        {
            StoryOutput(Helper.Insert(Pluck_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoLift(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsLiftable == true)
        {
            StoryOutput(Helper.Insert(Lift_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsLiftable == false)
        {
            StoryOutput(Helper.Insert(Lift_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoPry(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsPryable == true)
        {
            StoryOutput(Helper.Insert(Pry_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsPryable == false)
        {
            StoryOutput(Helper.Insert(Pry_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoSmoke(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsSmokeable == true)
        {
            StoryOutput(Helper.Insert(Smoke_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsSmokeable == false)
        {
            StoryOutput(Helper.Insert(Smoke_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoNoteLoc(IFOrderSummary Order)
    {
        bool handled = true;

        if (GG.ParseComment != null && GG.ParseComment.Length == 0)
            GG.ParseComment = null;

        Hero.Location.Note = GG.ParseComment;
        if( GG.ParseComment == null)
        {
            StoryOutput(IFGame.Note_Deleted);
        }
        else
        {
            StoryOutput(IFGame.Note_Noted);

        }

        return handled;
    }
    public bool DoNoteItem(IFOrderSummary Order)
    {
        bool handled = true;

        if (GG.ParseComment != null && GG.ParseComment.Length == 0)
            GG.ParseComment = null;

        Order.Object1.Note = GG.ParseComment;
        if (GG.ParseComment == null)
        {
            StoryOutput(IFGame.Note_Deleted);
        }
        else
        {
            StoryOutput(IFGame.Note_Noted);

        }

        return handled;
    }
    public bool DoNoteMe(IFOrderSummary Order)
    {
        bool handled = true;

        if (GG.ParseComment != null && GG.ParseComment.Length == 0)
            GG.ParseComment = null;

        Hero.Note = GG.ParseComment;
        if (GG.ParseComment == null)
        {
            StoryOutput(IFGame.Note_Deleted);
        }
        else
        {
            StoryOutput(IFGame.Note_Noted);

        }

        return handled;
    }
    public bool DoStroke(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsStrokeable == true)
        {
            StoryOutput(Helper.Insert(Stroke_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsSmokeable == false)
        {
            StoryOutput(Helper.Insert(Stroke_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoGetOut(IFOrderSummary Order)
    {
        bool handled = false;

        handled = DoGetOutGame(Order);
        if (handled == false)
        {

            StoryOutput(Helper.Insert(Get_Out_Solo_Standard, Hero));
        }
        handled = true;
        return handled;
    }

    public bool DoStandUp(IFOrderSummary Order)
    {
        bool handled = false;

        if (handled == false)
        {
            if( Hero.IsSeated == true)
            {
                StoryOutput(Helper.Insert(Get_Up_Solo_Standard, Hero));
                Hero.IsSeated = false;
            }
            else
            {
                StoryOutput(Helper.Insert(Get_Up_Solo_Standard_Fail, Hero));

            }
        }
        handled = true;

        return handled;
    }
    public bool DoSurface(IFOrderSummary Order)
    {
        bool handled = false;

        handled = DoSurfaceGame(Order);

        if (handled == false)
        {

            StoryOutput(Helper.Insert(Surface_Solo_Standard, Hero));
        }
        handled = true;

        return handled;
    }
    public bool DoChargeWith(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsLoadable == true && Order.Object2.IsLoadTool)
        {
            StoryOutput(Helper.Insert(Load_With_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsLoadable == false)
        {
            StoryOutput(Helper.Insert(Load_With_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsLoadTool == false)
        {
            StoryOutput(Helper.Insert(Load_With_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoScatterAt(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsScatterable == true && Order.Object2.IsScatterTarget)
        {
            StoryOutput(Helper.Insert(Scatter_At_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsScatterable == false)
        {
            StoryOutput(Helper.Insert(Scatter_At_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsScatterTarget == false)
        {
            StoryOutput(Helper.Insert(Scatter_At_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoRubWith(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object2.IsRubable== true && Order.Object1.IsRubTarget)
        {
            StoryOutput(Helper.Insert(Rub_With_Standard_Item, Hero, Order.Object2, Order.Object1));
            handled = true;
        }
        else if (Order.Object2.IsRubable == false)
        {
            StoryOutput(Helper.Insert(Rub_With_Standard_Item_Failed, Hero, Order.Object2, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsRubTarget == false)
        {
            StoryOutput(Helper.Insert(Rub_With_Standard_Item_Failed2, Hero, Order.Object2, Order.Object1));
            handled = true;
        }


        return handled;
    }
    public bool DoRubAt(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsRubable == true && Order.Object2.IsRubTarget)
        {
            StoryOutput(Helper.Insert(Rub_With_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsRubable == false)
        {
            StoryOutput(Helper.Insert(Rub_With_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsRubTarget == false)
        {
            StoryOutput(Helper.Insert(Rub_With_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }


        return handled;
    }
    public bool DoBreakWith(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsBreakable == true && Order.Object2.IsBreakTool)
        {
            StoryOutput(Helper.Insert(Break_With_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsBreakable == false)
        {
            StoryOutput(Helper.Insert(Break_With_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsBreakTool == false)
        {
            StoryOutput(Helper.Insert(Break_With_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }


        return handled;
    }
    public bool DoPourSolo(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsPourable == true)
        {
            StoryOutput(Helper.Insert(Pour_Solo_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsPourable == false)
        {
            StoryOutput(Helper.Insert(Pour_Solo_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoEmptySolo(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsPourable == true)
        {
            StoryOutput(Helper.Insert(Empty_Solo_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsPourable == false)
        {
            StoryOutput(Helper.Insert(Empty_Solo_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoTipSolo(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsTipable == true)
        {
            StoryOutput(Helper.Insert(Tip_Solo_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsTipable == false)
        {
            StoryOutput(Helper.Insert(Tip_Solo_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoHelp(IFOrderSummary Order)
    {
        bool handled = false;

        handled = DoHelpGame(Order);

        if (handled == false)
        {

            StoryOutput(Helper.Insert(Help_Failed, Hero));
        }
        handled = true;

        return handled;
    }
    public bool DoShake(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsShakeable== true)
        {
            StoryOutput(Helper.Insert(Shake_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsShakeable == false)
        {
            StoryOutput(Helper.Insert(Shake_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }


        return handled;
    }
    public bool DoBite(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsBiteable == true)
        {
            StoryOutput(Helper.Insert(Bite_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsBiteable == false)
        {
            StoryOutput(Helper.Insert(Bite_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }


        return handled;
    }
    public bool DoDigUp(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsDigupable == true)
        {
            StoryOutput(Helper.Insert(Dig_Up_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsDigupable == false)
        {
            StoryOutput(Helper.Insert(Dig_Up_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }


        return handled;
    }
    public bool DoLever(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsLeverable == true)
        {
            StoryOutput(Helper.Insert(Lever_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsLeverable == false)
        {
            StoryOutput(Helper.Insert(Lever_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }


        return handled;
    }
    public bool DoSoak(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsSoakable == true)
        {
            StoryOutput(Helper.Insert(Soak_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsSoakable == false)
        {
            StoryOutput(Helper.Insert(Soak_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }


        return handled;
    }
    public bool DoSpear(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsSpearable == true)
        {
            StoryOutput(Helper.Insert(Spear_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsSpearable == false)
        {
            StoryOutput(Helper.Insert(Spear_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }


        return handled;
    }
    public bool DoPole( IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsPoleTool == true)
        {
            StoryOutput(Helper.Insert(Pole_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsPoleTool == false)
        {
            StoryOutput(Helper.Insert(Pole_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }


        return handled;
    }
    public bool DoPole2(IFOrderSummary Order)
    {
        bool handled = false;

        if( Order.Object1.Id == Hero.Id )
        {
            handled = DoOrder(O_Pole, Order.Object2, null, null);
        }
        else
        {
            StoryOutput(Helper.Insert(Pole2_Standard_Item_Fail, Hero, Order.Object1));

        }


        return handled;
    }
    public bool DoBlow(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsBlowable == true)
        {
            StoryOutput(Helper.Insert(Blow_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsBlowable == false)
        {
            StoryOutput(Helper.Insert(Blow_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }


        return handled;
    }
    public bool DoPlay(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsPlayable == true)
        {
            StoryOutput(Helper.Insert(Play_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsBlowable == false)
        {
            StoryOutput(Helper.Insert(Play_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }


        return handled;
    }
    public bool DoYoho(IFOrderSummary Order)
    {
        bool handled = false;

        handled = DoYohoGame(Order);

        if (handled == false)
        {

            StoryOutput(Helper.Insert(Yoho_Failed, Hero));
        }
        handled = true;

        return handled;
    }
    public bool DoEnterSolo(IFOrderSummary Order)
    {
        bool handled = false;

        handled = DoEnterGame(Order);

        if (handled == false)
        {

            StoryOutput(Helper.Insert(Enter_Failed, Hero));
        }
        handled = true;

        return handled;
    }
    public bool DoPray(IFOrderSummary Order)
    {
        bool handled = false;

        handled = DoPrayGame(Order);

        if (handled == false)
        {

            StoryOutput(Helper.Insert(Pray_Failed, Hero));
        }
        handled = true;

        return handled;
    }
    public bool DoSing(IFOrderSummary Order)
    {
        bool handled = false;

        handled = DoSingGame(Order);

        if (handled == false)
        {

            StoryOutput(Helper.Insert(Sing_Failed, Hero));
        }
        handled = true;

        return handled;
    }
    public bool DoRemember(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1 == null || Order.Object1.Id == Hero.Id)
        {

            handled = DoRememberGame(Order);

            if (handled == false)
            {

                StoryOutput(Helper.Insert(Remember_Failed, Hero));
            }
            handled = true;
        }
        else
        {
            StoryOutput(Helper.Insert(Remember_Failed2, Hero));

        }
        return handled;
    }

    public bool DoMap( IFOrderSummary Order )
    {
        bool handled = false;


        if (_showMap != null)
        {
            StoryOutput(Map_Start);

            _showMap();
        }
        handled = true;
        return handled;
    }
    public bool DoTranscript(IFOrderSummary Order)
    {
        bool handled = true;

        string output = "";

        if (GS.ReplayRunning != ReplayRunningModes.none) return false;

        SaveTranscript(ref output);

        if( _writeTranscript != null )
        {
            _writeTranscript("transcript.txt", output);
        }

        StoryOutput(Transcript_Written);

        return handled;
    }
    public bool DoShareTranscript(IFOrderSummary Order)
    {
        bool handled = true;

        IFDialog ifd = ShareRequest(null, null);

        if (_dialogPlayer != null)
        {
            _dialogPlayer(ifd, true);
        }
        return handled;
    }
    public bool DoShareTranscriptFinal(ID Id)
    {
        bool handled = true;

        string output = "";

        if (GS.ReplayRunning != ReplayRunningModes.none) return false;

        SaveTranscript(ref output);
        SaveTranscriptServer(output, GG.PlayerName);

        StoryOutput(Transcript_Shared);

        return handled;
    }
    public bool DoLeverWith(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsLeverable == true && Order.Object2.IsLeverTool)
        {
            StoryOutput(Helper.Insert(Lever_With_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsLeverable == false)
        {
            StoryOutput(Helper.Insert(Lever_With_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsLeverTool == false)
        {
            StoryOutput(Helper.Insert(Lever_With_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoSoakWith(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsSoakable == true && Order.Object2.IsSoakTool)
        {
            StoryOutput(Helper.Insert(Soak_With_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsSoakable == false)
        {
            StoryOutput(Helper.Insert(Soak_With_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsSoakTool == false)
        {
            StoryOutput(Helper.Insert(Pull_With_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoSpearWith(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsSpearable == true && Order.Object2.IsSpearTool)
        {
            StoryOutput(Helper.Insert(Spear_With_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsSpearable == false)
        {
            StoryOutput(Helper.Insert(Spear_With_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsSpearTool == false)
        {
            StoryOutput(Helper.Insert(Spear_With_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoPushUnder(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsPushunderable == true && Order.Object2.IsPushunderItem )
        {
            StoryOutput(Helper.Insert(Push_Under_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsPushunderable == false)
        {
            StoryOutput(Helper.Insert(Push_Under_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsPushunderItem == false)
        {
            StoryOutput(Helper.Insert(Push_Under_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoCharge(IFOrderSummary Order)
    {
        bool handled = true;

        if (Order.Object1.IsLoadable == true)
        {
            StoryOutput(Helper.Insert(Charge_Standard_Item, Hero, Order.Object1));
            handled = true;
        }
        else if (Order.Object1.IsLoadable == false)
        {
            StoryOutput(Helper.Insert(Charge_Standard_Item_Failed, Hero, Order.Object1));
            handled = true;
        }

        return handled;
    }
    public bool DoStretchBetween(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsStretchable == true && Order.Object2.IsStretchTarget )
        {
            StoryOutput(Helper.Insert(Stretch_Between_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsStretchable == false)
        {
            StoryOutput(Helper.Insert(Stretch_Between_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsStretchTarget == false)
        {
            StoryOutput(Helper.Insert(Stretch_Between_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoStretchOver(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsStretchable == true && Order.Object2.IsStretchTarget)
        {
            StoryOutput(Helper.Insert(Stretch_Over_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsStretchable == false)
        {
            StoryOutput(Helper.Insert(Stretch_Over_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsStretchTarget == false)
        {
            StoryOutput(Helper.Insert(Stretch_Over_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
    public bool DoPlantIn(IFOrderSummary Order)
    {
        bool handled = false;

        if (Order.Object1.IsPlantable == true && Order.Object2.IsPlantTarget )
        {
            StoryOutput(Helper.Insert(Plant_In_Standard_Item, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object1.IsPlantable == false)
        {
            StoryOutput(Helper.Insert(Plant_In_Standard_Item_Failed, Hero, Order.Object1, Order.Object2));
            handled = true;
        }
        else if (Order.Object2.IsPlantTarget == false)
        {
            StoryOutput(Helper.Insert(Plant_In_Standard_Item_Failed2, Hero, Order.Object1, Order.Object2));
            handled = true;
        }

        return handled;
    }
}
