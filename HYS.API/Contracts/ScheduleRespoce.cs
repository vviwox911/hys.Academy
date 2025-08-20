namespace HYS.API.Contracts
{
    public record ScheduleRespoce(
        int id,
        List<int> participantIds,
        DateTime StartTime,
        DateTime EndTime);
}
