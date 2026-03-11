#region Using directives
using System;
using UAManagedCore;
using OpcUa = UAManagedCore.OpcUa;
using FTOptix.UI;
using FTOptix.HMIProject;
using FTOptix.NativeUI;
using FTOptix.Retentivity;
using FTOptix.CoreBase;
using FTOptix.Core;
using FTOptix.NetLogic;
#endregion

public class RuntimeNetLogic1 : BaseNetLogic
{
    public override void Start()
    {
        // Insert code to be executed when the user-defined logic is started
    }

    public override void Stop()
    {
        // Insert code to be executed when the user-defined logic is stopped
    }

    [ExportMethod]
    public void stampaValoriAlias()
    {
        var mioAlias = LogicObject.GetAlias("AliasPLC");
        if (mioAlias != null)
        {
            var puntatore = InformationModel.Get(mioAlias.NodeId);
            Log.Info("La struttura puntatata è: " + puntatore.BrowseName);
            
            

            if (puntatore != null)
            {
                //per accedere ad una singola variabile presente nella struttura puntatata dall'alias
                Log.Info(puntatore.GetVariable("Variable1").Value);

                //per iterare tra tutte le variabili presenti nella struttura puntata dall'alias
                foreach (IUAVariable item in puntatore.Children)
                {
                    Log.Info(item.BrowseName + " = " + item.Value);
                }
            }
        }
    }
}
