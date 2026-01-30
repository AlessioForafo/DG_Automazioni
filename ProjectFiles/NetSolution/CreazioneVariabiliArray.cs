#region Using directives
using System;
using UAManagedCore;
using OpcUa = UAManagedCore.OpcUa;
using FTOptix.UI;
using FTOptix.HMIProject;
using FTOptix.NetLogic;
using FTOptix.NativeUI;
using FTOptix.Retentivity;
using FTOptix.CoreBase;
using FTOptix.Core;
using FTOptix.Store;
using FTOptix.ODBCStore;
using FTOptix.WebUI;
#endregion

public class CreazioneVariabiliArray : BaseNetLogic
{
    [ExportMethod]
    public void CreazioneArray()
    {
        // Insert code to be executed by the method
        uint[] dimensione = new uint[1];
        dimensione[0] = 10;
        var mioArray = InformationModel.MakeVariable("ArrayTest", OpcUa.DataTypes.String,dimensione);
        Project.Current.Get("Model").Add(mioArray);
    }
}
