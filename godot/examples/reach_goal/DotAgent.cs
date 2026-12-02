#nullable enable
using System;
using Godot;

using GodotGymnasium;

namespace ReachGoal;

/// <summary>
/// A dot that a neural network moves toward Goal.
/// Observation: vector from the dot to the goal. Action: direction to move in.
/// </summary>
public partial class DotAgent : Node2D, IControllableAgent
{
    [Export, AgentParameter] public float Speed { get; set; } = 200f;      // px per second
    [Export, AgentParameter] public float GoalRadius { get; set; } = 20f;  // px
    /// px: the goal is seen up to this distance (observed as 1), farther goals are clipped.
    /// Training: also the arena's width.
    [Export, AgentParameter] public float ViewRange { get; set; } = 400f;
    /// Physics frames an action is held before the next decision.
    [Export, AgentParameter] public int ActionRepeat { get; set; } = 1;
    const float DrawRadius = 8f;                           // px, drawing only

    public ActionType ActionType => ActionType.Box;
    public int ActionSize => 2;

    /// Global position (px).
    public Vector2 Goal { get; set; }

    /// Goal - dot position (px).
    public Vector2 RelativeGoal
    {
        get => Goal - GlobalPosition;
        set => Goal = GlobalPosition + value;
    }

    public bool IsGoalReached => RelativeGoal.Length() < GoalRadius;

    Vector2 _velocity;

    public override void _Ready()
    {
        Goal = GlobalPosition;
    }

    public void ApplyAction(ReadOnlySpan<float> action)
    {
        _velocity = new Vector2(action[0], action[1]) * Speed;
    }

    public override void _PhysicsProcess(double delta)
    {
        GlobalPosition += _velocity * (float)delta;
        QueueRedraw();
    }

    public float[] GetObservation()
    {
        var rel = RelativeGoal.LimitLength(ViewRange) / ViewRange;
        return new[] { rel.X, rel.Y };
    }

    public override void _Draw() => DrawCircle(Vector2.Zero, DrawRadius, new Color(0.3f, 0.5f, 1f));
}
