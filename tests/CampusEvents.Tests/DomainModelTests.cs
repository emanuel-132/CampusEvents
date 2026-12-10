using CampusEvents.Models;
using Xunit;

namespace CampusEvents.Tests;

public class DomainModelTests
{
    [Fact]
    public void NewEvent_DefaultsToDraftAndEmptyRegistrations()
    {
        var ev = new Event();

        Assert.Equal(EventStatus.Draft, ev.Status);
        Assert.NotNull(ev.Registrations);
        Assert.Empty(ev.Registrations);
    }

    [Fact]
    public void Event_CanTransitionBetweenValidStatuses()
    {
        var ev = new Event { Title = "Tech Talk", Status = EventStatus.Draft };

        ev.Status = EventStatus.Published;
        Assert.Equal(EventStatus.Published, ev.Status);

        ev.Status = EventStatus.Cancelled;
        Assert.Equal(EventStatus.Cancelled, ev.Status);
    }

    [Fact]
    public void Category_InitializesWithEmptyEventsCollection()
    {
        var category = new Category { Name = "Workshops" };

        Assert.Equal("Workshops", category.Name);
        Assert.NotNull(category.Events);
        Assert.Empty(category.Events);
    }

    [Fact]
    public void Event_RemainingCapacityMatchesCapacityMinusRegistrations()
    {
        var ev = new Event { Title = "Hackathon", Capacity = 2 };
        ev.Registrations.Add(new Registration());

        var remaining = ev.Capacity - ev.Registrations.Count;

        Assert.Equal(1, remaining);
    }
}
