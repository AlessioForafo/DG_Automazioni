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

public class CreaDataGrid : BaseNetLogic
{
    public override void Start()
    {
        // Insert code to be executed when the user-defined logic is started
        var miaGrigia = InformationModel.Make<DataGrid>("MiaGriglia");
        miaGrigia.HorizontalAlignment = HorizontalAlignment.Stretch;
        miaGrigia.Height = 200;
        miaGrigia.Model = Project.Current.Get("DataStores/ODBCDatabase1").NodeId;
        miaGrigia.Query = "SELECT * FROM B_Tbl_CambioRicetta";
        var miaColonna = InformationModel.Make<DataGridColumn>("Colonna1");
        miaColonna.Title = "ID";
        miaColonna.OrderBy = "{Item}/ID";
                    

        var myDataItemTemplate = InformationModel.Make<DataGridLabelItemTemplate>("DataItemTemplate");
        IUAVariable link = InformationModel.MakeVariable<DynamicLink>("TextLink", FTOptix.Core.DataTypes.NodePath);
        link.Value = "{Item}/ID";
        myDataItemTemplate.GetVariable("Text").Refs.AddReference(FTOptix.CoreBase.ReferenceTypes.HasDynamicLink, link);

        miaColonna.DataItemTemplate = myDataItemTemplate;
        miaGrigia.Columns.Add(miaColonna);

        Owner.Add(miaGrigia);
    }

    public override void Stop()
    {
        // Insert code to be executed when the user-defined logic is stopped
    }
}
