using Xunit;

namespace SharingIsCaring.Tests;

public class ShipmentTrackerTests
{
    #region N - Creates new shipment with initial status CR01

    [Fact]
    public void N_Creates_Shipment_With_Status_CR01()
    {
        var tracker = new ShipmentTracker();

        tracker.N("SHP-001");

        Assert.Equal("CR01", tracker.G("SHP-001"));
    }

    [Fact]
    public void N_Returns_True_When_Shipment_Created()
    {
        var tracker = new ShipmentTracker();

        var result = tracker.N("SHP-001");

        Assert.True(result);
    }

    [Fact]
    public void N_Returns_False_When_Shipment_Already_Exists()
    {
        var tracker = new ShipmentTracker();
        tracker.N("SHP-001");

        var result = tracker.N("SHP-001");

        Assert.False(result);
    }

    #endregion

    #region G - Gets current status (null if not found)

    [Fact]
    public void G_Returns_Null_When_Shipment_Does_Not_Exist()
    {
        var tracker = new ShipmentTracker();

        var status = tracker.G("UNKNOWN");

        Assert.Null(status);
    }

    #endregion

    #region M - Moves shipment to new status if transition is valid

    [Fact]
    public void M_Returns_False_When_Shipment_Does_Not_Exist()
    {
        var tracker = new ShipmentTracker();

        var result = tracker.M("UNKNOWN", "VL02");

        Assert.False(result);
    }

    [Fact]
    public void M_Returns_False_When_Transition_Not_Allowed()
    {
        var tracker = new ShipmentTracker();
        tracker.N("SHP-001");

        var result = tracker.M("SHP-001", "DL10");

        Assert.False(result);
        Assert.Equal("CR01", tracker.G("SHP-001"));
    }

    #endregion

    #region CR01 - Created (initial state)

    [Fact]
    public void M_Can_Transition_From_CR01_To_VL02()
    {
        var tracker = new ShipmentTracker();
        tracker.N("SHP-001");

        var result = tracker.M("SHP-001", "VL02");

        Assert.True(result);
        Assert.Equal("VL02", tracker.G("SHP-001"));
    }

    [Fact]
    public void M_Can_Transition_From_CR01_To_RJ03()
    {
        var tracker = new ShipmentTracker();
        tracker.N("SHP-001");

        var result = tracker.M("SHP-001", "RJ03");

        Assert.True(result);
        Assert.Equal("RJ03", tracker.G("SHP-001"));
    }

    #endregion

    #region VL02 - Validated

    [Fact]
    public void M_Can_Transition_From_VL02_To_AP04()
    {
        var tracker = new ShipmentTracker();
        tracker.N("SHP-001");
        tracker.M("SHP-001", "VL02");

        var result = tracker.M("SHP-001", "AP04");

        Assert.True(result);
        Assert.Equal("AP04", tracker.G("SHP-001"));
    }

    [Fact]
    public void M_Can_Transition_From_VL02_To_RJ03()
    {
        var tracker = new ShipmentTracker();
        tracker.N("SHP-001");
        tracker.M("SHP-001", "VL02");

        var result = tracker.M("SHP-001", "RJ03");

        Assert.True(result);
        Assert.Equal("RJ03", tracker.G("SHP-001"));
    }

    #endregion

    #region RJ03 - Rejected (can be resubmitted)

    [Fact]
    public void M_Can_Transition_From_RJ03_Back_To_CR01()
    {
        var tracker = new ShipmentTracker();
        tracker.N("SHP-001");
        tracker.M("SHP-001", "RJ03");

        var result = tracker.M("SHP-001", "CR01");

        Assert.True(result);
        Assert.Equal("CR01", tracker.G("SHP-001"));
    }

    #endregion

    #region AP04 - Approved

    [Fact]
    public void M_Can_Transition_From_AP04_To_PK05()
    {
        var tracker = new ShipmentTracker();
        tracker.N("SHP-001");
        tracker.M("SHP-001", "VL02");
        tracker.M("SHP-001", "AP04");

        var result = tracker.M("SHP-001", "PK05");

        Assert.True(result);
        Assert.Equal("PK05", tracker.G("SHP-001"));
    }

    [Fact]
    public void M_Can_Transition_From_AP04_To_HD06()
    {
        var tracker = new ShipmentTracker();
        tracker.N("SHP-001");
        tracker.M("SHP-001", "VL02");
        tracker.M("SHP-001", "AP04");

        var result = tracker.M("SHP-001", "HD06");

        Assert.True(result);
        Assert.Equal("HD06", tracker.G("SHP-001"));
    }

    [Fact]
    public void M_Can_Transition_From_AP04_To_CA07()
    {
        var tracker = new ShipmentTracker();
        tracker.N("SHP-001");
        tracker.M("SHP-001", "VL02");
        tracker.M("SHP-001", "AP04");

        var result = tracker.M("SHP-001", "CA07");

        Assert.True(result);
        Assert.Equal("CA07", tracker.G("SHP-001"));
    }

    #endregion

    #region PK05 - Picked up

    [Fact]
    public void M_Can_Transition_From_PK05_To_IT08()
    {
        var tracker = new ShipmentTracker();
        tracker.N("SHP-001");
        tracker.M("SHP-001", "VL02");
        tracker.M("SHP-001", "AP04");
        tracker.M("SHP-001", "PK05");

        var result = tracker.M("SHP-001", "IT08");

        Assert.True(result);
        Assert.Equal("IT08", tracker.G("SHP-001"));
    }

    #endregion

    #region HD06 - Held (waiting)

    [Fact]
    public void M_Can_Transition_From_HD06_To_IT08()
    {
        var tracker = new ShipmentTracker();
        tracker.N("SHP-001");
        tracker.M("SHP-001", "VL02");
        tracker.M("SHP-001", "AP04");
        tracker.M("SHP-001", "HD06");

        var result = tracker.M("SHP-001", "IT08");

        Assert.True(result);
        Assert.Equal("IT08", tracker.G("SHP-001"));
    }

    [Fact]
    public void M_Can_Transition_From_HD06_To_CA07()
    {
        var tracker = new ShipmentTracker();
        tracker.N("SHP-001");
        tracker.M("SHP-001", "VL02");
        tracker.M("SHP-001", "AP04");
        tracker.M("SHP-001", "HD06");

        var result = tracker.M("SHP-001", "CA07");

        Assert.True(result);
        Assert.Equal("CA07", tracker.G("SHP-001"));
    }

    #endregion

    #region CA07 - Cancelled

    [Fact]
    public void M_Can_Transition_From_CA07_To_RF12()
    {
        var tracker = new ShipmentTracker();
        tracker.N("SHP-001");
        tracker.M("SHP-001", "VL02");
        tracker.M("SHP-001", "AP04");
        tracker.M("SHP-001", "CA07");

        var result = tracker.M("SHP-001", "RF12");

        Assert.True(result);
        Assert.Equal("RF12", tracker.G("SHP-001"));
    }

    #endregion

    #region IT08 - In Transit

    [Fact]
    public void M_Can_Transition_From_IT08_To_OD09()
    {
        var tracker = new ShipmentTracker();
        tracker.N("SHP-001");
        tracker.M("SHP-001", "VL02");
        tracker.M("SHP-001", "AP04");
        tracker.M("SHP-001", "PK05");
        tracker.M("SHP-001", "IT08");

        var result = tracker.M("SHP-001", "OD09");

        Assert.True(result);
        Assert.Equal("OD09", tracker.G("SHP-001"));
    }

    [Fact]
    public void M_Can_Transition_From_IT08_To_DL10()
    {
        var tracker = new ShipmentTracker();
        tracker.N("SHP-001");
        tracker.M("SHP-001", "VL02");
        tracker.M("SHP-001", "AP04");
        tracker.M("SHP-001", "PK05");
        tracker.M("SHP-001", "IT08");

        var result = tracker.M("SHP-001", "DL10");

        Assert.True(result);
        Assert.Equal("DL10", tracker.G("SHP-001"));
    }

    [Fact]
    public void M_Can_Transition_From_IT08_To_LO11()
    {
        var tracker = new ShipmentTracker();
        tracker.N("SHP-001");
        tracker.M("SHP-001", "VL02");
        tracker.M("SHP-001", "AP04");
        tracker.M("SHP-001", "PK05");
        tracker.M("SHP-001", "IT08");

        var result = tracker.M("SHP-001", "LO11");

        Assert.True(result);
        Assert.Equal("LO11", tracker.G("SHP-001"));
    }

    [Fact]
    public void M_Can_Transition_From_IT08_To_RT13()
    {
        var tracker = new ShipmentTracker();
        tracker.N("SHP-001");
        tracker.M("SHP-001", "VL02");
        tracker.M("SHP-001", "AP04");
        tracker.M("SHP-001", "PK05");
        tracker.M("SHP-001", "IT08");

        var result = tracker.M("SHP-001", "RT13");

        Assert.True(result);
        Assert.Equal("RT13", tracker.G("SHP-001"));
    }

    #endregion

    #region OD09 - Out for Delivery

    [Fact]
    public void M_Can_Transition_From_OD09_To_DL10()
    {
        var tracker = new ShipmentTracker();
        tracker.N("SHP-001");
        tracker.M("SHP-001", "VL02");
        tracker.M("SHP-001", "AP04");
        tracker.M("SHP-001", "PK05");
        tracker.M("SHP-001", "IT08");
        tracker.M("SHP-001", "OD09");

        var result = tracker.M("SHP-001", "DL10");

        Assert.True(result);
        Assert.Equal("DL10", tracker.G("SHP-001"));
    }

    [Fact]
    public void M_Can_Transition_From_OD09_To_RT13()
    {
        var tracker = new ShipmentTracker();
        tracker.N("SHP-001");
        tracker.M("SHP-001", "VL02");
        tracker.M("SHP-001", "AP04");
        tracker.M("SHP-001", "PK05");
        tracker.M("SHP-001", "IT08");
        tracker.M("SHP-001", "OD09");

        var result = tracker.M("SHP-001", "RT13");

        Assert.True(result);
        Assert.Equal("RT13", tracker.G("SHP-001"));
    }

    [Fact]
    public void M_Can_Transition_From_OD09_To_LO11()
    {
        var tracker = new ShipmentTracker();
        tracker.N("SHP-001");
        tracker.M("SHP-001", "VL02");
        tracker.M("SHP-001", "AP04");
        tracker.M("SHP-001", "PK05");
        tracker.M("SHP-001", "IT08");
        tracker.M("SHP-001", "OD09");

        var result = tracker.M("SHP-001", "LO11");

        Assert.True(result);
        Assert.Equal("LO11", tracker.G("SHP-001"));
    }

    #endregion

    #region DL10 - Delivered (terminal)

    [Fact]
    public void M_Cannot_Transition_From_DL10()
    {
        var tracker = new ShipmentTracker();
        tracker.N("SHP-001");
        tracker.M("SHP-001", "VL02");
        tracker.M("SHP-001", "AP04");
        tracker.M("SHP-001", "PK05");
        tracker.M("SHP-001", "IT08");
        tracker.M("SHP-001", "DL10");

        Assert.False(tracker.M("SHP-001", "CR01"));
        Assert.False(tracker.M("SHP-001", "RT13"));
    }

    #endregion

    #region LO11 - Lost

    [Fact]
    public void M_Can_Transition_From_LO11_To_FD14()
    {
        var tracker = new ShipmentTracker();
        tracker.N("SHP-001");
        tracker.M("SHP-001", "VL02");
        tracker.M("SHP-001", "AP04");
        tracker.M("SHP-001", "PK05");
        tracker.M("SHP-001", "IT08");
        tracker.M("SHP-001", "LO11");

        var result = tracker.M("SHP-001", "FD14");

        Assert.True(result);
        Assert.Equal("FD14", tracker.G("SHP-001"));
    }

    #endregion

    #region RF12 - Refunded (terminal)

    [Fact]
    public void M_Cannot_Transition_From_RF12()
    {
        var tracker = new ShipmentTracker();
        tracker.N("SHP-001");
        tracker.M("SHP-001", "VL02");
        tracker.M("SHP-001", "AP04");
        tracker.M("SHP-001", "CA07");
        tracker.M("SHP-001", "RF12");

        Assert.False(tracker.M("SHP-001", "CR01"));
        Assert.False(tracker.M("SHP-001", "DL10"));
    }

    #endregion

    #region RT13 - Returned to sender

    [Fact]
    public void M_Can_Transition_From_RT13_To_IT08()
    {
        var tracker = new ShipmentTracker();
        tracker.N("SHP-001");
        tracker.M("SHP-001", "VL02");
        tracker.M("SHP-001", "AP04");
        tracker.M("SHP-001", "PK05");
        tracker.M("SHP-001", "IT08");
        tracker.M("SHP-001", "RT13");

        var result = tracker.M("SHP-001", "IT08");

        Assert.True(result);
        Assert.Equal("IT08", tracker.G("SHP-001"));
    }

    [Fact]
    public void M_Can_Transition_From_RT13_To_HD06()
    {
        var tracker = new ShipmentTracker();
        tracker.N("SHP-001");
        tracker.M("SHP-001", "VL02");
        tracker.M("SHP-001", "AP04");
        tracker.M("SHP-001", "PK05");
        tracker.M("SHP-001", "IT08");
        tracker.M("SHP-001", "RT13");

        var result = tracker.M("SHP-001", "HD06");

        Assert.True(result);
        Assert.Equal("HD06", tracker.G("SHP-001"));
    }

    #endregion

    #region FD14 - Found (after lost)

    [Fact]
    public void M_Can_Transition_From_FD14_To_DL10()
    {
        var tracker = new ShipmentTracker();
        tracker.N("SHP-001");
        tracker.M("SHP-001", "VL02");
        tracker.M("SHP-001", "AP04");
        tracker.M("SHP-001", "PK05");
        tracker.M("SHP-001", "IT08");
        tracker.M("SHP-001", "LO11");
        tracker.M("SHP-001", "FD14");

        var result = tracker.M("SHP-001", "DL10");

        Assert.True(result);
        Assert.Equal("DL10", tracker.G("SHP-001"));
    }

    [Fact]
    public void M_Can_Transition_From_FD14_To_RF12()
    {
        var tracker = new ShipmentTracker();
        tracker.N("SHP-001");
        tracker.M("SHP-001", "VL02");
        tracker.M("SHP-001", "AP04");
        tracker.M("SHP-001", "PK05");
        tracker.M("SHP-001", "IT08");
        tracker.M("SHP-001", "LO11");
        tracker.M("SHP-001", "FD14");

        var result = tracker.M("SHP-001", "RF12");

        Assert.True(result);
        Assert.Equal("RF12", tracker.G("SHP-001"));
    }

    #endregion

    #region T, S and F - Counts and filters

    [Fact]
    public void T_Returns_Total_Shipment_Count()
    {
        var tracker = new ShipmentTracker();
        tracker.N("SHP-001");
        tracker.N("SHP-002");
        tracker.N("SHP-003");

        Assert.Equal(3, tracker.T);
    }

    [Fact]
    public void S_Returns_Count_Of_Shipments_In_Given_Status()
    {
        var tracker = new ShipmentTracker();
        tracker.N("SHP-001");
        tracker.N("SHP-002");
        tracker.M("SHP-002", "VL02");
        tracker.N("SHP-003");

        Assert.Equal(2, tracker.S("CR01"));
        Assert.Equal(1, tracker.S("VL02"));
    }

    [Fact]
    public void F_Returns_Shipment_Ids_In_Given_Status()
    {
        var tracker = new ShipmentTracker();
        tracker.N("SHP-001");
        tracker.N("SHP-002");
        tracker.M("SHP-001", "VL02");

        var inCR01 = tracker.F("CR01");

        Assert.Single(inCR01);
        Assert.Contains("SHP-002", inCR01);
    }

    #endregion

    #region Complete workflows

    [Fact]
    public void Happy_Path_Delivery_CR01_VL02_AP04_PK05_IT08_OD09_DL10()
    {
        var tracker = new ShipmentTracker();

        tracker.N("SHP-001");
        tracker.M("SHP-001", "VL02");
        tracker.M("SHP-001", "AP04");
        tracker.M("SHP-001", "PK05");
        tracker.M("SHP-001", "IT08");
        tracker.M("SHP-001", "OD09");
        tracker.M("SHP-001", "DL10");

        Assert.Equal("DL10", tracker.G("SHP-001"));
    }

    [Fact]
    public void Rejection_And_Resubmit_Workflow()
    {
        var tracker = new ShipmentTracker();

        tracker.N("SHP-001");
        tracker.M("SHP-001", "RJ03");
        tracker.M("SHP-001", "CR01");
        tracker.M("SHP-001", "VL02");
        tracker.M("SHP-001", "AP04");

        Assert.Equal("AP04", tracker.G("SHP-001"));
    }

    [Fact]
    public void Lost_And_Found_Then_Delivered_Workflow()
    {
        var tracker = new ShipmentTracker();

        tracker.N("SHP-001");
        tracker.M("SHP-001", "VL02");
        tracker.M("SHP-001", "AP04");
        tracker.M("SHP-001", "PK05");
        tracker.M("SHP-001", "IT08");
        tracker.M("SHP-001", "LO11");
        tracker.M("SHP-001", "FD14");
        tracker.M("SHP-001", "DL10");

        Assert.Equal("DL10", tracker.G("SHP-001"));
    }

    [Fact]
    public void Return_And_Redeliver_Workflow()
    {
        var tracker = new ShipmentTracker();

        tracker.N("SHP-001");
        tracker.M("SHP-001", "VL02");
        tracker.M("SHP-001", "AP04");
        tracker.M("SHP-001", "PK05");
        tracker.M("SHP-001", "IT08");
        tracker.M("SHP-001", "OD09");
        tracker.M("SHP-001", "RT13");
        tracker.M("SHP-001", "IT08");
        tracker.M("SHP-001", "DL10");

        Assert.Equal("DL10", tracker.G("SHP-001"));
    }

    [Fact]
    public void Cancellation_With_Refund_Workflow()
    {
        var tracker = new ShipmentTracker();

        tracker.N("SHP-001");
        tracker.M("SHP-001", "VL02");
        tracker.M("SHP-001", "AP04");
        tracker.M("SHP-001", "CA07");
        tracker.M("SHP-001", "RF12");

        Assert.Equal("RF12", tracker.G("SHP-001"));
    }

    [Fact]
    public void Hold_Then_Cancel_Workflow()
    {
        var tracker = new ShipmentTracker();

        tracker.N("SHP-001");
        tracker.M("SHP-001", "VL02");
        tracker.M("SHP-001", "AP04");
        tracker.M("SHP-001", "HD06");
        tracker.M("SHP-001", "CA07");
        tracker.M("SHP-001", "RF12");

        Assert.Equal("RF12", tracker.G("SHP-001"));
    }

    #endregion
}