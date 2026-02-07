namespace SharingIsCaring.Exercises;

/// <summary>
/// EXERCISE: Find the path to DL10 (Delivered)
/// 
/// Instructions:
/// 1. Replace the "????" placeholders with the correct status codes
/// 2. All tests must pass to complete the exercise
/// 
/// Available status codes:
/// CR01, VL02, RJ03, AP04, PK05, HD06, CA07, IT08, OD09, DL10, LO11, RF12, RT13, FD14
/// 
/// API:
/// - N(id) creates a new shipment (starts at CR01)
/// - M(id, status) moves to a new status (returns false if invalid transition)
/// - G(id) gets the current status
/// </summary>
public class FindThePathExercises
{
    #region Exercise 1: Happy Path (Easy)

    /// <summary>
    /// Find the shortest path from CR01 to DL10
    /// This is the "happy path" - a normal successful delivery
    /// </summary>
    [Fact]
    public void Exercise1_Find_The_Happy_Path_To_DL10()
    {
        var tracker = new ShipmentTracker();
        tracker.N("SHP-001");

        // TODO: Replace "????" with correct status codes
        Assert.True(tracker.M("SHP-001", "????"));
        Assert.True(tracker.M("SHP-001", "????"));
        Assert.True(tracker.M("SHP-001", "????"));
        Assert.True(tracker.M("SHP-001", "????"));
        Assert.True(tracker.M("SHP-001", "????"));
        Assert.True(tracker.M("SHP-001", "????"));

        Assert.Equal("DL10", tracker.G("SHP-001"));
    }

    #endregion

    #region Exercise 2: Lost and Found (Medium)

    /// <summary>
    /// Find a path where the shipment gets lost but then found and delivered
    /// The shipment must go through LO11 (Lost) and FD14 (Found) before reaching DL10
    /// </summary>
    [Fact]
    public void Exercise2_Lost_And_Found_Then_Delivered()
    {
        var tracker = new ShipmentTracker();
        tracker.N("SHP-001");

        // TODO: Replace "????" with correct status codes
        Assert.True(tracker.M("SHP-001", "????"));
        Assert.True(tracker.M("SHP-001", "????"));
        Assert.True(tracker.M("SHP-001", "????"));
        Assert.True(tracker.M("SHP-001", "????"));
        Assert.True(tracker.M("SHP-001", "LO11")); // Lost!
        Assert.True(tracker.M("SHP-001", "FD14")); // Found!
        Assert.True(tracker.M("SHP-001", "????")); // Delivered

        Assert.Equal("DL10", tracker.G("SHP-001"));
    }

    #endregion

    #region Exercise 3: The Long Way (Hard)

    /// <summary>
    /// Find a path that visits as many states as possible before reaching DL10
    /// You must visit at least 8 different states (including CR01 and DL10)
    /// Hint: Use rejection, hold, and return to make the journey longer!
    /// </summary>
    [Fact]
    public void Exercise3_Find_A_Long_Path_To_DL10()
    {
        var tracker = new ShipmentTracker();
        var visited = new HashSet<string>();

        tracker.N("SHP-001");
        visited.Add("CR01");

        // TODO: Add transitions and track visited states
        // Example:
        // Assert.True(tracker.M("SHP-001", "VL02")); visited.Add("VL02");

        // YOUR CODE HERE - add as many transitions as needed


        Assert.Equal("DL10", tracker.G("SHP-001"));
        visited.Add("DL10");

        Assert.True(visited.Count >= 8, $"You only visited {visited.Count} states. Try to visit at least 8!");
    }

    #endregion
}